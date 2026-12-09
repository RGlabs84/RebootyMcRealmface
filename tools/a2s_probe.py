r"""a2s_probe.py host port: ask a Valheim server's Steam query port for A2S_INFO and A2S_RULES, the way Watchy McRealmface does.

Prints one line per finding, "PASS  ..." or "FAIL  ...", and the rules it got. Exit 0 when the info answered and the mod's rb_* rules
are there, 1 otherwise. Standard library only.
"""
import socket
import struct
import sys


def ask(sock, addr, payload):
    sock.sendto(payload, addr)
    data, _ = sock.recvfrom(65535)
    if data[:4] != b"\xff\xff\xff\xff":
        raise ValueError("not a single-packet A2S answer")
    return data


def cstr(b, i):
    j = b.index(b"\x00", i)
    return b[i:j].decode("utf-8", "replace"), j + 1


def main(host, port):
    addr = (host, int(port))
    s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    s.settimeout(4)
    ok = True
    try:
        q = b"\xff\xff\xff\xffTSource Engine Query\x00"
        d = ask(s, addr, q)
        if d[4] == 0x41:
            d = ask(s, addr, q + d[5:9])
        if d[4] != 0x49:
            raise ValueError(f"unexpected info type {d[4]:#x}")
        name, i = cstr(d, 6)
        for _ in range(3):
            _, i = cstr(d, i)
        players = d[i + 2]
        print(f"PASS  a2s info answered: name '{name}', {players} player(s)")
    except (OSError, ValueError) as e:
        print(f"FAIL  a2s info: {e}")
        return 1
    try:
        q = b"\xff\xff\xff\xffV\xff\xff\xff\xff"
        d = ask(s, addr, q)
        if d[4] == 0x41:
            d = ask(s, addr, b"\xff\xff\xff\xffV" + d[5:9])
        if d[4] != 0x45:
            raise ValueError(f"unexpected rules type {d[4]:#x}")
        n = struct.unpack_from("<H", d, 5)[0]
        i, rules = 7, {}
        for _ in range(n):
            k, i = cstr(d, i)
            v, i = cstr(d, i)
            rules[k] = v
        mine = {k: v for k, v in rules.items() if k.startswith("rb_")}
        print(f"      rules: {len(rules)} in all; the mod's: {mine}")
        for k in ("rb_up", "rb_mem", "rb_n", "rb_rs", "rb_sd", "rb_v"):
            present = k in mine
            ok &= present
            print(f"{'PASS' if present else 'FAIL'}  a2s rule {k} present ({mine.get(k, 'missing')})")
    except (OSError, ValueError) as e:
        print(f"FAIL  a2s rules: {e}")
        return 1
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1], sys.argv[2]))
