#!/usr/bin/env python3
"""Tiny local web server for the Path to Heaven WebGL playtest build.

Double-clicking index.html does not work for Unity WebGL builds because
browsers block loading local game files from file://. This serves the same
folder over http://localhost instead and opens the default browser.
"""
import http.server
import os
import sys
import threading
import webbrowser

ROOT = os.path.dirname(os.path.abspath(__file__))


class Handler(http.server.SimpleHTTPRequestHandler):
    extensions_map = {
        **http.server.SimpleHTTPRequestHandler.extensions_map,
        ".html": "text/html; charset=utf-8",
        ".js": "application/javascript; charset=utf-8",
        ".wasm": "application/wasm",
        ".unityweb": "application/octet-stream",
        ".json": "application/json",
    }

    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=ROOT, **kwargs)

    def log_message(self, format, *args):
        pass  # keep the window quiet for non-technical players

    def end_headers(self):
        self.send_header("Cache-Control", "no-cache")
        super().end_headers()


def main():
    server = None
    port = 8000
    for candidate in range(8000, 8020):
        try:
            server = http.server.ThreadingHTTPServer(("127.0.0.1", candidate), Handler)
            port = candidate
            break
        except OSError:
            continue

    if server is None:
        print("Could not find a free local port (8000-8019).")
        print("Close any other copies of the game server and try again.")
        return 1

    url = "http://localhost:%d/" % port
    print()
    print("  Path to Heaven - local playtest server")
    print("  --------------------------------------")
    print("  A browser tab should open by itself. If it does not, open:")
    print("  " + url)
    print()
    print("  Keep this window open while playing.")
    print("  Close this window to stop the server.")
    print()

    try:
        threading.Timer(0.4, lambda: webbrowser.open(url)).start()
        server.serve_forever()
    except KeyboardInterrupt:
        print("\nServer stopped.")
    finally:
        server.server_close()
    return 0


if __name__ == "__main__":
    sys.exit(main())
