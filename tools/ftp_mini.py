"""ftp_mini.py FOLDER PORT USER PASSWORD : a throwaway FTP server for server-scenarios.ps1, Python's own library only.

127.0.0.1 only, one login, passive mode, plain FTP: just what .NET's FtpWebRequest uses to read and to write one file.
ftp_temp.py (pyftpdlib) does the same when a venv with that package is there.
"""
import os
import socket
import socketserver
import sys

ROOT, PORT, USER, PASSWORD = os.path.realpath(sys.argv[1]), int(sys.argv[2]), sys.argv[3], sys.argv[4]


class Session(socketserver.StreamRequestHandler):
    cwd, user, ok, pasv = "/", "", False, None

    def say(self, text):
        self.wfile.write((text + "\r\n").encode("utf-8"))

    def local(self, name):
        path = name if name.startswith("/") else self.cwd.rstrip("/") + "/" + name
        real = os.path.realpath(os.path.join(ROOT, path.lstrip("/")))
        return real if real == ROOT or real.startswith(ROOT + os.sep) else None

    def data(self):
        conn, _ = self.pasv.accept()
        self.pasv.close()
        self.pasv = None
        return conn

    def handle(self):
        self.say("220 ready")
        while True:
            line = self.rfile.readline(4096)
            if not line:
                return
            cmd, _, arg = line.decode("utf-8", "replace").strip().partition(" ")
            cmd = cmd.upper()
            if cmd == "USER":
                self.user = arg
                self.say("331 password")
            elif cmd == "PASS":
                self.ok = self.user == USER and arg == PASSWORD
                self.say("230 in" if self.ok else "530 no")
            elif cmd == "QUIT":
                self.say("221 bye")
                return
            elif not self.ok:
                self.say("530 log in first")
            elif cmd in ("OPTS", "TYPE", "NOOP"):
                self.say("200 ok")
            elif cmd == "PWD":
                self.say(f'257 "{self.cwd}"')
            elif cmd == "CWD":
                real = self.local(arg)
                if real and os.path.isdir(real):
                    self.cwd = "/" + os.path.relpath(real, ROOT).replace("\\", "/").replace(".", "", 1) if real == ROOT else "/" + os.path.relpath(real, ROOT).replace("\\", "/")
                    self.say("250 ok")
                else:
                    self.say("550 no such folder")
            elif cmd == "PASV":
                self.pasv = socket.create_server(("127.0.0.1", 0))
                self.pasv.settimeout(15)
                p = self.pasv.getsockname()[1]
                self.say(f"227 Entering Passive Mode (127,0,0,1,{p >> 8},{p & 255})")
            elif cmd in ("RETR", "STOR"):
                real = self.local(arg)
                if not real or self.pasv is None or (cmd == "RETR" and not os.path.isfile(real)):
                    self.say("550 cannot")
                    continue
                self.say("150 go")
                with self.data() as conn:
                    if cmd == "RETR":
                        with open(real, "rb") as f:
                            conn.sendall(f.read())
                    else:
                        with open(real, "wb") as f:
                            while chunk := conn.recv(65536):
                                f.write(chunk)
                self.say("226 done")
            else:
                self.say("502 not here")


class Server(socketserver.ThreadingTCPServer):
    allow_reuse_address = True
    daemon_threads = True


Server(("127.0.0.1", PORT), Session).serve_forever()
