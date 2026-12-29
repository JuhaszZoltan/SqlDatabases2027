#!/bin/sh
# használat: build_collection.sh <jegyzet.md> "<cím>" "<alcím>" "<lábléc>"
# mermaid -> SVG, Markdown -> HTML (pandoc), HTML -> PDF (Chromium/Playwright, build_pdf.js)
set -e
export LC_ALL=C.UTF-8 LANG=C.UTF-8
DIR=$(cd "$(dirname "$0")" && pwd)
IN="$1"; OUT="${IN%.md}.pdf"; SVG="${IN%.md}.svg.tmp.md"; SRC="${IN%.md}.tmp.md"; TMP="${IN%.md}.tmp.html"
node "$DIR/mermaid_to_svg.js" "$IN" "$SVG"
python3 "$DIR/collection_preprocess.py" "$SVG" "$SRC"
pandoc "$SRC" -s --embed-resources --resource-path="$(dirname "$IN")" \
  --css "$DIR/test_sheet.css" --css "$DIR/task_collection.css" --css "$DIR/notes.css" --css "$DIR/sql.css" \
  --metadata title="$2" --metadata subtitle="$3" --metadata lang=hu -o "$TMP"
node "$DIR/build_pdf.js" "$TMP" "$OUT" "$4"
rm -f "$SVG" "$SRC" "$TMP"
