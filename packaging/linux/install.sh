#!/usr/bin/env bash
set -euo pipefail
INSTALL_DIR="$HOME/.local/share/kreasiku"
BIN_DIR="$HOME/.local/bin"
APP_DIR="$HOME/.local/share/applications"
ICON_DIR="$HOME/.local/share/icons/hicolor/512x512/apps"

mkdir -p "$INSTALL_DIR" "$BIN_DIR" "$APP_DIR" "$ICON_DIR"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

cp -rf "$SCRIPT_DIR/app/"* "$INSTALL_DIR/"
chmod +x "$INSTALL_DIR/Kreasiku"
ln -sf "$INSTALL_DIR/Kreasiku" "$BIN_DIR/kreasiku"
cp -f "$SCRIPT_DIR/kreasiku.png" "$ICON_DIR/kreasiku.png"
sed "s|~/.local/share/kreasiku|$INSTALL_DIR|g" "$SCRIPT_DIR/kreasiku.desktop" > "$APP_DIR/kreasiku.desktop"

echo "Kreasiku installed! Run 'kreasiku' or launch from your Applications menu."
echo "Dibuat oleh Ariana Mischa Fadhila dari Syubadubin Studios."
