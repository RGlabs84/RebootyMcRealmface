r"""ftp_temp.py root port user password: a throwaway FTP server for one test (server-scenarios.ps1, scenario "ftp").

Serves ROOT (the test server's own folder) on 127.0.0.1:PORT to one user, read and write, like a rented host's FTP. Runs until
killed. Needs pyftpdlib, installed only in a scratch environment for the test (owner, 2026-12-08: "setting up a small ftp server
alongside the valheim server TEMP for this test only"). Never point it at anything but a test server's folder.
"""
import sys

from pyftpdlib.authorizers import DummyAuthorizer
from pyftpdlib.handlers import FTPHandler
from pyftpdlib.servers import FTPServer


def main(root, port, user, password):
    auth = DummyAuthorizer()
    auth.add_user(user, password, root, perm="elrw")   # list, read, write: what the widget needs
    handler = FTPHandler
    handler.authorizer = auth
    handler.passive_ports = range(60100, 60120)
    server = FTPServer(("127.0.0.1", int(port)), handler)
    print(f"ftp_temp: serving on 127.0.0.1:{port}", flush=True)
    server.serve_forever()


if __name__ == "__main__":
    main(*sys.argv[1:5])
