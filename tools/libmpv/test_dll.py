"""libmpv-2.dll 을 창·소리 없이(vo=null, ao=null) 직접 불러 시험한다.

    python -I test_dll.py <libmpv-2.dll> <시험 폴더> <결과.json> [--yt-dlp yt-dlp.exe] [--scripts 앱의 scripts 폴더] [--net]

시험 폴더의 media/ 는 처음 실행 때 PATH 의 ffmpeg 로 만든다(옛 DLL·새 DLL 이 같은 파일을 쓴다).
"""
import argparse, ctypes as C, faulthandler, json, shutil, subprocess, sys, time
from pathlib import Path

ap = argparse.ArgumentParser()
ap.add_argument("dll"); ap.add_argument("work"); ap.add_argument("out")
ap.add_argument("--only", default="", help="이름에 이 글자가 든 항목만"); ap.add_argument("--yt-dlp"); ap.add_argument("--scripts"); ap.add_argument("--net", action="store_true")
A = ap.parse_args()
WORK = Path(A.work).resolve(); MEDIA = WORK / "media"; SHOT = WORK / ("shot-" + Path(A.out).stem)
NOWIN = 0x08000000

SRT = "1\n00:00:00,500 --> 00:00:02,500\n안녕하세요 자막 시험입니다\n\n2\n00:00:02,600 --> 00:00:03,500\n두 번째 줄\n"
ASS = ("[Script Info]\nScriptType: v4.00+\nPlayResX: 640\nPlayResY: 360\n\n[V4+ Styles]\n"
       "Format: Name, Fontname, Fontsize, PrimaryColour, Alignment, Outline\nStyle: Default,Malgun Gothic,32,&H00FFFFFF,2,2\n\n"
       "[Events]\nFormat: Layer, Start, End, Style, Text\nDialogue: 0,0:00:00.50,0:00:02.50,Default,{\\b1}ASS 자막 시험\n")
SMI = ("<SAMI><BODY>\n<SYNC Start=500><P Class=KRCC>\n옛 자막 형식 시험입니다 안녕하세요 반갑습니다\n"
       "<SYNC Start=2500><P Class=KRCC>&nbsp;\n</BODY></SAMI>\n")
# (파일, 영상 인코더, 소리 인코더)
AV = [("h264_aac.mp4", "libx264", "aac"), ("hevc_aac.mp4", "libx265", "aac"), ("av1_opus.mp4", "libsvtav1", "libopus"),
      ("vp9_flac.mp4", "libvpx-vp9", "flac"), ("h264_ac3.mkv", "libx264", "ac3"), ("hevc_flac.mkv", "libx265", "flac"),
      ("vp9_opus.webm", "libvpx-vp9", "libopus"), ("av1_opus.webm", "libsvtav1", "libopus"), ("av1_ac3.mkv", "libsvtav1", "ac3"),
      ("mpeg4_mp3.avi", "mpeg4", "libmp3lame"), ("wmv2_wma.wmv", "wmv2", "wmav2"), ("h264_aac.ts", "libx264", "aac"),
      ("h264_aac.flv", "libx264", "aac"), ("mpeg2_mp2.mpg", "mpeg2video", "mp2"), ("theora_vorbis.ogv", "libtheora", "libvorbis")]
AUD = [("a.m4a", "aac"), ("a.opus", "libopus"), ("a.ac3", "ac3"), ("a.flac", "flac"), ("a.mp3", "libmp3lame"),
       ("a.ogg", "libvorbis"), ("a.wav", "pcm_s16le"), ("a.wma", "wmav2")]

def make_media():
    if MEDIA.exists():
        return
    tmp = WORK / "media.tmp"; shutil.rmtree(tmp, ignore_errors=True); tmp.mkdir(parents=True)
    base = ["ffmpeg", "-v", "error", "-y", "-f", "lavfi", "-i", "testsrc2=size=640x360:rate=25:duration=4",
            "-f", "lavfi", "-i", "sine=frequency=440:sample_rate=48000:duration=4"]
    for name, v, a in AV:
        subprocess.run(base + ["-c:v", v, "-pix_fmt", "yuv420p", "-c:a", a, "-ac", "2", str(tmp / name)], check=True, creationflags=NOWIN)
    for name, a in AUD:
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "lavfi", "-i", "sine=sample_rate=48000:duration=3",
                        "-c:a", a, "-ac", "2", str(tmp / name)], check=True, creationflags=NOWIN)
    (tmp / "utf8.srt").write_text(SRT, encoding="utf-8")
    (tmp / "cp949.srt").write_text(SRT, encoding="cp949")
    (tmp / "style.ass").write_text(ASS, encoding="utf-8")
    (tmp / "cp949.smi").write_text(SMI, encoding="cp949")
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(tmp / "h264_aac.mp4"), "-i", str(tmp / "utf8.srt"),
                    "-i", str(tmp / "style.ass"), "-map", "0", "-map", "1", "-map", "2", "-c", "copy", str(tmp / "embedded.mkv")],
                   check=True, creationflags=NOWIN)
    tmp.rename(MEDIA)

class Event(C.Structure):
    _fields_ = [("event_id", C.c_int), ("error", C.c_int), ("userdata", C.c_uint64), ("data", C.c_void_p)]
class Prop(C.Structure):
    _fields_ = [("name", C.c_char_p), ("format", C.c_int), ("data", C.c_void_p)]
class LogMsg(C.Structure):
    _fields_ = [("prefix", C.c_char_p), ("level", C.c_char_p), ("text", C.c_char_p), ("log_level", C.c_int)]
class EndFile(C.Structure):
    _fields_ = [("reason", C.c_int), ("error", C.c_int)]

lib = C.CDLL(str(Path(A.dll).resolve()))
def proto(n, res, *args):
    f = getattr(lib, n); f.restype = res; f.argtypes = list(args); return f
H = C.c_void_p
create = proto("mpv_create", H); init = proto("mpv_initialize", C.c_int, H)
set_opt = proto("mpv_set_option_string", C.c_int, H, C.c_char_p, C.c_char_p)
set_prop = proto("mpv_set_property_string", C.c_int, H, C.c_char_p, C.c_char_p)
get_prop = proto("mpv_get_property_string", C.c_void_p, H, C.c_char_p)
free = proto("mpv_free", None, C.c_void_p)
command = proto("mpv_command", C.c_int, H, C.POINTER(C.c_char_p))
command_async = proto("mpv_command_async", C.c_int, H, C.c_uint64, C.POINTER(C.c_char_p))
abort_async = proto("mpv_abort_async_command", None, H, C.c_uint64)
observe = proto("mpv_observe_property", C.c_int, H, C.c_uint64, C.c_char_p, C.c_int)
unobserve = proto("mpv_unobserve_property", C.c_int, H, C.c_uint64)
log_req = proto("mpv_request_log_messages", C.c_int, H, C.c_char_p)
wait_event = proto("mpv_wait_event", C.POINTER(Event), H, C.c_double)
wakeup = proto("mpv_wakeup", None, H)
destroy = proto("mpv_terminate_destroy", None, H)
err_str = proto("mpv_error_string", C.c_char_p, C.c_int)

def argv(args):
    return (C.c_char_p * (len(args) + 1))(*[a.encode("utf-8") for a in args], None)

class Mpv:
    def __init__(self, extra=(), config_dir=None):
        self.h = create()
        opts = [("vo", "null"), ("ao", "null"), ("hwdec", "no"), ("keep-open", "yes"), ("ytdl", "yes"),
                ("ytdl-format", "bestvideo[height<=?1440]+bestaudio/best"),
                ("ytdl-raw-options", "write-auto-subs=,sub-langs=(ko|en|ja|zh).*|.*-orig"), ("slang", "ko,kor,ko-orig"),
                ("input-default-bindings", "yes"), ("input-vo-keyboard", "yes"), ("sub-font-size", "90"),
                ("sub-border-size", "4"), ("sub-ass-override", "scale"), ("sub-auto", "no"), *extra]
        if config_dir:
            opts += [("config", "yes"), ("config-dir", str(config_dir)), ("load-scripts", "yes")]
        self.rejected = [k for k, v in opts if set_opt(self.h, k.encode(), v.encode("utf-8")) < 0]
        rc = init(self.h)
        if rc < 0:
            raise RuntimeError("init " + err_str(rc).decode())
        log_req(self.h, b"v")
        self.logs, self.errors, self.replies, self.changes, self.ended, self.events = [], [], {}, {}, [], []

    def pump(self, seconds, until=None):
        end = time.time() + seconds
        while True:
            e = wait_event(self.h, 0.05).contents
            i = e.event_id
            if i:
                self.events.append(i)
            if i == 2 and e.data:
                m = C.cast(e.data, C.POINTER(LogMsg)).contents
                line = "%s %s: %s" % (m.level.decode(), m.prefix.decode(), m.text.decode("utf-8", "replace").strip())
                self.logs.append(line)
                if m.level in (b"error", b"fatal"):
                    self.errors.append(line[:200])
            elif i == 5:
                self.replies[e.userdata] = e.error
            elif i == 7 and e.data:
                ef = C.cast(e.data, C.POINTER(EndFile)).contents
                self.ended.append((ef.reason, ef.error))
            elif i == 22 and e.data:
                p = C.cast(e.data, C.POINTER(Prop)).contents
                self.changes[p.name.decode()] = self.changes.get(p.name.decode(), 0) + 1
            if until and until():
                return True
            if time.time() > end:
                return False

    def get(self, name):
        p = get_prop(self.h, name.encode())
        if not p:
            return None
        s = C.string_at(p).decode("utf-8", "replace"); free(p); return s
    def set(self, name, value):
        return set_prop(self.h, name.encode(), value.encode("utf-8"))
    def cmd(self, *args):
        return command(self.h, argv(args))
    def load(self, path, seconds=20):
        n = self.events.count(21)
        self.cmd("loadfile", str(path), "replace")
        return self.pump(seconds, lambda: self.events.count(21) > n or bool(self.ended and self.ended[-1][0] == 4))
    def close(self):
        destroy(self.h)

R = {"version": None, "cases": {}}
def case(name, fn):
    if A.only not in name:
        return
    print("... " + name, flush=True)
    t = time.time()
    try:
        r = fn()
    except Exception as ex:
        r = {"ok": False, "exception": repr(ex)}
    r["seconds"] = round(time.time() - t, 1)
    R["cases"][name] = r
    print(("PASS " if r["ok"] else "FAIL ") + name, flush=True)

def num(x):
    try: return float(x)
    except (TypeError, ValueError): return None

def play_file(name, video):
    def run():
        m = Mpv([("untimed", "yes")] if video else [])
        try:
            loaded = m.load(MEDIA / name)
            r = {"vcodec": m.get("video-codec"), "acodec": m.get("audio-codec-name"), "format": m.get("file-format"),
                 "w": m.get("video-params/w"), "duration": round(num(m.get("duration")) or 0, 1)}
            if video:
                # 2초 지점의 디코딩 결과를 PNG 로 저장해 옛 DLL 과 픽셀을 비교한다
                m.set("pause", "yes"); m.cmd("seek", "2", "absolute+exact"); m.pump(1.0)
                png = SHOT / (name + ".png"); png.unlink(missing_ok=True)
                m.cmd("screenshot-to-file", str(png), "video")
                r["png"] = png.name if png.exists() else None
                m.set("pause", "no")
            eof = m.pump(12, lambda: m.get("eof-reached") == "yes")
            r.update(eof=eof, errors=m.errors[:5])
            r["ok"] = loaded and eof and not m.errors and bool(r["acodec"]) and (not video or (r["w"] == "640" and bool(r["png"])))
            return r
        finally:
            m.close()
    return run

def subtitle(sub, expect, external=True):
    def run():
        m = Mpv([("pause", "yes"), ("sub-codepage", "auto")])
        try:
            m.load(MEDIA / ("h264_aac.mp4" if external else "embedded.mkv"))
            if external:
                m.cmd("sub-add", str(MEDIA / sub), "select")
            else:
                m.set("sid", sub)
            m.cmd("seek", "1", "absolute+exact"); m.pump(1.5)
            r = {"text": m.get("sub-text"), "start": m.get("sub-start/full"), "lines": bool(m.get("sub-lines")), "errors": m.errors[:5]}
            r["ok"] = expect in (r["text"] or "") and r["start"] is not None
            return r
        finally:
            m.close()
    return run

def api():
    # 앱이 쓰는 비동기 명령·취소·속성 관찰·키 바인딩·목록·화면 조정·lavfi-complex
    m = Mpv()
    try:
        names = ["time-pos", "sub-start/full", "sub-end/full", "sub-text", "sid", "sub-delay", "pause"]
        obs = [observe(m.h, 0x48505000 + i, n.encode(), 1) for i, n in enumerate(names)]
        m.load(MEDIA / "h264_aac.mp4")
        rc = command_async(m.h, 7, argv(("sub-add", str(MEDIA / "utf8.srt"), "select")))
        m.pump(3, lambda: 7 in m.replies)
        command_async(m.h, 8, argv(("loadfile", str(MEDIA / "h264_ac3.mkv"), "append"))); abort_async(m.h, 8)
        m.pump(3, lambda: 8 in m.replies)
        props = {p: m.set(p, v) for p, v in [("video-zoom", "0.5"), ("video-pan-x", "0.1"), ("video-pan-y", "-0.1"), ("speed", "1.5"),
                 ("volume", "40"), ("mute", "yes"), ("audio-delay", "0.2"), ("sub-delay", "0.3"), ("loop-file", "inf"),
                 ("loop-playlist", "no"), ("ab-loop-a", "1"), ("ab-loop-b", "2"), ("sub-scale", "1.2"), ("audio-device", "auto")]}
        cmds = {c[0] + " " + c[1]: m.cmd(*c) for c in [("keybind", "MBTN_LEFT_DBL", "ignore"), ("show-text", "x", "100"),
                ("add", "sub-scale", "0.1"), ("cycle", "pause"), ("seek", "1", "absolute")]}
        graph = ("[vid1]split=2[bg][fg];[bg]scale=320:180:force_original_aspect_ratio=increase,crop=320:180,gblur=sigma=6,"
                 "scale=1920:1080[b];[fg]scale=1920:1080:force_original_aspect_ratio=decrease[f];[b][f]overlay=(W-w)/2:(H-h)/2[vo];[aid1]anull[ao]")
        m.set("ab-loop-a", "no"); m.set("ab-loop-b", "no"); m.set("pause", "no")
        graph_rc = m.set("lavfi-complex", graph); m.pump(2.5)
        ambient_w = m.get("video-out-params/dw") or m.get("video-params/w")
        m.set("lavfi-complex", ""); m.pump(0.5)
        r = {"observe": obs, "changes": sorted(m.changes), "async_rc": rc, "reply_subadd": m.replies.get(7), "reply_aborted": m.replies.get(8),
             "prop_fail": [k for k, v in props.items() if v < 0], "cmd_fail": [k for k, v in cmds.items() if v < 0],
             "lavfi_rc": graph_rc, "ambient_w": ambient_w, "bindings": bool(m.get("input-bindings")),
             "devices": bool(m.get("audio-device-list")), "tracks": m.get("track-list/count"), "errors": m.errors[:5]}
        for i in range(len(names)):
            unobserve(m.h, 0x48505000 + i)
        r["ok"] = (not any(obs) and {"time-pos", "sid", "pause"} <= set(m.changes) and rc == 0 and r["reply_subadd"] == 0
                   and not r["prop_fail"] and not r["cmd_fail"] and graph_rc == 0 and ambient_w == "1920" and not m.errors)
        return r
    finally:
        m.close()

def shutdown():
    # 재생 중 종료를 여러 번: 멈추지 않고 끝나야 한다
    times = []
    for i in range(15):
        m = Mpv()
        m.cmd("loadfile", str(MEDIA / AV[i % len(AV)][0]), "replace"); m.pump(0.02 * (i % 5))
        wakeup(m.h); t = time.time(); m.close(); times.append(time.time() - t)
    return {"ok": max(times) < 3, "max_close_s": round(max(times), 3)}

def hwdec_copy(name):
    # 창 없이 되는 복사 방식 하드웨어 디코딩만(화면에 직접 그리는 방식은 시험하지 못한다)
    def run():
        m = Mpv([("hwdec", "d3d11va-copy"), ("untimed", "yes")])
        try:
            m.load(MEDIA / name); m.pump(1.0)
            r = {"hwdec": m.get("hwdec-current"), "errors": m.errors[:5]}
            r["ok"] = r["hwdec"] == "d3d11va-copy"
            return r
        finally:
            m.close()
    return run

def net(url, config_dir=None, ytdl=False, seek=True):
    def run():
        extra = [("pause", "no")]
        if ytdl and A.yt_dlp:
            extra.append(("script-opts", "ytdl_hook-ytdl_path=" + str(Path(A.yt_dlp).resolve()).replace("\\", "/")))
        m = Mpv(extra, config_dir)
        try:
            loaded = m.load(url, 90)
            m.pump(15, lambda: (num(m.get("time-pos")) or 0) > 1.5)
            r = {"loaded": loaded, "w": m.get("video-params/w"), "vcodec": m.get("video-format"), "acodec": m.get("audio-codec-name"),
                 "format": m.get("file-format"), "pos": num(m.get("time-pos"))}
            if seek:
                m.cmd("seek", "8", "absolute"); m.pump(15, lambda: (num(m.get("time-pos")) or 0) > 8.3)
                r["pos_after_seek"] = num(m.get("time-pos"))
            r["curl"] = any(" curl" in l.split(":")[0] for l in m.logs)
            r["script_lines"] = [l[:160] for l in m.logs if "sponsorblock" in l.lower()][:4]
            r["sub_tracks"] = sum(1 for i in range(int(m.get("track-list/count") or 0)) if m.get("track-list/%d/type" % i) == "sub")
            r["errors"] = m.errors[:8]
            r["ok"] = loaded and (r["pos"] or 0) > 1 and bool(r["vcodec"]) and (not seek or (r["pos_after_seek"] or 0) > 8)
            return r
        finally:
            m.close()
    return run

def quit_while_streaming(url):
    # 받는 도중에 닫기: FFmpeg DASH 디먹서가 여기서 끝없이 도는 결함이 있었다(tools/patches)
    def run():
        times = []
        for _ in range(4):
            m = Mpv()
            m.load(url, 60); m.pump(1.0)
            t = time.time(); m.close(); times.append(round(time.time() - t, 2))
        return {"ok": max(times) < 10, "close_s": times}
    return run

def main():
    sys.stdout.reconfigure(encoding="utf-8")
    # 멈추면 어디서 멈췄는지 남기고 끝낸다
    faulthandler.dump_traceback_later(420, exit=True)
    make_media(); SHOT.mkdir(parents=True, exist_ok=True)
    m = Mpv(); R["version"] = [m.get("mpv-version"), m.get("ffmpeg-version"), m.get("libplacebo-version")]; R["rejected_options"] = m.rejected; m.close()
    print(R["version"], "거절된 옵션:", R["rejected_options"])
    for name, _, _ in AV:
        case("play " + name, play_file(name, True))
    for name, _ in AUD:
        case("play " + name, play_file(name, False))
    case("sub utf8.srt", subtitle("utf8.srt", "자막 시험"))
    case("sub cp949.srt", subtitle("cp949.srt", "자막 시험"))
    case("sub cp949.smi", subtitle("cp949.smi", "옛 자막 형식"))
    case("sub style.ass", subtitle("style.ass", "ASS 자막"))
    case("sub embedded srt", subtitle("1", "자막 시험", external=False))
    case("sub embedded ass", subtitle("2", "ASS 자막", external=False))
    case("api async/observe/commands/lavfi", api)
    case("shutdown", shutdown)
    for name in ("h264_aac.mp4", "hevc_aac.mp4", "vp9_opus.webm", "av1_opus.webm"):
        case("hwdec d3d11va-copy " + name, hwdec_copy(name))
    if A.net:
        cfg = WORK / "mpvcfg"
        if A.scripts:
            shutil.rmtree(cfg, ignore_errors=True)
            shutil.copytree(A.scripts, cfg / "scripts")
            (cfg / "script-opts").mkdir()
            (cfg / "script-opts" / "sponsorblock.conf").write_text(
                "python_path=%s\nskip_categories=sponsor,intro,outro,selfpromo,interaction\nreport_views=no\nauto_upvote=no\n"
                % sys.executable.replace("\\", "/"), encoding="utf-8")
        case("https mp4", net("https://test-videos.co.uk/vids/bigbuckbunny/mp4/h264/360/Big_Buck_Bunny_360_10s_1MB.mp4", seek=False))
        case("https hls", net("https://test-streams.mux.dev/x36xhzz/x36xhzz.m3u8"))
        case("https dash mpd", net("https://dash.akamaized.net/akamai/bbb_30fps/bbb_30fps.mpd"))
        case("https quit while streaming mp4", quit_while_streaming("https://test-videos.co.uk/vids/bigbuckbunny/mp4/h264/360/Big_Buck_Bunny_360_10s_1MB.mp4"))
        case("https quit while streaming hls", quit_while_streaming("https://test-streams.mux.dev/x36xhzz/x36xhzz.m3u8"))
        case("https quit while streaming dash", quit_while_streaming("https://dash.akamaized.net/akamai/bbb_30fps/bbb_30fps.mpd"))
        case("yt-dlp youtube + sponsorblock", net("https://www.youtube.com/watch?v=aqz-KE-bpKQ", cfg if A.scripts else None, ytdl=True))
    n = sum(c["ok"] for c in R["cases"].values())
    R["summary"] = "%d/%d" % (n, len(R["cases"]))
    Path(A.out).write_text(json.dumps(R, ensure_ascii=False, indent=1), encoding="utf-8")
    print("통과", R["summary"])

main()
