# serve.py: entrega o visualizador, os modelos do jogo e as cenas do teste em http://127.0.0.1:8123
import http.server,os
A=os.path.dirname(os.path.abspath(__file__))
R={'/nm/':A+'/node_modules/','/jogo/':A+'/../../Assets/Jogo/','/fake/':A+'/../fake/','/':A+'/web/'}
class H(http.server.SimpleHTTPRequestHandler):
    def translate_path(s,p):
        p=p.split('?')[0]
        for k,v in R.items():
            if p.startswith(k): return os.path.join(v,p[len(k):])
    def log_message(s,*a): pass
H.extensions_map['.js']='text/javascript'
http.server.ThreadingHTTPServer(('127.0.0.1',8123),H).serve_forever()
