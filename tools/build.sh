#!/bin/sh
# A jegyzet PDF-jének elkészítése. Kell hozzá: Python 3, pandoc, Node.js a playwright és a mermaid@11 csomaggal.
# használat: sh tools/build.sh
set -e
cd "$(dirname "$0")/.."
sh tools/pdf/build_collection.sh sql-databases-notes.md "Adatbázisok és SQL" "MySQL és MariaDB, SQL Server, SQLite" "Adatbázisok és SQL"
echo "kész: sql-databases-notes.pdf"
