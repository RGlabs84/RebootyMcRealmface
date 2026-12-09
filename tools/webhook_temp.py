"""webhook_temp.py PORT OUT : a throwaway stand-in for Discord's webhook, for server-scenarios.ps1.

Listens on 127.0.0.1 only, answers 204 like Discord does, and appends each posted body to OUT as one line.
"""
import http.server
import sys

PORT, OUT = int(sys.argv[1]), sys.argv[2]


class Hook(http.server.BaseHTTPRequestHandler):
    def do_POST(self):
        body = self.rfile.read(min(int(self.headers.get("Content-Length", 0)), 65536)).decode("utf-8", "replace")
        with open(OUT, "a", encoding="utf-8") as f:
            f.write(body.replace("\n", " ") + "\n")
        self.send_response(204)
        self.end_headers()

    def log_message(self, *_):
        pass


http.server.HTTPServer(("127.0.0.1", PORT), Hook).serve_forever()
