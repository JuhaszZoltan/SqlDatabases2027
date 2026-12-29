#!/bin/sh
# A kiadás letölthető fájljai a release mappába: a PDF, valamint a mintaadatok és a mintaprogramok egy zipben.
# használat: sh tools/release.sh 0.19.1
# A zip a legutóbbi commit data és samples mappájából készül (git archive).
set -e
cd "$(dirname "$0")/.."
V="$1"
if [ -z "$V" ]; then echo "használat: sh tools/release.sh <verzió, például 0.19.1>"; exit 1; fi
NOTES_REF="v$V" sh tools/build.sh
mkdir -p release
cp sql-databases-notes.pdf "release/SqlDatabasesNotes2027ByJZv$V.pdf"
git archive --format=zip -o "release/SqlDatabasesFiles2027ByJZv$V.zip" HEAD data samples
ls -l release
