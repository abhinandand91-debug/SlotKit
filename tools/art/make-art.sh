#!/bin/sh
# Makes the sample art and sounds in shared/ again. Needs macOS with Xcode's command line tools.
set -e
cd "$(dirname "$0")"
python3 make_art.py
swift svg-to-png.swift svg ../../shared/art
