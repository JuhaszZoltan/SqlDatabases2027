# Adatbázisok és SQL

Jegyzet a relációs adatbázisokról: lekérdezések, tervezés, és az, ami az ipari gyakorlatban kell hozzá (index, tranzakció, jogok, mentés, használat C#-ból). Azoknak szól, akik most találkoznak először adatbázissal; előismeret csak a C#-os fejezethez kell.

**Verzió:** [0.19.1](https://github.com/JuhaszZoltan/SqlDatabases2027/releases/tag/v0.19.1) (lásd [CHANGELOG.md](CHANGELOG.md)) · **Licenc:** [CC BY-NC-SA 4.0](LICENSE)

Legfrissebb verzió: https://github.com/JuhaszZoltan/SqlDatabases2027/releases/latest (PDF, és egy zip a mintaadatokkal és a mintaprogramokkal)

**Állapot:** minden fejezet kész, a jegyzet lektorálásra vár.

## Jegyzet

[sql-databases-notes.md](sql-databases-notes.md)

| Rész | Fejezet | Téma |
|---|---|---|
| Bevezetés | 0 | Mi az az adatbázis? |
|  | 1 | A környezet: MariaDB, VS Code, SQL Server, SQLite |
| I. Lekérdezések | 2 | Egy tábla lekérdezése |
|  | 3 | Függvények, feltételes értékek |
|  | 4 | Összesítés és csoportosítás |
|  | 5 | Táblák összekapcsolása |
|  | 6 | Aminek nincs párja (külső összekapcsolás) |
|  | 7 | Lekérdezés a lekérdezésben: allekérdezés, CTE, ablakfüggvény |
| II. Tervezés és felépítés | 8 | Táblák létrehozása |
|  | 9 | Adatok módosítása |
|  | 10 | Tervezés: a valóságtól a táblákig |
|  | 11 | Több a többhöz: a kapcsolótábla |
|  | 12 | Normálformák és az ipari gyakorlat |
| III. Ipari gyakorlat | 13 | Index és optimalizálás |
|  | 14 | Tranzakciók |
|  | 15 | Nézet, függvény, eljárás, trigger |
|  | 16 | Felhasználók, jogok, SQL-injekció |
|  | 17 | Mentés és helyreállítás |
|  | 18 | Adatbázis C#-ból |
|  | 19 | Saját adatbázis, elejétől a végéig |
| Függelékek | A–C | A három nyelvjárás, hibaüzenetek, puska |

A fő szöveg MariaDB-re készült, és MySQL-en is érvényes (a XAMPP-ban lévő MariaDB-vel is használható); a „Más szerveren” részek az SQL Server és az SQLite eltéréseit mutatják. A diagramok mermaid nyelven vannak a szövegben: a GitHub és a VS Code előnézete kirajzolja őket.

## Mintaadatok

A [data](data) mappában a jegyzet két adatbázisa van. Minden adat kitalált.

| Fájl | Mire való? |
|---|---|
| [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql), [`pastry-shop-sqlserver.sql`](data/pastry-shop-sqlserver.sql), [`pastry-shop-sqlite.sql`](data/pastry-shop-sqlite.sql) | a Habcsók Cukrászda adatbázisa a három rendszerre; újra futtatva visszaállítja az eredeti állapotot |
| [`pastry-shop.db`](data/pastry-shop.db) | ugyanez kész SQLite-fájlként |
| [`big-sales-mysql.sql`](data/big-sales-mysql.sql), [`big-sales-sqlserver.sql`](data/big-sales-sqlserver.sql), [`big-sales-sqlite.sql`](data/big-sales-sqlite.sql) | egymillió soros tábla a 13. fejezethez; a szkript állítja elő a sorokat |
| [`new-customers.csv`](data/new-customers.csv) | két új vevő a 9.5. rész importálásához |

## Mintaprogramok

A [samples](samples) mappában a 18. fejezet két teljes C#-programja van, megjegyzésekkel: egy konzolos és egy Windows Forms-os. A jegyzet csak a lényeges részeiket mutatja, és sorszámmal hivatkozik rájuk.

## PDF készítése

`sh tools/build.sh`. Kell hozzá Python 3, pandoc, és Node.js a `playwright` és a `mermaid@11` csomaggal.
