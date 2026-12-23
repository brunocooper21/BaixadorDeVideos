"""Teste local do gerador de opções de download. Requer yt-dlp, ffmpeg e o TestRules.dll."""
import functools, hashlib, json, pathlib, subprocess, sys, tempfile, threading
from http.server import ThreadingHTTPServer,SimpleHTTPRequestHandler
dotnet,harness=sys.argv[1:3]
with tempfile.TemporaryDirectory() as d:
    root=pathlib.Path(d); web=root/'web'; web.mkdir()
    for i in (1,2):
        subprocess.run(['ffmpeg','-v','error','-f','lavfi','-i','testsrc2=size=640x360:rate=24','-t',str(i),'-c:v','libx264','-pix_fmt','yuv420p',str(web/f'video-{i}.mp4')],check=True)
    class Handler(SimpleHTTPRequestHandler):
        def log_message(self,*args):pass
    srv=ThreadingHTTPServer(('127.0.0.1',0),functools.partial(Handler,directory=str(web)))
    threading.Thread(target=srv.serve_forever,daemon=True).start()
    urls=[f'http://127.0.0.1:{srv.server_port}/video-{i}.mp4' for i in (1,2)]
    try:
        for mode,count in [(3,1),(4,2)]:
            out=root/str(mode);out.mkdir()
            opts=json.loads(subprocess.check_output([dotnet,harness,str(mode),str(out),*urls[:count]]))
            assert len(opts)==count
            for opt in opts:
                ret=subprocess.check_output([sys.executable,'-m','yt_dlp','--ignore-config',*opt],text=True,stderr=subprocess.STDOUT)
                assert 'TEST_OK|' in ret,ret
            results=list(out.glob('*.mp4'));assert len(results)==count
            for f in results:
                assert hashlib.sha256(f.read_bytes()).digest()==hashlib.sha256((web/f.name).read_bytes()).digest()
                subprocess.run(['ffmpeg','-v','error','-i',str(f),'-f','null','-'],check=True)
            print(f'Modo {mode}: {count} arquivos, integridade e reprodução verificadas.')
    finally:srv.shutdown()
