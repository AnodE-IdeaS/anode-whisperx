#!/bin/sh
# AnodE WhisperX installer for Linux: run   ./Install.sh   in a terminal.
cd "$(dirname "$0")" || exit 1
chmod +x ./anode-whisperx-setup
exec ./anode-whisperx-setup install "$@"
