#!/bin/bash
# Starts the local game server on macOS. Double-click this file to play.
cd "$(dirname "$0")" || exit 1

PYTHON=""
if command -v python3 >/dev/null 2>&1; then
  PYTHON="python3"
elif command -v python >/dev/null 2>&1; then
  PYTHON="python"
fi

if [ -z "$PYTHON" ]; then
  echo
  echo "Python 3 is needed to start the local game server."
  echo "Install it from https://www.python.org/downloads/ (or: brew install python),"
  echo "or ask for the hosted web link instead."
  echo
  read -n 1 -s -r -p "Press any key to close..."
  echo
  exit 1
fi

"$PYTHON" play.py
status=$?
if [ $status -ne 0 ]; then
  echo
  read -n 1 -s -r -p "The server stopped. Press any key to close..."
  echo
fi
