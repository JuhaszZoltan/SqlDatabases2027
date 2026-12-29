# Mintaprogramok

A 18. fejezet két teljes programja, megjegyzésekkel. A jegyzet a fontos részeket magyarázza, és fájlnévvel, sorszámmal hivatkozik ide.

| Projekt | Mi ez? |
|---|---|
| `PastryConsole` | konzolos program: lekérdezés, módosítás, rendelés tranzakcióban, hibakezelés |
| `PastryManager` | Windows Forms-program: kereshető, szerkeszthető terméklista `DataGridView`-ban |

Kell hozzá a .NET 10, egy futó MariaDB vagy MySQL, és benne a `pastry_shop` adatbázis (`data/pastry-shop-mysql.sql`). Nyisd meg a `PastryShop.slnx` fájlt a Visual Studióban, állítsd be az indítandó projektet, és futtasd. A kapcsolati szöveg a `Program.cs`, illetve a `FrmMain.cs` elején van.
