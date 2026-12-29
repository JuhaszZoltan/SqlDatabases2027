# Adatbázisok és SQL

<!-- pdf-cover-begin -->
<!-- pdf-only
<p class="cover-title">Adatbázisok és SQL</p>
<p class="cover-sub">MySQL és MariaDB · SQL Server · SQLite</p>
-->

<div class="credits">

Összeállította: [Juhász Zoltán](https://www.linkedin.com/in/juhaszzoltan/)

Licenc: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/deed.hu)

</div>

<!-- pdf-only
<p class="cover-year">2027</p>
-->
<!-- pdf-cover-end -->

## A jegyzetről

**Miről szól?** Arról, hogyan kérdezel egy adatbázistól, hogyan tervezel olyat, amely évek múlva is használható, és hogyan építed be a programodba. Az első fejezetnél nem kell tudnod, mi az az SQL. Az utolsónál a saját projekted adatbázisát készíted el.

**Milyen adatbázissal?** A fő szöveg MariaDB-re készült, amely a MySQL testvére: a webes projektek nagy része a kettő valamelyikét használja, és az iskolai XAMPP-ban is ez van. A fejezetek végén a „Más szerveren” rész megmutatja, mi más SQL Serveren és SQLite-on; első olvasáskor nyugodtan átugorhatod. A mintaadatbázis mindhárom rendszerhez megvan, és minden lekérdezést mindhármon lefuttattunk, ahol a rendszer ismeri.

**Mit tartunk fontosnak?** Azt, ami a munkahelyen is számít: olvasható lekérdezések, beszédes nevek, az adatbázisban kikényszerített szabályok, paraméterezett lekérdezések, visszaállítható mentés. Az elméletből annyi van benne, amennyi a jó döntéshez kell. Ahol a tankönyvi megoldás és a gyakorlat eltér, ott megírjuk, miért.

**Hogyan használd?**

- Haladj sorban, és gépeld be a példákat. A lekérdezés olvasva mindig egyszerűbbnek látszik.
- Végig ugyanazzal az adatbázissal dolgozunk: egy cukrászda termékeivel, vevőivel és rendeléseivel. Ha elrontasz benne valamit, a betöltő szkript újra futtatva visszaállítja.
- A fejezetek végén „Mi történik?” kérdések és gyakorló feladatok vannak. A feladatoknál zárójelben ott az eredmény, amivel ellenőrizheted magad. Az „első” sor `id` szerint értendő, ha a feladat nem mond más sorrendet.
- A [letölthető fájlok](https://github.com/JuhaszZoltan/SqlDatabases2027/releases/latest) között a [`data`](data) mappában a mintaadatok, a [`samples`](samples) mappában a 18. fejezet két teljes programja van. A jegyzet a programoknak csak a lényeges részeit mutatja, és sorszámmal hivatkozik rájuk.
- A **Háttér** dobozok olvasnivalók, átugorhatod őket. A **Vigyázz** dobozokat ne ugord át.

**Mit kell hozzá tudni?** Az 1–17. fejezethez semmit, a 18.-hoz a C# alapjait: osztály, lista, metódus.

| Rész | Fejezet |
|---|---|
| **Bevezetés** | [0. Mi az az adatbázis?](#0-mi-az-az-adatbázis) |
|  | [1. A környezet](#1-a-környezet) |
| **I. Lekérdezések** | [2. Egy tábla lekérdezése](#2-egy-tábla-lekérdezése) |
|  | [3. Függvények, feltételes értékek](#3-függvények-feltételes-értékek) |
|  | [4. Összesítés és csoportosítás](#4-összesítés-és-csoportosítás) |
|  | [5. Táblák összekapcsolása](#5-táblák-összekapcsolása) |
|  | [6. Aminek nincs párja](#6-aminek-nincs-párja) |
|  | [7. Lekérdezés a lekérdezésben](#7-lekérdezés-a-lekérdezésben) |
| **II. Tervezés és felépítés** | [8. Táblák létrehozása](#8-táblák-létrehozása) |
|  | [9. Adatok módosítása](#9-adatok-módosítása) |
|  | [10. Tervezés: a valóságtól a táblákig](#10-tervezés-a-valóságtól-a-táblákig) |
|  | [11. Több a többhöz: a kapcsolótábla](#11-több-a-többhöz-a-kapcsolótábla) |
|  | [12. Normálformák és az ipari gyakorlat](#12-normálformák-és-az-ipari-gyakorlat) |
| **III. Ipari gyakorlat** | [13. Index és optimalizálás](#13-index-és-optimalizálás) |
|  | [14. Tranzakciók](#14-tranzakciók) |
|  | [15. Nézet, függvény, eljárás, trigger](#15-nézet-függvény-eljárás-trigger) |
|  | [16. Felhasználók, jogok, SQL-injekció](#16-felhasználók-jogok-sql-injekció) |
|  | [17. Mentés és helyreállítás](#17-mentés-és-helyreállítás) |
|  | [18. Adatbázis C#-ból](#18-adatbázis-c-ból) |
|  | [19. Saját adatbázis, elejétől a végéig](#19-saját-adatbázis-elejétől-a-végéig) |
| **Függelékek** | [A függelék: nyelvjárás-szótár](#a-függelék-nyelvjárás-szótár) |
|  | [B függelék: gyakori hibaüzenetek](#b-függelék-gyakori-hibaüzenetek) |
|  | [C függelék: egyoldalas puska](#c-függelék-egyoldalas-puska) |

# 0. Mi az az adatbázis?

| | |
|---|---|
| **Témakör** | adatbázis és adatbázis-kezelő, a relációs modell, tábla, sor, oszlop, kulcs, az SQL részei, a három rendszer, amellyel dolgozunk |
| **Előfeltétel** | semmi |
| **Becsült idő** | 1–2 tanóra, gép nélkül is olvasható |

Biztosan van olyan táblázatod, amely egyszerűnek indult. Egy cukrászda például így vezethetné a rendeléseit:

| Dátum | Vevő | E-mail | Mit? | Hány? | Ár |
|---|---|---|---|---:|---:|
| 11. 02. | Kovács Dóra | dora.kovacs@example.com | Krémes | 4 | 750 |
| 11. 02. | Kovács Dóra | dora.kovacs@example.com | Isler | 2 | 720 |
| 11. 05. | Kovacs Dóra | dora@example.com | krémes | 6 | 750 |
| 11. 05. | Tóth Milán | | Krémes, Zserbó | 2 | 1440 |

Négy sor, és máris baj van. Kovács Dóra egy vevő, vagy kettő? Melyik a jó e-mail-címe? Tóth Milán két krémest vitt, vagy kettőt mindkettőből? Hány krémest adtunk el novemberben? Ha ezt egy program kérdezi, a „Krémes”, a „krémes” és a „Krémes, Zserbó” három különböző válasz.

A táblázat nem hibás, csak nem erre való. Nem kérdez vissza, ha rosszul írsz bele valamit, nem tudja, hogy két sor ugyanarról az emberről szól, és nem bírja, ha húszan szerkesztik egyszerre.

> **Háttér: amikor elfogytak a sorok**
>
> 2020 őszén Angliában közel 16 ezer pozitív koronavírusteszt maradt ki a napi jelentésekből. A laborok adatait egy régi formátumú (`.xls`) Excel-fájlba gyűjtötték, amelyben egy munkalap 65 536 sornál véget ér. Ami nem fért bele, az figyelmeztetés nélkül kimaradt, az érintettek kontaktjait pedig napokkal később kezdték keresni. A táblázatkezelő azt tette, amire tervezték. A feladat volt adatbázisnak való.

## 0.1. Adatbázis és adatbázis-kezelő

Az **adatbázis** (database) összetartozó adatok rendezett gyűjteménye. Az **adatbázis-kezelő rendszer** (database management system, DBMS) az a program, amely vigyáz rá. A hétköznapi beszédben mindkettőre azt mondjuk, hogy „az adatbázis”, de érdemes tudni, hogy két dologról van szó: a MySQL a program, a cukrászda adatai az adatbázis.

A te programod soha nem nyúl közvetlenül az adatokhoz. Kérést küld az adatbázis-kezelőnek, és az válaszol:

```mermaid
flowchart LR
    A["Webshop"] -->|kérés| S["Adatbázis-kezelő"]
    B["Asztali program"] -->|kérés| S
    C["Te, a VS Code-ból"] -->|kérés| S
    S -->|válasz| A
    S -->|válasz| B
    S -->|válasz| C
    S <--> D[("Adatok a lemezen")]
```

Amit ezért cserébe kapsz:

- **Szabályok.** Az ár nem lehet negatív, két vevőnek nem lehet ugyanaz az e-mail-címe, nem létező terméket nem lehet rendelni. Aki megszegné, hibaüzenetet kap, akármelyik programból próbálkozik.
- **Kérdések.** „Melyik öt süteményből fogyott a legtöbb decemberben?” Egyetlen mondat, és nem neked kell megírnod hozzá a ciklust.
- **Egyidejűség.** Százan dolgozhatnak ugyanazokon az adatokon anélkül, hogy felülírnák egymást.
- **Biztonság.** Áramszünet után sem marad félig beírt rendelés, és beállítható, ki mit láthat.

## 0.2. A relációs modell

Az adatokat **táblákban** (table) tároljuk. Egy tábla egyféle dologról szól: a termékekről, a vevőkről vagy a rendelésekről.

```mermaid
flowchart TB
    subgraph T["products tábla"]
        direction TB
        H["id | name | price"]
        R1["1 | Dobostorta | 1190"]
        R2["5 | Krémes | 750"]
        R3["13 | Isler | 720"]
        H --- R1 --- R2 --- R3
    end
    O["oszlop, mező: minden sorban ugyanaz a típusú adat"] -.-> H
    S["sor, rekord: egyetlen termék"] -.-> R2
```

| Magyarul | Angolul | Mi az? |
|---|---|---|
| tábla | table | egyféle dolog összes adata |
| sor, rekord | row, record | egy darab abból a dologból |
| oszlop, mező | column, field | egy tulajdonság; neve és típusa van |
| elsődleges kulcs | primary key | az az oszlop, amely egyértelműen azonosít egy sort, többnyire az `id` |
| idegen kulcs | foreign key | olyan oszlop, amely egy másik tábla sorára mutat |

A két kulcs a lényeg. A rendelés nem másolja le a vevő nevét és e-mail-címét, csak azt írja fel: *a vevő az 5-ös*. Hogy ki az 5-ös, azt a vevők táblája tudja, **egyetlen helyen**. Ha Dóra új e-mail-címet kap, egy cellát kell átírni, és mindenhol jó lesz.

```mermaid
erDiagram
    customers ||--o{ orders : "rendel"
    customers {
        int id PK
        varchar name
        varchar email
    }
    orders {
        int id PK
        int customer_id FK
        datetime ordered_at
    }
```

Ezt a rajzot **egyed-kapcsolat diagramnak** (entity-relationship diagram, ERD) hívják. A `PK` az elsődleges, az `FK` az idegen kulcsot jelöli. A vonal végén a jelek azt mutatják, hogy egy vevőhöz (`||`: pontosan egy) nulla vagy több rendelés tartozhat (`o{`). A jelölést az 5. fejezettől folyamatosan használjuk, rajzolni a 10.-ben tanulsz meg.

> **Háttér: miért „relációs”?**
>
> 1970-ben Edgar F. Codd, az IBM matematikusa leírta, hogyan lehetne az adatokat matematikai relációkként, vagyis lényegében táblákként kezelni. Addig a programozónak tudnia kellett, hol és milyen sorrendben fekszik az adat a lemezen, és ha ez megváltozott, a programok elromlottak. Codd ötlete az volt, hogy elég legyen megmondani, **mit** kérsz; azt, hogy **hogyan** szedje össze, döntse el a gép. Több mint fél évszázad telt el, és a világ legtöbb üzleti rendszere még mindig így működik.

A „reláció” szó tehát nem a táblák közötti kapcsolatot jelenti, hanem magát a táblát. A könyvekben még ezekkel a szavakkal találkozhatsz: a sor neve *tuple* vagy *rekord*, az oszlopé *attribútum*. A gyakorlatban mindenki sort és oszlopot mond.

## 0.3. Az SQL

Az adatbázis-kezelővel **SQL** nyelven beszélünk (*Structured Query Language*, ejtsd: „eszkúel” vagy „szíkvöl”). Ez egy **deklaratív** nyelv: nem lépéseket írsz le, hanem azt, milyen eredményt szeretnél.

Hasonlítsd össze. Az ezer forintnál drágább termékek név szerint, C#-ban, ciklussal:

```csharp
List<Product> result = [];
foreach (Product product in products)
{
    if (product.Price > 1000)
    {
        result.Add(product);
    }
}
result.Sort((a, b) => a.Name.CompareTo(b.Name));
```

SQL-ben:

```sql
SELECT name, price
FROM products
WHERE price > 1000
ORDER BY name;
```

| name | price |
|---|---:|
| Citromtorta | 1190 |
| Diós bejgli | 3900 |
| Dobostorta | 1190 |
| Eszterházy-torta | 1250 |

*Összesen 9 sor, itt az első 4.*

Felolvasva szinte angol mondat: *válaszd ki a nevet és az árat a termékekből, ahol az ár nagyobb ezernél, név szerint rendezve*. Ha ismered a LINQ-t, ismerős lesz: azt mintázták erről, nem fordítva.

Az utasításokat feladat szerint szokták csoportosítani. A rövidítéseket nem kell bemagolni, de állásinterjún és vizsgakérdésben is előkerülnek:

| Rövidítés | Mire való? | Utasítások | Fejezet |
|---|---|---|---|
| **DQL** (query) | lekérdezés | `SELECT` | 2–7. |
| **DDL** (definition) | a szerkezet létrehozása, módosítása | `CREATE`, `ALTER`, `DROP` | 8. |
| **DML** (manipulation) | az adatok módosítása | `INSERT`, `UPDATE`, `DELETE` | 9. |
| **TCL** (transaction) | összetartozó lépések egyben | `COMMIT`, `ROLLBACK` | 14. |
| **DCL** (control) | jogosultságok | `GRANT`, `REVOKE` | 16. |

A `SELECT`-et sok helyen a DML-hez sorolják. Mindkét felosztással találkozol.

## 0.4. A három rendszer

Az SQL szabvány, de minden adatbázis-kezelőnek saját **nyelvjárása** (dialect) van. Az alapok közösek, a részletek eltérnek. Ebben a jegyzetben hárommal találkozol:

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Mi ez? | szerver: külön fut, hálózaton is elérhető | szerver | egyetlen fájl, szerver nélkül |
| Hol találkozol vele? | weboldalak, PHP, WordPress, az iskolai XAMPP | cégek, .NET-es rendszerek, a Visual Studio | telefonok, böngészők, kisebb asztali programok |
| Honnan lesz a gépeden? | saját telepítővel, vagy a XAMPP részeként | a Visual Studióval települ (LocalDB) | egy csomag a programodban |
| Ára | ingyenes | az Express és a LocalDB ingyenes, a nagyobbak nem | ingyenes, közkincs |

**A jegyzet MariaDB-vel dolgozik.** Ez a MySQL testvére, ezért amit itt tanulsz, MySQL-en is működik; ahol nem, azt külön jelezzük. Ahol a másik kettő eltér, a fejezet végén egy *Más szerveren* táblázat mutatja. Aki az egyiket jól ismeri, a másikhoz egy délután alatt hozzászokik; a teljes „szótár” az [A függelékben](#a-függelék-nyelvjárás-szótár) van.

> **Háttér: két lány neve**
>
> A MySQL egyik alapítója, a finn Michael „Monty” Widenius a rendszert a lányáról, My-ról nevezte el. A céget 2008-ban megvette a Sun, a Sunt 2010-ben az Oracle, amelynek saját, drága adatbázis-kezelője van. Widenius attól tartott, hogy a MySQL háttérbe szorul, ezért a szabad forráskódból elindított egy testvérprogramot, és a kisebbik lányáról, Mariáról nevezte el. A parancsok, a port, sőt a C#-os csomag is közös maradt, ezért a hétköznapi beszédben sokan mindkettőre azt mondják: MySQL. A mi szintünkön szinte mindenben egyformák.

**És a nem relációs adatbázisok?** Létezik ilyen is, gyűjtőnevük NoSQL: a MongoDB dokumentumokat tárol, a Redis kulcs–érték párokat. Van, amire jobbak. De ha az adataid között kapcsolatok vannak (vevő, rendelés, termék), és számít, hogy ne legyen bennük ellentmondás, a relációs adatbázis a jó első választás. Ezért ez a jegyzet erről szól.

## 0.5. A Habcsók Cukrászda

A fejezetek végig ugyanazzal az adatbázissal dolgoznak. A Habcsók egy kitalált cukrászda: vannak termékei, vevői, rendelései, receptjei és kilenc dolgozója. A tervrajza így néz ki; most elég, ha ránézel, mire a jegyzet végére érsz, ilyet te is tudsz készíteni.

```mermaid
erDiagram
    categories ||--o{ products : ""
    products ||--o{ product_allergens : ""
    allergens ||--o{ product_allergens : ""
    products ||--o{ recipe_items : ""
    ingredients ||--o{ recipe_items : ""
    products ||--o{ order_items : ""
    orders ||--|{ order_items : ""
    customers |o--o{ orders : ""
    employees ||--o{ orders : ""
```

| Tábla | Sorok | Mi van benne? |
|---|---:|---|
| `categories` | 6 | torta, sütemény, péksütemény… |
| `products` | 28 | a termékek |
| `allergens` | 6 | glutén, tojás, tej… |
| `product_allergens` | 71 | melyik termékben melyik allergén van |
| `ingredients` | 20 | alapanyagok, készlettel |
| `recipe_items` | 62 | melyik termékhez miből mennyi kell |
| `employees` | 9 | a dolgozók és a főnökük |
| `customers` | 20 | a törzsvevők |
| `orders` | 60 | a rendelések fejléce: ki, mikor |
| `order_items` | 150 | a rendelések tételei: miből, mennyi, mennyiért |

A nevek angolok, kisbetűsek, a szavakat aláhúzás választja el (`category_id`), a táblák neve többes számú. A tartalom magyar. Ez a felosztás a munkahelyeken is megszokott.

## Összefoglalás

- Az adatbázis-kezelő program, amely őrzi az adatokat, betartatja a szabályokat, és válaszol a kérdésekre.
- Egy tábla egyféle dologról szól. A sort az elsődleges kulcs azonosítja, a táblákat az idegen kulcsok kötik össze.
- Minden adat **egy helyen** legyen: ez a legfontosabb gondolat az egész jegyzetben.
- Az SQL-ben azt írod le, *mit* szeretnél, nem azt, *hogyan*.

## Gondold végig!

1. Nyisd meg a telefonod három alkalmazását. Milyen tábláik lehetnek? Mi lehet bennük az elsődleges kulcs?
2. Miért nem jó elsődleges kulcsnak a vevő neve? És az e-mail-címe? A telefonszáma?
3. A fejezet elején lévő táblázatból melyik két-három tábla lenne? Rajzold le papíron, nyilakkal.
4. Egy osztálynapló is lehetne adatbázis. Mi a különbség a „tanuló”, a „tantárgy” és a „jegy” között: melyik mutat melyikre?

---

# 1. A környezet

| | |
|---|---|
| **Témakör** | MariaDB, VS Code és a DBCode bővítmény, kapcsolat, szkript futtatása, az első lekérdezés; SQL Server LocalDB, SQLite |
| **Előfeltétel** | 0. fejezet |
| **Becsült idő** | 1–2 tanóra |

A fejezet végére fut a gépeden egy adatbázis-kezelő, benne van a Habcsók Cukrászda, és lekérdezted belőle az első adatokat. A MariaDB-s rész (1.1–1.4.) kell a folytatáshoz. Az SQL Servert és az SQLite-ot ráér akkor beállítani, amikor sorra kerül.

| Mi kell? | Honnan? |
|---|---|
| MariaDB Server, a legfrissebb LTS kiadás (Windows, x86_64, MSI) | [mariadb.org/download](https://mariadb.org/download/) |
| Visual Studio Code | [code.visualstudio.com](https://code.visualstudio.com/) |
| a jegyzet mintaadatai | a letöltött csomag [`data`](data) mappája |

## 1.1. Telepítsd a szervert

A MariaDB **szerver**: a háttérben fut, és arra vár, hogy valaki kérdezzen tőle. Töltsd le az MSI-telepítőt, indítsd el, és haladj végig a lapokon. Ahol nem írunk semmit, ott az alapbeállítás jó.

1. **License Agreement:** fogadd el (*I accept…*), enélkül nem enged tovább.
2. **Custom Setup:** maradhat minden. A *Database instance* a szerver, a *Client Programs* a parancssori programok (a 17. fejezetben kellenek), a *HeidiSQL* pedig egy ingyenes, ablakos kezelőprogram.

    ![A telepíthető összetevők](img/mariadb-setup-features.png)

3. **User settings:** vedd ki a pipát a *Modify password for database user 'root'* elől. Így a `root` jelszó nélkül marad, a jegyzet példái pedig ehhez igazodnak.

    ![A root jelszavának lapja, kivett pipával](img/mariadb-setup-root.png)

4. **Database settings:** maradjon szolgáltatás (*Install as service*), a neve `MariaDB`, a port (*TCP port*) `3306`.

    ![A szolgáltatás neve és a port](img/mariadb-setup-service.png)

5. **Install.**

Ha a gépen már van MySQL vagy MariaDB, a varázsló azt is megkérdezi, új példányt telepítsen-e, vagy a régit frissítse. Ha a port foglalt, előbb a másik szervert állítsd le.

A **port** azért kell, mert egy gépen sok szerver futhat, és ez mondja meg, melyikhez beszélsz, mint a lakás száma a házon belül. A `3306` a MySQL és a MariaDB szokásos portja.

A telepítés végén a szerver már fut, és ezután a Windowszal együtt indul. Nem lesz ikonja, sem ablaka. Ha látni akarod: *Start*, `Szolgáltatások`, és a listában a **MariaDB** sora. Ugyanitt lehet leállítani és újraindítani.

> **Vigyázz: jelszó nélküli rendszergazda.** A `root` nevű felhasználónak mindenhez joga van, és most nem adtunk neki jelszót. A saját gépeden, tanuláshoz ez kényelmes, és kívülről a telepítő nem is engedi be. Olyan gépen, amelyet mások is elérnek, az első dolog jelszót adni neki. A 16. fejezet erről szól.

> **Jó tudni: ha XAMPP van a gépen.** Sok iskolában a XAMPP nevű csomag van telepítve, amelyben webszerver és PHP is van, az adatbázis pedig szintén MariaDB. Az is jó: a vezérlőpultján a *MySQL* sorában nyomd meg a **Start** gombot, és folytasd az 1.2. ponttól, ugyanazokkal az adatokkal. A kettő egyszerre viszont nem futhat ugyanazon a porton. A XAMPP régebbi verziót hoz, elnézőbb beállításokkal; ahol emiatt mást látsz, szólunk.

## 1.2. Kapcsolódj a VS Code-ból

A lekérdezéseket `.sql` fájlba írjuk, és onnan futtatjuk. Így megmaradnak, Gitbe tehetők, és nem kell őket újra begépelni. A VS Code magától nem tud adatbázishoz csatlakozni, ezért kell hozzá egy bővítmény. Mi a **DBCode**-ot használjuk: mind a három adatbázis-kezelőnkkel működik, és amire szükségünk lesz, az ingyenes benne.

1. VS Code, *Extensions* (`Ctrl+Shift+X`), keresd meg: `DBCode`, majd **Install**.
2. A bal oldali sávban megjelenik a DBCode ikonja. Kattints rá, és a *Connections* résznél válaszd: **Add Connection**.
3. Válaszd a **MariaDB** csempét.
4. Töltsd ki:

    | Mező | Érték |
    |---|---|
    | Connect Via | Host and Port |
    | Host | `127.0.0.1` |
    | Port | `3306` |
    | Authentication Method | Username / Password |
    | Username | `root` |
    | Password | üresen marad |
    | Password Storage | Password not required |

5. **Test**, és ha sikerült, **Save**.

![A DBCode kapcsolati űrlapja kitöltve](img/dbcode-new-mysql.png)

> **Jó tudni: `localhost` és `127.0.0.1`.** Mindkettő a saját gépedet jelenti. Éles helyzetben itt egy távoli szerver neve állna, és a többi lépés ugyanaz lenne.

## 1.3. Töltsd be a cukrászdát

1. *File*, *Open Folder*: nyisd meg a jegyzet mintaadatait tartalmazó mappát.
2. Nyisd meg a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) fájlt. Nézz bele: `CREATE TABLE` és `INSERT` utasítások, egyszerű szöveg.
3. A fájl tetején kattints a **Select a connection** feliratra, és válaszd ki az előbbi kapcsolatot.
4. Jelöld ki az egész fájlt (`Ctrl+A`), és futtasd: `Ctrl+Enter`.
5. A DBCode első alkalommal megkérdezi, hol mutassa az eredményt. A **DBCode Panel** a kód alatt nyílik, ezt javasoljuk.
6. Frissítsd a kapcsolatok listáját: ott a `pastry_shop`, benne tíz tábla. Kattints a `products` nevére, és meglátod a süteményeket.

![A kapcsolatok listája és a products tábla tartalma](img/dbcode-connections.png)

A szkript elején ott a `DROP DATABASE IF EXISTS`, tehát akárhányszor futtathatod. Ha egy feladat közben elrontottál valamit, futtasd újra, és minden visszaáll. Ez a jegyzet *visszavonás* gombja.

Ugyanígy töltesz be bármilyen más `.sql` fájlt is, akármivel készült: mind utasítások sorozata. Ha a fájlban nincs `CREATE DATABASE` és `USE` (a phpMyAdmin exportjából például általában hiányzik), előbb hozz létre egy üres adatbázist. Nagyobb fájlnál kényelmesebb, ha meg sem nyitod: jobb gomb az adatbázison, **Execute SQL File**. Szerkesztőből futtatva a DBCode sok utasításnál külön rákérdezhet, hogy folytassa-e.

## 1.4. Az első lekérdezés

Készíts egy új fájlt `basics.sql` néven, válaszd ki hozzá a kapcsolatot és a `pastry_shop` adatbázist, és írd bele:

```sql
SELECT name, price
FROM products
WHERE price > 1000
ORDER BY price DESC;
```

| name | price |
|---|---:|
| Diós bejgli | 3900 |
| Vegán csokitorta | 1490 |
| Sajttorta | 1350 |
| Somlói galuska | 1290 |
| Feketeerdő-torta | 1290 |

*Összesen 9 sor, itt az első 5.*

![A lekérdezés és az eredménye a VS Code-ban](img/dbcode-query-result.png)

Ha ugyanezt látod, minden a helyén van.

| Billentyű | Mit futtat? |
|---|---|
| `Ctrl+Enter` | azt az **egy utasítást**, amelyben a kurzor áll |
| kijelölés, majd `Ctrl+Enter` | amit kijelöltél |
| `Ctrl+A`, majd `Ctrl+Enter` | az egész fájlt |

> **Vigyázz: hol áll a kurzor?** Ha egy fájlban öt utasítás van, a `Ctrl+Enter` azt küldi el, amelyikben éppen állsz. Egy `DELETE` mellett ez nem mindegy. Futtatás előtt nézz rá, hol villog.

- A pontosvessző zárja le az utasítást. Nélküle a következővel együtt küldi el, és hibát kapsz.
- A `--` után a sor végéig megjegyzés áll, több sorhoz `/* … */`.
- Az eredmény mellett az **Export / Share** gombbal CSV-t menthetsz.
- Ha új ablakban nyitod meg a fájlt, a kapcsolatot újra ki kell választani.

A bővítménynek van fizetős változata is. Ha egy gombnál előfizetést vagy próbaidőszakot ajánl, nyugodtan csukd be: a jegyzethez nem kell.

## 1.5. SQL Server: a LocalDB

A **LocalDB** az SQL Server fejlesztőknek szánt, kicsi változata. Nem kell elindítani, az első kapcsolódáskor magától ébred, és a Windows-felhasználóddal lépsz be, jelszó nélkül. A Visual Studio telepítője teszi fel, a *Data storage and processing* vagy az *ASP.NET and web development* csomaggal. Hogy megvan-e, azt egy terminálban így nézheted meg:

```text
sqllocaldb info
```

Ha a válaszban ott van az `MSSQLLocalDB`, kész. A DBCode-ban új kapcsolat, **SQL Server** csempe:

| Mező | Érték |
|---|---|
| Connect Via | Named Pipe / LocalDB (Windows only) |
| példány neve | `MSSQLLocalDB` |
| Authentication Method | Integrated (Kerberos) |

![A LocalDB kapcsolati űrlapja](img/dbcode-new-localdb.png)

> **Vigyázz: két csapda.** A példány neve itt csak `MSSQLLocalDB`; a máshol szokásos `(localdb)\MSSQLLocalDB` alak ezen az űrlapon hibát ad. A *Windows Authentication* pedig hiába hangzik jól: felhasználónevet és jelszót kér. A bejelentkezett Windows-felhasználóhoz az *Integrated* kell.

Töltsd be a [`pastry-shop-sqlserver.sql`](data/pastry-shop-sqlserver.sql) fájlt, ugyanúgy, mint az előbb. Ha csak SQL Serverrel dolgozol, a Microsoft saját **SQL Server (mssql)** bővítménye is jó választás.

## 1.6. SQLite: egyetlen fájl

Itt nincs szerver, és nincs mit elindítani. Az adatbázis egy fájl, a [`pastry-shop.db`](data/pastry-shop.db). A DBCode-ban **SQLite** csempe, *Storage Type*: **File**, és a *Browse* gombbal keresd meg.

> **Vigyázz: másolaton dolgozz.** Az SQLite-fájl a megnyitástól is változhat, és két segédfájl jelenik meg mellette (`-wal`, `-shm`). Az eredetit tedd el, így bármikor visszaállíthatod. Gitbe a két segédfájl ne kerüljön: a `.gitignore`-ba `*.db-wal` és `*.db-shm` való.

## 1.7. Diagramok a VS Code-ban

A jegyzet ábrái **Mermaid** nyelven készültek: szövegből lesz a rajz. Nem kell hozzá semmit telepítened. Nyiss egy `.md` fájlt, írd bele ezt, és nézd meg az előnézetét (`Ctrl+Shift+V`):

````markdown
```mermaid
erDiagram
    customers ||--o{ orders : "rendel"
```
````

![A diagram a VS Code beépített előnézetében](img/vscode-mermaid-preview.png)

Hogy mit jelentenek a jelek a vonal végén, azt a 10. fejezetben tanulod meg. Kész adatbázisról a DBCode is rajzol térképet: jobb gomb a kapcsolat alatt a *Tables* soron, **Entity Relationship Diagram**, majd **Load all table details**. Egy vonal hiányzik róla: a dolgozók főnökét (`manager_id`) nem rajzolja ki.

![A cukrászda diagramja a DBCode-ban](img/dbcode-er-diagram.png)

## Összefoglalás

- A MariaDB Windows-szolgáltatás: a géppel együtt indul, külön teendőd nincs vele.
- A kapcsolat négy adata: gép, port, felhasználó, jelszó.
- A betöltő szkript bármikor visszaállítja az eredeti adatokat.
- `Ctrl+Enter`: a kurzornál álló utasítás. Az egész fájlhoz előbb `Ctrl+A`.

## Gyakorló feladatok

1. Állítsd le a *MariaDB* szolgáltatást (Windows *Szolgáltatások* ablak), és futtass egy lekérdezést. Milyen hibát kapsz? Jegyezd meg, mert találkozol még vele. Utána indítsd el újra.
2. Kérdezd meg a szervereket, melyik verzió fut: MariaDB-n `SELECT VERSION();`, LocalDB-n `SELECT @@VERSION;`, SQLite-on `SELECT sqlite_version();`.
3. Írj a `basics.sql`-be két lekérdezést egymás alá, és futtasd külön mindkettőt.
4. Nézd meg a DBCode diagramján, melyik tábla kapcsolódik a legtöbb másikhoz.

---

# 2. Egy tábla lekérdezése

| | |
|---|---|
| **Témakör** | `SELECT`, oszlopnév és álnév, számított oszlop, `WHERE` és operátorai, `LIKE`, `IN`, `BETWEEN`, a `NULL`, `ORDER BY`, `LIMIT`, `DISTINCT` |
| **Előfeltétel** | 1. fejezet: a `pastry_shop` adatbázis fut, és tudsz benne lekérdezést futtatni |
| **Becsült idő** | 5–6 tanóra |

Munkanapjaid jó részében kérdezni fogsz egy adatbázistól, nem építeni. Ezért ezzel kezdünk. Egyetlen tábla elég hozzá, a termékeké:

| Oszlop | Típus | Mit tartalmaz? |
|---|---|---|
| `id` | egész szám | azonosító |
| `name` | szöveg | a termék neve |
| `category_id` | egész szám | melyik kategóriába tartozik (1: torta, 2: sütemény, 3: péksütemény, 4: fagylalt, 5: ital) |
| `price` | egész szám | ár forintban |
| `weight_g` | egész szám | tömeg grammban; az italoknál nincs megadva |
| `introduced_on` | dátum | mióta kapható |
| `is_available` | logikai | most kapható-e |
| `description` | szöveg | leírás; nem mindnek van |

Írd be és futtasd le a példákat, ne csak olvasd őket. A lekérdezés nem ront el semmit: a `SELECT` csak olvas.

## 2.1. Mit kérek? `SELECT … FROM`

```sql
SELECT name, price
FROM products;
```

| name | price |
|---|---:|
| Dobostorta | 1190 |
| Eszterházy-torta | 1250 |
| Rákóczi-túrós | 790 |
| Somlói galuska | 1290 |
| Krémes | 750 |

*Összesen 28 sor, itt az első 5.*

A `SELECT` után az oszlopok, vesszővel elválasztva, a `FROM` után a tábla. Az utasítást pontosvessző zárja le. A kulcsszavakat szokás nagybetűvel írni; az adatbázisnak mindegy, az olvasónak segít.

Ha minden oszlop kell, csillagot is írhatsz:

```sql
SELECT *
FROM products;
```

| id | name | category_id | price | weight_g | introduced_on | is_available | description |
|---:|---|---:|---:|---:|---|---:|---|
| 1 | Dobostorta | 1 | 1190 | 120 | 2019-03-01 | 1 | hat piskótalap, csokoládékrém, karamelltető |
| 2 | Eszterházy-torta | 1 | 1250 | 120 | 2019-03-01 | 1 | diós lapok, vaníliás krém |

*Összesen 28 sor, itt az első 2.*

> **Jó tudni: a csillag ismerkedésre való.** Kézzel nézelődve kényelmes. Programba ne írd: feleslegesen sok adatot hoz át, és ha valaki később új oszlopot tesz a táblába, a programod mást kap, mint amire számít. Ott mindig sorold fel, mi kell.

### Számított oszlop és álnév

Az oszlopok helyén számolhatsz is. Mennyibe kerül egy tucat, és mennyi az ára húsz százalék kedvezménnyel?

```sql
SELECT name,
       price,
       price * 12 AS dozen_price,
       price * 0.8 AS sale_price
FROM products;
```

| name | price | dozen_price | sale_price |
|---|---:|---:|---:|
| Dobostorta | 1190 | 14280 | 952.0 |
| Eszterházy-torta | 1250 | 15000 | 1000.0 |
| Rákóczi-túrós | 790 | 9480 | 632.0 |
| Somlói galuska | 1290 | 15480 | 1032.0 |

*Összesen 28 sor, itt az első 4.*

Az `AS` **álnevet** (alias) ad az oszlopnak. Nélküle az oszlop neve maga a képlet lenne (`price * 12`), amit egy programból elég kényelmetlen elérni. A tábla közben nem változik: a számított oszlop csak az eredményben létezik.

## 2.2. Melyik sorokat kérem? `WHERE`

```sql
SELECT name, price
FROM products
WHERE price >= 1290;
```

| name | price |
|---|---:|
| Somlói galuska | 1290 |
| Sajttorta | 1350 |
| Feketeerdő-torta | 1290 |
| Vegán csokitorta | 1490 |
| Diós bejgli | 3900 |

Az adatbázis minden sorra megnézi a feltételt, és csak azokat adja vissza, amelyekre igaz.

| Operátor | Jelentés |
|---|---|
| `=` | egyenlő; **egy** egyenlőségjel, nem kettő, mint C#-ban |
| `<>` | nem egyenlő; a `!=` is ugyanez |
| `<`, `<=`, `>`, `>=` | kisebb, nagyobb |
| `AND`, `OR`, `NOT` | és, vagy, nem |

A szöveget **aposztróf** közé írjuk, a dátumot szintén, `'év-hónap-nap'` alakban:

```sql
SELECT id, name, price
FROM products
WHERE name = 'Krémes';
```

| id | name | price |
|---:|---|---:|
| 5 | Krémes | 750 |

```sql
SELECT name, introduced_on
FROM products
WHERE introduced_on >= '2025-01-01';
```

| name | introduced_on |
|---|---|
| Vegán csokitorta | 2025-02-14 |
| Gesztenyepüré | 2026-11-10 |
| Diós bejgli | 2026-12-01 |

### Az `AND` erősebb, mint az `OR`

A cél: a tortákból és a süteményekből azok, amelyek ezer forintnál olcsóbbak. Elsőre ezt írnánk:

```sql
SELECT name, category_id, price
FROM products
WHERE category_id = 1 OR category_id = 2 AND price < 1000;
```

| name | category_id | price |
|---|---:|---:|
| Dobostorta | 1 | 1190 |
| Eszterházy-torta | 1 | 1250 |
| Rákóczi-túrós | 2 | 790 |
| Krémes | 2 | 750 |
| Francia krémes | 2 | 890 |
| Zserbó | 2 | 690 |
| Sajttorta | 1 | 1350 |
| Feketeerdő-torta | 1 | 1290 |

*Összesen 14 sor, itt az első 8.*

A lista elején az 1190 forintos Dobostorta áll. Ahogy a szorzás megelőzi az összeadást, úgy az `AND` is megelőzi az `OR`-t: a gép ezt olvasta ki belőle: *minden torta, meg az ezer forintnál olcsóbb sütemények*. Zárójel kell:

```sql
SELECT name, category_id, price
FROM products
WHERE (category_id = 1 OR category_id = 2) AND price < 1000;
```

| name | category_id | price |
|---|---:|---:|
| Rákóczi-túrós | 2 | 790 |
| Krémes | 2 | 750 |
| Francia krémes | 2 | 890 |

*Összesen 8 sor, itt az első 3.*

Ha egy feltételben `AND` és `OR` is van, akkor is tegyél zárójelet, ha nem lenne kötelező. Aki utánad olvassa, hálás lesz érte.

### `IN` és `BETWEEN`

Két gyakori feltételnek rövidebb alakja is van:

```sql
SELECT name, category_id, price
FROM products
WHERE category_id IN (3, 4)
  AND price BETWEEN 300 AND 450;
```

| name | category_id | price |
|---|---:|---:|
| Tepertős pogácsa | 3 | 320 |
| Kakaós csiga | 3 | 450 |
| Vaníliafagylalt | 4 | 450 |
| Csokoládéfagylalt | 4 | 450 |

Az `IN` egy felsorolásban keres, a `BETWEEN` egy tartományban, és **mindkét határ beletartozik**. Tagadni is lehet őket: `NOT IN`, `NOT BETWEEN`.

> **Vigyázz: `BETWEEN` és az időpont.** Ha egy oszlopban a dátum mellett óra és perc is van, a `BETWEEN '2026-11-01' AND '2026-11-30'` **nem** a teljes novembert adja: a `'2026-11-30'` éjfélt jelent, így az utolsó nap szinte teljesen kimarad. Időpontnál írd így: `ordered_at >= '2026-11-01' AND ordered_at < '2026-12-01'`. Ez mindig jó, és nem kell tudnod, hány napos a hónap.

## 2.3. Szövegrészlet keresése: `LIKE`

A `LIKE` mintára illeszt. Két **helyettesítő karaktere** (wildcard) van:

| Jel | Mit helyettesít? | Példa | Mire illik? |
|---|---|---|---|
| `%` | akárhány karaktert, nullát is | `'%torta'` | Dobostorta, Sajttorta |
| `_` | pontosan egyet | `'_sler'` | Isler |

```sql
SELECT name
FROM products
WHERE name LIKE '%csoko%';
```

| name |
|---|
| Csokoládéfagylalt |
| Forró csokoládé |

| Minta | Jelentés |
|---|---|
| `LIKE 'S%'` | S-sel kezdődik |
| `LIKE '%pogácsa'` | pogácsával végződik |
| `LIKE '%krém%'` | bárhol szerepel benne |

Most egy meglepetés. Mit vársz ettől a kereséstől?

```sql
SELECT name
FROM products
WHERE name LIKE '%KREM%';
```

| name |
|---|
| Francia krémes |
| Krémes |

A minta nagybetűs és ékezet nélküli, a MariaDB mégis megtalálta. Az adatbázis **rendezési szabálya** (collation) dönti el, mi számít egyenlőnek. A miénk `utf8mb4_hungarian_ci`: a `ci` a *case insensitive*, vagyis a kis- és nagybetű egyforma, és ez a szabály az `e` és az `é` között sem tesz különbséget. SQL Serveren ugyanez a keresés üres, mert ott az alapbeállítás figyel az ékezetre. SQLite-ban szintén üres. Ha egy keresés furcsán viselkedik az ékezetekkel, a collation az első gyanúsított.

## 2.4. Ami nincs: a `NULL`

Az Eszpresszónak nincs megadva a tömege. Nem nulla gramm, hanem *nem tudjuk*, vagy nincs értelme. Erre való a `NULL`. Keressük meg ezeket:

```sql
SELECT name, weight_g
FROM products
WHERE weight_g = NULL;
```

| name | weight_g |
|---|---|

*Üres eredmény: 0 sor.*

Nulla sor, hibaüzenet nélkül. A `NULL` ugyanis nem érték, hanem annak a jele, hogy nincs érték. Az „ismeretlen egyenlő ismeretlennel?” kérdésre a válasz nem igaz és nem is hamis, hanem **ismeretlen**, és a `WHERE` csak azt engedi át, ami biztosan igaz. Külön operátora van:

```sql
SELECT name, weight_g
FROM products
WHERE weight_g IS NULL;
```

| name | weight_g |
|---|---|
| Eszpresszó | NULL |
| Forró csokoládé | NULL |
| Házi limonádé | NULL |

A párja az `IS NOT NULL`. A csapda máshol is előjön:

```sql
SELECT COUNT(*) AS light FROM products WHERE weight_g < 100;
SELECT COUNT(*) AS not_light FROM products WHERE NOT (weight_g < 100);
SELECT COUNT(*) AS everything FROM products;
```

| light |
|---:|
| 11 |

| not_light |
|---:|
| 14 |

| everything |
|---:|
| 28 |

Tizenegy meg tizennégy az huszonöt, a termék pedig huszonnyolc. A három italra egyik feltétel sem igaz.

| Kifejezés | Eredmény, ha `weight_g` értéke `NULL` |
|---|---|
| `weight_g = 100`, `weight_g <> 100` | ismeretlen, a sor kimarad |
| `weight_g * 2`, `weight_g + 5` | `NULL` |
| `weight_g IS NULL` | igaz |

Ha hiányzó érték helyett valami mást szeretnél látni, a `COALESCE` az első nem `NULL` értéket adja vissza:

```sql
SELECT name, COALESCE(description, '(nincs leírás)') AS description
FROM products
WHERE category_id = 2;
```

| name | description |
|---|---|
| Rákóczi-túrós | omlós tészta, túró, tojáshab |
| Somlói galuska | háromféle piskóta, csokoládéöntet, tejszínhab |
| Krémes | (nincs leírás) |

*Összesen 11 sor, itt az első 3.*

> **Háttér: a háromértékű logika**
>
> A legtöbb programnyelvben egy feltétel igaz vagy hamis. Az SQL-ben van egy harmadik eset is, az ismeretlen (*unknown*). Codd eredetileg azért vezette be, hogy a hiányzó adat ne keveredjen össze a nullával vagy az üres szöveggel, amelyeknek saját jelentésük van. Azóta is vitatkoznak rajta: sokan inkább külön táblába tennék a ritkán kitöltött adatokat, hogy ne legyen `NULL`. A gyakorlatban együtt élünk vele, és aki szoftverfejlesztő, előbb-utóbb eltölt egy délutánt egy olyan hibával, amelyet egy lemaradt `IS NULL` okozott.

## 2.5. Sorrend: `ORDER BY`

Ha nem kérsz sorrendet, az adatbázis bármilyen sorrendben válaszolhat. Többnyire az `id` szerintit látod, de erre ne építs: egy új index vagy egy frissítés után megváltozhat.

```sql
SELECT name, price
FROM products
WHERE is_available = TRUE
ORDER BY price DESC, name;
```

| name | price |
|---|---:|
| Diós bejgli | 3900 |
| Vegán csokitorta | 1490 |
| Sajttorta | 1350 |
| Feketeerdő-torta | 1290 |
| Somlói galuska | 1290 |
| Eszterházy-torta | 1250 |

*Összesen 26 sor, itt az első 6.*

A `DESC` csökkenő (*descending*), az `ASC` növekvő sorrend; az utóbbi az alapértelmezés, nem kell kiírni. Több szempont is megadható: a második csak akkor számít, ha az első szerint egyenlők. A Feketeerdő-torta és a Somlói galuska ára azonos, ezért köztük a név dönt.

Rendezni álnév szerint is lehet, és olyan oszlop szerint is, amelyet nem íratsz ki.

## 2.6. Csak az eleje: `LIMIT`

A három legdrágább:

```sql
SELECT name, price
FROM products
ORDER BY price DESC
LIMIT 3;
```

| name | price |
|---|---:|
| Diós bejgli | 3900 |
| Vegán csokitorta | 1490 |
| Sajttorta | 1350 |

A `LIMIT 3` az első három sor. `ORDER BY` nélkül ez „valamelyik három” lenne, úgyhogy a kettő összetartozik.

Lapozáshoz azt is megadhatod, hányat hagyjon ki. A második ötös csoport:

```sql
SELECT name, price
FROM products
ORDER BY name
LIMIT 5 OFFSET 5;
```

| name | price |
|---|---:|
| Eszterházy-torta | 1250 |
| Feketeerdő-torta | 1290 |
| Flódni | 1090 |
| Forró csokoládé | 890 |
| Francia krémes | 890 |

> **Vigyázz: a holtverseny.** „Melyik a legdrágább torta?” A `LIMIT 1` mindig egyetlen sort ad, akkor is, ha hárman osztoznak az első helyen. Ha minden győztes kell, a 7. fejezet allekérdezése a megoldás. Mielőtt `LIMIT 1`-et írsz, kérdezd meg magadtól: mi van, ha kettő is van?

## 2.7. Ismétlődés nélkül: `DISTINCT`

Honnan vannak a vevőink? A `customers` tábla húsz sorában ugyanazok a városok ismétlődnek. A `DISTINCT` minden különböző értéket egyszer ad vissza:

```sql
SELECT DISTINCT city
FROM customers
ORDER BY city;
```

| city |
|---|
| Budapest |
| Dunakeszi |
| Gödöllő |
| Szentendre |
| Vác |

A `DISTINCT` a **teljes** kiválasztott sorra vonatkozik: a `SELECT DISTINCT city, name` a különböző város–név párokat adja.

> **Jó tudni.** Ha egy lekérdezésbe azért írsz `DISTINCT`-et, mert „valamiért mindent kétszer ad vissza”, állj meg. Az ismétlődésnek oka van, többnyire egy hibás összekapcsolás (5. fejezet), és a `DISTINCT` csak eltakarja.

## 2.8. Milyen sorrendben dolgozik?

Nem abban, ahogyan leírod:

```mermaid
flowchart LR
    F["FROM<br>melyik tábla"] --> W["WHERE<br>mely sorok"] --> S["SELECT<br>mely oszlopok"] --> D["DISTINCT"] --> O["ORDER BY<br>sorrend"] --> L["LIMIT<br>hány darab"]
```

Ez megmagyaráz egy gyakori hibát. A `sale_price` álnév a `SELECT`-ben születik, a `WHERE` viszont előbb fut, ezért még nem ismeri:

```sql
SELECT name, price * 0.8 AS sale_price
FROM products
WHERE sale_price < 400;
```

```text
ERROR 1054: Unknown column 'sale_price' in 'WHERE'
```

Írd ki a feltételben a képletet: `WHERE price * 0.8 < 400`. Az `ORDER BY` már a `SELECT` után jön, ott az álnév is jó.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Az első 3 sor | `… ORDER BY price DESC LIMIT 3` | `SELECT TOP 3 name, price … ORDER BY price DESC` | mint a MySQL |
| Lapozás | `LIMIT 5 OFFSET 5` | `ORDER BY name OFFSET 5 ROWS FETCH NEXT 5 ROWS ONLY` | mint a MySQL |
| Logikai érték | `TRUE`, `FALSE`, vagy `1`, `0` | csak `1`, `0` | mindkettő |
| Név idézése | `` `order` `` | `[order]` | `"order"` |
| Holtverseny | – | `SELECT TOP 1 WITH TIES …` | – |

Az SQL Serveres változatot is lefuttattuk:

```sql
SELECT TOP 3 name, price
FROM products
ORDER BY price DESC;
```

| name | price |
|---|---:|
| Diós bejgli | 3900 |
| Vegán csokitorta | 1490 |
| Sajttorta | 1350 |

## Összefoglalás

```sql
SELECT oszlop, kifejezés AS álnév
FROM tábla
WHERE feltétel
ORDER BY oszlop DESC, másik_oszlop
LIMIT darab;
```

- Szöveg és dátum aposztrófban, összehasonlítás egy egyenlőségjellel.
- `AND` és `OR` együtt: zárójel.
- `NULL`-t csak `IS NULL`-lal lehet keresni.
- Sorrend csak akkor van, ha kéred.

## Mi történik?

Mielőtt lefuttatod, írd le, mit vársz!

1. `SELECT name FROM products WHERE price = '750';`
2. `SELECT name FROM products WHERE name LIKE 'Isler%';` és ugyanez `=` jellel: `name = 'Isler%'`.
3. `SELECT name FROM products WHERE description <> 'csak ősszel';` Benne lesz az Isler, amelynek nincs leírása?
4. `SELECT name FROM products WHERE price BETWEEN 500 AND 300;`
5. `SELECT DISTINCT price FROM products;` Kevesebb vagy ugyanannyi sor, mint a termékek száma?

## Gyakorló feladatok

A zárójelben az elvárt eredmény áll. Ha nem ezt kapod, nézd meg, melyik sor a kakukktojás.

**Bemelegítés**

1. A fagylaltok (4-es kategória) neve és ára. *(Ellenőrzés: 4 sor, az első: Vaníliafagylalt · 450)*
2. A vevők neve és telefonszáma, név szerint. *(Ellenőrzés: 20 sor, az első: Bíró Levente · +36 30 555 1370)*
3. Azok a termékek, amelyeket a cukrászda nyitónapján, 2019. március 1-jén vezettek be. *(Ellenőrzés: 10 sor, az első: Dobostorta)*
4. A 400 ezer forintnál többet kereső dolgozók neve és beosztása, fizetés szerint csökkenően. *(Ellenőrzés: 7 sor, az első: Halmos Judit · üzletvezető)*

**Alapfeladatok**

5. A nem budapesti vevők, akiknek ismerjük az e-mail-címét. *(Ellenőrzés: 9 sor, az első: Szűcs Réka · Vác)*
6. A torták kilónkénti ára (`price / weight_g * 1000`), egy tizedesre: `ROUND(…, 1)`, csökkenően. *(Ellenőrzés: 6 sor, az első: Vegán csokitorta · 12416.7)*
7. Azok a termékek, amelyeknek a nevében szóköz van. *(Ellenőrzés: 11 sor, az első: Diós bejgli)*
8. A 2026-ban regisztrált vevők, a legfrissebb elöl. *(Ellenőrzés: 8 sor, az első: Hegyi Soma · 2026-12-20)*
9. A két legrégebben felvett dolgozó. *(Ellenőrzés: Halmos Judit · 2019-02-15; Berta Gergő · 2019-03-01)*
10. Milyen mértékegységek fordulnak elő az alapanyagoknál (`ingredients`)? Ábécérendben. *(Ellenőrzés: db; kg; l)*

**Kihívás**

11. Mennyit érnek a raktárban lévő alapanyagok egyenként (`stock * unit_cost`)? Az öt legértékesebb. *(Ellenőrzés: 5 sor, az első: vaj · 52080)*
12. Azok a kapható termékek, amelyek vagy péksütemények, vagy 500 forintnál olcsóbb fagylaltok. *(Ellenőrzés: 7 sor, az első: Sajtos pogácsa · 3 · 290)*
13. Azok a vevők, akikről az e-mail-cím és a telefonszám közül **pontosan az egyik** hiányzik. *(Ellenőrzés: 7 sor, az első: Nagy Balázs)*
14. A novemberi rendelések (`orders`) azonosítója és időpontja. Ellenőrizd, hogy a hónap utolsó napja is benne van-e! *(Ellenőrzés: 17 sor, az első: 37 · 2026-11-01 09:23:00)*

---

# 3. Függvények, feltételes értékek

| | |
|---|---|
| **Témakör** | szöveg-, szám- és dátumfüggvények, összefűzés, kerekítés, formázás, `CASE`, `COALESCE`, `NULLIF`, típusátalakítás |
| **Előfeltétel** | 2. fejezet |
| **Becsült idő** | 3–4 tanóra |

A táblában `2026-11-05 14:20:00` áll, a felhasználó viszont azt szeretné látni: *november 5., csütörtök*. A névből csak a keresztnév kell, az árat ezresre kerekítve kérik. Ezt mind elintézheted a lekérdezésben, függvényekkel. Egy függvény minden sorra külön fut le, és egy értéket ad vissza.

Nem kell őket fejből tudni. Azt kell tudnod, hogy *van ilyen*, és hogy hol nézed meg a pontos nevét.

## 3.1. Szövegek

```sql
SELECT name,
       CHAR_LENGTH(name) AS length,
       UPPER(name) AS upper_name,
       SUBSTR(name, 1, 3) AS code
FROM products;
```

| name | length | upper_name | code |
|---|---:|---|---|
| Citromtorta | 11 | CITROMTORTA | Cit |
| Csokoládéfagylalt | 17 | CSOKOLÁDÉFAGYLALT | Cso |
| Diós bejgli | 11 | DIÓS BEJGLI | Dió |
| Dobostorta | 10 | DOBOSTORTA | Dob |

*Összesen 28 sor, itt az első 4.*

| Függvény | Mit ad? | Példa | Eredmény |
|---|---|---|---|
| `CONCAT(a, b, …)` | összefűzi | `CONCAT('Isler', ' ', 720)` | `Isler 720` |
| `CHAR_LENGTH(s)` | hány karakter | `CHAR_LENGTH('Krémes')` | `6` |
| `LENGTH(s)` | hány **bájt** | `LENGTH('Krémes')` | `7` |
| `SUBSTR(s, honnan, hány)` | részlet; **1-től** számol | `SUBSTR('Krémes', 1, 3)` | `Kré` |
| `LEFT(s, n)`, `RIGHT(s, n)` | az eleje, a vége | `RIGHT('Krémes', 3)` | `mes` |
| `UPPER(s)`, `LOWER(s)` | nagybetűs, kisbetűs | `UPPER('ősz')` | `ŐSZ` |
| `TRIM(s)` | szóközök nélkül a két végén | `TRIM('  Isler ')` | `Isler` |
| `REPLACE(s, mit, mire)` | csere | `REPLACE('06-30-555', '-', '')` | `0630555` |
| `LOCATE(mit, s)` | hol van benne; `0`, ha nincs | `LOCATE('é', 'Krémes')` | `3` |

> **Vigyázz: a `LENGTH` bájtot számol.** A `Krémes` hat betű, de hét bájt, mert az ékezetes betű UTF-8-ban kettőt foglal. Karakterszámhoz a `CHAR_LENGTH` való. SQL Serverben és SQLite-ban fordított a helyzet: ott a `LEN`, illetve a `LENGTH` számol karaktert.

Az első karakter sorszáma **1**, nem 0. Ez C#-ból jövet az első napokban biztosan be fog csapni.

Az összefűzéssel egész mondatokat készíthetsz:

```sql
SELECT CONCAT(name, ' (', weight_g, ' g): ', price, ' Ft') AS label
FROM products
WHERE category_id = 1;
```

| label |
|---|
| Dobostorta (120 g): 1190 Ft |
| Eszterházy-torta (120 g): 1250 Ft |
| Sajttorta (140 g): 1350 Ft |

*Összesen 6 sor, itt az első 3.*

A vezetéknév és a keresztnév szétválasztásához megkeressük a szóközt:

```sql
SELECT name,
       SUBSTR(name, 1, LOCATE(' ', name) - 1) AS family_name,
       SUBSTR(name, LOCATE(' ', name) + 1) AS given_name
FROM employees;
```

| name | family_name | given_name |
|---|---|---|
| Halmos Judit | Halmos | Judit |
| Berta Gergő | Berta | Gergő |
| Kelemen Nóra | Kelemen | Nóra |

*Összesen 9 sor, itt az első 3.*

> **Jó tudni.** Ez a módszer elbukik annál, akinek kettős vezetékneve vagy két keresztneve van. Ha a programodnak szüksége van a keresztnévre (például a megszólításhoz), tárold eleve két oszlopban. Szétvágni mindig nehezebb, mint összefűzni. A tervezésről a 10. fejezetben lesz szó.

A `NULL` itt is ragadós: MySQL-ben, ha a `CONCAT` egyetlen darabja `NULL`, az egész eredmény az. SQL Serverben ugyanez a függvény üres szövegnek veszi.

```sql
SELECT CONCAT('Tel.: ', phone) AS wrong,
       CONCAT('Tel.: ', COALESCE(phone, 'nincs megadva')) AS good
FROM customers
WHERE id = 2;
```

| wrong | good |
|---|---|
| NULL | Tel.: nincs megadva |

## 3.2. Számok

```sql
SELECT ROUND(1234.567, 1) AS rounded,
       ROUND(1234.567, -2) AS to_hundreds,
       TRUNCATE(1234.567, 1) AS truncated,
       CEILING(4.1) AS up,
       FLOOR(4.9) AS down;
SELECT 7 / 2 AS division, 7 DIV 2 AS whole, 7 % 2 AS remainder;
```

| rounded | to_hundreds | truncated | up | down |
|---:|---:|---:|---:|---:|
| 1234.6 | 1200 | 1234.5 | 5 | 4 |

| division | whole | remainder |
|---:|---:|---:|
| 3.5000 | 3 | 1 |

A `ROUND` második paramétere a tizedesjegyek száma; negatív is lehet, akkor tízesre, százasra kerekít. A `TRUNCATE` nem kerekít, csak levágja a végét.

Mire jó ez? Készpénzes fizetésnél az összeget öt forintra kerekítjük:

```sql
SELECT name,
       price * 0.85 AS exact_price,
       ROUND(price * 0.85 / 5) * 5 AS cash_price
FROM products
WHERE category_id = 1;
```

| name | exact_price | cash_price |
|---|---:|---:|
| Dobostorta | 1011.50 | 1010 |
| Eszterházy-torta | 1062.50 | 1065 |
| Sajttorta | 1147.50 | 1150 |
| Feketeerdő-torta | 1096.50 | 1095 |

*Összesen 6 sor, itt az első 4.*

> **Vigyázz: osztás.** MySQL-ben a `7 / 2` értéke `3.5`. **SQL Serverben és SQLite-ban 3**, mert ott két egész szám hányadosa egész, mint C#-ban. Aki szerverek között költözik, ezzel futhat bele a legcsúnyább hibába: nincs hibaüzenet, csak rossz szám. Védekezés: `7 * 1.0 / 2`.

```sql
SELECT 7 / 2 AS division, 7 * 1.0 / 2 AS better;
```

| division | better |
|---:|---:|
| 3 | 3.500000 |

A `FORMAT` ezres tagolással írja ki a számot. A harmadik paramétere a nyelv:

```sql
SELECT SUM(salary) AS total,
       FORMAT(SUM(salary), 0, 'hu_HU') AS hungarian
FROM employees;
```

| total | hungarian |
|---:|---|
| 4488000 | 4 488 000 |

A magyar beállítás szóközt tesz az ezresek közé (a MySQL és a régebbi MariaDB pontot). Az eredmény **szöveg**, nem szám: tovább számolni nem lehet vele, és rosszul is rendeződik. Formázni ezért a végén érdemes, sőt többnyire nem is itt, hanem a programban, amelyik megjeleníti.

## 3.3. Dátumok

```sql
SELECT id, ordered_at,
       DATE(ordered_at) AS day,
       YEAR(ordered_at) AS year,
       MONTH(ordered_at) AS month,
       HOUR(ordered_at) AS hour
FROM orders;
```

| id | ordered_at | day | year | month | hour |
|---:|---|---|---:|---:|---:|
| 1 | 2026-09-05 09:10:00 | 2026-09-05 | 2026 | 9 | 9 |
| 2 | 2026-09-06 15:19:00 | 2026-09-06 | 2026 | 9 | 15 |
| 3 | 2026-09-07 14:27:00 | 2026-09-07 | 2026 | 9 | 14 |

*Összesen 60 sor, itt az első 3.*

| Függvény | Mit ad? |
|---|---|
| `NOW()`, `CURDATE()` | a mostani időpont, a mai nap |
| `DATE(t)`, `TIME(t)` | az időpont dátuma, órája |
| `YEAR`, `MONTH`, `DAY`, `HOUR`, `MINUTE` | egy-egy része, számként |
| `WEEKDAY(d)` | a hét napja, **hétfő = 0** |
| `DATE_ADD(d, INTERVAL 3 DAY)` | három nappal később; lehet `MONTH`, `YEAR`, `HOUR` is |
| `DATEDIFF(vége, eleje)` | a két dátum közti napok száma |
| `TIMESTAMPDIFF(YEAR, eleje, vége)` | teljes évek (vagy `MONTH`, `HOUR`…) |
| `DATE_FORMAT(t, minta)` | szöveg, a kért alakban |

Hány éve dolgozik valaki a cégnél? A mai nap helyett itt egy rögzített dátumot írtunk, hogy nálad is ugyanez jöjjön ki; a valóságban `CURDATE()` állna ott.

```sql
SELECT name, hired_on,
       TIMESTAMPDIFF(YEAR, hired_on, '2026-12-20') AS years,
       DATEDIFF('2026-12-20', hired_on) AS days
FROM employees
ORDER BY hired_on;
```

| name | hired_on | years | days |
|---|---|---:|---:|
| Halmos Judit | 2019-02-15 | 7 | 2865 |
| Berta Gergő | 2019-03-01 | 7 | 2851 |
| Takács Emese | 2020-01-07 | 6 | 2539 |
| Vass Lilla | 2020-05-04 | 6 | 2421 |

*Összesen 9 sor, itt az első 4.*

A `DATE_FORMAT` mintájában minden `%` jel után egy betű mondja meg, mi kerüljön oda. A magyar hónap- és napnevekhez be kell állítani a nyelvet; ez a kapcsolat végéig érvényes:

```sql
SET lc_time_names = 'hu_HU';
SELECT id, DATE_FORMAT(ordered_at, '%Y. %M %e., %W, %H:%i') AS nice
FROM orders
WHERE id <= 3;
```

| id | nice |
|---:|---|
| 1 | 2026. szeptember 5., szombat, 09:10 |
| 2 | 2026. szeptember 6., vasárnap, 15:19 |
| 3 | 2026. szeptember 7., hétfő, 14:27 |

| Jel | Jelentés | Jel | Jelentés |
|---|---|---|---|
| `%Y` | év | `%H` | óra, 00–23 |
| `%m`, `%M` | hónap száma, neve | `%i` | perc (az `%m` már foglalt volt) |
| `%d`, `%e` | nap két jeggyel, egy jeggyel | `%W` | a nap neve |

> **Vigyázz: függvény a `WHERE`-ben.** A `WHERE YEAR(ordered_at) = 2026` jól működik, de nagy táblán lassú: az adatbázisnak minden sorra ki kell számolnia az évet, és nem használhatja az oszlop indexét. A `WHERE ordered_at >= '2026-01-01' AND ordered_at < '2027-01-01'` ugyanazt adja, gyorsan. Hogy miért, a 13. fejezetből derül ki.

## 3.4. Ha…, akkor…: `CASE`

A `CASE` az SQL `if`–`else if`–`else` szerkezete. Nem utasítás, hanem **kifejezés**: értéke van, és bárhová beírhatod, ahová oszlopot is.

```sql
SELECT name, price,
       CASE
           WHEN price < 500 THEN 'olcsó'
           WHEN price < 1000 THEN 'közepes'
           ELSE 'prémium'
       END AS price_level
FROM products
ORDER BY price, name;
```

| name | price | price_level |
|---|---:|---|
| Sajtos pogácsa | 290 | olcsó |
| Tepertős pogácsa | 320 | olcsó |
| Csokoládéfagylalt | 450 | olcsó |
| Kakaós csiga | 450 | olcsó |
| Vaníliafagylalt | 450 | olcsó |
| Málnafagylalt | 480 | olcsó |

*Összesen 28 sor, itt az első 6.*

Az első teljesülő ág számít, a többit már nem nézi. `ELSE` nélkül a kimaradó sorok `NULL`-t kapnak.

Ha mindig ugyanazt az oszlopot hasonlítod, rövidebb alakja is van:

```sql
SELECT id,
       CASE is_available
           WHEN 1 THEN 'kapható'
           ELSE 'most nincs'
       END AS state
FROM products
WHERE category_id = 5;
```

| id | state |
|---:|---|
| 24 | kapható |
| 25 | kapható |
| 26 | most nincs |

Jól jön akkor is, ha a rendezés sem ábécé, sem szám szerinti. A pultos előbb az új rendeléseket szeretné látni, aztán a készeket:

```sql
SELECT id, status, ordered_at
FROM orders
WHERE status <> 'átvett'
ORDER BY CASE status
             WHEN 'új' THEN 1
             WHEN 'kész' THEN 2
             ELSE 3
         END, id;
```

| id | status | ordered_at |
|---:|---|---|
| 59 | új | 2026-12-11 13:56:00 |
| 60 | új | 2026-12-14 13:19:00 |
| 56 | kész | 2026-12-06 09:22:00 |
| 57 | kész | 2026-12-07 12:25:00 |
| 58 | kész | 2026-12-09 14:37:00 |
| 9 | lemondott | 2026-09-17 11:13:00 |

*Összesen 8 sor, itt az első 6.*

## 3.5. A `NULL` kezelése és a típusváltás

A `COALESCE(a, b, c)` balról jobbra az első olyat adja vissza, amelyik nem `NULL`. Hogyan érjük el a vevőt?

```sql
SELECT name, COALESCE(email, phone, 'nincs elérhetősége') AS contact
FROM customers
WHERE id BETWEEN 1 AND 4;
```

| name | contact |
|---|---|
| Kiss Anna | anna.kiss@example.com |
| Nagy Balázs | balazs.nagy@example.com |
| Szűcs Réka | reka.szucs@example.com |
| Őri Péter | nincs elérhetősége |

A `NULLIF(a, b)` az ellentéte: `NULL`-t ad, ha a kettő egyenlő. Leggyakrabban a nullával való osztást védik ki vele: `price / NULLIF(weight_g, 0)`.

> **Jó tudni.** Nullával osztani MySQL-ben nem hiba: az eredmény `NULL`, és legfeljebb figyelmeztetést kapsz. SQL Serverben hibaüzenettel leáll a lekérdezés.

Típust a `CAST` vált:

```sql
SELECT CAST('2026-12-24' AS DATE) AS a_date,
       CAST('750' AS SIGNED) + 1 AS a_number,
       CAST(1234.567 AS DECIMAL(10, 1)) AS one_decimal;
```

| a_date | a_number | one_decimal |
|---|---:|---:|
| 2026-12-24 | 751 | 1234.6 |

MySQL-ben az egész szám neve a `CAST`-ban `SIGNED`, a többi szervernél `INT` vagy `INTEGER`.

> **Háttér: mennyi az annyi?**
>
> A MySQL szívesen kitalálja, mire gondolhattál. A `'750' + 1` értéke `751`, a `'12 darab' + 1` értéke `13`, a `'sok' + 1` értéke pedig `1`, mert a szövegből annyit vesz számnak, amennyit az elején talál. Kényelmes, amíg valaki egy szöveges oszlopba azt nem írja, hogy *kb. 12*. Az SQL Server az utolsó kettőnél hibaüzenettel megáll. Elsőre bosszantóbb, hosszú távon barátságosabb.

## Más szerveren

| Feladat | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Összefűzés | `CONCAT(a, b)` | `CONCAT(a, b)` vagy `a + b` | `a \|\| b`; az újabbakban `CONCAT` is |
| Karakterszám | `CHAR_LENGTH(s)` | `LEN(s)` | `LENGTH(s)` |
| Részlet | `SUBSTR(s, 1, 3)` | `SUBSTRING(s, 1, 3)` | `SUBSTR(s, 1, 3)` |
| Keresés benne | `LOCATE('a', s)` | `CHARINDEX('a', s)` | `INSTR(s, 'a')` |
| Levágás | `TRUNCATE(x, 1)` | `ROUND(x, 1, 1)` | nincs, `CAST(x * 10 AS INTEGER) / 10.0` |
| Most | `NOW()` | `SYSDATETIME()` | `datetime('now', 'localtime')` |
| Év | `YEAR(d)` | `YEAR(d)` | `strftime('%Y', d)` |
| 3 nap múlva | `DATE_ADD(d, INTERVAL 3 DAY)` | `DATEADD(day, 3, d)` | `date(d, '+3 days')` |
| Különbség napokban | `DATEDIFF(b, a)` | `DATEDIFF(day, a, b)` | `julianday(b) - julianday(a)` |
| Formázott dátum | `DATE_FORMAT(d, '%Y-%m')` | `FORMAT(d, 'yyyy-MM')` | `strftime('%Y-%m', d)` |
| Szám nyelv szerint | `FORMAT(n, 0, 'hu_HU')` | `FORMAT(n, 'N0', 'hu-HU')` | nincs, a program dolga |

A `DATEDIFF` paramétereinek sorrendje a két szerveren **fordított**, és egyik sem szól, csak mínuszos számot kapsz.

> **Vigyázz: SQL Serverben `N` kell az ékezetes szöveg elé.** Az `'elérhetősége'` ott `elérhetosége` lesz: az `N` nélküli szöveg egy régi, nyugat-európai kódkészletbe kerül, amelyben nincs `ő` és `ű`. Helyesen: `N'elérhetősége'`. Az *N* a *national* rövidítése. Aki megszokja, hogy SQL Serverben minden szöveg elé odaírja, annak ez a hiba sosem jön elő.

```sql
SELECT 'hűtő' AS wrong, N'hűtő' AS good;
```

| wrong | good |
|---|---|
| huto | hűtő |

## Összefoglalás

- A függvény soronként fut, és a tábla adatait nem változtatja meg.
- A szövegek számozása 1-től indul, a `LENGTH` MySQL-ben bájtot számol.
- `CASE`: feltételes érték, bárhol használható. `COALESCE`: az első, ami nem `NULL`.
- Ha teheted, a `WHERE`-ben az oszlopot hagyd békén, és a másik oldalon számolj.
- A formázás többnyire a program dolga, nem a lekérdezésé.

A teljes lista: [MySQL-függvények](https://dev.mysql.com/doc/refman/8.4/en/functions.html), [SQL Server-függvények](https://learn.microsoft.com/en-us/sql/t-sql/functions/functions), [SQLite-függvények](https://www.sqlite.org/lang_corefunc.html).

## Mi történik?

1. `SELECT SUBSTR('Habcsók', 0, 3);`
2. `SELECT ROUND(2.5), ROUND(-2.5), ROUND(3.5);`
3. `SELECT DATE_ADD('2026-01-31', INTERVAL 1 MONTH);`
4. `SELECT COALESCE(NULL, 0, 5), NULLIF(5, 5);`
5. Egy `CASE`-ben felcserélted a két ágat: előbb `price < 1000`, aztán `price < 500`. Hány „olcsó” termék lesz?

## Gyakorló feladatok

**Bemelegítés**

1. A termékek neve csupa nagybetűvel, név szerint. *(Ellenőrzés: 28 sor, az első: CITROMTORTA)*
2. A vevők telefonszáma szóközök nélkül, azoknál, akiknek van. *(Ellenőrzés: 15 sor, az első: Kiss Anna · +36305551037)*
3. A dolgozók éves fizetése millió forintban, egy tizedesre. *(Ellenőrzés: 9 sor, az első: Halmos Judit · 9.4)*

**Alapfeladatok**

4. Az öt leghosszabb nevű termék és a nevük hossza. *(Ellenőrzés: 5 sor, az első: Csokoládéfagylalt · 17)*
5. A vevők neve, mellette *Budapest* vagy *vidék*. *(Ellenőrzés: 20 sor, az első: Kiss Anna · Budapest)*
6. A hétvégén (szombaton vagy vasárnap) leadott rendelések azonosítója és időpontja. *(Ellenőrzés: 19 sor, az első: 1 · 2026-09-05 09:10:00)*
7. Minden termék ára 7%-os áremelés után, tíz forintra kerekítve. *(Ellenőrzés: 28 sor, az első: Dobostorta · 1270)*
8. A rendelések, amelyeknél a rendelés napja és az átvétel (`pickup_on`) között legalább öt nap telik el. *(Ellenőrzés: 8 sor, az első: 5 · 5)*

**Kihívás**

9. A vevők monogramja: Kovács Dóra → `KD`. A kétjegyű betűkből (Sz, Zs) elég az első karakter. *(Ellenőrzés: 20 sor, az első: Kiss Anna · KA)*
10. Az e-mail-címek tartományneve (a `@` utáni rész), ismétlődés nélkül, ábécérendben. *(Ellenőrzés: example.com)*
11. Rejtsd el a telefonszámok közepét: `+36 30 *** 1370`. *(Ellenőrzés: 15 sor, az első: Kiss Anna · +36 30 *** 1037)*

---

# 4. Összesítés és csoportosítás

| | |
|---|---|
| **Témakör** | `COUNT`, `SUM`, `AVG`, `MIN`, `MAX`, `GROUP BY`, `HAVING`, feltételes összesítés, a lekérdezés végrehajtási sorrendje |
| **Előfeltétel** | 2–3. fejezet |
| **Becsült idő** | 4–5 tanóra |

A tulajdonost nem érdekli a százötven rendelési tétel. Őt az érdekli, mennyi volt a bevétel, melyik hónap volt a legjobb, és melyik város vevői rendelnek sokat. Sok sorból kevés szám: erről szól ez a fejezet.

## 4.1. Az öt összesítő függvény

```sql
SELECT COUNT(*) AS products,
       MIN(price) AS cheapest,
       MAX(price) AS dearest,
       SUM(price) AS total,
       ROUND(AVG(price), 1) AS average
FROM products;
```

| products | cheapest | dearest | total | average |
|---:|---:|---:|---:|---:|
| 28 | 290 | 3900 | 26150 | 933.9 |

Huszonnyolc sor ment be, egyetlen sor jött ki. Az **összesítő függvény** (aggregate function) sok sor értékéből számol egyet.

| Függvény | Mit számol? | És a `NULL`? |
|---|---|---|
| `COUNT(*)` | a sorok számát | a sort számolja, a tartalma mindegy |
| `COUNT(oszlop)` | hány sorban van az oszlopnak értéke | kihagyja |
| `COUNT(DISTINCT oszlop)` | hány **különböző** értéke van | kihagyja |
| `SUM`, `AVG`, `MIN`, `MAX` | összeg, átlag, legkisebb, legnagyobb | kihagyja |

A három számlálás közti különbség:

```sql
SELECT COUNT(*) AS customers,
       COUNT(email) AS with_email,
       COUNT(DISTINCT city) AS cities
FROM customers;
```

| customers | with_email | cities |
|---:|---:|---:|
| 20 | 16 | 5 |

> **Vigyázz: az `AVG` és a `NULL`.** Az átlag csak az ismert értékeket osztja el, és csak annyival. A termékek átlagos tömege tehát a 25 ismert tömeg átlaga, nem 28-cal osztva. Többnyire ez a jó. Ha viszont a hiányzó érték valójában nullát jelent (nem jött el, tehát nulla pontja van), írd ki: `AVG(COALESCE(points, 0))`.

Üres halmazon a `COUNT` nullát ad, a `SUM` viszont `NULL`-t. Ha egy program ezt számként várja, elszáll:

```sql
SELECT COUNT(*) AS items, SUM(price) AS total, COALESCE(SUM(price), 0) AS safe_total
FROM products
WHERE category_id = 6;
```

| items | total | safe_total |
|---:|---|---:|
| 0 | NULL | 0 |

## 4.2. Csoportonként egy sor: `GROUP BY`

Melyik városból hány vevőnk van?

```sql
SELECT city, COUNT(*) AS customers
FROM customers
GROUP BY city
ORDER BY customers DESC, city;
```

| city | customers |
|---|---:|
| Budapest | 9 |
| Vác | 4 |
| Szentendre | 3 |
| Dunakeszi | 2 |
| Gödöllő | 2 |

A `GROUP BY city` kupacokba rakja a sorokat a város szerint, és az összesítő függvény kupaconként számol:

```mermaid
flowchart LR
    subgraph A["20 sor"]
        R1["Budapest"]
        R2["Vác"]
        R3["Budapest"]
        R4["…"]
    end
    A --> G1["Budapest kupac"] --> C1["Budapest | COUNT"]
    A --> G2["Vác kupac"] --> C2["Vác | COUNT"]
    A --> G3["… kupac"] --> C3["… | COUNT"]
```

Egyszerre több szám is kérhető kupaconként, és több oszlop szerint is csoportosíthatsz:

```sql
SELECT category_id,
       COUNT(*) AS products,
       MIN(price) AS cheapest,
       MAX(price) AS dearest
FROM products
GROUP BY category_id
ORDER BY category_id;
```

| category_id | products | cheapest | dearest |
|---:|---:|---:|---:|
| 1 | 6 | 1190 | 1490 |
| 2 | 11 | 650 | 3900 |
| 3 | 4 | 290 | 490 |
| 4 | 4 | 450 | 480 |
| 5 | 3 | 590 | 890 |

A hatos kategória (ajándéktárgy) nincs a listában. Egyetlen terméke sincs, így kupac sem lett belőle. Hogyan lehet mégis kiíratni, nullával? Ahhoz két tábla kell, a 6. fejezetben visszatérünk rá.

### Mit szabad a `SELECT`-be írni?

Egy kupacból egy sor lesz. A `SELECT`-ben ezért csak olyasmi állhat, aminek a kupacon belül **egyetlen** értéke van:

- az az oszlop, amely szerint csoportosítottál, vagy
- összesítő függvény.

Mi legyen a `name` értéke annál a kupacnál, amelyben tizenegy sütemény van?

```sql
SELECT category_id, name, COUNT(*) AS products
FROM products
GROUP BY category_id;
```

| category_id | name | products |
|---:|---|---:|
| 1 | Dobostorta | 6 |
| 2 | Rákóczi-túrós | 11 |
| 3 | Sajtos pogácsa | 4 |
| 4 | Vaníliafagylalt | 4 |
| 5 | Eszpresszó | 3 |

A MariaDB válaszolt: kiválasztott egy nevet, és közben nem szólt, hogy a többit elhallgatja. Az SQL Server és az alapbeállítású MySQL 8 ugyanerre hibát ad:

```sql
SELECT category_id, name, COUNT(*) AS products
FROM products
GROUP BY category_id;
```

```text
Msg 8120: Column 'products.name' is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause.
```

> **Jó tudni: kérd meg, hogy szóljon.** Ebben a MariaDB alapból elnéző. Ha a munkameneted elején lefuttatod ezt, a hibás csoportosításra a MariaDB is figyelmeztet:
>
> `SET SESSION sql_mode = CONCAT(@@sql_mode, ',ONLY_FULL_GROUP_BY');`
>
> Tanuláshoz erősen ajánlott. Az a jó hiba, amelyik azonnal kiderül.

### Számított érték szerint is lehet

A havi rendelésszám:

```sql
SELECT DATE_FORMAT(ordered_at, '%Y-%m') AS month, COUNT(*) AS orders
FROM orders
GROUP BY DATE_FORMAT(ordered_at, '%Y-%m')
ORDER BY month;
```

| month | orders |
|---|---:|
| 2026-09 | 18 |
| 2026-10 | 18 |
| 2026-11 | 17 |
| 2026-12 | 7 |

MySQL-ben a `GROUP BY month` is jó, vagyis az álnév is használható. SQL Serverben ki kell írni a kifejezést, ezért itt így szerepel.

## 4.3. Szűrés a csoportokra: `HAVING`

Melyik városból van legalább három vevőnk? A `WHERE` erre nem jó: az egyes sorokra szűr, még mielőtt a kupacok elkészülnének. A kész kupacokra a `HAVING` való.

```sql
SELECT city, COUNT(*) AS customers
FROM customers
GROUP BY city
HAVING COUNT(*) >= 3
ORDER BY customers DESC, city;
```

| city | customers |
|---|---:|
| Budapest | 9 |
| Vác | 4 |
| Szentendre | 3 |

A kettő együtt is használható. Azok a termékek, amelyekből november elejétől (a 37-es rendeléstől kezdve) legalább tizenöt darab fogyott:

```sql
SELECT product_id, SUM(quantity) AS sold
FROM order_items
WHERE order_id >= 37
GROUP BY product_id
HAVING SUM(quantity) >= 15
ORDER BY sold DESC, product_id;
```

| product_id | sold |
|---:|---:|
| 19 | 29 |
| 4 | 21 |
| 22 | 21 |
| 17 | 20 |
| 24 | 19 |
| 1 | 17 |

| | `WHERE` | `HAVING` |
|---|---|---|
| Mire szűr? | az egyes sorokra | a kész csoportokra |
| Mikor fut? | csoportosítás előtt | csoportosítás után |
| Lehet benne `COUNT`, `SUM`? | nem | igen |

Ökölszabály: ami egyetlen soron eldönthető, az a `WHERE`-be megy. Kevesebb sorból lesz kupac, tehát gyorsabb is.

## 4.4. A teljes végrehajtási sorrend

```mermaid
flowchart LR
    F["1. FROM"] --> W["2. WHERE<br>sorok"] --> G["3. GROUP BY<br>kupacok"] --> H["4. HAVING<br>kupacok szűrése"] --> S["5. SELECT<br>oszlopok, álnevek"] --> O["6. ORDER BY"] --> L["7. LIMIT"]
```

Ha egy lekérdezés nem azt adja, amit vársz, menj végig rajta ebben a sorrendben. Futtasd le először csak a `FROM`-ot és a `WHERE`-t (`SELECT *`-gal), nézd meg, jók-e a sorok, és csak aztán csoportosíts.

> **Háttér: miért a `SELECT` van elöl?**
>
> A kérdés jogos: ha a `FROM` fut le először, miért nem azzal kezdjük? Az SQL elődjét, a SEQUEL-t 1974-ben Donald Chamberlin és Raymond Boyce tervezte az IBM-nél, kifejezetten azzal a céllal, hogy programozói képzettség nélkül is használható legyen. Ezért hasonlít egy angol mondatra: *select the name from the employees where…* Az emberi mondat sorrendje győzött a gépével szemben. A C# LINQ-ja később megfordította (`from p in products … select p.Name`), többek között azért, hogy a szerkesztő már tudja, milyen oszlopokat ajánljon fel.

## 4.5. Feltételes összesítés

Hány átvett és hány lemondott rendelés volt havonta? Két külön lekérdezés helyett egy is elég, ha a `CASE`-t az összesítésbe rakod:

```sql
SELECT DATE_FORMAT(ordered_at, '%Y-%m') AS month,
       COUNT(*) AS all_orders,
       SUM(CASE WHEN status = 'átvett' THEN 1 ELSE 0 END) AS picked_up,
       SUM(CASE WHEN status = 'lemondott' THEN 1 ELSE 0 END) AS cancelled
FROM orders
GROUP BY DATE_FORMAT(ordered_at, '%Y-%m')
ORDER BY month;
```

| month | all_orders | picked_up | cancelled |
|---|---:|---:|---:|
| 2026-09 | 18 | 17 | 1 |
| 2026-10 | 18 | 17 | 1 |
| 2026-11 | 17 | 16 | 1 |
| 2026-12 | 7 | 2 | 0 |

Minden sor 1-et vagy 0-t ér, és ezeket adjuk össze. Kimutatásoknál, irányítópultoknál ez az egyik leghasznosabb fogás.

## 4.6. Összefűzés csoportonként

Szövegeket is lehet összesíteni. Melyik kategóriában mik vannak?

```sql
SELECT category_id, GROUP_CONCAT(name ORDER BY name SEPARATOR ', ') AS products
FROM products
WHERE category_id IN (3, 4)
GROUP BY category_id;
```

| category_id | products |
|---:|---|
| 3 | Kakaós csiga, Sajtos pogácsa, Tepertős pogácsa, Túrós táska |
| 4 | Csokoládéfagylalt, Málnafagylalt, Sütőtökfagylalt, Vaníliafagylalt |

A `GROUP_CONCAT` megjelenítéshez kényelmes. Tárolni viszont **soha** ne tárolj így adatot, vesszővel elválasztva egyetlen mezőben; hogy miért nem, az a 11. fejezet első témája.

## Más szerveren

| Feladat | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Egész számok átlaga | tizedestört | **egész**; `AVG(price * 1.0)` kell | tizedestört |
| Összefűzés | `GROUP_CONCAT(x ORDER BY x SEPARATOR ', ')` | `STRING_AGG(x, ', ') WITHIN GROUP (ORDER BY x)` | `GROUP_CONCAT(x, ', ' ORDER BY x)` |
| Álnév a `GROUP BY`-ban | lehet | nem lehet | lehet |
| Nem csoportosított oszlop | beállítástól függ | hiba | megengedi |

```sql
SELECT AVG(price) AS whole, AVG(price * 1.0) AS better
FROM products;
```

| whole | better |
|---:|---:|
| 933 | 933.928571 |

## Összefoglalás

```sql
SELECT csoportosító_oszlop, COUNT(*), SUM(oszlop)
FROM tábla
WHERE sorokra vonatkozó feltétel
GROUP BY csoportosító_oszlop
HAVING csoportokra vonatkozó feltétel
ORDER BY …;
```

- `COUNT(*)` sorokat számol, `COUNT(oszlop)` értékeket.
- A `SELECT`-ben csoportosító oszlop vagy összesítő függvény állhat.
- `WHERE`: sorok, csoportosítás előtt. `HAVING`: csoportok, utána.

## Mi történik?

1. `SELECT COUNT(description) FROM products;` 28, vagy kevesebb?
2. `SELECT city, COUNT(*) FROM customers;` (nincs `GROUP BY`)
3. `SELECT category_id FROM products GROUP BY category_id;` Melyik kulcsszóval kaphatnád ugyanezt?
4. `SELECT customer_id, COUNT(*) FROM orders GROUP BY customer_id;` Hány vevője volt a vevő nélküli rendeléseknek?
5. `… WHERE COUNT(*) > 3 GROUP BY city`

## Gyakorló feladatok

**Bemelegítés**

1. Hány kapható termék van? *(Ellenőrzés: 26)*
2. A legkisebb, a legnagyobb és az átlagos fizetés; az átlag egészre kerekítve. *(Ellenőrzés: 290000 · 780000 · 498667)*
3. Hány rendelés van az egyes állapotokban? A legtöbb elöl. *(Ellenőrzés: 4 sor, az első: átvett · 52)*

**Alapfeladatok**

4. A teljes bevétel: az összes tétel `quantity * unit_price` értékének összege. *(Ellenőrzés: 409440)*
5. Az öt legnagyobb értékű rendelés azonosítója és értéke. *(Ellenőrzés: 5 sor, az első: 54 · 20860)*
6. Termékenként az eladott darabszám és a bevétel, a bevétel szerint csökkenően. *(Ellenőrzés: 25 sor, az első: 1 · 40 · 46100)*
7. Dolgozónként a kezelt rendelések száma, de csak ahol legalább tíz van, a legtöbb elöl. *(Ellenőrzés: 5 · 22; 6 · 22; 7 · 10)*
8. Az évente regisztrált vevők száma. *(Ellenőrzés: 2024 · 5; 2025 · 7; 2026 · 8)*

**Kihívás**

9. A hét melyik napján érkezik a legtöbb rendelés? Írd ki mind a hetet, hétfőtől vasárnapig. *(Ellenőrzés: 7 sor, az első: 0 · 7)*
10. Azok a termékek, amelyeket legalább két különböző áron adtunk el, a két árral együtt. *(Ellenőrzés: 6 sor, az első: 1 · 1090 · 1190)*
11. Kategóriánként a kapható és a nem kapható termékek száma, két külön oszlopban. *(Ellenőrzés: 5 sor, az első: 1 · 6 · 0)*

---

# 5. Táblák összekapcsolása

| | |
|---|---|
| **Témakör** | `INNER JOIN`, az `ON` feltétel, tábla-álnév, több tábla láncolása, összekapcsolás és csoportosítás együtt, ER-diagram olvasása |
| **Előfeltétel** | 4. fejezet |
| **Becsült idő** | 5–6 tanóra |

Az `orders` táblában ez áll: *a 3-as rendelést a 8-as vevő adta le*. Aki a pultnál áll, nevet szeretne látni. A név a `customers` táblában van. Össze kell kapcsolni a kettőt.

Ez a relációs adatbázisok legfontosabb művelete. Ha megérted, a többi már csak ennek a változata.

## 5.1. Két tábla: `INNER JOIN`

Melyik termék melyik kategóriába tartozik?

```mermaid
erDiagram
    categories ||--o{ products : "tartalmaz"
    categories {
        int id PK
        varchar name
    }
    products {
        int id PK
        varchar name
        int category_id FK
        int price
    }
```

A rajz szerint a `products.category_id` a `categories.id`-re mutat. Az összekapcsolás ezt követi:

```sql
SELECT products.name, categories.name, products.price
FROM products
INNER JOIN categories ON products.category_id = categories.id
ORDER BY products.id;
```

| name | name | price |
|---|---|---:|
| Dobostorta | torta | 1190 |
| Eszterházy-torta | torta | 1250 |
| Rákóczi-túrós | sütemény | 790 |
| Somlói galuska | sütemény | 1290 |
| Krémes | sütemény | 750 |
| Francia krémes | sütemény | 890 |

*Összesen 28 sor, itt az első 6.*

Mit csinált a gép? Minden termékhez megkereste azt a kategóriát, amelyre az `ON` feltétel igaz, és a két sort egymás mellé tette:

```mermaid
flowchart LR
    P["Krémes | category_id: 2"] -->|"category_id = id"| C["id: 2 | sütemény"]
    P2["Dobostorta | category_id: 1"] -->|"category_id = id"| C1["id: 1 | torta"]
    P3["Isler | category_id: 2"] --> C
```

- Az `ON` után az a feltétel áll, amely megmondja, **mi alapján** tartozik össze két sor. Szinte mindig: *idegen kulcs = elsődleges kulcs*.
- Mindkét táblában van `name` és `id`, ezért ki kell írni, melyikre gondolsz: `products.name`.

### Tábla-álnév

A teljes táblanevet minden oszlop elé kiírni fárasztó. A táblának is adható rövid álnév, és az oszlopoknak is adjunk rendes nevet, mert két `name` fejléccel nem sokra mennénk:

```sql
SELECT p.name AS product, c.name AS category, p.price
FROM products p
INNER JOIN categories c ON p.category_id = c.id
WHERE p.price > 1200
ORDER BY p.price DESC, p.id;
```

| product | category | price |
|---|---|---:|
| Diós bejgli | sütemény | 3900 |
| Vegán csokitorta | torta | 1490 |
| Sajttorta | torta | 1350 |
| Somlói galuska | sütemény | 1290 |

*Összesen 6 sor, itt az első 4.*

Innentől így írjuk. A betű többnyire a tábla kezdőbetűje, két szónál kettő: `order_items` → `oi`. Az `INNER` elhagyható, a sima `JOIN` ugyanazt jelenti.

> **Vigyázz: ha kimarad az `ON`.** `ON` nélkül minden termék minden kategória mellé odakerül: 28 × 6 = 168 sor. Ezt hívják **keresztszorzatnak** (cross join). Néha kell, többnyire baleset. A MySQL nem szól érte, úgyhogy ha gyanúsan sok sort kapsz, először az `ON`-okat számold meg.

```sql
SELECT COUNT(*) AS row_count
FROM products
JOIN categories;
```

| row_count |
|---:|
| 168 |

## 5.2. Több tábla egymás után

A 3-as rendelés: ki vette fel, kinek, és miből mennyit?

```mermaid
erDiagram
    customers |o--o{ orders : ""
    employees ||--o{ orders : ""
    orders ||--|{ order_items : ""
    products ||--o{ order_items : ""
    orders {
        int id PK
        int customer_id FK
        int employee_id FK
        datetime ordered_at
    }
    order_items {
        int order_id PK, FK
        int product_id PK, FK
        int quantity
        int unit_price
    }
```

Az utat a rajzon olvasod le. A termékekhez az `order_items` táblán át vezet az út, tehát azt is be kell kapcsolni, akkor is, ha a nevére senki nem kíváncsi:

```sql
SELECT o.id, c.name AS customer, e.name AS employee,
       p.name AS product, oi.quantity, oi.unit_price
FROM orders o
JOIN customers c ON o.customer_id = c.id
JOIN employees e ON o.employee_id = e.id
JOIN order_items oi ON oi.order_id = o.id
JOIN products p ON oi.product_id = p.id
WHERE o.id = 3
ORDER BY p.name;
```

| id | customer | employee | product | quantity | unit_price |
|---:|---|---|---|---:|---:|
| 3 | Fekete Zsolt | Vass Lilla | Kakaós csiga | 1 | 450 |
| 3 | Fekete Zsolt | Vass Lilla | Képviselőfánk | 4 | 650 |

A rendelésnek egy fejléce van, de több tétele, ezért a vevő neve minden sorban megismétlődik. Ez rendben van: az eredmény nem tábla, csak egy nézőpont. A tárolt adatban továbbra is egyszer szerepel.

**Így építs fel egy hosszú lekérdezést:**

1. Nézd meg a diagramon, mely táblák kellenek, és melyik köti össze őket.
2. Írd meg az elsőt `SELECT *`-gal, futtasd le.
3. Kapcsolj hozzá **egyet**, futtasd le, nézd meg a sorok számát. Annyi lett, amennyit vártál?
4. Ha minden tábla bent van, jöhet a `WHERE`, a végén a `SELECT` oszlopai.

Aki öt `JOIN`-t egyszerre ír meg, annak öt helyen kell hibát keresnie.

## 5.3. Mennyi sor lesz belőle?

Ezt a kérdést mindig tedd fel magadnak:

| Honnan hová? | Példa | Hány sor lesz? |
|---|---|---|
| a „több” oldalról az „egyre” | termék → kategória | ugyanannyi, mint a termék |
| az „egy” oldalról a „többre” | rendelés → tételek | annyi, ahány tétel |

A második eset csapda, ha közben számolsz is. Hány rendelést adtak le összesen?

```sql
SELECT COUNT(*) AS wrong, COUNT(DISTINCT o.id) AS good
FROM orders o
JOIN order_items oi ON oi.order_id = o.id;
```

| wrong | good |
|---:|---:|
| 150 | 60 |

Hatvan rendelés van, de a tételekkel összekapcsolva százötven sor. A `COUNT(*)` ezeket számolja. Ha egy összeg vagy egy darabszám gyanúsan nagy, szinte mindig ez az ok.

## 5.4. Összekapcsolás és csoportosítás

Most ér össze a két fejezet. Melyik termékből mennyi fogyott, és mennyi bevételt hozott?

```sql
SELECT p.name,
       SUM(oi.quantity) AS pieces,
       SUM(oi.quantity * oi.unit_price) AS income
FROM order_items oi
JOIN products p ON oi.product_id = p.id
JOIN orders o ON oi.order_id = o.id
WHERE o.status <> 'lemondott'
GROUP BY p.id, p.name
ORDER BY income DESC, p.name
LIMIT 5;
```

| name | pieces | income |
|---|---:|---:|
| Dobostorta | 40 | 46100 |
| Eszpresszó | 71 | 40850 |
| Krémes | 52 | 39000 |
| Flódni | 22 | 23980 |
| Somlói galuska | 19 | 23910 |

Két dolgot nézz meg:

- **`GROUP BY p.id, p.name`**, és nem csak `p.name`. Két különböző terméknek lehet azonos a neve. Vevőknél ez nem elmélet: két Kiss Annánk van. Ha csak név szerint csoportosítasz, a kettőből egy lesz, és senki nem veszi észre.
- A bevételt az **`oi.unit_price`** adja, nem a `p.price`. Az első a rendeléskori ár, a második a mostani. Októberben áremelés volt; a szeptemberi bevételt nem számolhatjuk mostani áron.

```sql
SELECT SUM(oi.quantity * oi.unit_price) AS real_income,
       SUM(oi.quantity * p.price) AS with_current_price
FROM order_items oi
JOIN products p ON oi.product_id = p.id;
```

| real_income | with_current_price |
|---:|---:|
| 409440 | 414780 |

A két Kiss Anna:

```sql
SELECT c.id, c.name, c.city, COUNT(*) AS orders
FROM customers c
JOIN orders o ON o.customer_id = c.id
WHERE c.name = 'Kiss Anna'
GROUP BY c.id, c.name, c.city;
```

| id | name | city | orders |
|---:|---|---|---:|
| 1 | Kiss Anna | Budapest | 8 |
| 7 | Kiss Anna | Vác | 1 |

> **Háttér: a vesszős forma**
>
> Régi könyvekben és régi kódban ezt látod: `FROM products p, categories c WHERE p.category_id = c.id`. Ugyanazt jelenti, és ma is működik. A `JOIN … ON` az SQL-92 szabvánnyal, 1992-ben jött, hogy külön legyen az, *hogyan tartoznak össze* a táblák, és az, *mely sorokra vagyok kíváncsi*. A régi alakban egy elfelejtett feltétel csendben keresztszorzatot ad, és tíz feltétel között nehéz észrevenni, melyik hiányzik. Olvasni tudd, írni már ne írd.

## 5.5. Nem csak egyenlőség lehet

Az `ON`-ba bármilyen feltétel mehet. Mely termékpárok kerülnek pontosan ugyanannyiba?

```sql
SELECT a.name AS first_product, b.name AS second_product, a.price
FROM products a
JOIN products b ON a.price = b.price AND a.id < b.id
ORDER BY a.price DESC, a.id, b.id;
```

| first_product | second_product | price |
|---|---|---:|
| Somlói galuska | Feketeerdő-torta | 1290 |
| Dobostorta | Citromtorta | 1190 |
| Francia krémes | Forró csokoládé | 890 |
| Rákóczi-túrós | Házi limonádé | 790 |
| Málnafagylalt | Sütőtökfagylalt | 480 |
| Kakaós csiga | Vaníliafagylalt | 450 |
| Kakaós csiga | Csokoládéfagylalt | 450 |
| Vaníliafagylalt | Csokoládéfagylalt | 450 |

A `products` tábla itt **kétszer** szerepel, két álnéven. Az `a.id < b.id` nélkül minden termék önmagával is párba állna, és minden pár kétszer jönne ki. Az ilyen, önmagával összekapcsolt tábláról a következő fejezetben lesz még szó.

## Összefoglalás

```sql
SELECT …
FROM elso_tabla e
JOIN masodik_tabla m ON m.elso_id = e.id
WHERE …;
```

- Az `ON` szinte mindig: idegen kulcs = elsődleges kulcs.
- Az utat az ER-diagram mutatja; a köztes táblát is be kell kapcsolni.
- Egy-a-többhöz irányban megsokszorozódnak a sorok: számolásnál erre figyelj.
- Csoportosítani az `id` szerint is kell, a név nem azonosít.

Ismétléshez: [MySQL: JOIN](https://dev.mysql.com/doc/refman/8.4/en/join.html).

## Mi történik?

1. `SELECT name FROM products JOIN categories ON category_id = categories.id;`
2. Egy `JOIN`-ban elírtad: `ON p.id = c.id`. Kapsz hibaüzenetet? Hány sort?
3. A hatvan rendelésből hét vevő nélküli. Hány sort ad az `orders JOIN customers ON customer_id = customers.id`?
4. `SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id;` Hányszor szerepel benne az, aki háromszor rendelt? És aki soha?

## Gyakorló feladatok

**Bemelegítés**

1. A fagylaltok neve és ára, a kategória **nevére** szűrve. *(Ellenőrzés: 4 sor, az első: Vaníliafagylalt · 450)*
2. Az október 10-i és az utáni rendelések időpontja és a kezelő dolgozó neve. *(Ellenőrzés: 36 sor, az első: 2026-10-10 11:01:00 · Orosz Máté)*
3. Mely termékeket rendelték a 10-es rendelésben? Név szerint. *(Ellenőrzés: 4 sor, az első: Francia krémes · 4)*

**Alapfeladatok**

4. Kategóriánként a termékek száma és átlagára, a kategória nevével, egészre kerekítve. *(Ellenőrzés: 5 sor, az első: torta · 6 · 1293)*
5. Városonként a rendelések száma, a legtöbb elöl. *(Ellenőrzés: 4 sor, az első: Budapest · 35)*
6. Az öt legtöbbet költő vevő neve és költése. *(Ellenőrzés: 5 sor, az első: Kiss Anna · 77380)*
7. Milyen hozzávalók kellenek a Dobostortához, és mennyi (`recipe_items`, `ingredients`)? A hozzávaló neve szerint. *(Ellenőrzés: 5 sor, az első: cukor · 0.030 · kg)*

**Kihívás**

8. A bevétel kategóriánként és hónaponként, a kategória azonosítója, azon belül a hónap szerint. *(Ellenőrzés: 19 sor, az első: torta · 2026-09 · 30520)*
9. Mennyi az egyes termékek alapanyagköltsége (`recipe_items.quantity * unit_cost`), és hány százaléka ez az eladási árnak? A legdrágábban előállítható elöl. *(Ellenőrzés: 13 sor, az első: Diós bejgli · 1306 · 33)*
10. Mely termékpárok szerepeltek együtt legalább három rendelésben? (Az 5.5. önmagával összekapcsolt táblája segít, de most az `order_items`-szel.) A leggyakoribb elöl. *(Ellenőrzés: 9 sor, az első: Dobostorta · Eszpresszó · 5)*

---

# 6. Aminek nincs párja

| | |
|---|---|
| **Témakör** | `LEFT JOIN`, `RIGHT JOIN`, `FULL JOIN`, hiányzó párok keresése, `COUNT` külső összekapcsolással, önmagával összekapcsolt tábla |
| **Előfeltétel** | 5. fejezet |
| **Becsült idő** | 3–4 tanóra |

Az előző fejezet végén volt egy kérdés: a hatvan rendelésből hétnek nincs vevője, hány sort ad a `JOIN`? Ötvenhármat. A hét rendelés eltűnt, és erről senki nem szólt.

Az `INNER JOIN` csak azt adja vissza, aminek **mindkét oldalon** van párja. Ha a „nincs” is fontos, más összekapcsolás kell.

## 6.1. `LEFT JOIN`

```sql
SELECT o.id, o.ordered_at, c.name AS customer
FROM orders o
LEFT JOIN customers c ON o.customer_id = c.id
WHERE o.id BETWEEN 3 AND 6
ORDER BY o.id;
```

| id | ordered_at | customer |
|---:|---|---|
| 3 | 2026-09-07 14:27:00 | Fekete Zsolt |
| 4 | 2026-09-08 15:06:00 | NULL |
| 5 | 2026-09-09 14:22:00 | Kovács Dóra |
| 6 | 2026-09-11 15:37:00 | Nagy Balázs |

A `LEFT JOIN` a **bal oldali**, vagyis az elsőként írt tábla minden sorát megtartja. Ha nincs hozzá pár, a jobb oldal oszlopai `NULL`-t kapnak. A 4-es rendelést név nélkül adták le a pultnál.

```mermaid
flowchart LR
    subgraph L["orders (bal)"]
        O3["3-as | customer_id: van"]
        O4["4-es | customer_id: NULL"]
    end
    subgraph R["customers (jobb)"]
        C["a vevő"]
    end
    O3 --> C
    O4 -.-> N["nincs párja: NULL"]
```

| | Mit ad vissza? |
|---|---|
| `INNER JOIN` | csak a párokat |
| `LEFT JOIN` | a párokat, és a **bal** tábla pár nélküli sorait |
| `RIGHT JOIN` | a párokat, és a **jobb** tábla pár nélküli sorait |
| `FULL JOIN` | a párokat, és mindkét tábla pár nélküli sorait |

A `RIGHT JOIN` ugyanaz, mint a `LEFT JOIN` felcserélt táblákkal. A gyakorlatban szinte mindenki csak a `LEFT`-et használja, mert könnyebb követni, ha mindig a bal oldal a „teljes”. `FULL JOIN` a MySQL-ben és a MariaDB-ben nincs; SQL Serverben és SQLite-ban van.

## 6.2. Ami hiányzik: `LEFT JOIN … IS NULL`

Mely termékeket nem rendelte még soha senki?

```sql
SELECT p.id, p.name
FROM products p
LEFT JOIN order_items oi ON oi.product_id = p.id
WHERE oi.product_id IS NULL
ORDER BY p.id;
```

| id | name |
|---:|---|
| 23 | Sütőtökfagylalt |
| 26 | Házi limonádé |
| 28 | Diós bejgli |

Két lépésben gondolkodj. A `LEFT JOIN` megtart minden terméket; amelyiknek nem volt rendelése, ott a jobb oldal csupa `NULL`. A `WHERE` pedig pont ezeket hagyja meg. Ez az úgynevezett *anti-join*, és folyton szükséged lesz rá: vevők rendelés nélkül, tanulók jegy nélkül, felhasználók bejelentkezés nélkül.

Az `IS NULL`-t a jobb oldali tábla **kulcsára** írd, mert az valódi sorban sosem `NULL`. Egy olyan oszlop, amely magától is lehet üres, hamis találatot adna.

## 6.3. Számolás nullával

A 4. fejezetben kimaradt a lista végéről az ajándéktárgy, mert nincs egy terméke sem. Most megoldjuk:

```sql
SELECT c.name, COUNT(*) AS wrong, COUNT(p.id) AS good
FROM categories c
LEFT JOIN products p ON p.category_id = c.id
GROUP BY c.id, c.name
ORDER BY c.id;
```

| name | wrong | good |
|---|---:|---:|
| torta | 6 | 6 |
| sütemény | 11 | 11 |
| péksütemény | 4 | 4 |
| fagylalt | 4 | 4 |
| ital | 3 | 3 |
| ajándéktárgy | 1 | 0 |

A `COUNT(*)` sorokat számol, és az ajándéktárgynak van egy sora, csupa `NULL`-lal. A `COUNT(p.id)` csak azt számolja, ahol tényleg van termék. **`LEFT JOIN` mellett mindig a jobb oldali tábla kulcsát számold.**

Összegnél ugyanez a `COALESCE` dolga: `COALESCE(SUM(oi.quantity), 0)`.

## 6.4. A leggyakoribb hiba: feltétel rossz helyen

Listázzuk az összes italt azzal, hogy decemberben hány darab fogyott belőle! A december az 54-es rendeléssel kezdődik.

```sql
SELECT p.name, COALESCE(SUM(oi.quantity), 0) AS sold
FROM products p
LEFT JOIN order_items oi ON oi.product_id = p.id
WHERE p.category_id = 5
  AND oi.order_id >= 54
GROUP BY p.id, p.name
ORDER BY p.id;
```

| name | sold |
|---|---:|
| Eszpresszó | 12 |
| Forró csokoládé | 5 |

Hová lett a Házi limonádé? A `LEFT JOIN` még megtartotta, `NULL`-lal. A `WHERE oi.order_id >= 54` viszont kidobta a sorát, mert a `NULL >= 54` nem igaz. A `LEFT JOIN`-ból észrevétlenül `INNER JOIN` lett.

A jobb oldali táblára vonatkozó feltétel az `ON`-ba való:

```sql
SELECT p.name, COALESCE(SUM(oi.quantity), 0) AS sold
FROM products p
LEFT JOIN order_items oi ON oi.product_id = p.id AND oi.order_id >= 54
WHERE p.category_id = 5
GROUP BY p.id, p.name
ORDER BY p.id;
```

| name | sold |
|---|---:|
| Eszpresszó | 12 |
| Forró csokoládé | 5 |
| Házi limonádé | 0 |

| A feltétel | hová való? | Mit jelent? |
|---|---|---|
| a bal oldali tábláról szól | `WHERE` | ezek a termékek érdekelnek |
| a jobb oldali tábláról szól | `ON` | ezek a párok érdekelnek |

## 6.5. A tábla önmagával

Az `employees` tábla `manager_id` oszlopa a főnökre mutat, aki maga is dolgozó, tehát ugyanebben a táblában van. Ezt **önhivatkozó** kapcsolatnak hívják (self-reference).

```mermaid
flowchart BT
    B["2 | Berta Gergő"] -->|manager_id| H["1 | Halmos Judit"]
    V["5 | Vass Lilla"] -->|manager_id| H
    K["3 | Kelemen Nóra"] -->|manager_id| B
    P["4 | Pintér Dávid"] -->|manager_id| B
```

Kinek ki a főnöke? A táblát kétszer használjuk, egyszer dolgozóként, egyszer főnökként:

```sql
SELECT e.name AS employee, e.position, m.name AS manager
FROM employees e
LEFT JOIN employees m ON e.manager_id = m.id
ORDER BY e.id;
```

| employee | position | manager |
|---|---|---|
| Halmos Judit | üzletvezető | NULL |
| Berta Gergő | cukrász | Halmos Judit |
| Kelemen Nóra | cukrász | Berta Gergő |
| Pintér Dávid | cukrásztanuló | Berta Gergő |
| Vass Lilla | felszolgáló | Halmos Judit |
| Orosz Máté | felszolgáló | Vass Lilla |
| Sipos Hanna | felszolgáló | Vass Lilla |
| Fülöp Áron | futár | Halmos Judit |
| Takács Emese | könyvelő | Halmos Judit |

A `LEFT` itt is számít: Halmos Juditnak nincs főnöke, `INNER JOIN`-nal kimaradna a listából.

> **Háttér: a faszerkezet ára**
>
> Szervezeti ábra, mappák, kategóriák alkategóriákkal, hozzászólások válaszai: mind ilyen önhivatkozó tábla. Tárolni egyszerű, elég egyetlen plusz oszlop. A nehézség a kérdezésnél jön: „ki mindenki tartozik Judit alá, akárhány szinten?” Ezt sima `JOIN`-nal nem lehet megírni, mert nem tudod előre, hány szint lesz. Az SQL:1999 szabvány hozta be rá a rekurzív lekérdezést (`WITH RECURSIVE`); a MySQL-be csak a 2018-as 8.0-val, a MariaDB-be a 10.2-vel érkezett. A 7. fejezet végén kipróbáljuk.

## 6.6. Melyik kell nekem?

```mermaid
flowchart TB
    Q1{"Kell az is, aminek<br>nincs párja?"}
    Q1 -->|nem| I["JOIN"]
    Q1 -->|igen| Q2{"Csak az kell,<br>aminek nincs?"}
    Q2 -->|nem| L["LEFT JOIN"]
    Q2 -->|igen| A["LEFT JOIN …<br>WHERE jobb.id IS NULL"]
```

A feladatok szövegéből is kiderül. „Minden vevő, és a rendelései száma”: `LEFT`. „A vevők, akik rendeltek”: `INNER`. „Akik még nem”: `LEFT` és `IS NULL`.

## Összefoglalás

- Az `INNER JOIN` szó nélkül eldobja, aminek nincs párja. Számold meg a sorokat.
- `LEFT JOIN`: a bal oldal minden sora megmarad.
- `LEFT JOIN` mellett `COUNT(jobb.id)`, és a jobb oldalra vonatkozó feltétel az `ON`-ba megy.
- A „nincs neki” kérdés mintája: `LEFT JOIN … WHERE jobb.id IS NULL`.

## Mi történik?

1. `categories c LEFT JOIN products p` és `products p LEFT JOIN categories c`: melyik ad több sort?
2. `customers LEFT JOIN orders LEFT JOIN order_items`: hány sora lesz annak a vevőnek, aki soha nem rendelt?
3. `orders o LEFT JOIN customers c ON o.customer_id = c.id JOIN order_items oi ON oi.order_id = o.id`: kimarad innen a vevő nélküli rendelés?
4. A 6.2. lekérdezésében az `IS NULL`-t a `p.id`-re írod. Hány sort kapsz?

## Gyakorló feladatok

**Bemelegítés**

1. A vevők, akik még soha nem rendeltek. *(Ellenőrzés: 5 sor, az első: 12 · Lakatos Bence)*
2. Az allergén, amely egyetlen termékben sincs benne. *(Ellenőrzés: földimogyoró)*

**Alapfeladatok**

3. Minden vevő neve és rendeléseinek száma, a nullákkal együtt; a legkevesebb elöl. *(Ellenőrzés: 20 sor, az első: Lakatos Bence · 0)*
4. Minden termék és az összes eladott darabszáma; amiből nem fogyott, ott 0. A legkevesebb elöl. *(Ellenőrzés: 28 sor, az első: Sütőtökfagylalt · 0)*
5. A termékek, amelyeknek nincs receptjük (`recipe_items`). *(Ellenőrzés: 15 sor, az első: Francia krémes)*
6. Főnökönként a közvetlen beosztottak száma, a legtöbb elöl. *(Ellenőrzés: Halmos Judit · 4; Berta Gergő · 2; Vass Lilla · 2)*

**Kihívás**

7. Minden dolgozó, és hogy decemberben hány rendelést kezelt. A nullák is kellenek! A legtöbb elöl. *(Ellenőrzés: 9 sor, az első: Vass Lilla · 5)*
8. Azok a dolgozók, akik legalább a főnökük fizetésének háromnegyedét keresik, a főnök nevével. *(Ellenőrzés: 4 sor, az első: Berta Gergő · 690000 · Halmos Judit · 780000)*
9. Azok a vevők, akik szeptemberben rendeltek, de azóta nem. *(Ellenőrzés: 7 · Kiss Anna; 11 · Ötvös Klára)*

---

# 7. Lekérdezés a lekérdezésben

| | |
|---|---|
| **Témakör** | allekérdezés a `WHERE`-ben, a `SELECT`-ben és a `FROM`-ban, `IN`, `EXISTS`, `ALL`, `ANY`, közös táblakifejezés (`WITH`), `UNION`, ablakfüggvények, rekurzió |
| **Előfeltétel** | 5–6. fejezet |
| **Becsült idő** | 6–7 tanóra |

„Mely termékek drágábbak az átlagnál?” Ehhez előbb tudni kell az átlagot. Megteheted két lépésben: lekérdezed, felírod, beírod a másodikba. De holnap változik egy ár, és kezdheted elölről. Jobb, ha a második kérdés maga kérdezi meg az elsőt.

## 7.1. Egyetlen értéket adó allekérdezés

```sql
SELECT name, price
FROM products
WHERE price > (SELECT AVG(price) FROM products)
ORDER BY price, id;
```

| name | price |
|---|---:|
| Gesztenyepüré | 950 |
| Mákos guba | 990 |
| Flódni | 1090 |
| Dobostorta | 1190 |
| Citromtorta | 1190 |

*Összesen 11 sor, itt az első 5.*

A zárójelben álló lekérdezés az **allekérdezés** (subquery). Előbb az fut le, az eredménye kerül a helyére, és utána fut a külső. Az allekérdezés önmagában is futtatható: jelöld ki és próbáld ki külön, mielőtt beépíted.

Ez oldja meg a 2. fejezet holtversenyét is. A legolcsóbb fagylaltok, mind:

```sql
SELECT name, price
FROM products
WHERE category_id = 4
  AND price = (SELECT MIN(price) FROM products WHERE category_id = 4)
ORDER BY id;
```

| name | price |
|---|---:|
| Vaníliafagylalt | 450 |
| Csokoládéfagylalt | 450 |

> **Vigyázz: egyetlen érték.** A `=`, `<`, `>` után az allekérdezés legfeljebb egy sort és egy oszlopot adhat. Ha többet ad, a MySQL hibaüzenete: *Subquery returns more than 1 row*. Az SQLite viszont szó nélkül az elsőt veszi. Lehet, hogy a gépeden ma egy sort ad, és fél év múlva, amikor lesz még egy Kiss Anna, hibázik.

```sql
SELECT id FROM orders
WHERE customer_id = (SELECT id FROM customers WHERE name = 'Kiss Anna');
```

```text
ERROR 1242: Subquery returns more than 1 row
```

## 7.2. Több értéket adó allekérdezés: `IN`

```sql
SELECT id, ordered_at
FROM orders
WHERE customer_id IN (SELECT id FROM customers WHERE city = 'Szentendre')
ORDER BY id;
```

| id | ordered_at |
|---:|---|
| 7 | 2026-09-12 16:03:00 |
| 9 | 2026-09-17 11:13:00 |
| 28 | 2026-10-17 16:16:00 |
| 32 | 2026-10-23 14:18:00 |
| 41 | 2026-11-08 15:33:00 |
| 51 | 2026-11-25 12:37:00 |
| 59 | 2026-12-11 13:56:00 |
| 60 | 2026-12-14 13:19:00 |

Ugyanez `JOIN`-nal is megy. Melyiket válaszd? Ha a másik táblából **oszlop is kell** az eredménybe, `JOIN`. Ha csak szűrni akarsz vele, az `IN` jobban olvasható, és nem sokszorozza meg a sorokat.

### A `NOT IN` csapdája

Kik azok a dolgozók, akiknek nincs beosztottjuk? Vagyis akiknek az azonosítója nem szerepel a `manager_id` oszlopban:

```sql
SELECT name
FROM employees
WHERE id NOT IN (SELECT manager_id FROM employees);
```

| name |
|---|

*Üres eredmény: 0 sor.*

Üres, pedig legalább a cukrásztanulónak biztosan nincs. A `manager_id` oszlopban van egy `NULL` (az üzletvezetőé). A „nem szerepel benne?” kérdésre az adatbázis azt feleli: *nem tudom, mert van köztük egy ismeretlen*. A nem tudom nem igaz, tehát egyetlen sor sem jön.

```sql
SELECT name
FROM employees
WHERE id NOT IN (SELECT manager_id FROM employees WHERE manager_id IS NOT NULL)
ORDER BY id;
```

| name |
|---|
| Kelemen Nóra |
| Pintér Dávid |
| Orosz Máté |
| Sipos Hanna |
| Fülöp Áron |
| Takács Emese |

`NOT IN` és allekérdezés együtt: vagy zárd ki a `NULL`-t, vagy használd inkább a következőt.

## 7.3. Van-e egyáltalán? `EXISTS`

```sql
SELECT c.name
FROM customers c
WHERE NOT EXISTS (
    SELECT 1
    FROM orders o
    WHERE o.customer_id = c.id
)
ORDER BY c.id;
```

| name |
|---|
| Lakatos Bence |
| Somogyi Petra |
| Papp Olivér |
| Gulyás Nikolett |
| Hegyi Soma |

Olvasd így: *azok a vevők, akikhez nem létezik olyan rendelés, amelynek ő a vevője*. Az `EXISTS` csak azt nézi, van-e legalább egy sor; hogy mi van benne, nem érdekli, ezért szokás `SELECT 1`-et írni. A `NULL` itt nem okoz gondot.

Van egy lényeges különbség az eddigiekhez képest. Az allekérdezésben szerepel a `c.id`, vagyis a külső lekérdezés aktuális sora. Az ilyet **korrelált** (correlated) allekérdezésnek hívják: önmagában nem futtatható, és gondolatban minden külső sorra újra lefut.

A „nincs neki” kérdésre így már három megoldásod van:

| Megoldás | Mikor? |
|---|---|
| `NOT EXISTS (…)` | alapeset: érthető és biztonságos |
| `LEFT JOIN … IS NULL` | ha amúgy is `JOIN`-olsz |
| `NOT IN (…)` | ha a lista biztosan nem tartalmaz `NULL`-t |

### Korrelált allekérdezés összehasonlítással

Mely termékek drágábbak a **saját kategóriájuk** átlagánál?

```sql
SELECT p.name, p.category_id, p.price
FROM products p
WHERE p.price > (
    SELECT AVG(x.price)
    FROM products x
    WHERE x.category_id = p.category_id
)
ORDER BY p.category_id, p.price DESC, p.id;
```

| name | category_id | price |
|---|---:|---:|
| Vegán csokitorta | 1 | 1490 |
| Sajttorta | 1 | 1350 |
| Diós bejgli | 2 | 3900 |
| Somlói galuska | 2 | 1290 |
| Túrós táska | 3 | 490 |
| Kakaós csiga | 3 | 450 |
| Málnafagylalt | 4 | 480 |
| Sütőtökfagylalt | 4 | 480 |
| Forró csokoládé | 5 | 890 |
| Házi limonádé | 5 | 790 |

### `ALL` és `ANY`

A `> ALL (…)` azt jelenti: *mindegyiknél nagyobb*; a `> ANY (…)`: *legalább az egyiknél nagyobb*. Mely termékek drágábbak minden tortánál?

```sql
SELECT name, price
FROM products
WHERE price > ALL (SELECT price FROM products WHERE category_id = 1);
```

| name | price |
|---|---:|
| Diós bejgli | 3900 |

A gyakorlatban inkább ezt írjuk: `price > (SELECT MAX(price) …)`. Az `ALL` és az `ANY` ritka, de felismerni jó. SQLite-ban nincsenek.

## 7.4. Allekérdezés a `SELECT`-ben és a `FROM`-ban

A `SELECT`-ben egy plusz oszlop lehet:

```sql
SELECT name, price,
       price - (SELECT AVG(price) FROM products) AS difference
FROM products
ORDER BY id;
```

| name | price | difference |
|---|---:|---:|
| Dobostorta | 1190 | 256.0714 |
| Eszterházy-torta | 1250 | 316.0714 |
| Rákóczi-túrós | 790 | -143.9286 |
| Somlói galuska | 1290 | 356.0714 |

*Összesen 28 sor, itt az első 4.*

A `FROM`-ban pedig úgy viselkedik, mint egy tábla. Mennyi egy átlagos rendelés értéke? Előbb rendelésenként összegezni kell, aztán az összegeket átlagolni. Két összesítés egymás után, ez egyetlen lekérdezésben nem megy:

```sql
SELECT ROUND(AVG(t.total)) AS average_order
FROM (
    SELECT order_id, SUM(quantity * unit_price) AS total
    FROM order_items
    GROUP BY order_id
) t;
```

| average_order |
|---:|
| 6824 |

A `FROM`-ban álló allekérdezésnek MySQL-ben és SQL Serverben kötelező nevet adni (`t`). SQL Serverben a `ROUND`-nak a második paraméter is kötelező: `ROUND(…, 0)`.

## 7.5. Olvasható lépések: `WITH`

Ha egy allekérdezésben van egy allekérdezés, amelyben van egy allekérdezés, azt belülről kifelé kell olvasni. A `WITH` ugyanezt fentről lefelé teszi olvashatóvá: nevet ad a részeredménynek, és azt a neve alapján használod. A neve **közös táblakifejezés** (common table expression, CTE).

A legjobb öt vevő és az, hogy az átlagos vevőnél mennyivel költenek többet:

```sql
WITH spending AS (
    SELECT o.customer_id, SUM(oi.quantity * oi.unit_price) AS total
    FROM orders o
    JOIN order_items oi ON oi.order_id = o.id
    WHERE o.customer_id IS NOT NULL
    GROUP BY o.customer_id
),
average AS (
    SELECT AVG(total) AS avg_total
    FROM spending
)
SELECT c.name, s.total, ROUND(s.total - a.avg_total) AS above_average
FROM spending s
CROSS JOIN average a
JOIN customers c ON c.id = s.customer_id
ORDER BY s.total DESC
LIMIT 5;
```

| name | total | above_average |
|---|---:|---:|
| Kiss Anna | 77380 | 52903 |
| Kovács Dóra | 63090 | 38613 |
| Bíró Levente | 37300 | 12823 |
| Varga Eszter | 28430 | 3953 |
| Őri Péter | 22570 | -1907 |

Úgy olvasd, mint egy programot: először a vevők költése, aztán az átlag, végül a kettő együtt. A CTE csak ennek az egy utasításnak a végéig él.

**Ha egy lekérdezés túl bonyolult, így bontsd szét.** Írd meg az első részt, futtasd le, nézd meg az eredményt, adj neki nevet, és lépj tovább. A hosszú lekérdezések nagy része így lesz megírható.

## 7.6. Két lista egymás alatt: `UNION`

A `JOIN` egymás mellé tesz, a `UNION` egymás alá. A cukrászda körlevelet küld a dolgozóknak és a budapesti vevőknek:

```sql
SELECT name, 'dolgozó' AS kind
FROM employees
UNION ALL
SELECT name, 'vevő'
FROM customers
WHERE city = 'Budapest'
ORDER BY kind, name;
```

| name | kind |
|---|---|
| Berta Gergő | dolgozó |
| Fülöp Áron | dolgozó |
| Halmos Judit | dolgozó |
| Kelemen Nóra | dolgozó |

*Összesen 18 sor, itt az első 4.*

- Mindkét félben ugyanannyi oszlop kell, egyeztethető típussal. A fejléc az elsőből jön.
- A `UNION` kiszűri az ismétlődő sorokat, a `UNION ALL` nem. Ha tudod, hogy nincs ismétlődés, vagy nem baj, az `ALL` a gyorsabb.
- `ORDER BY` csak a legvégén lehet, és az egészre vonatkozik.

Rokonai az `INTERSECT` (ami mindkettőben megvan) és az `EXCEPT` (ami csak az elsőben). MySQL-ben a 8.0.31-es változat óta használhatók, MariaDB-ben, SQL Serverben és SQLite-ban régebb óta.

## 7.7. Ablakfüggvények: számolj úgy, hogy a sorok megmaradnak

A `GROUP BY` kupaconként egy sort hagy. Sokszor viszont a sorok is kellenek, és mellettük az összesítés. Erre valók az **ablakfüggvények** (window functions). Minden termék mellé odaírjuk a kategóriája átlagárát és azt, hányadik legdrágább a kategóriájában:

```sql
SELECT category_id, name, price,
       ROUND(AVG(price) OVER (PARTITION BY category_id)) AS category_average,
       RANK() OVER (PARTITION BY category_id ORDER BY price DESC) AS place
FROM products
ORDER BY category_id, place, id;
```

| category_id | name | price | category_average | place |
|---:|---|---:|---:|---:|
| 1 | Vegán csokitorta | 1490 | 1293 | 1 |
| 1 | Sajttorta | 1350 | 1293 | 2 |
| 1 | Feketeerdő-torta | 1290 | 1293 | 3 |
| 1 | Eszterházy-torta | 1250 | 1293 | 4 |
| 1 | Dobostorta | 1190 | 1293 | 5 |
| 1 | Citromtorta | 1190 | 1293 | 5 |
| 2 | Diós bejgli | 3900 | 1155 | 1 |
| 2 | Somlói galuska | 1290 | 1155 | 2 |

*Összesen 28 sor, itt az első 8.*

Az `OVER` teszi ablakfüggvénnyé. Benne a `PARTITION BY` mondja meg, mely sorok tartoznak össze (ez a „kupac”), az `ORDER BY` pedig azt, milyen sorrendben nézze őket.

A holtversenyt háromféleképpen kezelheted:

```sql
SELECT name, price,
       ROW_NUMBER() OVER (ORDER BY price DESC, id) AS row_num,
       RANK() OVER (ORDER BY price DESC) AS rank_num,
       DENSE_RANK() OVER (ORDER BY price DESC) AS dense_num
FROM products
WHERE category_id = 1
ORDER BY price DESC, id;
```

| name | price | row_num | rank_num | dense_num |
|---|---:|---:|---:|---:|
| Vegán csokitorta | 1490 | 1 | 1 | 1 |
| Sajttorta | 1350 | 2 | 2 | 2 |
| Feketeerdő-torta | 1290 | 3 | 3 | 3 |
| Eszterházy-torta | 1250 | 4 | 4 | 4 |
| Dobostorta | 1190 | 5 | 5 | 5 |
| Citromtorta | 1190 | 6 | 5 | 5 |

| | Két holtverseny után |
|---|---|
| `ROW_NUMBER` | sorszám, nincs holtverseny |
| `RANK` | sportverseny: két ötödik után hetedik jön |
| `DENSE_RANK` | két ötödik után hatodik jön |

### A csoportonkénti első néhány

„Kategóriánként a két legdrágább termék”: állásinterjúk kedvenc kérdése. Az ablakfüggvény eredményére a `WHERE`-ben nem lehet szűrni, mert később születik, mint ahogy a `WHERE` lefut. CTE kell köré:

```sql
WITH ranked AS (
    SELECT c.name AS category, p.name, p.price,
           ROW_NUMBER() OVER (PARTITION BY p.category_id ORDER BY p.price DESC, p.id) AS place
    FROM products p
    JOIN categories c ON c.id = p.category_id
)
SELECT category, name, price
FROM ranked
WHERE place <= 2
ORDER BY category, price DESC, name;
```

| category | name | price |
|---|---|---:|
| fagylalt | Málnafagylalt | 480 |
| fagylalt | Sütőtökfagylalt | 480 |
| ital | Forró csokoládé | 890 |
| ital | Házi limonádé | 790 |
| péksütemény | Túrós táska | 490 |
| péksütemény | Kakaós csiga | 450 |
| sütemény | Diós bejgli | 3900 |
| sütemény | Somlói galuska | 1290 |
| torta | Vegán csokitorta | 1490 |
| torta | Sajttorta | 1350 |

### Göngyölített összeg és az előző sor

```sql
WITH monthly AS (
    SELECT MONTH(o.ordered_at) AS month, SUM(oi.quantity * oi.unit_price) AS income
    FROM orders o
    JOIN order_items oi ON oi.order_id = o.id
    GROUP BY MONTH(o.ordered_at)
)
SELECT month, income,
       SUM(income) OVER (ORDER BY month) AS running_total,
       income - LAG(income) OVER (ORDER BY month) AS change_from_previous
FROM monthly
ORDER BY month;
```

| month | income | running_total | change_from_previous |
|---:|---:|---:|---:|
| 9 | 124620 | 124620 | NULL |
| 10 | 132200 | 256820 | 7580 |
| 11 | 108940 | 365760 | -23260 |
| 12 | 43680 | 409440 | -65260 |

Ha az `OVER`-ben `ORDER BY` van, a `SUM` az elejétől az aktuális sorig összegez. A `LAG` az előző sor értékét adja, a párja, a `LEAD`, a következőét. Az első hónapnak nincs előzője, ezért ott `NULL` áll. A december csak a hónap közepéig tart, a visszaesés tehát nem az üzlet hibája.

> **Háttér: a kései vendég**
>
> Az ablakfüggvényeket az Oracle már az ezredforduló előtt tudta, 2003-ban a szabványba is bekerültek, 2005-ben az SQL Server is megkapta a rangsorolókat (a göngyölített összeget csak 2012-ben). A MySQL viszont csak 2018-ban, a 8.0-s változattal követte (a MariaDB valamivel előbb, a 10.2-ben). A közte eltelt években a MySQL-fejlesztők trükkös változókkal és önmagukkal összekapcsolt táblákkal számoltak göngyölített összeget. Ha a neten egy régi MySQL-válaszban `@rownum := @rownum + 1` jellegű sorokat látsz, ennek a korszaknak az emléke. Ma már nincs rá szükség.

## 7.8. Rekurzió: tetszőleges mélység

A 6. fejezetben nyitva maradt a kérdés: ki tartozik Halmos Judit alá, akárhány szinten? A rekurzív CTE a saját eredményére hivatkozik:

```sql
WITH RECURSIVE team AS (
    SELECT id, name, position, 0 AS level
    FROM employees
    WHERE manager_id IS NULL
    UNION ALL
    SELECT e.id, e.name, e.position, t.level + 1
    FROM employees e
    JOIN team t ON e.manager_id = t.id
)
SELECT level, name, position
FROM team
ORDER BY level, id;
```

| level | name | position |
|---:|---|---|
| 0 | Halmos Judit | üzletvezető |
| 1 | Berta Gergő | cukrász |
| 1 | Vass Lilla | felszolgáló |
| 1 | Fülöp Áron | futár |
| 1 | Takács Emese | könyvelő |
| 2 | Kelemen Nóra | cukrász |
| 2 | Pintér Dávid | cukrásztanuló |
| 2 | Orosz Máté | felszolgáló |
| 2 | Sipos Hanna | felszolgáló |

```mermaid
flowchart LR
    A["Kiindulás:<br>akinek nincs főnöke"] --> B["Keresd meg az<br>előző kör embereinek<br>beosztottjait"]
    B -->|"volt új sor"| B
    B -->|"nem volt"| C["Kész"]
```

SQL Serverben a `RECURSIVE` szó nem kell, elég a `WITH`. Jó, ha tudod, hogy ilyen van; megírni ritkán kell.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| `ALL`, `ANY` | van | van | nincs |
| Rekurzió | `WITH RECURSIVE` | `WITH` | `WITH RECURSIVE` |
| `INTERSECT`, `EXCEPT` | MySQL 8.0.31, MariaDB 10.3 óta | van | van |
| `ROUND(x)` | van | `ROUND(x, 0)` | van |

## Melyiket mikor?

| Kérdés | Eszköz |
|---|---|
| az átlagnál drágább | allekérdezés a `WHERE`-ben |
| aki soha nem… | `NOT EXISTS` |
| összegek átlaga, több lépés | `WITH` |
| csoportonként az első három, sorszám, göngyölítés | ablakfüggvény |
| két azonos szerkezetű lista együtt | `UNION ALL` |

## Összefoglalás

- Az allekérdezés adhat egy értéket, egy listát vagy egy egész táblát; attól függ, hová írhatod.
- `NOT IN` helyett `NOT EXISTS`, ha `NULL` is lehet a listában.
- Bonyolult kérdést `WITH`-tel bonts lépésekre, és minden lépést futtass le külön.
- `GROUP BY`: a sorok eltűnnek. `OVER`: a sorok maradnak.

## Mi történik?

1. `SELECT name FROM products WHERE price = (SELECT MAX(price) FROM products WHERE category_id = 6);`
2. Az `EXISTS` belsejében `SELECT 1` helyett `SELECT NULL` áll. Változik az eredmény?
3. Két táblában ugyanaz az öt város szerepel. Hány sort ad a `UNION`, és hányat a `UNION ALL`?
4. Egy ablakfüggvényből kihagyod a `PARTITION BY`-t. Mi lesz a „kupac”?

## Gyakorló feladatok

**Bemelegítés**

1. Az átlagnál nehezebb termékek neve és tömege, a legnehezebb elöl. *(Ellenőrzés: 10 sor, az első: Diós bejgli · 500)*
2. A legkorábban regisztrált vevő neve, `LIMIT` nélkül. *(Ellenőrzés: Kiss Anna · 2024-03-11)*
3. Azok a termékek, amelyekben van dióféle (allergén), `IN`-nel. *(Ellenőrzés: 6 sor, az első: Eszterházy-torta)*

**Alapfeladatok**

4. Azok a termékek, amelyekben **nincs** tej. Figyelj arra is, amelyhez egyetlen allergén sincs felírva! *(Ellenőrzés: 5 sor, az első: Vegán csokitorta)*
5. A dolgozók neve, fizetése, és hogy mennyivel tér el a beosztásuk átlagfizetésétől. Ablakfüggvénnyel. *(Ellenőrzés: 9 sor, az első: Halmos Judit · üzletvezető · 780000 · 0)*
6. Vevőnként a legutóbbi rendelés időpontja, csak azoknál, akik rendeltek már, a legrégebbi elöl. *(Ellenőrzés: 15 sor, az első: Kiss Anna · 2026-09-28 15:19:00)*
7. Az átlagosnál nagyobb értékű rendelések azonosítója és értéke. A legnagyobb elöl. Használj `WITH`-et! *(Ellenőrzés: 21 sor, az első: 54 · 20860)*

**Kihívás**

8. Minden vevő legutóbbi rendelésének **teljes** értéke, a legnagyobb elöl. *(Ellenőrzés: 15 sor, az első: Kiss Anna · 54 · 20860)*
9. Kategóriánként a legtöbbet eladott termék és a darabszáma. *(Ellenőrzés: 5 sor, az első: torta · Dobostorta · 40)*
10. Hány nap telt el egy-egy vevő két egymást követő rendelése között? Vevőnként az átlagot írd ki, egy tizedesre, azoknál, akik legalább háromszor rendeltek. A legsűrűbben rendelő elöl. *(Ellenőrzés: 9 sor, az első: Kiss Anna · 9.6)*

---

# 8. Táblák létrehozása

| | |
|---|---|
| **Témakör** | `CREATE DATABASE`, `CREATE TABLE`, adattípusok, `NOT NULL`, `DEFAULT`, `UNIQUE`, `CHECK`, `PRIMARY KEY`, `FOREIGN KEY`, a törlés három módja, `ALTER TABLE`, `DROP` |
| **Előfeltétel** | 5. fejezet (elsődleges és idegen kulcs) |
| **Becsült idő** | 4–5 tanóra |

Eddig kész adatbázisban dolgoztál. Most építesz egyet. A Habcsók tortakészítő tanfolyamokat indít, és nyilván kell tartani a **tanfolyamokat** meg az **oktatókat**. Két tábla, külön adatbázisban, hogy a mintánkat ne piszkáljuk.

```mermaid
erDiagram
    instructors ||--o{ courses : "tartja"
    instructors {
        int id PK
        varchar name
        varchar email UK
    }
    courses {
        int id PK
        varchar title
        int instructor_id FK
        datetime starts_at
        int max_people
        int price
        text description
        boolean is_public
    }
```

## 8.1. Az adatbázis

```sql
DROP DATABASE IF EXISTS pastry_school;

CREATE DATABASE pastry_school
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;

USE pastry_school;
```

- A `CHARACTER SET utf8mb4` azt mondja meg, milyen betűket tud tárolni: ezzel mindent, az ő-től az emojiig.
- A `COLLATE` a rendezés és az összehasonlítás szabálya. A `hungarian_ci`-vel az *Ö* az *O* után jön, ahogy a magyar ábécében.
- A `USE` kiválasztja, melyik adatbázisban dolgozzanak a további utasítások.
- A `DROP DATABASE IF EXISTS` miatt a szkript akárhányszor lefuttatható. **Törli az egészet**, kérdés és visszavonás nélkül, ezért csak ott írd le, ahol tényleg ezt akarod.

> **Háttér: miért utf8mb4?**
>
> A MySQL `utf8` nevű karakterkészlete valójában nem teljes UTF-8: karakterenként legfeljebb három bájtot tárol, miközben a szabvány négyet is enged. Az emojik és néhány ritkább írásjel négybájtos, így egy vidám hozzászólás hibaüzenetet vagy csonka szöveget okozhatott. A javítást nem tehették a régi név alá, mert sok program számított a régi viselkedésre, ezért 2010-ben új néven érkezett: `utf8mb4`, ahol az *mb4* annyit jelent, hogy *most bytes 4*, legfeljebb négy bájt. Ha egy régi feladatban `utf8`-at látsz, ma nyugodtan írj helyette `utf8mb4`-et.

## 8.2. Az első tábla

```sql
CREATE TABLE instructors (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(60) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE
);
```

Soronként egy oszlop: **név, típus, megkötések**, a sorok között vessző, az utolsó után nincs.

- `PRIMARY KEY`: ez azonosítja a sort. Egyedi, és nem lehet `NULL`.
- `AUTO_INCREMENT`: az értékét az adatbázis adja, egyesével növelve. Ha törölsz egy sort, a száma nem lesz újra kiosztva. Így van jól: a régi számlán szereplő 17-es vevő ne legyen holnap valaki más.
- `NOT NULL`: kötelező kitölteni.
- `UNIQUE`: nem ismétlődhet.

> **Jó tudni: `id`, vagy valami valódi?** Elsődleges kulcs lehetne a rendszám vagy az adószám is; ezt **természetes kulcsnak** (natural key) hívják. A gyakorlatban szinte mindig **mesterséges kulcsot** (surrogate key), vagyis sorszámot használunk, mert a valóság változik: az e-mail-címet lecserélik, a rendszámot elírják és javítani kell, és ilyenkor minden rá mutató táblát módosítani kellene. A természetes azonosító azért nem vész el: `UNIQUE` megkötést kap.

## 8.3. Típusok

A típus megmondja, mi kerülhet az oszlopba, mennyi helyet foglal, és hogyan lehet vele számolni.

| Mire? | MySQL-típus | Megjegyzés |
|---|---|---|
| egész szám | `INT` | ±2,1 milliárdig; nagyobbra `BIGINT` |
| pénz, pontos tizedestört | `DECIMAL(10, 2)` | összesen 10 számjegy, ebből 2 tizedes |
| mért érték | `DOUBLE` | közelítő; hőmérséklet, koordináta |
| rövid szöveg | `VARCHAR(60)` | legfeljebb 60 karakter; csak annyit foglal, amennyi benne van |
| fix hosszú kód | `CHAR(2)` | országkód, valutakód |
| hosszú szöveg | `TEXT` | leírás, hozzászólás |
| dátum | `DATE` | `'2026-12-24'` |
| időpont | `DATETIME` | `'2026-12-24 18:00:00'` |
| igaz–hamis | `BOOLEAN` | valójában `TINYINT(1)`: 1 vagy 0 |

Három döntés, amelyen a kezdők el szoktak csúszni:

**A pénz nem `DOUBLE`.** A kettes számrendszerben a tizedestörtek nagy része nem írható le pontosan:

```sql
SELECT CAST(0.1 AS DOUBLE) + CAST(0.2 AS DOUBLE) = 0.3 AS with_double,
       0.1 + 0.2 = 0.3 AS with_decimal;
```

| with_double | with_decimal |
|---:|---:|
| 0 | 1 |

Forintnál az `INT` is megfelel, eurónál `DECIMAL`.

**A telefonszám nem szám.** Nem adsz össze két telefonszámot, viszont az elején lévő `0` és `+` számít. Ugyanez igaz az irányítószámra és az adószámra. Ökölszabály: ha nem számolnál vele, szöveg.

**A dátum nem szöveg.** Ha `VARCHAR`-ba írod, hogy `2026. 12. 24.`, akkor nem lehet rendezni, napokat számolni belőle, és senki nem akadályozza meg, hogy valaki `dec. 24`-et írjon be.

## 8.4. A második tábla: megkötések és idegen kulcs

```sql
CREATE TABLE courses (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(80) NOT NULL,
    instructor_id INT NOT NULL,
    starts_at DATETIME NOT NULL,
    max_people INT NOT NULL DEFAULT 8,
    price INT NOT NULL,
    description TEXT NULL,
    is_public BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT ck_courses_max_people CHECK (max_people BETWEEN 1 AND 20),
    CONSTRAINT ck_courses_price CHECK (price >= 0),
    CONSTRAINT fk_courses_instructors
        FOREIGN KEY (instructor_id) REFERENCES instructors (id)
);
```

- `DEFAULT 8`: ha a beszúráskor nem adod meg, ennyi lesz.
- `CHECK`: feltétel, amelynek minden sorra igaznak kell lennie.
- `FOREIGN KEY … REFERENCES`: az `instructor_id` csak olyan szám lehet, amely létezik az `instructors` táblában.
- `CONSTRAINT név`: a megkötés neve. Nem kötelező, de a hibaüzenetben ez jelenik meg, és ha később törölni kell, ezzel hivatkozol rá. Bevált minta: `fk_melyik_mire`, `ck_tábla_oszlop`.

**A sorrend számít:** előbb az a tábla, amelyre hivatkoznak. Törölni fordított sorrendben kell.

Írjunk bele, és nézzük meg, tényleg őrködik-e:

```sql
INSERT INTO instructors (name, email) VALUES
    ('Berta Gergő', 'gergo@habcsok.example'),
    ('Kelemen Nóra', 'nora@habcsok.example');

INSERT INTO courses (title, instructor_id, starts_at, price) VALUES
    ('Macaron kezdőknek', 2, '2027-01-16 10:00', 18900),
    ('Dobostorta hat lappal', 1, '2027-01-23 09:00', 24900);
```

*2 sor érintett.*

Nem létező oktató:

```sql
INSERT INTO courses (title, instructor_id, starts_at, price)
VALUES ('Karamellezés', 99, '2027-02-06 10:00', 15900);
```

```text
ERROR 1452: Cannot add or update a child row: a foreign key constraint fails (`pastry_school`.`courses`, CONSTRAINT `fk_courses_instructors` FOREIGN KEY (`instructor_id`) REFERENCES `instructors` (`id`))
```

Foglalt e-mail-cím:

```sql
INSERT INTO instructors (name, email)
VALUES ('Berta Géza', 'gergo@habcsok.example');
```

```text
ERROR 1062: Duplicate entry 'gergo@habcsok.example' for key 'email'
```

Ezer fős tanfolyam:

```sql
INSERT INTO courses (title, instructor_id, starts_at, price, max_people)
VALUES ('Tortashow', 1, '2027-02-13 10:00', 9900, 1000);
```

```text
ERROR 4025: CONSTRAINT `ck_courses_max_people` failed for `pastry_school`.`courses`
```

Ezek nem kudarcok, hanem az adatbázis munkája. A programod is ellenőrizhet, sőt ellenőrizzen is, hogy barátságos üzenetet adjon. De a program többféle lehet, és hibás is lehet. Az adatbázis az utolsó védvonal.

> **Vigyázz: a `CHECK` és a régi MySQL.** A MySQL a 8.0.16-os változat előtt (a MariaDB a 10.2.1 előtt) a `CHECK`-et elfogadta, de szó nélkül figyelmen kívül hagyta. Ha egy régi szerveren dolgozol, próbáld ki egy rossz adattal, mielőtt számítasz rá.

## 8.5. Mi legyen a gyerekekkel? Törlés idegen kulccsal

Berta Gergő felmond. Mi történjen a tanfolyamaival?

```sql
DELETE FROM instructors WHERE id = 1;
```

```text
ERROR 1451: Cannot delete or update a parent row: a foreign key constraint fails (`pastry_school`.`courses`, CONSTRAINT `fk_courses_instructors` FOREIGN KEY (`instructor_id`) REFERENCES `instructors` (`id`))
```

Alapesetben az adatbázis nem engedi törölni, amíg hivatkoznak rá. Ez az egyik lehetőség a háromból:

| Megoldás | Hogyan? | Mikor jó? |
|---|---|---|
| **tiltás** | alapeset (`RESTRICT`, `NO ACTION`) | a gyerek önállóan is fontos: vevő és számla |
| **kaszkád** | `ON DELETE CASCADE` | a gyereknek a szülő nélkül nincs értelme: rendelés és tételei |
| **elengedés** | `ON DELETE SET NULL` | a kapcsolat megszűnhet, a sor marad: cikk és törölt szerzője |

A mintaadatbázisban az `order_items` kaszkádol: ha törölsz egy rendelést, a tételei is mennek vele. A `products` törlése viszont tiltott, ha már rendelték.

A valódi rendszerekben a negyedik út a leggyakoribb, a **logikai törlés** (soft delete): a sor marad, csak jelöljük, hogy nem él. Ezért van a termékeknek `is_available` oszlopuk. A múlt évi számlán szereplő süteménynek akkor is léteznie kell, ha már nem sütjük.

> **Vigyázz: a kaszkád csendes.** Egy `DELETE FROM customers WHERE id = 5` törölheti a vevő összes rendelését és azok minden tételét, és a válasz ennyi lesz: *1 sor érintett*. Kaszkádot csak ott állíts be, ahol a gyerek tényleg a szülő része.

## 8.6. Módosítás: `ALTER TABLE`

A tábla kész, de a világ változik. Kell egy telefonszám, a cím hosszabb lehet, az `is_public` névnél jobb az `is_visible`, a leírásra pedig mégsincs szükség:

```sql
ALTER TABLE instructors
    ADD COLUMN phone VARCHAR(20) NULL AFTER email;

ALTER TABLE courses
    MODIFY COLUMN title VARCHAR(120) NOT NULL;

ALTER TABLE courses
    CHANGE COLUMN is_public is_visible BOOLEAN NOT NULL DEFAULT TRUE;

ALTER TABLE courses
    DROP COLUMN description;
```

| Utasítás | Mit csinál? |
|---|---|
| `ADD COLUMN …` | új oszlop |
| `MODIFY COLUMN név típus …` | típus és megkötés módosítása; **mindent** újra le kell írni, a `NOT NULL`-t is |
| `CHANGE COLUMN régi új típus …` | átnevezés; a típust és a megkötéseket itt is újra le kell írni |
| `RENAME COLUMN régi TO új` | átnevezés röviden; MySQL 8 és MariaDB 10.5 óta |
| `DROP COLUMN név` | oszlop törlése, a benne lévő adattal együtt |
| `ADD CONSTRAINT …`, `DROP CONSTRAINT név` | megkötés utólag |

Mi lesz egy új, kötelező oszloppal a meglévő sorokban? Kell neki kezdőérték, különben az adatbázis talál ki egyet, vagy nem engedi:

```sql
ALTER TABLE courses
    ADD COLUMN level VARCHAR(20) NOT NULL DEFAULT 'kezdő';
```

Nézd meg, mi lett belőle. A `DESCRIBE` a tábla szerkezetét mutatja, a `SHOW CREATE TABLE` pedig azt az utasítást, amellyel most létre lehetne hozni:

```sql
DESCRIBE courses;
```

| Field | Type | Null | Key | Default | Extra |
|---|---|---|---|---|---|
| id | int(11) | NO | PRI | NULL | auto_increment |
| title | varchar(120) | NO |  | NULL |  |
| instructor_id | int(11) | NO | MUL | NULL |  |
| starts_at | datetime | NO |  | NULL |  |
| max_people | int(11) | NO |  | 8 |  |
| price | int(11) | NO |  | NULL |  |
| is_visible | tinyint(1) | NO |  | 1 |  |
| level | varchar(20) | NO |  | kezdő |  |

> **Jó tudni: ne kézzel, hanem szkripttel.** Ha a saját gépeden átnevezel egy oszlopot, azt a kollégád gépén és az éles szerveren is meg kell tenni. Ezért a módosításokat sorszámozott SQL-fájlokba írják (`001-create.sql`, `002-add-phone.sql`), és ezeket Gitben tárolják. Ez a **migráció** (migration). Az Entity Framework ugyanezt csinálja automatikusan.

## 8.7. Törlés: `DROP` és `TRUNCATE`

| Utasítás | Mi vész el? |
|---|---|
| `DELETE FROM courses;` | az összes sor; a tábla marad |
| `TRUNCATE TABLE courses;` | az összes sor, gyorsan; a sorszámozás újraindul |
| `DROP TABLE courses;` | a sorok és a tábla is |
| `DROP DATABASE pastry_school;` | minden |

Egyik sem kérdez vissza. A Lomtár itt nem segít, csak a mentés (17. fejezet).

```sql
DROP DATABASE pastry_school;
```

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Automatikus sorszám | `INT AUTO_INCREMENT PRIMARY KEY` | `INT IDENTITY(1,1) PRIMARY KEY` | `INTEGER PRIMARY KEY` |
| Szöveg | `VARCHAR(60)` | `NVARCHAR(60)` | `TEXT` |
| Hosszú szöveg | `TEXT` | `NVARCHAR(MAX)` | `TEXT` |
| Igaz–hamis | `BOOLEAN` | `BIT` | `INTEGER`, 0 vagy 1 |
| Időpont | `DATETIME` | `DATETIME2` | `TEXT`, `'2026-12-24 18:00:00'` |
| Pontos tizedes | `DECIMAL(10, 2)` | `DECIMAL(10, 2)` | nincs; egész fillérben, vagy közelítő `REAL` |
| Oszlop módosítása | `MODIFY COLUMN` | `ALTER COLUMN` | nem lehet, új tábla kell |
| Oszlop átnevezése | `RENAME COLUMN a TO b` | `EXEC sp_rename 't.a', 'b', 'COLUMN'` | `RENAME COLUMN a TO b` |
| Tábla szerkezete | `DESCRIBE t` | `EXEC sp_help 't'` | `PRAGMA table_info(t)` |

Két dolog, amely az SQLite-ot különccé teszi:

- **Az idegen kulcs alapból ki van kapcsolva.** Kapcsolatonként be kell kapcsolni: `PRAGMA foreign_keys = ON;`. A C#-os csomag (`Microsoft.Data.Sqlite`) ezt megteszi helyetted, más programok nem mindig.
- **A típust nem veszi szigorúan.** Egy `INTEGER` oszlopba beírhatod, hogy *sok*, és eltárolja. Ha ezt nem szeretnéd, a `CREATE TABLE … (…) STRICT;` alak már ellenőriz.

```sql
CREATE TABLE demo_loose (amount INTEGER);
INSERT INTO demo_loose VALUES ('sok');
```

```sql
CREATE TABLE demo_strict (amount INTEGER) STRICT;
INSERT INTO demo_strict VALUES ('sok');
```

```text
Error: cannot store TEXT value in INTEGER column demo_strict.amount
```

A MySQL-hez hozzászokva az SQL Serverben az lep meg, hogy a `UNIQUE` oszlopban csak **egyetlen** `NULL` lehet. A mintaadatbázis SQL Serveres változata ezért szűrt indexet használ: `CREATE UNIQUE INDEX … WHERE email IS NOT NULL`.

## Összefoglalás

- Oszlop = név + típus + megkötések. A `NOT NULL` legyen az alap, a `NULL` a kivétel.
- Mesterséges `id` az elsődleges kulcs, a valódi azonosító `UNIQUE`.
- Az idegen kulcsot mindig írd ki; nélküle a kapcsolat csak szándék.
- Törlésnél döntsd el előre: tiltás, kaszkád, elengedés vagy logikai törlés.

Ismétléshez: [MySQL: CREATE TABLE](https://dev.mysql.com/doc/refman/8.4/en/create-table.html), [adattípusok](https://dev.mysql.com/doc/refman/8.4/en/data-types.html), [T-SQL: CREATE TABLE](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql).

## Mi történik?

1. A `courses` táblát az `instructors` előtt próbálod létrehozni.
2. Egy `VARCHAR(20)` oszlopba 30 betűs szöveget írsz. És ha a szerver laza beállítással fut (9.6.)?
3. Törlöd az utolsó, 5-ös `id`-jű sort, és beszúrsz egy újat. Mennyi lesz az `id`-je?
4. Kétszer futtatod le ugyanazt a `CREATE TABLE`-t. Mit segít az `IF NOT EXISTS`?

## Gyakorló feladatok

Mindhez külön adatbázist hozz létre, és a szkript elején töröld, hogy újrafuttatható legyen.

1. **Vendégkönyv.** Egy tábla: név, üzenet, időpont (alapértéke a mostani: `DEFAULT CURRENT_TIMESTAMP`), látható-e. Az üzenet ne lehessen üres: `CHECK (CHAR_LENGTH(message) > 0)`.
2. **Hűtőnapló.** Hűtők (név, hely, legkisebb és legnagyobb megengedett hőfok) és mérések (melyik hűtő, mikor, hány fok). Ne lehessen a legkisebb nagyobb a legnagyobbnál. Ugyanahhoz a hűtőhöz ugyanabban az időpontban csak egy mérés lehessen: `UNIQUE (fridge_id, measured_at)`.
3. **Beosztás.** Műszakok: melyik dolgozó, mettől, meddig. Az idegen kulcs és a „vége későbbi, mint az eleje” ellenőrzés is legyen benne. Gondold végig: megakadályozza ez, hogy valakit egyszerre két műszakba osszanak be?
4. **Javítsd ki!** Mi a baj ezzel a táblával? Legalább öt dolgot keress.

    ```sql
    CREATE TABLE Dolgozók (
        nev VARCHAR(255),
        telefon INT,
        fizetes DOUBLE,
        szuletett VARCHAR(20),
        kor INT,
        beosztas1 VARCHAR(255),
        beosztas2 VARCHAR(255)
    );
    ```
5. Írd át a 2. feladat szkriptjét SQL Serverre vagy SQLite-ra, és futtasd le.

---

# 9. Adatok módosítása

| | |
|---|---|
| **Témakör** | `INSERT`, több sor egyszerre, `INSERT … SELECT`, CSV-import, `UPDATE`, `DELETE`, módosítás másik tábla alapján, „ha van, frissítsd”, szigorú mód |
| **Előfeltétel** | 5. és 8. fejezet |
| **Becsült idő** | 4–5 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

A `SELECT` ártalmatlan. Az `UPDATE` és a `DELETE` nem: nincs visszavonás gomb, és egy elfelejtett `WHERE` az egész táblát átírja. Ez a fejezet ezért nemcsak az utasításokról szól, hanem arról is, hogyan szokás őket biztonságosan használni.

Kísérletezz bátran: ha valamit elrontasz, futtasd le újra a `pastry-shop-mysql.sql` szkriptet, és minden a régi.

## 9.1. Új sor: `INSERT`

```sql
INSERT INTO customers (name, email, city, registered_on)
VALUES ('Szalai Fruzsina', 'fruzsina.szalai@example.com', 'Vác', '2026-12-21');
```

*1 sor érintett.*

- Előbb az oszlopok, aztán ugyanabban a sorrendben az értékek.
- Az `id` kimaradt: azt az adatbázis adja.
- A `phone` is kimaradt: `NULL` lett, mert az oszlop ezt megengedi.

Mi lett az új sor azonosítója? Erre a rendelés felvételekor lesz szükség, hiszen a tételeknek tudniuk kell, melyik rendeléshez tartoznak:

```sql
INSERT INTO customers (name, city, registered_on)
VALUES ('Bodnár Ákos', 'Budapest', '2026-12-21');

SELECT LAST_INSERT_ID() AS new_id;
```

| new_id |
|---:|
| 22 |

> **Vigyázz: ne a `MAX(id)`-t kérdezd!** Lehet, hogy a te beszúrásod és a kérdésed között valaki más is felvett egy vevőt, és az ő számát kapod meg. A `LAST_INSERT_ID()` mindig a **saját kapcsolatod** utolsó beszúrására vonatkozik.

Több sort egyetlen utasítással is felvehetsz. Ez sokkal gyorsabb, mint ugyanannyi külön `INSERT`:

```sql
INSERT INTO allergens (name) VALUES
    ('hal'),
    ('mustár'),
    ('szezámmag');
```

*3 sor érintett.*

Lekérdezés eredményét is beszúrhatod. Decemberi akció: a péksüteményekből dobozos változat készül, tíz darabos kiszerelésben, tíz százalék kedvezménnyel:

```sql
INSERT INTO products (name, category_id, price, weight_g, introduced_on)
SELECT CONCAT(name, ' (10 db)'), category_id, price * 9, weight_g * 10, '2026-12-22'
FROM products
WHERE category_id = 3;
```

*4 sor érintett.*

> **Vigyázz: oszlopnevek nélkül is lehet, de ne tedd.** Az `INSERT INTO allergens VALUES (10, 'hal')` működik, amíg valaki új oszlopot nem tesz a táblába, vagy meg nem változtatja a sorrendet. Az oszloplista néhány másodperc gépelés, és évekig véd.

## 9.2. Módosítás: `UPDATE`

Drágul a fagylalt húsz forinttal. **Előbb nézd meg, mit fogsz módosítani:**

```sql
SELECT id, name, price, price + 20 AS new_price
FROM products
WHERE category_id = 4
ORDER BY id;
```

| id | name | price | new_price |
|---:|---|---:|---:|
| 20 | Vaníliafagylalt | 450 | 470 |
| 21 | Csokoládéfagylalt | 450 | 470 |
| 22 | Málnafagylalt | 480 | 500 |
| 23 | Sütőtökfagylalt | 480 | 500 |

Négy sor, pont azok, amelyekre gondoltál. Most jöhet ugyanaz a `WHERE`-rel:

```sql
UPDATE products
SET price = price + 20
WHERE category_id = 4;
```

*4 sor érintett.*

Négy sor érintett. Ha a szám más, mint amit vártál, valami félrement.

Több oszlop is módosítható egyszerre: `SET price = 520, is_available = FALSE`.

### A hiányzó `WHERE`

Az `UPDATE products SET price = 520;` minden termék árát 520 forintra állítja, és utána már senki nem tudja, mennyi volt. Nincs az a gyakorlott fejlesztő, akivel ilyesmi ne történt volna meg legalább egyszer. Így védekezz:

1. **Írd meg előbb `SELECT`-ként**, nézd meg az eredményt, és csak aztán cseréld ki az első sort `UPDATE`-re vagy `DELETE`-re.
2. **Kezdd a `WHERE`-rel** a gépelést.
3. **Kapcsold be a biztonsági övet:** `SET SQL_SAFE_UPDATES = 1;`. Ezután a MySQL visszautasítja azt az `UPDATE`-et és `DELETE`-et, amelynek a `WHERE`-jében nincs kulcs:

    ```sql
    SET SQL_SAFE_UPDATES = 1;
    UPDATE products SET price = 520;
    ```

    ```text
    ERROR 1175: You are using safe update mode and you tried to update a table without a WHERE that uses a KEY column
    ```

    Az öv kapcsolatonként él, és a kulcs nélküli, de szándékos módosítást is megállítja. A fejezet további példáihoz kapcsold ki: `SET SQL_SAFE_UPDATES = 0;`.

4. **Olvasd el a figyelmeztetést.** A DBCode szól, ha `WHERE` nélkül futtatnál `UPDATE`-et, de az *Execute Anyway* gomb van kijelölve: egy reflexből megnyomott `Enter`, és lefutott.

    ![A DBCode figyelmeztetése](img/dbcode-missing-where.png)

5. **Tranzakcióban dolgozz**, és csak akkor véglegesítsd, ha jó. Erről a 14. fejezet szól.

> **Háttér: egy fáradt este a GitLabnál**
>
> A GitLab egyik mérnöke 2017. január 31-én este egy akadozó adatbázis-másolatot próbált helyrehozni. Azt hitte, a tartalék szerveren törli az adatkönyvtárat, valójában az élesen tette. Egy-két másodperc alatt észrevette és leállította, de addigra nagyjából 300 GB eltűnt. A napi mentések helye üres volt: hónapok óta hibával álltak le, a hibaüzenetek pedig sosem érkeztek meg. Végül egy hat órával korábbi, kézzel készített pillanatkép mentette meg őket. A cég nem hallgatta el: a helyreállítást élőben közvetítette, és [részletes elemzést](https://about.gitlab.com/blog/postmortem-of-database-outage-of-january-31/) tett közzé.

### Módosítás másik tábla alapján

Aki legalább nyolcszor rendelt, legyen törzsvevő. Hogy ki az, azt a rendelések mondják meg. Ehhez kell egy új oszlop, aztán egy `UPDATE` allekérdezéssel:

```sql
ALTER TABLE customers ADD COLUMN is_regular BOOLEAN NOT NULL DEFAULT FALSE;

UPDATE customers
SET is_regular = TRUE
WHERE id IN (
    SELECT customer_id
    FROM orders
    WHERE customer_id IS NOT NULL
    GROUP BY customer_id
    HAVING COUNT(*) >= 8
);
```

*2 sor érintett.*

Ha maga az új **érték** jön a másik táblából, a MySQL `JOIN`-t is enged az `UPDATE`-ben. Beszállítói áremelés: minden dióval készülő termék ára nőjön száz forinttal.

```sql
UPDATE products p
JOIN recipe_items r ON r.product_id = p.id
JOIN ingredients i ON i.id = r.ingredient_id
SET p.price = p.price + 100
WHERE i.name = 'dió';
```

*4 sor érintett.*

## 9.3. Törlés: `DELETE`

```sql
DELETE FROM orders
WHERE status = 'lemondott';
```

*3 sor érintett.*

Három rendelés törlődött. A tételeik is, mert az `order_items` kaszkádol (8. fejezet); erről a válasz nem beszél.

Ha a sorra hivatkoznak, és nincs kaszkád, az adatbázis nem engedi:

```sql
DELETE FROM products
WHERE id = 5;
```

```text
ERROR 1451: Cannot delete or update a parent row: a foreign key constraint fails (`pastry_shop`.`order_items`, CONSTRAINT `fk_order_items_products` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`))
```

Olyat törölni, ami nincs, nem hiba: *0 sor érintett*. A programodban ezért nézd meg az érintett sorok számát, ha tudnod kell, történt-e valami.

## 9.4. Ha van, frissítsd; ha nincs, szúrd be

Beérkezett öt kiló liszt és két kiló kókuszreszelék. Lisztünk van, kókusz még nem volt. Az egyiknél `UPDATE` kell, a másiknál `INSERT`. Ezt a műveletet *upsert*-nek hívják:

```sql
INSERT INTO ingredients (name, unit, stock, unit_cost)
VALUES ('liszt', 'kg', 5, 320),
       ('kókuszreszelék', 'kg', 2, 3400)
ON DUPLICATE KEY UPDATE stock = stock + VALUES(stock);
```

*3 sor érintett.*

```sql
SELECT name, stock
FROM ingredients
WHERE name IN ('liszt', 'kókuszreszelék')
ORDER BY name;
```

| name | stock |
|---|---:|
| kókuszreszelék | 2.00 |
| liszt | 47.50 |

Az adatbázis onnan tudja, hogy a liszt már létezik, hogy a `name` oszlop `UNIQUE`. Egyedi kulcs nélkül ez nem működik, egyszerűen két liszt lenne. A `VALUES(stock)` a beszúrni kívánt érték. A MySQL 8 már elavultnak jelzi, de elfogadja; a MariaDB-ben ez a szokásos alak.

> **Jó tudni.** A visszajelzés itt becsapós: a MySQL egy beszúrást 1, egy frissítést 2 érintett sornak számol, ezért látsz 3-at.

## 9.5. Adatok fájlból

A valóságban ritkán gépelsz adatot. Kapsz egy CSV-t, és az a dolgod, hogy bekerüljön.

**Ablakból** a MariaDB-vel együtt települő HeidiSQL a legegyszerűbb: *Tools*, *Import CSV file*. Állítsd be a mezőelválasztót (magyar Excelből mentve `;`), a karakterkódolást, és azt, hogy az első sor fejléc. (A DBCode *Import Data* parancsa ugyanezt tudja, de az fizetős.)

**SQL-lel** a `LOAD DATA` a leggyorsabb. Hozd létre a `C:\import` mappát, és másold bele a [`new-customers.csv`](data/new-customers.csv) fájlt:

```text
name;email;city;registered_on
Barta Zsófia;zsofia.barta@example.com;Vác;2026-12-22
Deák Márton;;Budapest;2026-12-22
```

```sql
LOAD DATA LOCAL INFILE 'C:/import/new-customers.csv'
INTO TABLE customers
CHARACTER SET utf8mb4
FIELDS TERMINATED BY ';'
LINES TERMINATED BY '\r\n'
IGNORE 1 LINES
(name, @email, city, registered_on)
SET email = NULLIF(@email, '');
```

A `@email` egy változó: előbb oda kerül a mező, és az üres szövegből `NULL` lesz. Enélkül Deák Márton e-mail-címe üres szöveg lenne, és mivel az oszlop `UNIQUE`, a következő cím nélküli vevő már be sem férne. Az elérési útban `/` legyen, ne `\`.

A `LOCAL` azt jelenti, hogy a fájlt a kliens olvassa be, és ezt nem minden kliens engedi. Ha hibát kapsz, hagyd el ezt az egy szót: ilyenkor a szerver olvassa a fájlt, hiszen most ugyanazon a gépen fut. A szerver viszont a saját Windows-fiókjával dolgozik, a Dokumentumok mappádba nem biztos, hogy belát. Ezért van a fájl a `C:\import` mappában.

**A biztos módszer** nagyobb vagy bizonytalan adatnál: importálj egy ideiglenes, csupa szöveges táblába, nézd meg, mi jött, és onnan `INSERT … SELECT`-tel tedd a helyére, közben javítva, ami kell. A hibás sorokat így ki tudod listázni, nem az import közepén derül ki, hogy a 4 312. sorban a dátum helyén *nem tudom* áll.

## 9.6. A csendes csonkítás

Mi történik, ha rossz adatot írsz be?

```sql
INSERT INTO ingredients (name, unit, stock, unit_cost)
VALUES ('mandulaliszt', 'csomag', 1, 5200);
```

```text
ERROR 1406: Data too long for column 'unit' at row 1
```

A `unit` oszlopba öt betű fér, a *csomag* hat. A szerver hibát ad, és semmit nem ír be. Ez a **szigorú mód** (strict mode), és ma ez az alapbeállítás. Nem volt mindig így, és régi szervereken, sőt a XAMPP-ban ma sem az. Próbáljuk ki, milyen a laza:

```sql
SET SESSION sql_mode = '';
INSERT INTO ingredients (name, unit, stock, unit_cost)
VALUES ('mandulaliszt', 'csomag', 'három', 5200);
```

*1 sor érintett.*

```text
Warning 1265: Data truncated for column 'unit' at row 1
```

```text
Warning 1366: Incorrect decimal value: 'három' for column `pastry_shop`.`ingredients`.`stock` at row 1
```

*Egy sor érintett*, látszólag minden rendben. A két figyelmeztetést könnyű nem észrevenni. Nézzük meg, mi került be:

```sql
SELECT name, unit, stock
FROM ingredients
WHERE name = 'mandulaliszt';
```

| name | unit | stock |
|---|---|---:|
| mandulaliszt | csoma | 0.00 |

Öt betűre vágott mértékegység, nulla készlet. Az adat hibás, és erről senki nem tud. A kapcsolatodban állítsd vissza a szigorú módot, a csoportosítási szabállyal együtt (4. fejezet). A `TRADITIONAL` a legszigorúbb csomag: a nullával osztott érték és a lehetetlen dátum (`2026-00-10`) beírása is hiba:

```sql
SET SESSION sql_mode = 'TRADITIONAL,ONLY_FULL_GROUP_BY';
```

Egy idegen szerveren az első dolgod legyen megnézni: `SELECT @@sql_mode;`. Véglegesen a szerver `my.ini` fájljában állítható be (a telepítési mappa `data` almappájában van): a `[mysqld]` sor alá írd be ugyanezt, `sql_mode=` kezdettel, aztán indítsd újra a szolgáltatást. (A fájl a `Program Files` alatt van, ezért a szerkesztőt rendszergazdaként kell indítani, különben a mentés nem sikerül.) **Fejlesztéshez mindig ezt ajánlom.** Egy hibaüzenet két perc, egy fél évig gyűlő hibás adat hetek munkája.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Az új azonosító | `LAST_INSERT_ID()` | `SCOPE_IDENTITY()` vagy `OUTPUT inserted.id` | `last_insert_rowid()` vagy `RETURNING id` |
| Upsert | `ON DUPLICATE KEY UPDATE` | `MERGE`, vagy `UPDATE`, és ha 0 sor, `INSERT` | `ON CONFLICT (name) DO UPDATE SET …` |
| `UPDATE` másik táblával | `UPDATE a JOIN b … SET` | `UPDATE a SET … FROM a JOIN b …` | `UPDATE a SET … FROM b WHERE …` |
| CSV | `LOAD DATA` | `BULK INSERT` | a parancssori program `.import` parancsa |
| Túl hosszú szöveg | beállítástól függ | hiba | elfogadja |

```sql
INSERT INTO allergens (name)
OUTPUT inserted.id
VALUES (N'zeller');
```

| id |
|---:|
| 7 |

```sql
INSERT INTO ingredients (name, unit, stock, unit_cost)
VALUES ('liszt', 'kg', 5, 320)
ON CONFLICT (name) DO UPDATE SET stock = stock + excluded.stock
RETURNING name, stock;
```

| name | stock |
|---|---:|
| liszt | 47.5 |

## Összefoglalás

- `INSERT`-nél mindig írd ki az oszlopokat.
- `UPDATE` és `DELETE` előtt futtasd le ugyanazt `SELECT`-ként.
- Nézd meg az érintett sorok számát. Az az egyetlen visszajelzésed.
- Kapcsold be a szigorú módot.

Ismétléshez: [INSERT](https://dev.mysql.com/doc/refman/8.4/en/insert.html), [UPDATE](https://dev.mysql.com/doc/refman/8.4/en/update.html), [DELETE](https://dev.mysql.com/doc/refman/8.4/en/delete.html), [SQL-módok](https://dev.mysql.com/doc/refman/8.4/en/sql-mode.html).

## Mi történik?

1. `UPDATE products SET price = price * 1.1 WHERE id = 5;` Az ár 750. Mi kerül az `INT` oszlopba?
2. `UPDATE products SET price = 1290 WHERE name = 'Sajttorta' OR name = 'Citromtorta';` lefut kétszer egymás után. Mi változik másodszorra?
3. `INSERT INTO product_allergens VALUES (5, 1);`, pedig ez a sor már létezik.
4. `UPDATE order_items SET quantity = 0 WHERE order_id = 1;`
5. `DELETE FROM employees WHERE id = 5;` Két okból sem sikerülhet. Mi a kettő?

## Gyakorló feladatok

Minden feladat előtt állítsd vissza az adatbázist, és minden módosítás után ellenőrizd `SELECT`-tel.

**Bemelegítés**

1. Vedd fel magadat vevőként, a mai dátummal (`CURDATE()`).
2. A *Házi limonádé* mostantól kapható, és 850 forintba kerül.
3. Vegyél fel egy új kategóriát (*szendvics*), és bele két terméket egyetlen `INSERT`-tel.

**Alapfeladatok**

4. A 2023-ban vagy később felvett dolgozók fizetése nőjön öt százalékkal, ezer forintra kerekítve. Hány sor érintett? *(Ellenőrzés: 3)*
5. A `kész` állapotú rendelések legyenek `átvett`ek. *(3 sor)*
6. Töröld az ajándéktárgy kategóriát. Miért sikerül, amikor a tortát nem lehet?
7. Vegyél fel egy teljes rendelést: mai időpont, a 3-as vevő, a 6-os dolgozó, benne két krémes és egy eszpresszó, a **mostani áron**. Az árat ne kézzel írd be, hanem `INSERT … SELECT`-tel olvasd ki.

**Kihívás**

8. Vond le a készletből egy Dobostorta alapanyagait a receptje szerint. Nézd meg utána a vajat: miért nem pontosan 0,025 kg-mal lett kevesebb?
9. Töröld azokat a vevőket, akik soha nem rendeltek. *(5 sor)*
10. Az áremelés előtt mentsd el az összes mostani árat egy `price_history` táblába (termék, ár, dátum), és csak utána emelj. A táblát is te tervezd meg.

---

# 10. Tervezés: a valóságtól a táblákig

| | |
|---|---|
| **Témakör** | egyed, tulajdonság, kapcsolat, ER-diagram, kapcsolattípusok, kötelező és elhagyható kapcsolat, többértékű tulajdonság, önhivatkozás, gyenge egyed, többágú kapcsolat, ER-modellből táblák |
| **Előfeltétel** | 5. és 8. fejezet |
| **Becsült idő** | 6–8 tanóra |

Egy rosszul megírt lekérdezést öt perc javítani. Egy rosszul megtervezett adatbázist, amelyre már ráépült egy program és benne van két év adata, hetekig tart. Ezért rajzolunk, mielőtt gépelnénk.

A tervezéshez nem zsenialitás kell, hanem jó kérdések, a megfelelő sorrendben.

## 10.1. A feladat

A Habcsók beszállítást vállal. A tulajdonos így meséli el:

> „Esküvőkre, céges rendezvényekre viszünk süteményt. Egy ügyfélnek több rendezvénye is lehet az évek során. Minden rendezvénynek van helyszíne és időpontja, és egy felelőse a mieink közül. Az ügyfeleknek több telefonszámuk is van, az esküvőszervezőnek például három. Vannak kocsijaink, egy nagyobb rendezvényre több is megy. A kocsiknál fel kell írni, mikor voltak szervizben.”

## 10.2. Egyedek, tulajdonságok, kapcsolatok

Olvasd végig a szöveget háromszor.

**Először a főneveket keresd**, amelyekből több van, és amelyekről adatot tárolunk. Ezek az **egyedek** (entity), belőlük lesznek a táblák: *ügyfél, rendezvény, helyszín, dolgozó, kocsi, szerviz*.

**Másodszor az adatokat.** Ezek a **tulajdonságok** (attribute), belőlük lesznek az oszlopok: a rendezvény időpontja, a kocsi rendszáma, a helyszín címe.

**Harmadszor az igéket.** Ezek a **kapcsolatok** (relationship): az ügyfél *megrendel* egy rendezvényt, a dolgozó *felel* érte, a kocsi *odamegy*.

A legnehezebb kérdés szinte mindig ez: *önálló egyed, vagy csak egy tulajdonság?* A helyszín lehetne egy szöveges oszlop a rendezvénynél. Mikor legyen mégis külön tábla?

- Van saját adata? (cím, telefonszám, van-e hűtőjük)
- Többször is előfordul, és mindig ugyanannak kell lennie?
- Akarsz-e rá szűrni, választani belőle egy listából?

Ha bármelyikre igen a válasz, külön tábla. Ha csak egy odaírt megjegyzés, maradhat oszlop. Nem kell mindent táblává tenni: a vevő városa a mintaadatbázisban egyszerű szöveg, mert semmi mást nem akarunk tudni a városokról.

## 10.3. Hány tartozik hányhoz?

Minden kapcsolatnál **két** kérdést tegyél fel, egyet-egyet mindkét irányból:

1. *Egy ügyfélhez hány rendezvény tartozhat?* Több.
2. *Egy rendezvényhez hány ügyfél tartozhat?* Egy.

| Válaszok | A kapcsolat neve | Hogyan lesz belőle tábla? |
|---|---|---|
| több, egy | **egy a többhöz** (1:N) | idegen kulcs a **„több” oldalon** |
| több, több | **több a többhöz** (N:N) | külön **kapcsolótábla** |
| egy, egy | **egy az egyhez** (1:1) | többnyire ugyanaz a tábla; ha nem, közös kulcs |

A második kérdést hajlamosak vagyunk elfelejteni. „Egy rendezvényhez több kocsi megy.” Rendben, de egy kocsi hány rendezvényre megy? Az évek során sokra. Tehát több a többhöz.

Az ER-diagramon a vonal két végén látszik a válasz. Belülről kifelé olvasd: az egyik jel azt mutatja, legalább hány, a másik azt, legfeljebb hány.

| Mermaid | Jelentés |
|---|---|
| `\|\|` | pontosan egy |
| `o\|`, `\|o` | nulla vagy egy |
| `}o`, `o{` | nulla vagy több |
| `}\|`, `\|{` | egy vagy több |

```mermaid
erDiagram
    clients ||--o{ events : "megrendel"
    venues ||--o{ events : "helyet ad"
    employees |o--o{ events : "felel"
```

Az `events` oldalán mindhárom vonal „nulla vagy több”: lehet olyan helyszín, ahol még nem volt rendezvényünk. A `clients` oldalán „pontosan egy”: rendezvény nem lehet megrendelő nélkül. A felelős viszont lehet, hogy még nincs kijelölve (`|o`).

**A minimum dönti el a `NULL`-t.** Ha a kapcsolat kötelező, az idegen kulcs `NOT NULL`. Ha elhagyható, `NULL` is lehet.

## 10.4. Egy a többhöz

A leggyakoribb eset. Az idegen kulcs **mindig a „több” oldalra** kerül: a rendezvény tudja, ki rendelte, és nem az ügyfél tudja, milyen rendezvényei vannak. Miért nem fordítva? Mert az ügyfél sorában egyetlen cella van, és abba nem fér el akárhány rendezvény.

```sql
DROP DATABASE IF EXISTS pastry_catering;
CREATE DATABASE pastry_catering CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE pastry_catering;

CREATE TABLE clients (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(80) NOT NULL,
    email VARCHAR(100) NULL
);

CREATE TABLE venues (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(80) NOT NULL,
    address VARCHAR(120) NOT NULL,
    has_fridge BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE employees (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(60) NOT NULL
);

CREATE TABLE events (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(100) NOT NULL,
    client_id INT NOT NULL,
    venue_id INT NOT NULL,
    responsible_id INT NULL,
    starts_at DATETIME NOT NULL,
    guests INT NOT NULL CHECK (guests > 0),
    FOREIGN KEY (client_id) REFERENCES clients (id),
    FOREIGN KEY (venue_id) REFERENCES venues (id),
    FOREIGN KEY (responsible_id) REFERENCES employees (id)
);
```

Az idegen kulcs neve többnyire a hivatkozott tábla egyes számban és `_id`. Ha a szerep többet mond, legyen a szerep: `responsible_id` jobb, mint `employee_id`. Ha pedig két kapcsolat is van ugyanahhoz a táblához (ki vette fel, ki szállítja ki), akkor másképp nem is lehet.

## 10.5. Több telefonszám: a többértékű tulajdonság

„Az esküvőszervezőnek három telefonszáma van.” Három csábító, de rossz megoldás:

| Ötlet | Mi vele a baj? |
|---|---|
| `phone1`, `phone2`, `phone3` | kinek négy van? Aki egy számot keres, három oszlopban keresi |
| egy oszlop: `'0630…, 0620…'` | nem lehet rá rendesen keresni, módosítani, ellenőrizni |
| az ügyfél háromszor a táblában | három ügyfél lett belőle |

Ha valamiből több lehet, az **másik tábla**, egy a többhöz kapcsolattal:

```sql
CREATE TABLE client_phones (
    id INT AUTO_INCREMENT PRIMARY KEY,
    client_id INT NOT NULL,
    phone VARCHAR(20) NOT NULL,
    note VARCHAR(40) NULL,
    UNIQUE (client_id, phone),
    FOREIGN KEY (client_id) REFERENCES clients (id) ON DELETE CASCADE
);
```

A `note` oszlop ráadás: *munkahelyi*, *a mennyasszony anyja*. Három oszlopos megoldásnál ennek sem lett volna helye.

> **Jó tudni: a józan ész is számít.** Ha a megrendelő azt mondja: „egy szám kell, és kész”, akkor egy oszlop kell, és kész. Nem az a jó terv, amelyik minden elképzelhető helyzetre fel van készítve, hanem amelyik a valódi igényt kiszolgálja, és később bővíthető.

## 10.6. Ami csak valamivel együtt létezik: a gyenge egyed

A szervizbejegyzésnek a kocsi nélkül nincs értelme. A rendelés tételének a rendelés nélkül sincs. Az ilyen neve **gyenge egyed** (weak entity). A tankönyvi megoldás szerint a kulcsa a szülő kulcsából és egy sorszámból áll:

```sql
CREATE TABLE vans (
    id INT AUTO_INCREMENT PRIMARY KEY,
    plate VARCHAR(10) NOT NULL UNIQUE,
    is_refrigerated BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE van_services (
    van_id INT NOT NULL,
    service_no INT NOT NULL,
    serviced_on DATE NOT NULL,
    cost INT NOT NULL,
    PRIMARY KEY (van_id, service_no),
    FOREIGN KEY (van_id) REFERENCES vans (id) ON DELETE CASCADE
);
```

A `service_no` kocsinként újrakezdődik, ezért az `AUTO_INCREMENT` itt nem segít: a következő számot a programnak kell kiszámolnia. A gyakorlatban a gyenge egyed is sokszor kap saját, sorszám `id`-t. Kényelmesebb rá hivatkozni egy programból (`/services/42`), és az Entity Framework is jobban szereti. Ami a gyengeségéből megmarad: a szülőre mutató idegen kulcs `NOT NULL`, és kaszkádol.

## 10.7. Egy az egyhez

Ha két dolog mindig párban van, az többnyire **egy tábla**. Külön csak akkor érdemes tenni, ha van rá okod:

- a második fele ritkán van kitöltve (csak a hűtős kocsiknak van hőmérsékleti adatlapjuk),
- más jogosultság kell hozzá (a fizetések ne a nevek mellett legyenek),
- nagyon nagy, és ritkán kell (fénykép, önéletrajz).

A megvalósítása: a második tábla elsődleges kulcsa **egyben** idegen kulcs is.

```sql
CREATE TABLE van_cooling_data (
    van_id INT PRIMARY KEY,
    min_temperature DECIMAL(4, 1) NOT NULL,
    max_temperature DECIMAL(4, 1) NOT NULL,
    FOREIGN KEY (van_id) REFERENCES vans (id) ON DELETE CASCADE
);
```

Mivel a `van_id` elsődleges kulcs, egy kocsihoz legfeljebb egy adatlap tartozhat. Ha sima idegen kulcs lenne, egy a többhöz kapcsolatot kaptunk volna.

## 10.8. Önmagára mutató kapcsolat

A 6. fejezetben láttad: a dolgozó főnöke is dolgozó. Ugyanígy a kategória alkategóriái, a hozzászólás válaszai. Egy oszlop kell hozzá, a `manager_id`, amely ugyanannak a táblának az `id`-jére mutat. Szinte mindig `NULL` is lehet, mert valahol véget ér a sor:

```mermaid
flowchart BT
    B["2 | Berta Gergő | manager_id: 1"] --> H["1 | Halmos Judit | manager_id: NULL"]
    V["5 | Vass Lilla | manager_id: 1"] --> H
    K["3 | Kelemen Nóra | manager_id: 2"] --> B
    P["4 | Pintér Dávid | manager_id: 2"] --> B
```

Az ER-diagramon a vonal ilyenkor ugyanahhoz a dobozhoz tér vissza: `employees |o--o{ employees : "főnöke"`.

## 10.9. Amikor három dolog tartozik össze

A rendezvényeken a munkatársaknak feladatuk van: *Vass Lilla a Tóth-esküvőn tálal, a céges vacsorán számláz*. Kell hozzá a dolgozó, a rendezvény és a feladat. Egyetlen kapcsolat, három résztvevővel: ez a **többágú** (n-ary) kapcsolat. Nem lehet három páros kapcsolatra szétbontani, mert elveszne belőle, hogy *ki, hol, mit*. Olyan kapcsolótábla lesz belőle, amelyben három idegen kulcs van:

```mermaid
erDiagram
    employees ||--o{ assignments : ""
    events ||--o{ assignments : ""
    tasks ||--o{ assignments : ""
    assignments {
        int employee_id PK, FK
        int event_id PK, FK
        int task_id PK, FK
    }
```

A kapcsolótábla annyira fontos, hogy külön fejezetet kapott: a következő teljesen róla szól.

## 10.10. A kész terv

```mermaid
erDiagram
    clients ||--o{ events : ""
    clients ||--o{ client_phones : ""
    venues ||--o{ events : ""
    employees |o--o{ events : "felelős"
    events ||--o{ event_vans : ""
    vans ||--o{ event_vans : ""
    vans ||--o{ van_services : ""
    vans ||--o| van_cooling_data : ""
    events ||--o{ assignments : ""
    employees ||--o{ assignments : ""
    tasks ||--o{ assignments : ""
```

Mielőtt megírod az SQL-t, **próbáld ki a tervet kérdésekkel**. Mondd ki, mit fognak kérdezni tőle, és nézd meg, végig tudsz-e menni a vonalakon:

- *Melyik kocsik mennek szombaton?* `events` → `event_vans` → `vans`. Megvan.
- *Ki dolgozik két rendezvényen ugyanaznap?* `assignments` → `events`. Megvan.
- *Mennyit fizetett az ügyfél?* Nincs meg. A tulajdonos nem is említette. **Kérdezz rá.**

Az utolsó a legfontosabb: a jó tervező nem kitalálja, ami hiányzik, hanem megkérdezi.

Az `event_vans`, a `tasks` és az `assignments` tábla SQL-je még hiányzik. A következő fejezet után te írod meg.

> **Háttér: a varjúláb**
>
> Az egyed-kapcsolat modellt Peter Chen írta le 1976-ban. Az ő rajzain téglalap az egyed, rombusz a kapcsolat, ellipszis a tulajdonság; a tankönyvekben és a vizsgafeladatokban ma is találkozol vele. A gyakorlatban inkább a *varjúláb* (crow's foot) jelölés terjedt el: a „több” oldalon szétágazó vonal egy madár lábára hasonlít. Kisebb helyen elfér, az oszlopokat is mutatja, és alig több, mint a kész táblák képe. Ezt használja a Mermaid, a MySQL Workbench és a legtöbb mai eszköz is.

## 10.11. Tervezés Mermaidben

A jegyzet összes ábrája **Mermaid**: egyszerű szöveg, amelyből rajz lesz. Ott van a Markdown-fájlban, Gitben követhető, és nem kell egérrel tologatni benne semmit. A GitHub és a VS Code Markdown-előnézete is megjeleníti.

````text
```mermaid
erDiagram
    clients ||--o{ events : "megrendel"
    clients {
        int id PK
        varchar name
    }
    events {
        int id PK
        int client_id FK
        datetime starts_at
    }
```
````

- Egy sor egy kapcsolat: *bal tábla, vonal, jobb tábla, kettőspont, felirat*. A felirat kötelező; ha nem kell, `""`.
- A kapcsos zárójelben: *típus, név*, aztán `PK`, `FK` vagy `UK` (egyedi). Kettő is lehet, vesszővel: `PK, FK`.
- A típusban nem lehet vessző: `decimal(8,2)` helyett `decimal`.

Ha színes, beadandóba vagy dokumentációba illő kép kell, két ingyenes eszköz is van rá. Mindkettő a `CREATE TABLE` szkriptből építi fel az ábrát, és PNG-be menti:

- **ERD Editor** (VS Code extension, a kiadója *dineug*): hozz létre egy üres `pastry-shop.erd.json` fájlt, és nyisd meg az *Open ERD Editor* ikonnal. A vásznon jobb gomb: *Import*, *Schema SQL*, utána *Auto Layout*. A kijelölt táblák színe a *Color*, a kép az *Export*, *Image* menüpontban van. A `.erd.json` a projekttel együtt verziókezelhető.
- **[drawDB](https://www.drawdb.app/)**: ugyanez a böngészőben, regisztráció nélkül.

![A cukrászda ábrája az ERD Editorból: termékek narancs, rendelések kék, személyek zöld, receptek lila](img/pastry-shop-erd.png)

Így olvasd a jeleket: a varjúláb karikával *nulla vagy több*, a vonás karikával *nulla vagy egy*, a két vonás *pontosan egy*. A folytonos vonalnál az idegen kulcs része az elsődleges kulcsnak (a kapcsolótábláknál), a szaggatottnál nem. A `D:C` felirat az `ON DELETE CASCADE` jele. Az `employees` sarkán az ív a táblába tér vissza: ez a 10.8. rész önhivatkozása, egy dolgozónak legfeljebb egy főnöke van, egy főnöknek több beosztottja is lehet. Más eszközök ugyanezt szögletes hurokkal rajzolják.

Az ábrából visszaexportált SQL-ből a `CHECK` feltételek kimaradhatnak, ezért az eredeti szkript marad a mérvadó.

Kész adatbázisról a DBCode is rajzol diagramot (1. fejezet). Tervezni viszont papíron, táblán vagy Mermaidben érdemes, még az első `CREATE TABLE` előtt.

## Összefoglalás

1. Főnevek → táblák, adatok → oszlopok, igék → kapcsolatok.
2. Minden kapcsolatnál kérdezz **mindkét irányból**.
3. 1:N: idegen kulcs a „több” oldalon. N:N: kapcsolótábla. 1:1: egy tábla, vagy közös kulcs.
4. Ha valamiből több lehet, az másik tábla.
5. Próbáld ki a tervet a várható kérdésekkel, és ami hiányzik, arra kérdezz rá.

## Gondold végig!

1. Egy tanuló és egy tanulói szekrény: hány az egyhez? Mi történik, ha a szekrényt jövőre más kapja, és tudni akarod, kié volt tavaly?
2. Miért nem elég, ha a `responsible_id` mellé odaírod a felelős nevét is?
3. A „születési dátum” és az „életkor” közül melyiket tárolod, és miért?
4. Mi a baj azzal, ha minden táblának ugyanaz a tanár tartja karban a nevét szövegként, `created_by VARCHAR(50)` oszlopban? Mikor mégis ez a jó?

## Tervezési feladatok

Mindegyikhez: egyedek, a kapcsolatok típusa mindkét irányú indoklással, Mermaid-diagram, `CREATE TABLE` szkript, és **három kérdés, amelyet a megrendelőnek tennél fel**.

1. **Kutyakozmetika.** Gazdák, kutyák, időpontok, szolgáltatások (nyírás, fürdetés), árak. Egy időponton több szolgáltatás is kérhető.
2. **Lakógyűlés.** Lakások, tulajdonosok (egy lakásnak több is lehet, tulajdoni hányaddal), gyűlések, napirendi pontok, szavazatok.
3. **Podcast.** Műsorok, epizódok, vendégek, témacímkék, hallgatói értékelések. Egy vendég több epizódban is szerepelhet.
4. **Labdarúgó-bajnokság.** Csapatok, játékosok, mérkőzések, gólok. A mérkőzésnek hazai és vendégcsapata van: hogyan lesz ebből két idegen kulcs ugyanarra a táblára? És ha egy játékos szezon közben csapatot vált?
5. **Saját ötlet.** Olyasmi, amit te használnál.

---

# 11. Több a többhöz: a kapcsolótábla

| | |
|---|---|
| **Témakör** | a több-több kapcsolat, tiszta és saját adatot hordozó kapcsolótábla, összetett kulcs vagy saját `id`, lekérdezések mindkét irányból, „mindegyik”, „egyik sem”, módosítás, ugyanez Entity Framework Core-ban |
| **Előfeltétel** | 7–8. és 10. fejezet |
| **Becsült idő** | 5–6 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

Tanulók és szakkörök. Színészek és filmek. Receptek és hozzávalók. Rendelések és termékek. Felhasználók és jogosultságok. Alig van olyan valódi adatbázis, amelyben ne lenne több-több kapcsolat, és alig van olyan kezdő, aki elsőre jól oldja meg. Ezért kapott saját fejezetet.

## 11.1. A probléma

A cukrászdában ki kell írni, melyik süteményben milyen allergén van.

- Egy termékben **több** allergén lehet: a Dobostortában glutén, tojás és tej.
- Egy allergén **több** termékben is ott lehet: a tej majdnem mindegyikben.

Mindkét irányból „több” a válasz. Hová tegyük az idegen kulcsot?

### Első ötlet: idegen kulcs a terméknél

| id | name | allergen_id |
|---:|---|---:|
| 1 | Dobostorta | 1 |

Egy cellába egy szám fér. Hol a tojás és a tej?

### Második ötlet: több oszlop

| id | name | allergen1 | allergen2 | allergen3 |
|---:|---|---:|---:|---:|
| 1 | Dobostorta | 1 | 2 | 3 |
| 4 | Somlói galuska | 1 | 2 | 3 |

A Somlói galuskában négy van. Hová kerül a dióféle? És hogyan kérdezed meg, miben van tej?

`WHERE allergen1 = 3 OR allergen2 = 3 OR allergen3 = 3`

Minden új oszlopnál minden lekérdezést át kell írni.

### Harmadik ötlet: vesszővel egy mezőben

| id | name | allergens |
|---:|---|---|
| 1 | Dobostorta | 1,2,3 |
| 7 | Zserbó | 1,2,3,4 |
| 99 | Csodatorta | 11,12 |

Ez a legnépszerűbb rossz megoldás, mert eleinte működni látszik. Aztán valaki megkeresi az 1-es allergént tartalmazókat így: `LIKE '%1%'`, és megkapja a Csodatortát is, mert a 11-ben és a 12-ben is van egyes. Az idegen kulcs nem ellenőrizhet semmit: a 47-es allergén is beleírható, pedig nincs ilyen. Index nem segít rajta, egy elem kivétele szövegszerkesztés. Aki tortát eszik mogyoróallergiásan, annak ez nem elméleti kérdés.

### Negyedik ötlet: ismétlődő sorok

| id | name | price | allergen_id |
|---:|---|---:|---:|
| 1 | Dobostorta | 1190 | 1 |
| 1 | Dobostorta | 1190 | 2 |
| 1 | Dobostorta | 1190 | 3 |

Így minden pár elfér, de az `id` már nem azonosít, és az ár háromszor szerepel. Ha az egyiket átírod, a másik kettőt meg elfelejted, melyik az igazi?

## 11.2. A megoldás: egy harmadik tábla

Vedd észre, hogy a negyedik ötletben a párok **jók** voltak, csak nem a termékek táblájába valók. Adjunk nekik sajátot:

```mermaid
erDiagram
    products ||--o{ product_allergens : ""
    allergens ||--o{ product_allergens : ""
    products {
        int id PK
        varchar name
        int price
    }
    product_allergens {
        int product_id PK, FK
        int allergen_id PK, FK
    }
    allergens {
        int id PK
        varchar name
    }
```

```mermaid
flowchart LR
    subgraph P["products"]
        P1["1 | Dobostorta"]
        P5["5 | Krémes"]
    end
    subgraph K["product_allergens"]
        K1["1 – 1"]
        K2["1 – 3"]
        K4["5 – 1"]
        K3["5 – 3"]
    end
    subgraph A["allergens"]
        A1["1 | glutén"]
        A3["3 | tej"]
    end
    P1 --- K1 --- A1
    P1 --- K2 --- A3
    P5 --- K3 --- A3
    P5 --- K4 --- A1
```

*(A rajzon csak néhány pár szerepel.)*

A `product_allergens` a **kapcsolótábla** (junction table, join table). Egy sora egyetlen tényt mond ki: *ebben a termékben van ez az allergén*. Nem több, nem kevesebb.

**Egy több-több kapcsolatból két egy-több kapcsolat lett.** Ez az egész fejezet lényege. A „több” oldal mindkétszer a kapcsolótábla, ezért nála van mindkét idegen kulcs, a két eredeti tábla pedig nem is tud a dologról.

```sql
DROP TABLE product_allergens;

CREATE TABLE product_allergens (
    product_id INT NOT NULL,
    allergen_id INT NOT NULL,
    PRIMARY KEY (product_id, allergen_id),
    FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
    FOREIGN KEY (allergen_id) REFERENCES allergens (id)
);
```

- Az elsődleges kulcs **összetett** (composite key): a két oszlop **együtt** egyedi. Az 1-es termék többször is szerepelhet, a 3-as allergén is, de az (1, 3) pár csak egyszer.
- Ha törlöd a terméket, a hozzá tartozó párok is törlődnek: önmagukban semmi értelmük.
- Az allergén törlését viszont tiltjuk. Nem szeretnénk, hogy egy véletlen törléssel az összes termékről lekerüljön a *tej*.

Az új tábla üres. **Töltsd be újra a cukrászdát** (`pastry-shop-mysql.sql`), hogy a párok is visszakerüljenek; a szkriptben ugyanez a tábladefiníció van.

### Hogyan nevezzük el?

Két bevett minta van. Vagy a két tábla neve együtt (`product_allergens`), vagy, ha a kapcsolatnak van rendes neve az életben, akkor az: a tanuló és a szakkör közti tábla *jelentkezés* (`enrollments`), a felhasználó és a cikk közti *kedvenc* (`favorites`). A második szinte mindig jobb. Ha találsz rá szót, használd.

## 11.3. Lekérdezések

### Az egyik irányból és a másikból

Milyen allergén van a Zserbóban?

```sql
SELECT a.name
FROM products p
JOIN product_allergens pa ON pa.product_id = p.id
JOIN allergens a ON a.id = pa.allergen_id
WHERE p.name = 'Zserbó'
ORDER BY a.id;
```

| name |
|---|
| glutén |
| tojás |
| tej |
| diófélék |

Miben van szójabab?

```sql
SELECT p.name
FROM allergens a
JOIN product_allergens pa ON pa.allergen_id = a.id
JOIN products p ON p.id = pa.product_id
WHERE a.name = 'szójabab'
ORDER BY p.id;
```

| name |
|---|
| Vegán csokitorta |
| Csokoládéfagylalt |
| Forró csokoládé |

A két lekérdezés ugyanaz, csak a túlsó végéről nézve. Mindig **két** `JOIN` kell: be a kapcsolótáblába, és ki belőle a másik oldalon.

Ha a túloldalról csak az azonosító kell, vagy csak a darabszám, a harmadik tábla elhagyható. Hány allergén van termékenként?

```sql
SELECT p.name, COUNT(pa.allergen_id) AS allergens
FROM products p
LEFT JOIN product_allergens pa ON pa.product_id = p.id
GROUP BY p.id, p.name
ORDER BY allergens DESC, p.id;
```

| name | allergens |
|---|---:|
| Somlói galuska | 4 |
| Zserbó | 4 |
| Diós bejgli | 4 |
| Dobostorta | 3 |
| Eszterházy-torta | 3 |

*Összesen 28 sor, itt az első 5.*

### Étlap: egy termék, egy sor

A pultnál lévő táblára egy termék egy sorba férjen ki. Tárolni nem szabad vesszővel elválasztva, **megjeleníteni** viszont lehet:

```sql
SELECT p.name,
       COALESCE(GROUP_CONCAT(a.name ORDER BY a.id SEPARATOR ', '), 'allergénmentes') AS allergens
FROM products p
LEFT JOIN product_allergens pa ON pa.product_id = p.id
LEFT JOIN allergens a ON a.id = pa.allergen_id
WHERE p.category_id = 4
GROUP BY p.id, p.name
ORDER BY p.id;
```

| name | allergens |
|---|---|
| Vaníliafagylalt | tojás, tej |
| Csokoládéfagylalt | tojás, tej, szójabab |
| Málnafagylalt | allergénmentes |
| Sütőtökfagylalt | tojás, tej |

### „Egyik sem”: ami nincs benne

Mit ehet az, aki nem ehet sem glutént, sem tejet? Az első ösztön ez lenne: `WHERE a.name <> 'glutén' AND a.name <> 'tej'`. **Rossz**, és veszélyes. A Dobostortában tojás is van; az a sora átmegy a szűrőn, és a torta megjelenik a gluténérzékenynek ajánlott listán.

Nem az a kérdés, van-e olyan allergénje, amelyik *nem* ez a kettő, hanem az, hogy **nem létezik** hozzá ilyen pár:

```sql
SELECT p.name
FROM products p
WHERE NOT EXISTS (
    SELECT 1
    FROM product_allergens pa
    JOIN allergens a ON a.id = pa.allergen_id
    WHERE pa.product_id = p.id
      AND a.name IN ('glutén', 'tej')
)
ORDER BY p.id;
```

| name |
|---|
| Málnafagylalt |
| Eszpresszó |
| Házi limonádé |

### „Legalább az egyik” és „mindegyik”

Miben van tojás **vagy** dióféle? Az `IN` elég, de aki mindkettőt tartalmazza, kétszer jönne ki, ezért kell a `DISTINCT`:

```sql
SELECT DISTINCT p.id, p.name
FROM products p
JOIN product_allergens pa ON pa.product_id = p.id
JOIN allergens a ON a.id = pa.allergen_id
WHERE a.name IN ('tojás', 'diófélék')
ORDER BY p.id;
```

| id | name |
|---:|---|
| 1 | Dobostorta |
| 2 | Eszterházy-torta |
| 3 | Rákóczi-túrós |

*Összesen 21 sor, itt az első 3.*

Miben van tojás **és** dióféle is? A `WHERE a.name = 'tojás' AND a.name = 'diófélék'` mindig üres, hiszen egy sorban egyetlen allergén van, és az nem lehet egyszerre kettő. A bevált fogás: szűrd ki a keresetteket, és **számold meg, megvan-e mind**.

```sql
SELECT p.name
FROM products p
JOIN product_allergens pa ON pa.product_id = p.id
JOIN allergens a ON a.id = pa.allergen_id
WHERE a.name IN ('tojás', 'diófélék')
GROUP BY p.id, p.name
HAVING COUNT(*) = 2
ORDER BY p.id;
```

| name |
|---|
| Eszterházy-torta |
| Somlói galuska |
| Zserbó |
| Flódni |
| Diós bejgli |

Kettőt kerestünk, tehát kettőnek kell meglennie. Azért számolhatunk ilyen egyszerűen, mert az összetett kulcs miatt egy pár nem szerepelhet kétszer. Ugyanígy működik egy webáruház címkeszűrője, és így keresed meg azt a dolgozót, akinek *mind a három* szükséges képesítése megvan.

> **Háttér: a relációs osztás**
>
> A „mindegyik” kérdésnek saját neve van az elméletben: **relációs osztás**. Codd eredeti műveletei között szerepelt a szorzás mellett ez is, azzal a logikával, hogy ha a szorzás minden párt előállít, az osztás megkeresi, kihez tartozik az összes pár. Az SQL-be soha nem került bele önálló kulcsszóként, ezért ma is `GROUP BY` és `HAVING COUNT`, vagy két egymásba ágyazott `NOT EXISTS` kell hozzá. Az utóbbit így kell olvasni: *nincs olyan allergén, amelyik ne lenne benne*. A legtöbben a számolást választják.

## 11.4. A kapcsolat is lehet adat

Az allergénnél elég annyi: *van benne*. A receptnél viszont az is kell: *mennyi*. A Dobostortához három dekagramm cukor kell. Hová kerüljön a mennyiség?

- A termékhez? Nem, mert a Dobostortának ötféle mennyisége van.
- A cukorhoz? Nem, mert más süteménybe más mennyiség kell.
- A **kettő párosához**. Tehát a kapcsolótáblába.

```mermaid
erDiagram
    products ||--o{ recipe_items : ""
    ingredients ||--o{ recipe_items : ""
    recipe_items {
        int product_id PK, FK
        int ingredient_id PK, FK
        decimal quantity "ebből mennyi kell"
    }
    ingredients {
        int id PK
        varchar name
        varchar unit
        decimal stock
        int unit_cost
    }
```

Az ellenőrző kérdés mindig ugyanaz: **melyikhez tartozik ez az adat? Az egyikhez, a másikhoz, vagy a párhoz?**

| Kapcsolat | A pár saját adata |
|---|---|
| rendelés – termék | darabszám, rendeléskori ár |
| tanuló – szakkör | jelentkezés napja, állapot |
| színész – film | szerep neve |
| felhasználó – csoport | mikortól tag, rendszergazda-e |
| dolgozó – képesítés | mikor szerezte, meddig érvényes |

Az ilyen táblák gyakran önálló életre kelnek. Az `order_items` neve nem is `orders_products`, mert a *rendelési tétel* a cukrászdában is létező fogalom.

### A rendeléskori ár

Az `order_items` táblában van `unit_price`, pedig a terméknek is van `price` oszlopa. Fölösleges ismétlés? Nem: **két különböző adat**. Az egyik azt mondja meg, mennyibe kerül most, a másik azt, mennyiért adtuk el akkor. Októberben drágult a Dobostorta. Ha a tételhez nem írtuk volna fel az akkori árat, a szeptemberi számlák visszamenőleg megváltoznának.

```sql
SELECT o.id, o.ordered_at, oi.unit_price AS paid, p.price AS current_price
FROM order_items oi
JOIN orders o ON o.id = oi.order_id
JOIN products p ON p.id = oi.product_id
WHERE p.name = 'Dobostorta'
  AND o.id IN (2, 17, 35, 55)
ORDER BY o.id;
```

| id | ordered_at | paid | current_price |
|---:|---|---:|---:|
| 2 | 2026-09-06 15:19:00 | 1090 | 1190 |
| 17 | 2026-09-29 10:46:00 | 1090 | 1190 |
| 35 | 2026-10-28 15:31:00 | 1190 | 1190 |
| 55 | 2026-12-05 10:11:00 | 1190 | 1190 |

Ha egy webáruházas feladatban csak egyetlen dolgot jegyzel meg ebből a fejezetből, ez legyen az.

## 11.5. Összetett kulcs vagy saját `id`?

A kapcsolótáblának kétféleképpen lehet elsődleges kulcsa:

```sql
-- két részlet egy-egy CREATE TABLE-ből, önmagukban nem futnak
-- A: összetett kulcs
PRIMARY KEY (product_id, allergen_id)

-- B: saját id, és a pár egyedi
id INT AUTO_INCREMENT PRIMARY KEY,
…
UNIQUE (product_id, allergen_id)
```

| | A: összetett kulcs | B: saját `id` |
|---|---|---|
| Ismétlődés | kizárva | csak a `UNIQUE` zárja ki, **ne felejtsd le** |
| Mikor jó? | tiszta kapcsolótábla, semmi más nem hivatkozik rá | más tábla is hivatkozik a párra, vagy webes felületen szerkeszted |
| Példa | `product_allergens` | jelentkezés, amelyhez befizetések tartoznak |
| Hátrány | hivatkozni két oszloppal kell rá | egy oszloppal és egy indexszel több |

Mindkettő helyes, a munkahelyeken mindkettővel találkozol. A legnagyobb hiba a harmadik változat: saját `id`, `UNIQUE` nélkül. Ilyenkor ugyanaz a pár kétszer is bekerülhet, és a recept hirtelen kétszer annyi cukrot kér.

**És ha ugyanaz a pár többször is előfordulhat?** Valaki kétszer kölcsönzi ki ugyanazt a könyvet, két különböző napon. Akkor a pár önmagában tényleg nem egyedi, a **pár és az időpont együtt** már igen. Kérdezd meg mindig: *előfordulhat ez kétszer?* Ha igen, a kulcsba kell az is, ami megkülönbözteti a két alkalmat.

> **Jó tudni: a sorrend is számít.** A `PRIMARY KEY (product_id, allergen_id)` gyorsan megtalálja egy termék allergénjeit, mert elsősorban a termék szerint van rendezve, mint a telefonkönyv a vezetéknév szerint. A fordított kérdéshez (*miben van tej?*) az `allergen_id`-re is kell index. A MySQL ezt az idegen kulcs miatt magától létrehozza, az SQL Server és az SQLite nem. Bővebben a 13. fejezetben.

## 11.6. Módosítás

**Hozzáadás.** A flódniba szójalecitin is kerül:

```sql
INSERT INTO product_allergens (product_id, allergen_id)
SELECT p.id, a.id
FROM products p
JOIN allergens a ON a.name = 'szójabab'
WHERE p.name = 'Flódni';
```

*1 sor érintett.*

Itt a `JOIN` az `ON` után nem a szokásos kulcspárt kapja, hiszen a párt most hozzuk létre. Programból egyszerűbb: ott már ismered a két azonosítót, és `VALUES (15, 5)` lesz belőle.

**Elvétel.** Törlöd a párt; a termék és az allergén is marad:

```sql
DELETE pa
FROM product_allergens pa
JOIN products p ON p.id = pa.product_id
JOIN allergens a ON a.id = pa.allergen_id
WHERE p.name = 'Flódni' AND a.name = 'szójabab';
```

*1 sor érintett.*

**Csere.** A felhasználó egy űrlapon bepipálja, mi van a flódniban (glutén, tojás, diófélék), és menti. Mi változott? A legegyszerűbb: töröld az összes régi párt, és szúrd be az újakat, **egy tranzakcióban** (14. fejezet), hogy ne maradhasson félúton.

```sql
START TRANSACTION;
DELETE FROM product_allergens WHERE product_id = 15;
INSERT INTO product_allergens (product_id, allergen_id) VALUES (15, 1), (15, 2), (15, 4);
COMMIT;
```

Ez csak tiszta kapcsolótáblánál jó. Ha a párnak saját adata is van (mikor jelentkezett), a törlés azt is elviszi, ezért ott a különbséget kell kiszámolni.

## 11.7. Kapcsolótábla ugyanahhoz a táblához

*Ehhez a süteményhez ezt az italt ajánljuk.* Termék és termék között is lehet több-több kapcsolat. A két oszlop ilyenkor nem lehet egyszerre `product_id`, a szerepük szerint kapnak nevet:

```sql
CREATE TABLE product_pairings (
    product_id INT NOT NULL,
    recommended_id INT NOT NULL,
    PRIMARY KEY (product_id, recommended_id),
    CHECK (product_id <> recommended_id),
    FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE,
    FOREIGN KEY (recommended_id) REFERENCES products (id) ON DELETE CASCADE
);

INSERT INTO product_pairings VALUES (1, 24), (5, 24), (5, 25), (28, 25);
```

```sql
SELECT p.name AS product, r.name AS recommended
FROM product_pairings pp
JOIN products p ON p.id = pp.product_id
JOIN products r ON r.id = pp.recommended_id
ORDER BY p.id, r.id;
```

| product | recommended |
|---|---|
| Dobostorta | Eszpresszó |
| Krémes | Eszpresszó |
| Krémes | Forró csokoládé |
| Diós bejgli | Forró csokoládé |

Itt az irány számít: a krémeshez ajánljuk a kávét, nem a kávéhoz a krémest. Az **ismeretség** viszont kölcsönös. Ott dönteni kell: vagy mindkét irányt tárolod (két sor), vagy csak azt, ahol az első azonosító a kisebb (`CHECK (user_id < friend_id)`), és a lekérdezésben mindkét oszlopot nézed.

> **Vigyázz: SQL Server és a két kaszkád.** Az SQL Server nem enged két `ON DELETE CASCADE`-et ugyanahhoz a táblához (*may cause cycles or multiple cascade paths*). Az egyiket hagyd el, és azt az irányt a programban töröld.

SQL Serveren ez a tábla nem jön létre:

```sql
-- SQL Server
CREATE TABLE product_pairings (
    product_id INT NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    recommended_id INT NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    PRIMARY KEY (product_id, recommended_id)
);
```

```text
Msg 1785: Introducing FOREIGN KEY constraint 'FK__product_p__recom__70DDC3D8' on table 'product_pairings' may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints.
```

## 11.8. Ugyanez Entity Framework Core-ban

Ha C#-ban dolgozol, a **tiszta** kapcsolótáblát az EF Core elrejti előled. Elég, ha mindkét osztálynak van listája a másikból:

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Allergen> Allergens { get; } = [];
}

public class Allergen
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Product> Products { get; } = [];
}
```

Az EF ebből magától létrehoz egy `AllergenProduct` táblát, két oszloppal (`AllergensId`, `ProductsId`) és összetett kulccsal. Az adatbázisban ugyanaz van, mint amit kézzel írtál; csak a kódban nem látszik. A lekérdezés:

```csharp
List<Product> milky = await db.Products
    .Where(p => p.Allergens.Any(a => a.Name == "tej"))
    .ToListAsync();
```

Az `Any` a háttérben `EXISTS` lesz, a tagadott `!p.Allergens.Any(…)` pedig `NOT EXISTS`.

Ha a kapcsolatnak **saját adata** van, saját osztály kell neki, két egy-több kapcsolattal, pont úgy, ahogy az adatbázisban:

```csharp
public class RecipeItem
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    public decimal Quantity { get; set; }
}
```

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<RecipeItem>()
        .HasKey(item => new { item.ProductId, item.IngredientId });
}
```

> **Vigyázz: a tizedesek.** Az EF a `decimal`-ból `decimal(18,2)` oszlopot csinál, vagyis két tizedesre kerekít. A 0,025 kiló vajból így 0,03 lenne. Ha több kell, mondd meg neki: `[Precision(8, 3)]` a tulajdonság fölé.

Aki az adatbázis felől érti, annak az EF viselkedése sem varázslat. Fordítva sokkal nehezebb.

## Összefoglalás

- Több a többhöz: **harmadik tábla**, két idegen kulccsal. Egy sora egy pár.
- A pár ne szerepelhessen kétszer: összetett elsődleges kulcs, vagy saját `id` és `UNIQUE`.
- Ami a párhoz tartozik (mennyiség, dátum, ár), az a kapcsolótáblába kerül.
- Lekérdezéskor két `JOIN`: be és ki. „Egyik sem”: `NOT EXISTS`. „Mindegyik”: `HAVING COUNT(*) = n`.
- Vesszővel elválasztott listát soha ne tárolj.

Ismétléshez: [EF Core: many-to-many](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many).

## Mi történik?

1. `INSERT INTO product_allergens VALUES (1, 1);`
2. `DELETE FROM products WHERE id = 28;` Hány sor tűnik el összesen, és mely táblákból?
3. Egy termék három allergénnel és öt hozzávalóval szerepel. Hány sort kapsz, ha egyetlen lekérdezésben mindkét kapcsolótáblát hozzákapcsolod?
4. A „mindegyik” lekérdezésben a `HAVING COUNT(*) = 2`-t kihagyod. Mit kapsz?

A harmadik külön figyelmet érdemel. A két kapcsolótábla sorai egymással is összeszorzódnak, és a `SUM` hamis lesz:

```sql
SELECT COUNT(*) AS joined_rows, SUM(r.quantity) AS wrong_quantity
FROM products p
JOIN product_allergens pa ON pa.product_id = p.id
JOIN recipe_items r ON r.product_id = p.id
WHERE p.id = 1;
```

| joined_rows | wrong_quantity |
|---:|---:|
| 15 | 2.535 |

Védekezés: külön lekérdezés, vagy előbb összegezz `WITH`-ben, és csak utána kapcsolj.

## Gyakorló feladatok

Az ellenőrző értékek is a frissen betöltött adatbázishoz tartoznak.

**Lekérdezések**

1. Az egyes allergének neve, és hogy hány termékben vannak benne. A nulla is kell! A legtöbb elöl. *(Ellenőrzés: 6 sor, az első: tej · 23)*
2. Mely termékekhez kell dió, és egyenként mennyi? *(Ellenőrzés: 4 sor, az első: Eszterházy-torta · 0.030)*
3. Hány darabot lehet elkészíteni a mostani készletből az egyes termékekből? A szűkös hozzávaló a döntő: `MIN(FLOOR(stock / quantity))`. A legkevesebb elöl. *(Ellenőrzés: 13 sor, az első: Gesztenyepüré · 24)*
4. Mely vevők rendeltek már Dobostortát **és** Krémest is, akár külön alkalommal? *(Ellenőrzés: 4 sor, az első: Kiss Anna)*
5. Mely termékekben van pontosan ugyanannyi allergén, mint a Zserbóban? *(Ellenőrzés: Somlói galuska; Diós bejgli)*

**Tervezés**

6. A vevők **kedvenc** termékeket jelölhetnek meg. Tervezd meg a táblát, írd meg a szkriptet, tegyél bele néhány sort, és kérdezd le az öt legnépszerűbb kedvencet.
7. A dolgozóknak **képesítéseik** vannak (HACCP-vizsga, targoncavezetői engedély), megszerzési és lejárati dátummal. Ugyanazt a vizsgát többször is le lehet tenni. Mi legyen a kulcs? Ki az, akinek 60 napon belül lejár valamije?
8. Egy tanulmányi versenyen **csapatok** indulnak, egy tanuló több csapatban is lehet, csapatonként egy kapitánnyal. Rajzold meg, és döntsd el, hová kerül a kapitány: a csapathoz vagy a kapcsolótáblába? Mindkét megoldásnak mi az előnye és a hátránya?
9. Fejezd be a 10. fejezet rendezvényszervező adatbázisát: írd meg az `event_vans`, a `tasks` és az `assignments` tábla SQL-jét. Egy dolgozó egy rendezvényen több feladatot is kaphat: mi legyen az `assignments` kulcsa? Aztán kérdezd le, ki dolgozik ugyanazon a napon két rendezvényen.

---

# 12. Normálformák és az ipari gyakorlat

| | |
|---|---|
| **Témakör** | redundancia, módosítási, beszúrási és törlési anomália, funkcionális függés, 1NF, 2NF, 3NF, BCNF, mikor és hogyan térünk el tőlük tudatosan, elnevezések, tervezési ellenőrzőlista |
| **Előfeltétel** | 10–11. fejezet |
| **Becsült idő** | 5–6 tanóra |

Aki az előző két fejezet szerint tervez, magától szinte mindig jó táblákat kap. Akkor minek a normálformák? Mert gyakran **kész** táblát kapsz: egy Excelt, egy régi programot, egy kolléga tervét. Ilyenkor kell egy mérce, amivel meg tudod mondani, mi a baj vele, és hogyan javítsd.

A második fele legalább ilyen fontos: mikor hagyd abba. A cél nem a matematikailag legszebb adatbázis, hanem az, amelyikkel dolgozni lehet.

## 12.1. Egy tábla mindenre

Egy cukrászda így vezette a rendeléseit:

| order_no | ordered_on | customer | customer_phone | products | total |
|---:|---|---|---|---|---:|
| 101 | 2026-11-02 | Kovács Dóra | 555 1185 | Krémes 4 × 750, Isler 2 × 720 | 4440 |
| 102 | 2026-11-05 | Kovács Dóra | 555 1185 | Krémes 6 × 750 | 4500 |
| 103 | 2026-11-05 | Tóth Milán | 555 1222 | Zserbó 2 × 690 | 1380 |

Ugyanaz az adat több helyen szerepel: ez a **redundancia**. Nem a hely a gond, a lemez olcsó. A gond az, hogy a másolatok **elszakadhatnak egymástól**. Háromféleképpen üt vissza:

| Anomália | Mi történik? |
|---|---|
| **módosítási** (update) | Dóra új számot kap. Az egyik sorban átírod, a másikban nem. Melyik a jó? |
| **beszúrási** (insert) | Új süteményt vennél fel az árlistába, de nincs hová, amíg valaki nem rendel belőle. |
| **törlési** (delete) | Törlöd a 103-as rendelést, és vele elvész Tóth Milán telefonszáma, meg az is, hogy mennyibe kerül a Zserbó. |

A normalizálás ezeket szünteti meg: a táblát kisebbekre **bontjuk** (dekompozíció), úgy, hogy közben ne vesszen el információ.

## 12.2. Első normálforma: egy cellában egy érték

> **1NF:** minden cellában egyetlen érték van, nincsenek ismétlődő oszlopcsoportok, és a soroknak van kulcsa.

A `products` oszlopban lista van, és a neveken kívül darabszám meg ár is. Bontsuk külön sorokra:

| order_no | product | ordered_on | customer_id | customer | customer_phone | category | quantity | unit_price |
|---:|---|---|---:|---|---|---|---:|---:|
| 101 | Krémes | 2026-11-02 | 5 | Kovács Dóra | 555 1185 | sütemény | 4 | 750 |
| 101 | Isler | 2026-11-02 | 5 | Kovács Dóra | 555 1185 | sütemény | 2 | 720 |
| 102 | Krémes | 2026-11-05 | 5 | Kovács Dóra | 555 1185 | sütemény | 6 | 750 |
| 103 | Zserbó | 2026-11-05 | 6 | Tóth Milán | 555 1222 | sütemény | 2 | 690 |

A sort most az `(order_no, product)` pár azonosítja. A `total` kimaradt, mert kiszámolható. Már lehet szűrni és összegezni, viszont az ismétlődés még több lett. Ez rendben van: egy lépéssel előrébb vagyunk, és még nem végeztünk.

**Mi számít „egy értéknek”?** A teljes név egy cellában: megfelel, ha soha nem akarod szétszedni. A cím egy cellában: jó egy borítékhoz, nem jó, ha irányítószám szerint kell szállítani. A mérce mindig az, hogy *mit akarsz vele csinálni*.

## 12.3. Funkcionális függés

A folytatáshoz egyetlen fogalom kell. **Az A meghatározza a B-t**, ha az A ismeretében a B már csak egyféle lehet. Jele: A → B.

- `order_no → ordered_on, customer_id`: ha tudom, melyik rendelés, akkor a napja és a vevője adott.
- `customer_id → customer, customer_phone`: ha tudom, ki a vevő, a telefonszáma is adott.
- `product → category`: a Krémes mindig sütemény.
- `order_no, product → quantity, unit_price`: a mennyiséghez mindkettő kell.

```mermaid
flowchart LR
    O["order_no"] --> D["ordered_on"]
    O --> CI["customer_id"]
    CI --> C["customer"]
    CI --> PH["customer_phone"]
    P["product"] --> CAT["category"]
    O & P --> Q["quantity, unit_price"]
```

Egy jó táblában minden nyíl **a kulcsból** indul. Ami máshonnan indul, az rossz helyen van. A második és a harmadik normálforma ezt mondja ki két lépésben.

## 12.4. Második normálforma: az egész kulcstól függjön

> **2NF:** 1NF, és minden nem kulcs oszlop a **teljes** kulcstól függ, nem csak a felétől.

A kulcs az `(order_no, product)` pár. A dátum csak a rendeléstől függ, a kategória csak a terméktől. Ezek fél kulcstól függenek, tehát külön táblába valók:

**orders**

| order_no | ordered_on | customer_id | customer | customer_phone |
|---:|---|---:|---|---|
| 101 | 2026-11-02 | 5 | Kovács Dóra | 555 1185 |
| 102 | 2026-11-05 | 5 | Kovács Dóra | 555 1185 |
| 103 | 2026-11-05 | 6 | Tóth Milán | 555 1222 |

**products**

| product | category |
|---|---|
| Krémes | sütemény |
| Isler | sütemény |
| Zserbó | sütemény |

**order_items**

| order_no | product | quantity | unit_price |
|---:|---|---:|---:|
| 101 | Krémes | 4 | 750 |
| 101 | Isler | 2 | 720 |
| 102 | Krémes | 6 | 750 |
| 103 | Zserbó | 2 | 690 |

Az `order_items` kapcsolótábla lett, pedig nem is erre készültünk. **Ha a kulcs egyetlen oszlop, a 2NF automatikusan teljesül**, ezért a gyakorlatban főleg kapcsolótábláknál kell rá figyelni: a termék neve ne legyen benne a rendelés tételeiben.

## 12.5. Harmadik normálforma: csak a kulcstól függjön

> **3NF:** 2NF, és nincs olyan nem kulcs oszlop, amely egy **másik nem kulcs** oszloptól függ.

Az `orders` táblában a telefonszám a vevőtől függ, a vevő pedig a rendeléstől: `order_no → customer_id → customer_phone`. Ez **közvetett** (tranzitív) függés. A vevő adatai külön táblába mennek:

**customers**

| id | name | phone |
|---:|---|---|
| 5 | Kovács Dóra | 555 1185 |
| 6 | Tóth Milán | 555 1222 |

**orders**

| order_no | ordered_on | customer_id |
|---:|---|---:|
| 101 | 2026-11-02 | 5 |
| 102 | 2026-11-05 | 5 |
| 103 | 2026-11-05 | 6 |

És hol van egy sütemény **mostani** ára? A táblázatban csak az látszik, mennyiért adták el, a kettő pedig nem ugyanaz az adat. A mostani ár a terméktől függ, tehát a `products` táblában a helye:

**products**

| product | category | price |
|---|---|---:|
| Krémes | sütemény | 750 |
| Isler | sütemény | 720 |
| Zserbó | sütemény | 690 |

Kész. Minden adat egy helyen van, mind a három anomália eltűnt (új süteménynek rendelés nélkül is van helye, és a 103-as rendelés törlése után is megmarad a Zserbó ára), és `JOIN`-okkal az eredeti táblázat bármikor előállítható.

Az egészet egyetlen mondatban is meg lehet jegyezni: **minden oszlop a kulcsról szóljon, a teljes kulcsról, és semmi másról.**

```mermaid
flowchart LR
    U["Egy nagy táblázat"] -->|"egy cella, egy érték"| N1["1NF"]
    N1 -->|"fél kulcstól függő<br>oszlopok ki"| N2["2NF"]
    N2 -->|"nem kulcstól függő<br>oszlopok ki"| N3["3NF"]
    N3 --> S["Itt többnyire<br>megállunk"]
```

> **Háttér: eskü a kulcsra**
>
> Az angol nyelvű könyvekben a három normálformát egy bírósági eskü mintájára tanítják: az adat függjön *the key, the whole key, and nothing but the key, so help me Codd*, vagyis a kulcstól, a teljes kulcstól, és semmi mástól, Codd engem úgy segéljen. A mondást William Kent 1983-as, közérthető cikkéhez kötik, a Codd nevével játszó végét már mások tették hozzá. Codd 1970-ben és 1971-ben írta le az első három normálformát, tehát amit ma tanulsz, öregebb, mint a személyi számítógép.

## 12.6. És a többi?

**BCNF** (Boyce–Codd): a 3NF szigorúbb változata. Minden függés bal oldalán kulcs áll, kivétel nélkül. Akkor tér el a 3NF-től, ha egy táblában több, egymást átfedő összetett kulcs is lehetne. Példa: egy versenyen minden zsűritag egyetlen kategóriát pontoz, és minden sütemény kategóriánként egy zsűritagot kap.

| product | contest_category | judge |
|---|---|---|
| Krémes | íz | Ádám |
| Krémes | látvány | Bea |
| Isler | íz | Ádám |

A kulcs a `(product, contest_category)`, viszont a `judge → contest_category` is igaz, és a zsűritag nem kulcs. Ádám kategóriája kétszer szerepel. Javítás: külön `judges (judge, contest_category)` tábla. Ilyennel ritkán találkozol, és ha az ER-modellből indulsz (a zsűritag önálló egyed), magától elkerülöd.

A **4NF** arról szól, hogy egy táblában ne tarts két, egymástól független több-több kapcsolatot. Például egy `(product, allergen, ingredient)` táblában az allergéneknek és a hozzávalóknak nincs közük egymáshoz. Ha a 11. fejezet szerint külön kapcsolótáblákat csinálsz, már teljesítetted is. Az **5NF** ennek a ritka folytatása, a gyakorlatban alig találkozol vele.

## 12.7. Amikor szándékosan eltérünk

A normalizálásnak ára van: minden kérdéshez több `JOIN` kell. A munkahelyeken ezért az a szokás: **tervezz harmadik normálformára, és csak okkal térj el tőle.** Az okot írd le.

### Ami nem is redundancia

| Eset | Miért nem az? |
|---|---|
| `unit_price` a rendelés tételében | a rendeléskori ár más adat, mint a mostani |
| a szállítási cím a rendelésben | a vevő azóta elköltözhetett; a csomag oda ment, ahová akkor kérte |
| a termék neve a számlán | a számla utólag nem változhat |

Ezek **pillanatképek**. Az anomália itt éppen az lenne, ha változnának.

### Ami igen, de megéri

**Tárolt végösszeg.** A rendelés összege kiszámolható a tételekből. Ha viszont a lista percenként ezerszer nyílik meg, érdemes lehet egy `total` oszlop az `orders` táblában. Az ára: minden tételmódosításnál frissíteni kell, és ha valahol elfelejtik, hazudik. Csak akkor, ha **megmérted**, hogy a számolás lassú, és **egyetlen helyen** van a frissítése (egy tranzakcióban vagy egy triggerben, 14–15. fejezet).

**Számlálók.** A hozzászólások száma egy fórumon, a kedvelések száma. Ugyanaz az üzlet.

**Kimutatástábla.** A havi zárás adatai minden hónapban egyszer kiszámolva, külön táblában. A múlt már nem változik, tehát nem tud elromlani.

### Amit nem kell szétszedni

- **Irányítószám és város.** Az irányítószám többnyire meghatározza a várost, ezért ez a 3NF megsértésének látszik. Csakhogy nem mindig: a 8777 például három községé (Homokkomárom, Hosszúvölgy, Fűzvölgy). A legtöbb program egymás mellett tárolja a kettőt a címnél. Az irányítószám ritkán változik, a cím együtt értelmes, és senki nem akar minden névjegyhez még egy `JOIN`-t. Webáruháznál, ahol a címet a vevő gépeli, ez a jó döntés. A postánál nem.
- **Néhány fix érték.** A rendelés állapota lehet külön tábla, és lehet egyszerű szöveg egy `CHECK`-kel: `CHECK (status IN ('új', 'kész', 'átvett', 'lemondott'))`. Ha a felhasználó bővítheti, vagy több adata van (szín, sorrend), tábla. Ha a program kódja is ismeri mind a négyet, a `CHECK` egyszerűbb.
- **Név.** Nem kell külön keresztnév-tábla azért, mert az Anna ismétlődik. Két vevő azonos keresztneve véletlen egyezés, nem ugyanaz az adat. Kérdezd meg: *ha az egyiket megváltoztatom, a másiknak is változnia kell?* Ha nem, nincs redundancia.

Az utolsó kérdés az egész fejezet legjobb iránytűje. **Másolat az, aminek együtt kell változnia.**

### Túl általános terv

A másik véglet, amikor valaki mindenre felkészül. Egyetlen `things` tábla és egy `properties` tábla `(thing_id, name, value)` oszlopokkal: ebbe bármi belefér, új tulajdonsághoz sem kell `ALTER TABLE`. Csakhogy nincs benne típus, nincs `NOT NULL`, nincs idegen kulcs, és egy „piros és 5000 forintnál olcsóbb” kereséshez a táblát kétszer kell önmagával összekapcsolni. Ennek a mintának neve is van (**EAV**, entity-attribute-value), és van, ahol indokolt: egy webáruház, ahol a termékfajtáknak száz különböző tulajdonsága lehet. Alapnak rossz.

Ugyanez a baj a túlzásba vitt szétszedéssel: ahol a név, a cím, az utca, a házszám és a házszám betűjele is külön tábla, ott a legegyszerűbb lista tíz `JOIN`, és a következő fejlesztő, aki te leszel fél év múlva, sírni fog.

## 12.8. Elnevezések és szokások

Egy adatbázisban bármilyen következetes rendszer jobb, mint a keverék. Ez a jegyzet így csinálja:

| | Szokás | Példa |
|---|---|---|
| Nyelv | angol, ékezet nélkül | `customers` |
| Táblanév | többes szám, kisbetű, aláhúzás | `order_items` |
| Elsődleges kulcs | `id` | `customers.id` |
| Idegen kulcs | egyes szám + `_id`, vagy a szerep | `customer_id`, `manager_id` |
| Logikai | kérdés, amelyre igen vagy nem a válasz | `is_available`, `has_fridge` |
| Dátum | `_on` a nap, `_at` az időpont | `hired_on`, `ordered_at` |
| Mértékegység | a névben, ha nem egyértelmű | `weight_g`, `duration_min` |

Az Entity Framework és a legtöbb SQL Serveres projekt nagy kezdőbetűt és egybeírást használ: `OrderItems`, `CustomerId`. Ott az a szokás, ott azt kövesd. A MySQL-nél a kisbetű azért is jó, mert Linuxon a táblanevekben a kis- és nagybetű különbözik, Windowson nem: ami nálad működik, az a szerveren elromolhat.

Kerüld azokat a neveket, amelyek kulcsszavak: `order`, `group`, `user`, `key`. Többes számban többnyire jók: `orders`, `users`.

**Két oszlop, amelyet a legtöbb helyen minden tábla megkap:** `created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` és `updated_at`. Fél év múlva, amikor valaki megkérdezi, mikor romlott el, örülni fogsz nekik.

## 12.9. Ellenőrzőlista

Mielőtt azt mondod, kész a terv:

- [ ] Minden táblának van elsődleges kulcsa.
- [ ] Minden kapcsolatnál ki van írva az idegen kulcs, és eldöntöttem, mi történik törléskor.
- [ ] Nincs `valami1`, `valami2`, `valami3` oszlop.
- [ ] Nincs vesszővel elválasztott lista egy cellában.
- [ ] Több-több kapcsolat kapcsolótáblával, és a pár egyedi.
- [ ] Ha megváltozik egy adat, **egyetlen** cellát kell átírni. Ahol nem, ott le van írva, miért.
- [ ] Nem tárolok olyat, ami másból kiszámolható (életkor, végösszeg), vagy tudom, miért teszem.
- [ ] A pénz `INT` vagy `DECIMAL`, a dátum `DATE` vagy `DATETIME`, a telefonszám szöveg.
- [ ] `NOT NULL` mindenhol, ahol az adat kötelező.
- [ ] Ami egyedi, az `UNIQUE`.
- [ ] Kipróbáltam a tervet öt valódi kérdéssel.
- [ ] Más is megértené a neveket, magyarázat nélkül.

## Összefoglalás

- Redundancia az, aminek együtt *kell* változnia, mégis több helyen van.
- 1NF: egy cella, egy érték. 2NF: a teljes kulcstól. 3NF: csak a kulcstól.
- Tervezz 3NF-re, és csak leírt, megmért okkal térj el.
- Az ár, a cím és a név a rendelésben nem redundancia, hanem pillanatkép.

## Gondold végig!

1. `employees (id, name, position, position_salary_min)`: melyik normálformát sérti?
2. `grades (student_id, subject_id, teacher_name, grade)`, a kulcs a két azonosító együtt. A tanár a tantárgytól függ. Melyik normálforma sérül? És ha egy tantárgyat két tanár tanít?
3. Egy ügyfélnek külön számlázási és szállítási címe van. Két oszlopcsoport, vagy külön `addresses` tábla? Mitől függ?
4. A `customers.is_regular` oszlop (9. fejezet) kiszámolható a rendelésekből. Megéri tárolni?

## Gyakorló feladatok

1. **Normalizáld!** Írd fel a függéseket, bontsd 3NF-re, rajzold meg Mermaidben, írd meg a `CREATE TABLE`-eket.

    | jegyszám | film | hossz | terem | férőhely | kezdés | sor | szék | néző e-mail | néző neve | ár |
    |---|---|---|---|---|---|---|---|---|---|---|
    | 5001 | Hóvihar | 112 | Nagy | 180 | 2026-12-20 18:00 | F | 12 | dora@example.com | Kovács Dóra | 2900 |
    | 5002 | Hóvihar | 112 | Nagy | 180 | 2026-12-20 18:00 | F | 13 | dora@example.com | Kovács Dóra | 2900 |
    | 5003 | Csendes tó | 95 | Kamara | 42 | 2026-12-20 20:15 | B | 4 | milan@example.com | Tóth Milán | 2400 |

    Hogyan biztosítod, hogy ugyanarra a székre ugyanarra az előadásra ne lehessen két jegyet eladni?
2. **Átköltöztetés.** Hozd létre az 1NF-es táblát a 12.2. szakaszból `legacy_orders` néven, töltsd fel, majd `INSERT … SELECT DISTINCT` utasításokkal vidd át az adatait az új, 3NF-es táblákba. Ellenőrizd, hogy a teljes bevétel ugyanannyi maradt.
3. **Keress hibát!** Vidd végig a 12.9. ellenőrzőlistát a `pastry_shop` adatbázison. Két dolgot biztosan találsz, amin lehet vitatkozni. Te mit változtatnál, és miért?
4. **Vita.** Egy osztálytársad szerint a `status` oszlopnak külön táblája kell. Érvelj mellette három mondatban, aztán ellene is.

---

# 13. Index és optimalizálás

| | |
|---|---|
| **Témakör** | mi az index, `CREATE INDEX`, végrehajtási terv (`EXPLAIN`), összetett és lefedő index, mikor nem használja a szerver, lapozás, az index ára, optimalizálási sorrend |
| **Előfeltétel** | 4–5. és 8. fejezet |
| **Becsült idő** | 4–5 tanóra |

A mintaadatbázisban minden lekérdezés azonnal lefut. Harminc terméknél mindegy, hogyan írod meg. Egymilliónál nem.

## 13.1. Egymillió sor

A [`big-sales-mysql.sql`](data/big-sales-mysql.sql) szkript létrehoz egy `pastry_big` adatbázist, benne egyetlen `sales` táblával: egymillió eladás, 2022-től 2026 végéig, ötvenezer vevővel. Futtasd le, és keressük meg az 1234-es vevő vásárlásait:

```sql
SELECT id, customer_no, sold_at, amount
FROM sales
WHERE customer_no = 1234;
```

| id | customer_no | sold_at | amount |
|---:|---:|---|---:|
| 48208 | 1234 | 2022-03-29 22:21:39 | 1320 |
| 98208 | 1234 | 2022-06-28 18:54:59 | 2940 |
| 148208 | 1234 | 2022-09-27 15:28:19 | 1300 |

*Összesen 20 sor, itt az első 3.*

Húsz sor. A mi gépünkön körülbelül **200 ezredmásodperc** alatt lett meg. Nem hangzik soknak, de ha száz felhasználó kérdezi egyszerre, a szerver máris küszködik.

Miért ennyi? A táblában a sorok `id` szerint állnak. Hogy hol vannak az 1234-es vevő sorai, azt a szerver nem tudja, tehát megnézi **mind az egymilliót**. Mintha egy könyvben úgy keresnél meg egy szót, hogy az első oldaltól végigolvasod.

A könyvek végén ezért van tárgymutató. Az adatbázisban ez az **index**:

```sql
CREATE INDEX ix_sales_customer_no ON sales (customer_no);
```

Ugyanaz a lekérdezés most **egy ezredmásodpercnél is rövidebb**. A lekérdezésen egy betűt sem változtattunk, a szerver magától veszi észre, hogy van mit használnia.

## 13.2. Hogyan működik?

Az index egy külön, **rendezett** lista: az oszlop értékei, és mindegyik mellett, hogy melyik sorban vannak. Mivel rendezett, nem kell végigolvasni; elég néhányszor felezgetve odaugrani. A valóságban fa alakú szerkezet, B-fának hívják:

```mermaid
flowchart TB
    R["1 … 50 000"] --> A["1 … 16 000"]
    R --> B["16 001 … 33 000"]
    R --> C["33 001 … 50 000"]
    A --> A1["1 … 700"]
    A --> A2["701 … 1 400"]
    A --> A3["…"]
    A2 --> L["1234 → sorok:<br>48 208, 98 208, …"]
```

Az egymillió sorból három-négy lépés lesz. Tízmilliónál is csak eggyel több.

> **Háttér: mit jelent a B?**
>
> A B-fát 1970-ben Rudolf Bayer és Edward McCreight találta ki a Boeing kutatólaborjában, hogy a lassú lemezen tárolt nagy indexekben minél kevesebb olvasással lehessen keresni. Hogy a B mit rövidít, sosem árulták el. Lehet *Bayer*, *Boeing*, *balanced* (kiegyensúlyozott), *broad* vagy *bushy*. McCreight évtizedekkel később annyit mondott róla: minél többet gondolkodsz azon, mit jelent a B, annál jobban megérted a B-fákat.

Az elsődleges kulcs magától index, sőt a MySQL a teljes táblát eszerint tárolja. A `UNIQUE` is indexet hoz létre, hiszen másképp hogyan ellenőrizné gyorsan az ismétlődést? A MySQL az idegen kulcsokhoz is készít egyet, **az SQL Server és az SQLite nem**: ott neked kell.

## 13.3. A terv: `EXPLAIN`

Ne találgass, kérdezd meg. Az `EXPLAIN` nem futtatja le a lekérdezést, hanem megmondja, hogyan tenné:

```sql
EXPLAIN SELECT id, customer_no, sold_at, amount FROM sales WHERE customer_no = 1234;
```

| | `type` | `key` | `rows` | `Extra` |
|---|---|---|---:|---|
| index nélkül | `ALL` | NULL | 997 667 | Using where |
| indexszel | `ref` | ix_sales_customer_no | 20 | |

Négy oszlopot nézz:

- **`type`**: hogyan jut el a sorokhoz. Fentről lefelé egyre rosszabb:

| `type` | Jelentés |
|---|---|
| `const`, `eq_ref` | egyetlen sor, elsődleges vagy egyedi kulccsal |
| `ref` | néhány sor, index alapján |
| `range` | egy tartomány az indexből (`>`, `BETWEEN`, `LIKE 'a%'`) |
| `index` | végigolvassa a teljes indexet |
| `ALL` | végigolvassa a teljes táblát |

- **`key`**: melyik indexet használja. `NULL`: egyiket sem.
- **`rows`**: **becslés** arról, hány sort kell megnéznie. Az összekapcsolásoknál ezek összeszorzódnak.
- **`Extra`**: figyelj erre a kettőre: `Using filesort` (külön kell rendeznie), `Using temporary` (ideiglenes táblát épít). `Using index`: ez jó hír, elég volt az index.

Az `ALL` kis táblánál teljesen rendben van. Harminc terméknél a szerver indexszel is inkább végigolvassa.

Az `EXPLAIN`-t mindig beírhatod az utasítás elé, bármilyen programot használsz. A DBCode *Explain* gombja a tervet rajzban is megmutatná, de az a fizetős változat része.

## 13.4. Miért nem használja?

Van indexed, és mégis `ALL`. Majdnem mindig az alábbiak egyike az ok.

**1. Az oszlop függvénybe van csomagolva.** Tegyünk indexet a dátumra, és számoljuk meg a decemberi eladásokat:

```sql
CREATE INDEX ix_sales_sold_at ON sales (sold_at);
```

```sql
SELECT COUNT(*) AS december
FROM sales
WHERE YEAR(sold_at) = 2026 AND MONTH(sold_at) = 12;

SELECT COUNT(*) AS december
FROM sales
WHERE sold_at >= '2026-12-01' AND sold_at < '2027-01-01';
```

| december |
|---:|
| 12361 |

| december |
|---:|
| 12361 |

Ugyanaz az eredmény. Az első nálunk 116, a második 2 ezredmásodperc. Az index a **dátumok** szerint rendezett, nem az évük vagy a hónapjuk szerint, ezért az elsőnél minden bejegyzésből ki kell számolni az évet. A másodiknál odaugrik december elsejéhez, és a hónap végéig olvas. Az oszlop álljon **magában** az egyik oldalon, és a másikon számolj.

**2. A `LIKE` százalékjellel kezdődik.** A `LIKE 'KUPON-1%'` használja az indexet, a `LIKE '%7'` nem tudja. A telefonkönyvben is könnyű megtalálni a *Kov*-val kezdődőket, de az *-ács*-ra végződőkhöz végig kell olvasni.

**3. Más a típus.** Ha a szöveges oszlopot számmal hasonlítod össze (`coupon = 1007`), minden sort át kell alakítania. Szöveget aposztrófba.

**4. Túl sok sor felel meg.** A `product_no > 5` feltétel a tábla nagy részére igaz. Oda-vissza ugrálni az index és a tábla között ilyenkor lassabb, mint egyszerűen végigolvasni, és a szerver ezt tudja.

Ez néha neki is félremegy. Összeadjuk az 5-ös termék eladásait, összesen 35 714 sort:

| | Idő nálunk |
|---|---:|
| index nélkül | 155 ms |
| `(product_no)` index | 205 ms |
| `(product_no, amount)` index | 7 ms |

A második sor nem elírás: **az index lassított rajta**. A szerver megtalálta a 35 714 bejegyzést, aztán mindegyikért külön elment a táblába az összegért. A harmadiknál erre nem volt szükség.

## 13.5. Összetett és lefedő index

Az index több oszlopból is állhat. Az előző táblázat harmadik sora így készült:

```sql
CREATE INDEX ix_sales_product_amount ON sales (product_no, amount);
```

Ebben minden benne van, ami a lekérdezéshez kell, a táblához hozzá sem kell nyúlni. Ez a **lefedő index** (covering index); az `EXPLAIN` *Using index*-et ír.

**Az oszlopok sorrendje számít.** A `(product_no, amount)` olyan, mint a telefonkönyv: vezetéknév, azon belül keresztnév.

| Feltétel | Segít az index? |
|---|---|
| `product_no = 5` | igen |
| `product_no = 5 AND amount > 1000` | igen, mindkettőre |
| `amount > 1000` | nem: a keresztnév alapján nem tudsz a telefonkönyvben keresni |

Ökölszabály: előbb az, amire egyenlőséggel szűrsz, aztán az, amire tartománnyal vagy ami szerint rendezel.

## 13.6. Lapozás

A lista negyvenöt-ezredik oldala:

```sql
SELECT id, sold_at, amount FROM sales ORDER BY id LIMIT 20 OFFSET 900000;
```

Nálunk 206 ezredmásodperc. A szerver előállít 900 020 sort, és kidobja az első 900 000-et. Az első oldal gyors, az utolsó lassú.

Ha az a kérdés, hogy *jöhet a következő húsz*, jegyezd meg az utoljára mutatott sor kulcsát, és onnan folytasd:

```sql
SELECT id, sold_at, amount FROM sales WHERE id > 900000 ORDER BY id LIMIT 20;
```

Egy ezredmásodperc alatt. Ezt **kulcs szerinti lapozásnak** (keyset pagination) hívják; a végtelenül görgethető hírfolyamok így működnek. Hátránya, hogy nem lehet vele a 37. oldalra ugrani. Kis táblánál maradhat az `OFFSET`.

## 13.7. Az index ára

Ha ennyire jó, miért nem teszünk minden oszlopra? Mert:

- **Írni lassabb.** Minden `INSERT`, `UPDATE`, `DELETE` az összes érintett indexet is módosítja.
- **Helyet foglal**, néha többet, mint maga a tábla.
- **Karban kell tartani**, és az optimalizálónak több közül kell választania.

| Tegyél indexet | Ne tegyél |
|---|---|
| idegen kulcsokra (ha a szerver nem teszi meg) | kis táblákra |
| amire gyakran szűrsz vagy rendezel | amire soha nem keresel |
| ami egyedi: `UNIQUE` | ahol két-három érték van, egyenletesen (`is_active`) |

Mérd meg a különbséget magad is, és töröld, ami nem kell:

```sql
DROP INDEX ix_sales_product_amount ON sales;
DROP INDEX ix_sales_sold_at ON sales;
DROP INDEX ix_sales_customer_no ON sales;
```

## 13.8. Optimalizálás, ebben a sorrendben

> „Korai optimalizálás minden baj gyökere”, írta Donald Knuth 1974-ben. A mondatot szeretik idézni, a folytatását kevésbé: a kritikus három százaléknál viszont nem szabad elszalasztani a lehetőséget. Ehhez előbb tudni kell, melyik az a három százalék.

1. **Mérj.** Melyik lekérdezés lassú, valódi mennyiségű adattal? A `SET GLOBAL slow_query_log = ON;` bekapcsolja a lassú lekérdezések naplóját.
2. **Kevesebbet kérj.** Csak a szükséges oszlopokat, csak a látható oldalt.
3. **Kevesebbszer kérdezz.** Ha a program listáz húsz rendelést, és mindegyikhez külön lekérdezi a vevőt, az huszonegy lekérdezés egy helyett. Ez az **N+1 probléma**, és az Entity Framework mellett nagyon könnyű beleesni. Megoldás: `JOIN`, EF-ben `Include` vagy `Select`.
4. **`EXPLAIN`**, és ha kell, **egy** index. Mérd meg, tényleg gyorsult-e.
5. **Írd át** a lekérdezést: függvény le az oszlopról, `EXISTS` a `DISTINCT` helyett, részeredmény `WITH`-ben.
6. **Csak a legvégén** jön a tárolt végösszeg és a többi denormalizálás (12. fejezet).

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Terv | `EXPLAIN SELECT …` | *Actual Execution Plan*, vagy `SET STATISTICS IO ON` | `EXPLAIN QUERY PLAN SELECT …` |
| Valódi mérés | MySQL: `EXPLAIN ANALYZE`, MariaDB: `ANALYZE SELECT …` | a tényleges terv | – |
| Teljes olvasás neve | `ALL` | Clustered Index Scan | `SCAN` |
| Célzott keresés neve | `ref`, `range` | Index Seek | `SEARCH` |
| Lefedő index | minden oszlop a kulcsban | `INCLUDE (amount)` | minden oszlop a kulcsban |
| Index törlése | `DROP INDEX név ON tábla` | `DROP INDEX név ON tábla` | `DROP INDEX név` |

A nagy táblának SQL Serveres és SQLite-os változata is van ([`big-sales-sqlserver.sql`](data/big-sales-sqlserver.sql), [`big-sales-sqlite.sql`](data/big-sales-sqlite.sql)). SQLite-ban ugyanez, előbb index nélkül, aztán indexszel:

```sql
DROP INDEX IF EXISTS ix_sales_customer_no;
```

```sql
EXPLAIN QUERY PLAN SELECT * FROM sales WHERE customer_no = 1234;
```

| id | parent | notused | detail |
|---:|---:|---:|---|
| 2 | 0 | 215 | SCAN sales |

```sql
CREATE INDEX ix_sales_customer_no ON sales (customer_no);
EXPLAIN QUERY PLAN SELECT * FROM sales WHERE customer_no = 1234;
```

| id | parent | notused | detail |
|---:|---:|---:|---|
| 3 | 0 | 61 | SEARCH sales USING INDEX ix_sales_customer_no (customer_no=?) |

## Összefoglalás

- Index nélkül a szerver mindent végigolvas; indexszel odaugrik.
- `EXPLAIN`: `type`, `key`, `rows`. Nagy táblánál az `ALL` figyelmeztetés.
- Az oszlop álljon magában: `sold_at >= '…'`, ne `YEAR(sold_at) = …`.
- Összetett indexnél a sorrend számít, balról jobbra használható.
- Előbb mérj, aztán változtass, aztán megint mérj.

Ismétléshez: [MySQL: optimalizálás indexekkel](https://dev.mysql.com/doc/refman/8.4/en/optimization-indexes.html), [EXPLAIN](https://dev.mysql.com/doc/refman/8.4/en/explain-output.html). Kitűnő, ingyenes könyv a témáról: [Use The Index, Luke](https://use-the-index-luke.com/).

## Mi történik?

1. `EXPLAIN SELECT * FROM products WHERE id = 5;` Mi lesz a `type`?
2. Van egy `(city, name)` indexed. Melyik lekérdezésnek segít: `city = 'Vác'`, `name = 'Kiss Anna'`, vagy `city = 'Vác' ORDER BY name`?
3. Egy táblára tíz index van, és éjjelente kétmillió sort importálsz bele. Mit tennél az import előtt?

## Gyakorló feladatok

Mindet a `pastry_big` adatbázisban. Írd fel az időt és az `EXPLAIN` sorát index nélkül és indexszel.

1. A 2024. márciusi bevétel, indexszel a `sold_at` oszlopon. Írd meg rossz (`YEAR(…)` és `MONTH(…)`) és jó alakban is. Segít-e ugyanez az index a teljes 2024-es évnél?
2. Azok az eladások, amelyeknél kupont használtak. Segít-e index, ha a sorok ezreléke felel meg?
3. A tíz legtöbbet költő vevő. Milyen lefedő index gyorsítana rajta a legtöbbet?
4. Egy vevő legutóbbi öt vásárlása: `WHERE customer_no = ? ORDER BY sold_at DESC LIMIT 5`. Tervezz hozzá összetett indexet, és ellenőrizd, hogy eltűnt-e a `Using filesort`.
5. Mérd meg, mennyi ideig tart a tábla feltöltése index nélkül, és mennyi, ha előtte három indexet hozol létre rajta.

---

# 14. Tranzakciók

| | |
|---|---|
| **Témakör** | `START TRANSACTION`, `COMMIT`, `ROLLBACK`, `SAVEPOINT`, ACID, automatikus véglegesítés, vissza nem vonható utasítások, izolációs szintek, zárolás, `FOR UPDATE`, holtpont |
| **Előfeltétel** | 9. fejezet |
| **Becsült idő** | 3–4 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

Valaki megrendel nyolc Dobostortát. Ehhez be kell írni egy sort az `orders`, egyet az `order_items` táblába, és le kell vonni az alapanyagokat. A második lépés után elmegy az áram. A rendelés megvan, a készlet viszont rossz.

Vannak lépések, amelyek csak **együtt** érvényesek: vagy mind megtörténik, vagy egyik sem. Ez a **tranzakció**.

## 14.1. Mind vagy semmi

```sql
START TRANSACTION;

INSERT INTO orders (customer_id, employee_id, ordered_at, pickup_on)
VALUES (5, 6, '2026-12-22 10:15:00', '2026-12-23');

INSERT INTO order_items (order_id, product_id, quantity, unit_price)
VALUES (LAST_INSERT_ID(), 1, 8, 1190);

UPDATE ingredients i
JOIN recipe_items r ON r.ingredient_id = i.id
SET i.stock = i.stock - r.quantity * 8
WHERE r.product_id = 1;

COMMIT;
```

- `START TRANSACTION`: innentől egybe tartozik. (`BEGIN` is jó.)
- `COMMIT`: véglegesítés, most lett igaz.
- `ROLLBACK`: visszavonás, mintha az egész meg sem történt volna.

A `COMMIT`-ig csak **te** látod a változásokat, mindenki más a régi állapotot. Ha a kapcsolat megszakad, a szerver magától visszavonja.

Próbáld ki a visszavonást is, ez az a mentőöv, amiről a 9. fejezetben szó volt:

```sql
START TRANSACTION;
DELETE FROM order_items;
SELECT COUNT(*) AS inside FROM order_items;
ROLLBACK;
SELECT COUNT(*) AS after_rollback FROM order_items;
```

| inside |
|---:|
| 0 |

| after_rollback |
|---:|
| 151 |

**Kézi javítás éles adaton mindig így:** `START TRANSACTION`, módosítás, ellenőrzés `SELECT`-tel, és csak ha jó, `COMMIT`.

### Részleges visszavonás

Egy hosszabb tranzakcióban mentési pontokat is tehetsz le:

```sql
START TRANSACTION;
UPDATE products SET price = 800 WHERE id = 5;
SAVEPOINT after_kremes;
UPDATE products SET price = 1 WHERE id = 1;
ROLLBACK TO SAVEPOINT after_kremes;
COMMIT;
SELECT id, name, price FROM products WHERE id IN (1, 5) ORDER BY id;
```

| id | name | price |
|---:|---|---:|
| 1 | Dobostorta | 1190 |
| 5 | Krémes | 800 |

## 14.2. Amit nem lehet visszavonni

Alapesetben minden utasítás önmagában egy tranzakció, azonnali véglegesítéssel. Ez az **autocommit**. A `START TRANSACTION` ezt függeszti fel, a következő `COMMIT`-ig vagy `ROLLBACK`-ig.

MySQL-ben és MariaDB-ben viszont vannak utasítások, amelyek **szó nélkül véglegesítik**, ami addig nyitva volt (implicit commit), és maguk sem vonhatók vissza:

- `CREATE`, `ALTER`, `DROP`, `TRUNCATE`, tehát minden, ami a szerkezetet módosítja,
- `GRANT`, `REVOKE`, `CREATE USER`,
- `LOCK TABLES`, és egy újabb `START TRANSACTION`.

```sql
START TRANSACTION;
UPDATE ingredients SET stock = 0 WHERE name = 'liszt';
CREATE TABLE notes (id INT);
ROLLBACK;
SELECT name, stock FROM ingredients WHERE name = 'liszt';
```

| name | stock |
|---|---:|
| liszt | 0.00 |

A `ROLLBACK` elkésett: a `CREATE TABLE` már véglegesítette a nullát. **A `TRUNCATE` ezért nem ugyanaz, mint a `DELETE`.** SQL Serverben és SQLite-ban a `CREATE TABLE` is visszavonható.

## 14.3. ACID

Négy tulajdonság, amelyet egy tranzakciótól elvárunk. Vizsgán és állásinterjún is kérdezik.

| | Angolul | Mit ígér? |
|---|---|---|
| **A** | atomicity, oszthatatlanság | mind vagy semmi |
| **C** | consistency, konzisztencia | a megkötések a végén teljesülnek |
| **I** | isolation, elkülönítés | az egyszerre futók nem zavarják egymást |
| **D** | durability, tartósság | ami véglegesítve lett, áramszünet után is megvan |

A MySQL-ben ezt az **InnoDB** tárolómotor adja, amely évek óta az alapértelmezett. A régi MyISAM motor sem tranzakciót, sem idegen kulcsot nem ismer. Ha egy régi adatbázisban a `ROLLBACK` nem csinál semmit, nézd meg: `SHOW TABLE STATUS;`, *Engine* oszlop.

## 14.4. Ketten egyszerre

A nehezebb kérdés: mi van, ha két tranzakció ugyanazokhoz az adatokhoz nyúl? Az utolsó fél kiló dió:

```mermaid
sequenceDiagram
    participant A as 1. pénztár
    participant D as Adatbázis
    participant B as 2. pénztár
    A->>D: Mennyi dió van?
    D-->>A: 0,5 kg
    B->>D: Mennyi dió van?
    D-->>B: 0,5 kg
    A->>D: Elég. stock = 0,1
    B->>D: Elég. stock = 0,1
    Note over D: 0,8 kg fogyott, a készlet szerint 0,4
```

Mindketten helyesen számoltak, az eredmény mégis rossz. Ez az **elveszett módosítás** (lost update). Három védekezés, a legegyszerűbbtől:

**1. Ne számolj a programban.** Az adatbázis egyetlen utasítása nem szakítható félbe:

```sql
UPDATE ingredients
SET stock = stock - 0.4
WHERE name = 'dió' AND stock >= 0.4;
```

*1 sor érintett.*

Ha 1 sor érintett, megkaptad. Ha 0, nem volt elég. Egy feltétel, egy ellenőrzés, nincs lyuk közte. Az esetek nagy részére ez elég.

**2. Foglald le, mielőtt gondolkodsz.** Ha közben mást is kell nézni vagy számolni, a `FOR UPDATE` zárolja a kiolvasott sort, és a másik tranzakció vár, amíg végzel:

```sql
START TRANSACTION;
SELECT stock FROM ingredients WHERE name = 'dió' FOR UPDATE;
-- itt számol a program
UPDATE ingredients SET stock = stock - 0.4 WHERE name = 'dió';
COMMIT;
```

| stock |
|---:|
| 4.70 |

**3. Vedd észre utólag.** Webes űrlapnál nem zárolhatsz fél óráig, amíg valaki ebédel. Kiolvasáskor megjegyzel egy verziószámot, és mentéskor beleírod a feltételbe: `UPDATE … SET …, version = version + 1 WHERE id = 9 AND version = 3`. Ha 0 sor érintett, közben valaki más módosította, és szólsz a felhasználónak. Az Entity Framework ezt *concurrency token* néven tudja.

### Próbáld ki két ablakban

Nyiss **két külön kapcsolatot** (két VS Code-ablakot, vagy a VS Code mellé egy parancssori `mariadb -u root pastry_shop`-ot), és felváltva futtasd:

| 1. ablak | 2. ablak |
|---|---|
| `START TRANSACTION;` | |
| `UPDATE ingredients SET stock = stock - 1 WHERE id = 9;` | |
| | `UPDATE ingredients SET stock = stock - 1 WHERE id = 9;` és vár… |
| `COMMIT;` | …most lefut |

Ha az első nagyon sokáig nem végez, a második feladja (alapból 50 másodperc után):

```text
ERROR 1205: Lock wait timeout exceeded; try restarting transaction
```

## 14.5. Izolációs szintek

Mennyire lásson egy tranzakció a többi munkájába? Minél szigorúbb az elkülönítés, annál kevesebb a meglepetés, és annál több a várakozás.

| Szint | Piszkos olvasás | Nem ismételhető olvasás | Fantom sor |
|---|---|---|---|
| `READ UNCOMMITTED` | lehet | lehet | lehet |
| `READ COMMITTED` | nem | lehet | lehet |
| `REPEATABLE READ` | nem | nem | lehet * |
| `SERIALIZABLE` | nem | nem | nem |

- **Piszkos olvasás:** olyat látsz, amit a másik még nem véglegesített, és lehet, hogy vissza is von.
- **Nem ismételhető olvasás:** kétszer kérdezed le ugyanazt a sort, és közben megváltozott.
- **Fantom sor:** kétszer futtatod ugyanazt a feltételt, és közben új sor jelent meg.

A **MySQL alapbeállítása a `REPEATABLE READ`**: az első olvasáskor pillanatkép készül, és a tranzakció végéig abból olvasol. *(A sima `SELECT` itt emiatt fantom sort sem lát.) Az **SQL Serveré a `READ COMMITTED`**. Ugyanaz a program a két szerveren emiatt másképp viselkedhet.

A MariaDB újabb kiadásai (11.6 óta) ezen a szinten szigorúbbak: ha a pillanatképed óta valaki más módosította a sort, a te `UPDATE`-ed nem felülírja, hanem hibát kap, és a tranzakciót újra kell kezdeni:

```text
ERROR 1020: Record has changed since last read in table 'ingredients'; try restarting transaction
```

A régebbi MariaDB (a XAMPP-é is) és a MySQL ilyenkor szó nélkül módosít.

Beállítása egy tranzakcióra: `SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;`, a `START TRANSACTION` előtt. A legtöbb programban az alapbeállítás jó; azt kell tudnod, hogy van ilyen, és hogy a `SELECT` után írt `UPDATE` ettől még nem biztonságos.

## 14.6. Holtpont

Az első tranzakció lefoglalta a lisztet, és a cukorra vár. A második lefoglalta a cukrot, és a lisztre vár. Ez a **holtpont** (deadlock):

```mermaid
flowchart LR
    T1["1. tranzakció<br>fogja: liszt"] -->|"vár rá: cukor"| T2["2. tranzakció<br>fogja: cukor"]
    T2 -->|"vár rá: liszt"| T1
```

A szerver észreveszi, és az egyiket feláldozza, hogy a másik mehessen:

```text
ERROR 1213: Deadlock found when trying to get lock; try restarting transaction
```

Ez nem adathiba. A visszavont tranzakciót **újra kell indítani**, ahogy az üzenet is mondja. Megelőzni így lehet:

- mindenki **ugyanabban a sorrendben** foglaljon (például `id` szerint növekvőben),
- a tranzakció legyen **rövid**: előbb számolj ki mindent, és csak utána nyisd meg,
- **soha ne várj benne felhasználóra** vagy hálózati hívásra.

### Teljes tábla zárolása

Létezik `LOCK TABLES` is: `WRITE` módban más se nem olvassa, se nem írja a táblát, `READ` módban írni nem lehet.

```sql
LOCK TABLES customers WRITE;
UPDATE customers SET city = 'Vác' WHERE id = 12;
UNLOCK TABLES;
```

Amíg tart, csak a felsorolt táblákhoz nyúlhatsz. Karbantartáskor, nagy átalakításnál hasznos, egy működő programban szinte soha: mindenkit megállít.

> **Háttér: tranzakció papíron**
>
> Az ötlet régebbi, mint a számítógép: a kettős könyvvitelben minden tétel két helyen szerepel, és csak együtt érvényes. Az adatbázisos változatot az 1970-es években Jim Gray dolgozta ki az IBM-nél. Az ACID betűszót 1983-ban Theo Härder és Andreas Reuter alkotta meg, tréfásan talán arra is utalva, hogy a savpróba mutatja meg, igazi-e az arany. Gray 1998-ban Turing-díjat kapott, főleg a tranzakciókért. Minden bankkártyás fizetésnél az ő munkáját használod.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Kezdés | `START TRANSACTION` | `BEGIN TRANSACTION` | `BEGIN` |
| Alap izoláció | `REPEATABLE READ` | `READ COMMITTED` | egyszerre csak egy író van, `SERIALIZABLE` |
| Sor lefoglalása | `SELECT … FOR UPDATE` | `SELECT … FROM t WITH (UPDLOCK)` | `BEGIN IMMEDIATE` |
| `CREATE TABLE` visszavonható | nem | igen | igen |
| Mentési pont | `SAVEPOINT a` | `SAVE TRANSACTION a` | `SAVEPOINT a` |

SQL Serverben egy hiba **nem** mindig vonja vissza az egész tranzakciót. Írd a szkript elejére: `SET XACT_ABORT ON;`, és akkor igen.

## Összefoglalás

- Ami összetartozik, `START TRANSACTION` és `COMMIT` közé kerül.
- A szerkezetet módosító utasítások MySQL-ben mindent véglegesítenek.
- Készletlevonás: `UPDATE … WHERE stock >= …`, és nézd meg az érintett sorok számát.
- A holtpont normális jelenség: újrapróbálni kell.

Ismétléshez: [MySQL: tranzakciók](https://dev.mysql.com/doc/refman/8.4/en/commit.html), [implicit commit](https://dev.mysql.com/doc/refman/8.4/en/implicit-commit.html), [izolációs szintek](https://dev.mysql.com/doc/refman/8.4/en/innodb-transaction-isolation-levels.html).

## Mi történik?

1. `START TRANSACTION`, két `INSERT`, aztán bezárod a VS Code-ot.
2. Tranzakcióban beszúrsz egy vevőt, megkapja a 21-es azonosítót, majd `ROLLBACK`. Mi lesz a következő vevő azonosítója?
3. Az első ablakban nyitott tranzakció van egy módosítással. A másodikban `SELECT`-tel kérdezed ugyanazt a sort. Vár, vagy választ kap? Melyik értéket?
4. A 14.1. rendelésében a termék azonosítóját elírod: 99. Az `INSERT` hibát ad, te viszont `COMMIT`-olsz. Mi marad az adatbázisban?

## Gyakorló feladatok

1. Írj szkriptet, amely egy lemondott rendelést úgy töröl, hogy a hozzávalók visszakerülnek a készletbe. Egy tranzakcióban.
2. Két dolgozó műszakot cserél. Tervezz hozzá egyszerű táblát, és írd meg a cserét úgy, hogy egy pillanatig se legyen üres műszak.
3. Két ablakkal idézz elő holtpontot az `ingredients` táblán. Írd le pontosan a lépések sorrendjét.
4. Két ablakkal mutasd meg a `REPEATABLE READ` és a `READ COMMITTED` különbségét ugyanazon a soron.

---

# 15. Nézet, függvény, eljárás, trigger

| | |
|---|---|
| **Témakör** | `VIEW`, `CREATE FUNCTION`, `CREATE PROCEDURE`, paraméterek, változók, `IF`, hibajelzés, `TRIGGER`, módosítás és törlés, mikor érdemes használni |
| **Előfeltétel** | 7., 9. és 14. fejezet |
| **Becsült idő** | 4–5 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

Az adatbázisban nemcsak adat lehet, hanem kód is. Négyféle, a legegyszerűbbel kezdjük.

## 15.1. Nézet: elmentett lekérdezés

A rendelések értékét már sokszor kiszámoltuk, mindig ugyanazzal a három `JOIN`-nal. A **nézet** (view) nevet ad neki:

```sql
CREATE VIEW order_summary AS
SELECT o.id,
       o.ordered_at,
       o.status,
       COALESCE(c.name, 'pultnál') AS customer,
       COUNT(*) AS items,
       SUM(oi.quantity * oi.unit_price) AS total
FROM orders o
JOIN order_items oi ON oi.order_id = o.id
LEFT JOIN customers c ON c.id = o.customer_id
GROUP BY o.id, o.ordered_at, o.status, c.name;
```

Innentől úgy használod, mint egy táblát:

```sql
SELECT id, customer, items, total
FROM order_summary
WHERE total > 15000
ORDER BY total DESC;
```

| id | customer | items | total |
|---:|---|---:|---:|
| 54 | Kiss Anna | 3 | 20860 |
| 44 | Varga Eszter | 3 | 20130 |
| 14 | Kiss Anna | 5 | 20110 |
| 16 | Kiss Anna | 4 | 17780 |
| 36 | Kovács Dóra | 3 | 17580 |
| 25 | Rácz Botond | 5 | 16770 |
| 20 | Kovács Dóra | 4 | 15720 |

A nézet nem tárol adatot, minden lekérdezéskor újra lefut, tehát mindig friss. Mire jó?

- **Rövidít:** a bonyolult rész egyszer van megírva, egy helyen.
- **Elrejt:** készíthetsz `public_employees` nézetet a fizetés oszlopa nélkül, és a program csak ahhoz kap jogot.
- **Véd a változástól:** ha átszervezed a táblákat, a nézet neve és oszlopai maradhatnak.

Amire **nem** jó: gyorsabb nem lesz tőle semmi. És a nézetre épülő nézetre épülő nézetet egy idő után senki nem érti.

Módosítás: `CREATE OR REPLACE VIEW order_summary AS …`. Törlés: `DROP VIEW order_summary;`.

## 15.2. Függvény: érték, amelyet te számolsz

Beépített függvényeket már használtál. Sajátot is írhatsz:

```sql
DELIMITER //

CREATE FUNCTION order_total(p_order_id INT)
RETURNS INT
READS SQL DATA
BEGIN
    DECLARE v_total INT;

    SELECT SUM(quantity * unit_price)
    INTO v_total
    FROM order_items
    WHERE order_id = p_order_id;

    RETURN COALESCE(v_total, 0);
END //

DELIMITER ;
```

```sql
SELECT id, status, order_total(id) AS total
FROM orders
WHERE id IN (54, 59, 60)
ORDER BY id;
```

| id | status | total |
|---:|---|---:|
| 54 | átvett | 20860 |
| 59 | új | 640 |
| 60 | új | 3360 |

Mi van benne?

- **`DELIMITER //`**: a függvény belsejében is van pontosvessző. Ha a kliens az elsőnél elküldené, fél függvény érkezne a szerverre. Ezért átmenetileg a `//` lesz az utasítás vége. Ez nem SQL, hanem a kliensprogramnak szóló utasítás. A VS Code-ban az egész részt jelöld ki, a két `DELIMITER` sorral együtt, úgy futtasd; a piros aláhúzással ne törődj.
- **`p_`, `v_`**: szokás, hogy a paraméter és a változó neve ne keveredjen az oszlopnevekkel. Ha a paramétert is `order_id`-nek hívnád, az `order_id = order_id` minden sorra igaz lenne.
- **`DECLARE`** változót hoz létre, a `SELECT … INTO` ebbe ír.
- **`READS SQL DATA`**: megmondja, hogy a függvény olvas az adatokból, de nem módosít. A tisztán számoló függvényé `DETERMINISTIC`.

> **Vigyázz: soronként fut.** A fenti függvény minden rendelésre külön lekérdezés. Hatvannál észrevehetetlen, hatvanezernél fájdalmas. Listához a nézet vagy a `JOIN` jobb.

Van elágazás is. Kedvezmény a törzsvevőknek:

```sql
DELIMITER //

CREATE FUNCTION discount_percent(p_order_count INT)
RETURNS INT
DETERMINISTIC
BEGIN
    IF p_order_count >= 8 THEN
        RETURN 10;
    ELSEIF p_order_count >= 4 THEN
        RETURN 5;
    ELSE
        RETURN 0;
    END IF;
END //

DELIMITER ;
```

```sql
SELECT c.name, COUNT(o.id) AS orders, discount_percent(COUNT(o.id)) AS discount
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name
ORDER BY orders DESC, c.id;
```

| name | orders | discount |
|---|---:|---:|
| Kovács Dóra | 10 | 10 |
| Kiss Anna | 8 | 10 |
| Bíró Levente | 7 | 5 |
| Őri Péter | 4 | 5 |
| Tóth Milán | 4 | 5 |

*Összesen 20 sor, itt az első 5.*

## 15.3. Tárolt eljárás: több lépés egy néven

A függvény értéket ad vissza, és nem módosít. Az **eljárás** (stored procedure) tesz valamit, akár több lépésben. Az előző fejezet rendelésfelvétele:

```sql
DELIMITER //

CREATE PROCEDURE place_order(
    IN p_customer_id INT,
    IN p_employee_id INT,
    IN p_product_id INT,
    IN p_quantity INT,
    OUT p_order_id INT
)
BEGIN
    DECLARE v_price INT;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    SELECT price
    INTO v_price
    FROM products
    WHERE id = p_product_id AND is_available = TRUE;

    IF v_price IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Ez a termék most nem kapható.';
    END IF;

    START TRANSACTION;

    INSERT INTO orders (customer_id, employee_id, ordered_at)
    VALUES (p_customer_id, p_employee_id, NOW());

    SET p_order_id = LAST_INSERT_ID();

    INSERT INTO order_items (order_id, product_id, quantity, unit_price)
    VALUES (p_order_id, p_product_id, p_quantity, v_price);

    COMMIT;
END //

DELIMITER ;
```

```sql
CALL place_order(5, 6, 5, 2, @new_order);
SELECT @new_order AS order_id, order_total(@new_order) AS total;
```

| order_id | total |
|---:|---:|
| 61 | 1500 |

```sql
CALL place_order(5, 6, 26, 1, @new_order);
```

```text
ERROR 1644: Ez a termék most nem kapható.
```

- `IN`: bemenő paraméter, `OUT`: kimenő. A `@new_order` a te kapcsolatod változója, ebbe kerül az eredmény.
- A `SIGNAL` saját hibát dob; a program ugyanúgy elkapja, mint a szerver többi hibáját.
- Az `EXIT HANDLER` hiba esetén visszavonja a tranzakciót, a `RESIGNAL` pedig továbbadja a hibát. Enélkül a hívó azt hinné, minden rendben.

Listázás: `SHOW PROCEDURE STATUS WHERE Db = 'pastry_shop';`. Módosítani MySQL-ben a törzsét nem lehet: `DROP PROCEDURE IF EXISTS place_order;`, és újra létre kell hozni.

## 15.4. Trigger: ha ez történik, tedd meg azt is

A **trigger** magától fut le, amikor egy táblába beszúrnak, módosítanak vagy törölnek. Legjobb felhasználása a naplózás. Ki akarjuk deríteni, mikor mennyi volt egy termék ára:

```sql
CREATE TABLE price_changes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    product_id INT NOT NULL,
    old_price INT NOT NULL,
    new_price INT NOT NULL,
    changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE CASCADE
);

DELIMITER //

CREATE TRIGGER trg_products_price_log
AFTER UPDATE ON products
FOR EACH ROW
BEGIN
    IF NEW.price <> OLD.price THEN
        INSERT INTO price_changes (product_id, old_price, new_price)
        VALUES (NEW.id, OLD.price, NEW.price);
    END IF;
END //

DELIMITER ;
```

```sql
UPDATE products SET price = price + 30 WHERE category_id = 5;
UPDATE products SET description = 'frissen facsarva' WHERE id = 26;
SELECT product_id, old_price, new_price FROM price_changes ORDER BY product_id;
```

| product_id | old_price | new_price |
|---:|---:|---:|
| 24 | 590 | 620 |
| 25 | 890 | 920 |
| 26 | 790 | 820 |

- `BEFORE` vagy `AFTER`, és `INSERT`, `UPDATE` vagy `DELETE`: hat lehetőség.
- `OLD` a régi sor, `NEW` az új. Beszúrásnál nincs `OLD`, törlésnél nincs `NEW`.
- `BEFORE` triggerben a `NEW` értékei módosíthatók: `SET NEW.email = LOWER(NEW.email);`.
- A leírás módosítása nem került a naplóba, erre való az `IF`.

> **Vigyázz: a trigger láthatatlan.** Valaki lefuttat egy `UPDATE`-et, és egy másik tábla is megváltozik, amiről a kódban szó sincs. Órákig lehet keresni, mi csinálta. Naplózásra jó. Üzleti szabályt, levonást, számolást csak akkor tegyél bele, ha mindenki tud róla, és dokumentálva van. Megnézni: `SHOW TRIGGERS;`

## 15.5. Az adatbázisban vagy a programban?

Örök vita, egyszerű választ nem fogsz kapni rá. A mai szokás:

| Az adatbázisba | A programba |
|---|---|
| megkötések (`CHECK`, `UNIQUE`, idegen kulcs) | üzleti szabályok (kedvezmény, jogosultság) |
| nézet, ha többen használják ugyanazt a lekérdezést | ami gyakran változik |
| naplózó trigger | amit tesztelni akarsz |
| eljárás tömeges, éjszakai feldolgozáshoz | ami más rendszerekkel is beszél |

A programkód Gitben van, tesztelhető, hibakereshető, és egy másik adatbázisra is átvihető. Régebbi vállalati rendszerekben viszont több ezer tárolt eljárással találkozhatsz, és jó okuk volt rá: egy helyen volt a logika, minden program ugyanazt használta. Érteni kell mindkettőt.

> **Háttér: a túl okos adatbázis**
>
> A tárolt eljárás az 1980-as évek végén lett divat, elsőként a Sybase kínálta. Akkoriban a program minden felhasználó gépén külön telepítve volt, a hálózat lassú: olcsóbb volt egyszer elküldeni egy eljárás nevét, mint húsz lekérdezést. A Sybase kódjából lett a Microsoft SQL Server, a nyelve ma is a Transact-SQL. Amikor a webes alkalmazásokkal a program is a szerverre költözött, az ok nagy része megszűnt, a szokás viszont sok helyen maradt.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Nézet | van | van, `CREATE OR ALTER VIEW` | van |
| Függvény, eljárás | van | van | **nincs**, a programban írod |
| Hívás | `CALL place_order(…)` | `EXEC place_order …` | – |
| Trigger | soronként (`FOR EACH ROW`) | **utasításonként**; az `inserted`, `deleted` táblák | soronként |
| Kötegek elválasztása | `DELIMITER` | `GO` | – |
| Saját hiba | `SIGNAL` | `THROW 50000, N'…', 1` | `RAISE(ABORT, '…')`, triggerben |

SQL Serverben a trigger egyszer fut le az egész `UPDATE`-re, akkor is, ha száz sort érint. A két táblát ezért össze kell kapcsolni:

```sql
CREATE TABLE price_changes (
    id INT IDENTITY(1,1) PRIMARY KEY,
    product_id INT NOT NULL,
    old_price INT NOT NULL,
    new_price INT NOT NULL,
    changed_at DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);
GO
CREATE TRIGGER trg_products_price_log ON products
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO price_changes (product_id, old_price, new_price)
    SELECT i.id, d.price, i.price
    FROM inserted i
    JOIN deleted d ON d.id = i.id
    WHERE i.price <> d.price;
END;
GO
```

```sql
UPDATE products SET price = price + 30 WHERE category_id = 5;
SELECT product_id, old_price, new_price FROM price_changes ORDER BY product_id;
```

| product_id | old_price | new_price |
|---:|---:|---:|
| 24 | 590 | 620 |
| 25 | 890 | 920 |
| 26 | 790 | 820 |

A függvény T-SQL-ben:

```sql
CREATE OR ALTER FUNCTION dbo.order_total(@order_id INT)
RETURNS INT
AS
BEGIN
    RETURN COALESCE(
        (SELECT SUM(quantity * unit_price) FROM order_items WHERE order_id = @order_id),
        0);
END;
GO
```

```sql
SELECT id, dbo.order_total(id) AS total
FROM orders
WHERE id = 54;
```

| id | total |
|---:|---:|
| 54 | 20860 |

## Összefoglalás

- Nézet: elmentett `SELECT`, adatot nem tárol.
- Függvény: értéket ad. Eljárás: tesz valamit, `CALL`-lal hívod.
- Trigger: magától fut. Naplózásra jó, meglepetésnek rossz.
- MySQL-ben a `DELIMITER` a kliensnek szól.

Ismétléshez: [CREATE VIEW](https://dev.mysql.com/doc/refman/8.4/en/create-view.html), [CREATE PROCEDURE, FUNCTION](https://dev.mysql.com/doc/refman/8.4/en/create-procedure.html), [triggerek](https://dev.mysql.com/doc/refman/8.4/en/triggers.html).

## Mi történik?

1. Módosítod egy termék árát, majd lekérdezed az `order_summary` nézetet. Megváltozik a régi rendelések összege?
2. A `DELIMITER` sorok nélkül futtatod a `CREATE FUNCTION`-t. Hol áll meg?
3. `UPDATE products SET price = price;` Hány sor kerül a naplóba?
4. A trigger belsejében hiba történik. Mi lesz az eredeti `UPDATE`-tel?

## Gyakorló feladatok

1. Nézet `menu` néven: kapható termékek, kategória neve, ár, allergének vesszővel felsorolva.
2. Függvény `full_price(p_product_id, p_quantity)`: 10 darabtól 5, 20 darabtól 10 százalék kedvezménnyel.
3. Eljárás `raise_prices(p_category_id, p_percent)`: egy kategória árait emeli, tíz forintra kerekítve. Dobjon hibát, ha a százalék 0-nál kisebb vagy 50-nél nagyobb.
4. Trigger, amely megakadályozza, hogy egy `átvett` rendelés tételeit módosítsák.
5. Bővítsd az eljárást: a készletből is vonja le a hozzávalókat, és ha valamelyik nem elég, ne rögzítse a rendelést. (A készlet két tizedesre kerekít, mint a 9. fejezet 8. feladatában.)

---

# 16. Felhasználók, jogok, SQL-injekció

| | |
|---|---|
| **Témakör** | `root` és a többiek, `CREATE USER`, `GRANT`, `REVOKE`, `SHOW GRANTS`, szerepkörök, a legkisebb jog elve, SQL-injekció, jelszavak és személyes adatok |
| **Előfeltétel** | 9. és 15. fejezet |
| **Becsült idő** | 2–3 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

Eddig `root`-ként dolgoztál, jelszó nélkül. A `root` mindent megtehet: egy elgépelt mondattal az összes adatbázist törölheti. A saját gépeden ez rendben van. Éles szerveren egyetlen program sem csatlakozhat így.

## 16.1. Felhasználó és jog

A pultosok programja termékeket olvas és rendeléseket rögzít. Fizetést ne lásson, terméket ne töröljön.

```sql
CREATE USER 'pultos'@'localhost' IDENTIFIED BY 'Habos-Kremes-26';

GRANT SELECT ON pastry_shop.products TO 'pultos'@'localhost';
GRANT SELECT, INSERT, UPDATE ON pastry_shop.orders TO 'pultos'@'localhost';
GRANT SELECT, INSERT ON pastry_shop.order_items TO 'pultos'@'localhost';
```

A felhasználó neve két részből áll: ki, és **honnan**. A `'pultos'@'localhost'` csak erről a gépről léphet be, a `'pultos'@'%'` bárhonnan. A kettő két külön felhasználó, külön jelszóval és jogokkal.

A `GRANT` olvasható mondatként: *add meg ezt a jogot, ezen a táblán, ennek a felhasználónak*. A `pastry_shop.*` az egész adatbázist jelentené.

Mit kapott?

```sql
SHOW GRANTS FOR 'pultos'@'localhost';
```

| Grants for pultos@localhost |
|---|
| GRANT USAGE ON *.* TO `pultos`@`localhost` IDENTIFIED BY PASSWORD '*673CC629DD38DC3012CF7BE09CDB7BC4327E144E' |
| GRANT SELECT, INSERT, UPDATE ON `pastry_shop`.`orders` TO `pultos`@`localhost` |
| GRANT SELECT, INSERT ON `pastry_shop`.`order_items` TO `pultos`@`localhost` |
| GRANT SELECT ON `pastry_shop`.`products` TO `pultos`@`localhost` |

Az első sor (`USAGE`) annyit jelent, hogy beléphet, de önmagában semmit sem tehet. A hosszú kód a jelszó lenyomata, nem maga a jelszó. Ha `pultos`-ként csatlakozol, és rendelést akarsz törölni:

```text
ERROR 1142: DELETE command denied to user 'pultos'@'localhost' for table `pastry_shop`.`orders`
```

Visszavonni a `REVOKE` tud, törölni a `DROP USER`:

```sql
REVOKE UPDATE ON pastry_shop.orders FROM 'pultos'@'localhost';
```

Jelszócsere: `ALTER USER 'pultos'@'localhost' IDENTIFIED BY '…';`

## 16.2. Szerepkörök

Ha húsz pultos van, húszszor kellene kiadni ugyanazokat a jogokat. A **szerepkör** (role) egy névre gyűjti őket:

```sql
CREATE ROLE counter_staff;
GRANT SELECT ON pastry_shop.products TO counter_staff;
GRANT SELECT, INSERT ON pastry_shop.orders TO counter_staff;

GRANT counter_staff TO 'pultos'@'localhost';
```

Ettől még belépéskor nem lesz aktív. Alapértelmezetté kell tenni, és ezt a két rendszer kicsit másképp írja:

| | |
|---|---|
| MariaDB | `SET DEFAULT ROLE counter_staff FOR 'pultos'@'localhost';` |
| MySQL 8 | `SET DEFAULT ROLE counter_staff TO 'pultos'@'localhost';` |

```sql
DROP USER 'pultos'@'localhost';
DROP ROLE counter_staff;
```

## 16.3. A legkisebb jog elve

Mindenki, ember és program, **csak annyi jogot kapjon, amennyi a dolgához kell** (principle of least privilege). Egy szokásos felosztás:

| Felhasználó | Jogok |
|---|---|
| a program | `SELECT`, `INSERT`, `UPDATE`, `DELETE` a saját adatbázisán |
| kimutatások | `SELECT`, lehetőleg csak nézeteken |
| mentés | `SELECT`, `LOCK TABLES`, `SHOW VIEW`, `TRIGGER` |
| telepítő, migráció | `CREATE`, `ALTER`, `DROP` is |
| `root` | csak a szerver gazdája, csak helyben |

Ha a programot feltörik, a támadó annyit tehet, amennyit a program. Ha a program `root`, mindent.

A szervert is érdemes elzárni. Ha csak a saját gépedről használod, a `my.ini` `[mysqld]` része alá írd be (rendszergazdaként indított szerkesztővel, 9.6.), majd indítsd újra a szolgáltatást:

```text
bind-address=127.0.0.1
```

Ettől kezdve a hálózatról senki nem éri el, akármilyen jelszava van. Éles szerveren, ahová más gépről is csatlakoznak, ugyanezt a tűzfal szabályozza.

## 16.4. SQL-injekció

A bejelentkező űrlap a beírt nevet beleilleszti a lekérdezésbe:

```csharp
// ROSSZ: így soha ne csináld
command.CommandText = "SELECT id FROM users WHERE name = '" + txtName.Text + "'";
```

Amíg mindenki rendesen ír, jó. Aztán valaki ezt írja a mezőbe: `' OR '1' = '1`. A szerverhez ez érkezik:

```sql
SELECT id, name FROM customers WHERE name = '' OR '1' = '1';
```

| id | name |
|---:|---|
| 1 | Kiss Anna |
| 2 | Nagy Balázs |

*Összesen 20 sor, itt az első 2.*

A feltétel mindig igaz, és megkapja **az összes** vevőt. Ez az **SQL-injekció** (SQL-befecskendezés, SQL injection): a felhasználó által beírt szöveg adatból utasítássá válik. Ugyanígy lehet törölni, módosítani, más táblák tartalmát kiolvasni. De rossz szándék sem kell hozzá: egy *O'Hara* nevű vevő aposztrófja ugyanúgy elrontja a lekérdezést.

A védekezés egyetlen szó: **paraméter**.

```csharp
command.CommandText = "SELECT id FROM users WHERE name = @name;";
command.Parameters.AddWithValue("@name", txtName.Text);
```

A lekérdezés szövege és az érték külön utazik. A szerver az értéket soha nem értelmezi SQL-ként, bármi van benne. Nem kell hozzá szűrni, aposztrófot duplázni, tiltólistát vezetni.

Két dolog, amire a paraméter nem jó:

- **Tábla- és oszlopnév** nem lehet paraméter. Ha a felhasználó választja ki, mi szerint rendezzen, a választását egy **megengedett listából** fordítsd le oszlopnévre.
- A `LIKE` jelei: a `%` a paraméterben is helyettesítő karakter marad. Ez nem támadás, csak furcsa találatokat ad.

Az Entity Framework és a LINQ magától paraméterez. A `FromSqlRaw` összefűzött szöveggel viszont ugyanolyan veszélyes, mint a fenti példa.

> **Háttér: a kis Bobby Tables**
>
> Az xkcd képregény [egyik leghíresebb része](https://xkcd.com/327/) 2007-ből: az iskola felhívja az anyukát, hogy elveszett az egész éves tanulónyilvántartás. „Tényleg így hívják a fiát: Robert'); DROP TABLE Students;-- ?” „Igen. Mi csak Bobby Tablesnek szólítjuk.” A fejlesztők azóta ezen a néven emlegetik a hibát, sőt a [bobby-tables.com](https://bobby-tables.com/) oldal nyelvenként összegyűjti, hogyan kell paraméterezni. Az SQL-injekció elsőként 1998-ban került nyilvánosságra, és az OWASP biztonsági listáján az injekciós hibák azóta is ott vannak. Pedig két sor kód kivédi.

## 16.5. Jelszó és személyes adat

**Jelszót soha ne tárolj olvashatóan**, és titkosítva se, mert ami visszafejthető, azt vissza is fejtik. Csak a **lenyomatát** (hash) tárold, erre való, lassú algoritmussal: Argon2, bcrypt, PBKDF2. Belépéskor a beírt jelszó lenyomatát hasonlítod össze a tárolttal. ASP.NET Core-ban az Identity ezt megcsinálja helyetted; ha lehet, ne írj sajátot.

**Személyes adatból annyit tárolj, amennyi kell**, és addig, ameddig kell. Születési dátumot csak akkor kérj, ha használod is. A tesztadatbázisba soha ne valódi vevők kerüljenek: a mintaadatbázisban ezért van minden cím az `example.com` alatt, amelyet kifejezetten példáknak tartanak fenn.

**A kapcsolati adatok ne kerüljenek a Gitbe.** Jelszó a kódban, feltöltve egy nyilvános repóba: percek alatt megtalálják, erre programok vannak. ASP.NET Core-ban fejlesztéskor a *user secrets*, éles gépen környezeti változó a helye.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Ki léphet be? | felhasználó, jelszóval | Windows-felhasználó (LocalDB: ez az alap), vagy SQL-bejelentkezés | aki a fájlt olvasni tudja |
| Felhasználó | `CREATE USER` | `CREATE LOGIN` a szerverre, `CREATE USER` az adatbázisba | nincs |
| Jogok | `GRANT … TO` | `GRANT … TO`, és van `DENY` is | nincs, a fájlrendszer jogai |
| Szerepkör | `CREATE ROLE` | `CREATE ROLE`, `ALTER ROLE … ADD MEMBER` | nincs |

SQLite-nál a fájl maga az adatbázis: aki lemásolja, mindent visz. Érzékeny adatot ezért titkosítás nélkül ne tegyél bele.

## Összefoglalás

- A program ne `root`-ként csatlakozzon.
- `GRANT` ad, `REVOKE` elvesz, `SHOW GRANTS` megmutat.
- Felhasználótól jövő érték **mindig** paraméter.
- Jelszó helyett lenyomat, kapcsolati adat a kódon kívül.

Ismétléshez: [MySQL: jogosultságok](https://dev.mysql.com/doc/refman/8.4/en/privilege-system.html), [szerepkörök](https://dev.mysql.com/doc/refman/8.4/en/roles.html), [OWASP: SQL-injekció](https://community.owasp.org/attacks/SQL_Injection).

## Gyakorló feladatok

1. Hozd létre újra a 15.1. rész `order_summary` nézetét (az újratöltés eldobta), és egy `reporter` felhasználót, aki csak ezt olvashatja. Lépj be vele, és próbáld ki, hogy a `customers` táblát tényleg nem látja-e.
2. A könyvelő a dolgozók nevét és fizetését látja, de nem módosíthatja. Hogyan oldod meg nézettel?
3. Írd be a 16.4. rossz lekérdezésébe, mit gépelne be valaki, hogy csak a budapesti vevőket kapja meg. Aztán írd át paraméteresre, és próbáld ki ugyanazt a szöveget.
4. Nézd meg a legutóbbi programodat: van benne összefűzött SQL? Javítsd ki.

---

# 17. Mentés és helyreállítás

| | |
|---|---|
| **Témakör** | logikai és fizikai mentés, `mariadb-dump`, visszatöltés, teljes, különbségi és növekményes mentés, bináris napló, időponthoz kötött helyreállítás, mentési szokások |
| **Előfeltétel** | 9. fejezet |
| **Becsült idő** | 2–3 tanóra |

Egy adatbázist háromféleképpen lehet elveszíteni: elromlik a gép, valaki elront valamit, vagy valaki szándékosan tönkreteszi. Mindháromra ugyanaz a válasz. A mentés unalmas, amíg nincs rá szükség, és felbecsülhetetlen azon az egy napon, amikor van.

## 17.1. Dump: az adatbázis egy szövegfájlban

A **dump** egy SQL-szkript: `CREATE TABLE` és `INSERT` utasítások, amelyekből az egész adatbázis újra felépíthető. Pontosan olyan, mint a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql), amellyel a jegyzetet kezdted. Ha beadandó projekthez vagy vizsgamunkához adatbázist kérnek, ezt kell mellékelni.

A dumpot a szerverrel együtt települő parancssori program készíti. Nyiss egy terminált a MariaDB `bin` mappájában (`C:\Program Files\MariaDB 12.3\bin`, a szám a verziódtól függ). PowerShellben az aktuális mappa programja elé `.\` kell: `.\mariadb-dump`. A mentés helyét, a `C:\backup` mappát előbb hozd létre, a program nem teszi meg helyetted.

```text
mariadb-dump -u root --single-transaction --routines --triggers --default-character-set=utf8mb4 --databases pastry_shop --result-file=C:\backup\pastry-shop-2026-12-22.sql
```

| Kapcsoló | Miért? |
|---|---|
| `--single-transaction` | egyetlen pillanat állapotát menti, és közben mások dolgozhatnak |
| `--routines` | a függvények és eljárások is bekerülnek; enélkül kimaradnak |
| `--triggers` | a triggerek is; ez alapból be van kapcsolva |
| `--databases` | `CREATE DATABASE` és `USE` is lesz benne |
| `--result-file` | ezzel írd ki, ne `>` jellel: a PowerShell a `>`-nél átkódolhatja a szöveget, és elromlanak az ékezetek |

> **Jó tudni: régi nevek.** A MySQL-ben és a XAMPP-ban ugyanezek a programok `mysql`, `mysqldump` és `mysqlbinlog` néven vannak meg, a kapcsolóik azonosak. A XAMPP-ban a `C:\xampp\mysql\bin` mappában keresd őket. Ha phpMyAdminnal mentesz (*Exportálás*), az *Egyéni* módban pipáld be a `CREATE DATABASE` utasítást is.

**Visszatöltés** a DBCode-ban: nyisd meg a fájlt, és futtasd, mint a cukrászda szkriptjét. Parancssorból:

```text
mariadb -u root --default-character-set=utf8mb4 -e "source C:/backup/pastry-shop-2026-12-22.sql"
```

A visszatöltés a dumpban szereplő táblákat eldobja és újra létrehozza. Ami a mentés óta történt, elvész.

> **Vigyázz: a fájlok másolása nem mentés.** Csábító lemásolni a szerver `data` mappájából a `pastry_shop` almappát. Az InnoDB azonban az adatok egy részét a közös `ibdata1` és naplófájlokban tartja, így a mappa önmagában nem állítható vissza. Ha a szerver elromlik, az emberek többsége itt jön rá, hogy nincs mentése. Fájlszinten csak a **teljes** `data` mappa másolata jó, és csak akkor, ha a szerver le van állítva.

## 17.2. Mennyit mentünk egyszerre?

Egy több száz gigabájtos adatbázist nem lehet óránként teljesen elmenteni.

| Mentés | Mit tartalmaz? | Visszaállításhoz kell |
|---|---|---|
| **teljes** (full) | mindent | csak ez |
| **különbségi** (differential) | ami az utolsó **teljes** óta változott | a teljes és az utolsó különbségi |
| **növekményes** (incremental) | ami az utolsó **bármilyen** mentés óta változott | a teljes és az összes azóta készült, sorban |

```mermaid
flowchart LR
    subgraph K["Különbségi"]
        direction LR
        KV["V: teljes"] --> KH["H"]
        KV --> KK["K"]
        KV --> KS["Sze"]
    end
    subgraph N["Növekményes"]
        direction LR
        NV["V: teljes"] --> NH["H"] --> NK["K"] --> NS["Sze"]
    end
```

A különbségi napról napra nő, viszont gyorsan visszaállítható. A növekményes mindig kicsi, de ha a láncból egy hiányzik, onnantól semmi sem jó.

## 17.3. Növekményes mentés: a bináris napló

A MySQL növekményes mentése a **bináris napló** (binary log): a szerver minden módosítást sorban felír bele. A MySQL 8-ban alapból be van kapcsolva, a MariaDB-ben nincs. A `my.ini` `[mysqld]` részében kapcsolod be (rendszergazdaként indított szerkesztővel, 9.6.), utána a szolgáltatást újra kell indítani:

```text
log-bin=mysql-bin
server-id=1
```

Ezzel azt is meg lehet tenni, amit az éjszakai mentéssel nem: visszaállni **egy tetszőleges pillanatra**. Történjen ez:

1. Éjjel teljes mentés készült.
2. Reggel új vevőt vettek fel.
3. Délután valaki `WHERE` nélkül törölte az összes rendelési tételt.

Visszatöltjük az éjszakait, aztán lejátsszuk a naplót a törlésig, és ott megállunk. Előbb megkeressük a pontot:

```text
mariadb -u root -e "SHOW BINLOG EVENTS IN 'mysql-bin.000003'"

Pos  Event_type      End_log_pos  Info
343  Gtid            385          BEGIN GTID 0-1-24
385  Annotate_rows   0            INSERT INTO customers (name, city, …
502  Table_map       0            table_id: 29 (pastry_shop.customers)
574  Write_rows_v1   0            table_id: 29 flags: STMT_END_F
634  Xid             665          COMMIT
708  Gtid            750          BEGIN GTID 0-1-25
750  Annotate_rows   0            DELETE FROM order_items
796  Table_map       0            table_id: 31 (pastry_shop.order_items)
860  Delete_rows_v1  0            table_id: 31 flags: STMT_END_F
3443 Xid             3474         COMMIT
```

A napló nem az utasítást, hanem a **megváltozott sorokat** tárolja (`Write_rows`, `Delete_rows`), az eredeti utasítás az `Annotate_rows` sorban olvasható. A törlés tranzakciója a 708-as helyen kezdődik. A teljes mentés óta eddig kell visszajátszani:

```text
mariadb -u root -e "source full.sql"
mariadb-binlog --start-position=343 --stop-position=708 --result-file=replay.sql ..\data\mysql-bin.000003
mariadb -u root --default-character-set=utf8mb4 -e "source replay.sql"
```

A naplófájl a szerver `data` mappájában van, ezért kell elé az út, ha a `bin` mappából indítod a programot. Itt se használj `|` jelet a két program között: a PowerShell azzal is átkódolja a szöveget.

Kipróbáltuk: a 150 tétel újra megvan, és a reggeli új vevő is. Pozíció helyett időpont is megadható: `--stop-datetime="2026-12-22 14:59:00"`. Hogy a kezdőpont hol volt, azt a dump írja bele magába, ha a `--master-data=2` kapcsolóval készült.

## 17.4. A 3-2-1 szabály, és a legfontosabb, amit elfelejtenek

- **3** példány az adatból,
- **2** különböző eszközön,
- **1** közülük máshol: másik épületben vagy a felhőben.

A RAID, a tükrözött lemez és az automatikus szinkronizálás **nem mentés**. A `DELETE`-et is hűségesen lemásolják, a másodperc törtrésze alatt.

És a legfontosabb: **az a mentés, amelyiket még sosem töltöttél vissza, csak remény.** Időnként próbáld ki egy másik adatbázisba vagy gépre, és számold meg a sorokat. A GitLab esete a 9. fejezetből erről szólt: volt öt mentési módszerük, és egyik sem működött megbízhatóan.

> **Háttér: amikor a gyerek meg akarta nézni a filmet**
>
> 1998-ban a Pixarnál valaki véletlenül lefuttatott egy törlő parancsot a *Toy Story 2* gépén, és a figurák egymás után tűntek el a képernyőről. A mentésről kiderült, hogy egy ideje hibás, csak senki nem vette észre. A filmet az mentette meg, hogy Galyn Susman műszaki vezető kisbabája miatt otthonról is dolgozott, és volt nála egy másolat. A gépet takarókba csomagolva, a hátsó ülésen vitték vissza a stúdióba. Azóta is a mentésről szóló előadások kedvenc története.

## 17.5. Adatbázis átvitele másik szerverre

Ugyanolyan szerverre a dump jó. Régebbi MariaDB-re vagy MySQL-re, például egy iskolai XAMPP-ra, négy dolgon akadhat el:

| Mit látsz? | Miért? | Mit tegyél? |
|---|---|---|
| `Unknown command '\-'` | a dump első sorát (`/*M!999999\- …`) a régi `mysql` program nem érti | töröld ki az első sort |
| `1005 … errno: 121` vagy `1826 Duplicate foreign key constraint name '1'` | a név nélküli idegen kulcs neve az új MariaDB-ben táblánként `1`, `2`, a régiben és a MySQL-ben viszont az egész adatbázisban egyedi kell legyen | adj nevet az idegen kulcsoknak: `CONSTRAINT fk_products_categories …` |
| `1273 Unknown collation: 'utf8mb4_uca1400_ai_ci'` | rendezés megadása nélkül az új MariaDB ezt választja | a `CREATE DATABASE` végén add meg: `COLLATE utf8mb4_hungarian_ci` |
| ugyanez a hiba nézetnél, triggernél, eljárásnál | a dump a kapcsolat rendezését is kiírja | a fájlban cseréld le mindenhol `utf8mb4_unicode_ci`-re; MySQL 8-ba töltve a triggereknél a `NO_AUTO_CREATE_USER,` szót is töröld |

A cukrászda szkriptje ezért nevezi el az idegen kulcsait, és ezért adja meg a rendezést. Visszafelé, régiről újra, nincs ilyen gond.

**Más nyelvjárásra** a dump nem jó: a MySQL dumpja SQL Serveren az első `AUTO_INCREMENT`-nél megáll. Ilyenkor a szerkezetet kézzel írod át (az [A függelék](#a-függelék-nyelvjárás-szótár) segít), az adatokat pedig CSV-n vagy egy kis programon keresztül viszed. A mintaadatbázis ezért van meg három külön szkriptben.

## Más szerveren

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Szkript | `mariadb-dump`, `mysqldump` | SSMS: *Tasks → Generate Scripts*, adatokkal: *Schema and data* | `.dump` a parancssori programban |
| Teljes mentés | dump | `BACKUP DATABASE pastry_shop TO DISK = N'C:\backup\full.bak' WITH INIT` | a fájl másolata, vagy `VACUUM INTO 'copy.db'` |
| Különbségi | nincs beépítve | `BACKUP DATABASE … WITH DIFFERENTIAL` | nincs |
| Növekményes | bináris napló | tranzakciós napló: `BACKUP LOG` | nincs |
| Visszaállítás | a dump futtatása | `RESTORE DATABASE … FROM DISK` | a fájl visszamásolása |

SQLite-nál a fájlt csak akkor másold sima másolással, ha a program nem fut. A `VACUUM INTO` futás közben is biztonságos.

## Összefoglalás

- Dump: `mariadb-dump --single-transaction --routines --databases`, és `--result-file`.
- Teljes, különbségi, növekményes: a mérlegen a mentés és a visszaállítás ideje van.
- A bináris naplóval egy adott pillanatra is vissza lehet állni.
- Próbáld ki a visszatöltést, mielőtt szükség lenne rá.

Ismétléshez: [MySQL: mentés és helyreállítás](https://dev.mysql.com/doc/refman/8.4/en/backup-and-recovery.html), [mysqldump](https://dev.mysql.com/doc/refman/8.4/en/mysqldump.html).

## Gyakorló feladatok

1. Mentsd el a `pastry_shop`-ot, töröld az adatbázist, és töltsd vissza. Ellenőrizd a táblák sorainak számát és egy ékezetes nevet.
2. Töltsd be a dumpot `pastry_test` néven, hogy az eredeti megmaradjon. Mit kell átírni a fájlban?
3. Írj egy `.bat` vagy PowerShell-szkriptet, amely a mai dátummal ellátott nevű fájlba ment, és állítsd be a Windows Feladatütemezőjében, hogy minden este lefusson.
4. Egy iskola adatbázisa 2 GB, naponta 5 MB változik. Tervezz mentési rendet: mi, mikor, hová, meddig őrizve? Mennyi adat veszhet el legrosszabb esetben?

---

# 18. Adatbázis C#-ból

| | |
|---|---|
| **Témakör** | NuGet-csomag, kapcsolati szöveg, kapcsolat, parancs, olvasó, paraméter, tranzakció, hibakezelés, adatkezelő osztály, `DataGridView`, átállás másik szerverre, Entity Framework Core |
| **Előfeltétel** | 9., 14. és 16. fejezet, C# osztályok, listák, kivételkezelés |
| **Becsült idő** | 5–6 tanóra |

> **Kezdés előtt** futtasd le újra a [`pastry-shop-mysql.sql`](data/pastry-shop-mysql.sql) szkriptet. A kimenetek a frissen betöltött adatbázishoz tartoznak, és a szkript rögtön a `pastry_shop`-ot választja ki. Ha közben új kapcsolatot nyitsz: `USE pastry_shop;`.

Eddig te gépelted a lekérdezéseket. Most a programod fogja.

A fejezet két kis programról szól. Itt a lényeges részeket nézzük meg; a két teljes, megjegyzésekkel ellátott program a letölthető fájlok [`samples`](samples) mappájában van. Előbb próbáld meg magad összerakni, és akkor nyisd meg, ha elakadtál.

## 18.1. A csomag és a kapcsolat

A .NET minden adatbázishoz ugyanazt a mintát használja (**ADO.NET**), csak a csomag más. Új konzolalkalmazás, [`PastryConsole`](samples/PastryConsole) néven, .NET 10-zel, és a NuGet-csomagkezelőben a **MySqlConnector** (MariaDB-hez is ez kell).

| Szerver | Csomag | Osztályok |
|---|---|---|
| MySQL, MariaDB | `MySqlConnector` | `MySqlConnection`, `MySqlCommand`, `MySqlDataReader` |
| SQL Server | `Microsoft.Data.SqlClient` | `SqlConnection`, `SqlCommand`, `SqlDataReader` |
| SQLite | `Microsoft.Data.Sqlite` | `SqliteConnection`, `SqliteCommand`, `SqliteDataReader` |

A `Microsoft.Data.Sqlite` a .NET-tel együtt kap új verziót: .NET 10-es projekthez a legfrissebb **10.0**-s kiadását válaszd, akkor is, ha van már 11-es. A másik kettőből a legfrissebb jó.

A **kapcsolati szöveg** (connection string) mondja meg, hová és kiként csatlakozz:

```text
Server=localhost;Port=3306;Database=pastry_shop;User ID=root;Password=;
```

Ne feledd: ez csak a saját gépeden, tanuláshoz jó így (16. fejezet).

## 18.2. Lekérdezés

```mermaid
flowchart LR
    C["Connection<br>a vonal"] --> K["Command<br>a kérdés"] --> P["Parameters<br>az értékek"] --> R["DataReader<br>a válasz, soronként"]
```

Egy osztály tárolja az adatot, egy másik beszél az adatbázissal. Az utóbbi neve **repository**, vagyis adattár. A program többi része nem is tudja, hogy SQL van mögötte.

Az adatosztály a tábla egy sora. A `weight_g` lehet `NULL`, ezért `int?`:

```csharp
public class Product
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public int Price { get; init; }
    public int? WeightG { get; init; }
}
```

A `ProductRepository` a kapcsolati szöveget kapja meg, és metódusonként egy kérdésre válaszol. Az első azt adja vissza, mi kerül legalább ennyibe. A kapcsolat és a parancs:

```csharp
using MySqlConnection connection = new(connectionString);
connection.Open();

using MySqlCommand command = connection.CreateCommand();
command.CommandText = """
    SELECT id, name, price, weight_g
    FROM products
    WHERE price >= @minimumPrice
    ORDER BY price DESC, name;
    """;
command.Parameters.AddWithValue("@minimumPrice", minimumPrice);
```

Az olvasó egyszerre egy sort mutat. A `Read()` a következőre lép, és `false`-t ad, ha elfogytak:

```csharp
using MySqlDataReader reader = command.ExecuteReader();
while (reader.Read())
{
    products.Add(new Product
    {
        Id = reader.GetInt32("id"),
        Name = reader.GetString("name"),
        Price = reader.GetInt32("price"),
        WeightG = reader.IsDBNull(reader.GetOrdinal("weight_g"))
            ? null
            : reader.GetInt32("weight_g")
    });
}
```

A teljes metódus: [`ProductRepository.cs`, 10–45. sor](samples/PastryConsole/ProductRepository.cs#L10-L45).

Három módja van a futtatásnak, a kérdéstől függ, melyik kell:

| Metódus | Mikor? | Mit ad? | Példa |
|---|---|---|---|
| `ExecuteReader()` | több sort vársz | olvasót, amelyen soronként lépkedsz | `GetByMinimumPrice` |
| `ExecuteScalar()` | egyetlen értéket vársz (`COUNT`, `MAX`) | az első sor első oszlopát, `object`-ként | [`ProductRepository.cs`, 48–58. sor](samples/PastryConsole/ProductRepository.cs#L48-L58) |
| `ExecuteNonQuery()` | módosítasz | az érintett sorok számát | [`ProductRepository.cs`, 62–73. sor](samples/PastryConsole/ProductRepository.cs#L62-L73) |

Figyeld meg:

- **`using`** a kapcsolat, a parancs és az olvasó előtt: a metódus végén akkor is lezárja őket, ha közben kivétel történt. Lezáratlan kapcsolatokkal egy idő után az egész szerver elfogy.
- **Metódusonként új kapcsolat.** Pazarlásnak tűnik, de nem az: a csomag a háttérben megtartja és újra kiadja a nyitott kapcsolatokat (*connection pooling*).
- **`IsDBNull`**: ha az oszlop `NULL`, a `GetInt32` kivételt dob. Ezért kell előbb megkérdezni.
- **`@minimumPrice`**: paraméter, mindig.

## 18.3. Tranzakció

A rendelés több `INSERT`. Vagy mind, vagy egyik sem. A váza:

```csharp
using MySqlTransaction transaction = connection.BeginTransaction();

// a rendelés beszúrása, aztán a tételeké egy ciklusban
orderCommand.Transaction = transaction;

transaction.Commit();
```

Minden parancsnak meg kell adni a tranzakciót. Két részlet kell még hozzá. A rendelés új azonosítója, mert a tételek erre hivatkoznak:

```csharp
long orderId = orderCommand.LastInsertedId;
```

És a tétel beszúrása, amelyből kiderül, ha a termék nem kapható:

```csharp
itemCommand.CommandText = """
    INSERT INTO order_items (order_id, product_id, quantity, unit_price)
    SELECT @orderId, id, @quantity, price
    FROM products
    WHERE id = @productId AND is_available = TRUE;
    """;
// …
if (itemCommand.ExecuteNonQuery() == 0)
{
    throw new InvalidOperationException($"A(z) {productId}. termék nem kapható.");
}
```

A teljes metódus: [`OrderRepository.cs`, 9–57. sor](samples/PastryConsole/OrderRepository.cs#L9-L57).

Ha bármelyik tétel hibázik, kivétel keletkezik, a `Commit` nem fut le, és a `using` a tranzakció eldobásakor visszavonja az egészet. Az ár a termékek táblájából jön, `INSERT … SELECT`-tel: így a program akkor sem tud hibás áron eladni, ha a képernyőn még a régi ár látszik.

A C# `null` és az adatbázis `NULL` értéke nem ugyanaz. Paraméternek `DBNull.Value`-t kell adni.

## 18.4. A program és a hibák

A főprogram létrehozza a két repositoryt, és hívja a metódusaikat. Három dolog romolhat el benne, és mindhárom másik üzenetet érdemel:

```csharp
catch (InvalidOperationException ex)
{
    Console.WriteLine($"A rendelés nem sikerült: {ex.Message}");
}
catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.UnableToConnectToHost)
{
    Console.WriteLine("Az adatbázis nem érhető el. Fut a MariaDB szolgáltatás?");
}
catch (MySqlException ex)
{
    Console.WriteLine($"Adatbázishiba ({ex.Number}): {ex.Message}");
}
```

A legszűkebb eset áll elöl, a legáltalánosabb a végén. A teljes program: [`Program.cs`](samples/PastryConsole/Program.cs). Futtatva ezt írja ki:

```text
Termékek száma: 28
Diós bejgli            3900 Ft    500 g
Vegán csokitorta       1490 Ft    120 g
Sajttorta              1350 Ft    140 g
Feketeerdő-torta       1290 Ft    130 g
Somlói galuska         1290 Ft    200 g
Az ár módosult.
Az új rendelés száma: 61
A rendelés nem sikerült: A(z) 26. termék nem kapható.
```

A sikertelen rendelésből semmi nem maradt az adatbázisban: nézd meg az `orders` táblát. Állítsd le a *MariaDB* szolgáltatást, és futtasd újra:

```text
Az adatbázis nem érhető el. Fut a MariaDB szolgáltatás?
```

**Ellenőrizd**

| Mit csinálsz? | Mi az elvárt eredmény? |
|---|---|
| Futtatod, majd lekérdezed a 61-es rendelést | két tétel, a krémes már 790 forinton |
| Futtatod másodszor is | az új rendelés száma **63**, nem 62: a visszavont rendelés elhasználta a számát |
| A jelszóhoz beírsz valamit | adatbázishiba, 1045-ös számmal |
| A `products` nevet `product`-ra írod át az SQL-ben | adatbázishiba, 1146-os számmal |

## 18.5. Asztali program: `DataGridView`

Windows Forms-alkalmazás ([`PastryManager`](samples/PastryManager)), amely listázza, szűri és módosítja a termékeket. A vezérlők:

| Vezérlő | Név | Beállítás |
|---|---|---|
| Label | `lblSearch` | Text: `Keresés:` |
| TextBox | `txtSearch` | |
| DataGridView | `dgvProducts` | AllowUserToAddRows, AllowUserToDeleteRows: `False`; AutoSizeColumnsMode: `Fill`; Anchor: mind a négy oldal |
| Label | `lblStatus` | az ablak alján |

A `Product` osztály most írható tulajdonságokkal készül (`set`), mert a rács módosítja őket. A repository két metódusa a konzolos mintát követi: a `Search` névrészletre szűr, az `Update` egy terméket ment ([`ProductRepository.cs`](samples/PastryManager/ProductRepository.cs)). A keresés feltétele:

```sql
WHERE name LIKE CONCAT('%', @namePart, '%')
```

Az űrlap betöltéskor és minden leütés után újra lekérdez:

```csharp
List<Product> products = repository.Search(txtSearch.Text.Trim());
dgvProducts.DataSource = products;
dgvProducts.Columns["Id"]!.Visible = false;
dgvProducts.Columns["Name"]!.ReadOnly = true;
lblStatus.Text = $"{products.Count} termék";
```

A szerkesztés után a rács már beleírta az új értéket a `Product` objektumba. Menteni kell, vagy kiírni, miért nem sikerült:

```csharp
repository.Update(product);
lblStatus.Text = $"{product.Name}: elmentve.";
```

```csharp
lblStatus.Text = ex.Number switch
{
    (int)MySqlErrorCode.UnableToConnectToHost => "Az adatbázis nem érhető el. Fut a MariaDB szolgáltatás?",
    4025 or 3819 => "Az árnak nullánál nagyobbnak kell lennie.",
    _ => $"Adatbázishiba: {ex.Message}"
};
```

A teljes űrlap: [`FrmMain.cs`](samples/PastryManager/FrmMain.cs).

Csatold be az eseményeket: `FrmMain` *Load*, `txtSearch` *TextChanged*, `dgvProducts` *CellEndEdit* és *DataError*.

![A program a „krém” keresés után: két termék a rácsban, alul a darabszám](img/pastry-manager.png)

- A rács a `DataSource`-ban kapott lista tulajdonságaiból magától készít oszlopokat, a `bool`-ból jelölőnégyzetet.
- Az űrlapon nincs SQL. Ha holnap SQL Serverre váltasz, a `FrmMain`-ot nem kell megnyitni.
- A hibaüzenetek egy részét a **megkötéseink** adják: a negatív árat az adatbázis `CHECK`-je utasítja el (4025 a MariaDB-ben, 3819 a MySQL-ben), a program csak lefordítja magyarra.
- Ha az adatbázis elutasítja az új árat, a rácsban még ott a rossz szám. Ezért hiba után újra beolvassuk a listát ([`FrmMain.cs`, 39–51. sor](samples/PastryManager/FrmMain.cs#L39-L51)). A `BeginInvoke` megvárja, amíg a rács befejezi a cella szerkesztését: amíg az tart, nem szabad kicserélni alatta az adatokat.
- A `DataError` akkor jön, ha a beírt szöveg nem alakítható a tulajdonság típusára (*abc* az `int` helyén). Kezelő nélkül a rács egy hosszú, angol hibaablakot mutat.

## 18.6. Másik szerverre váltás

Mi változik, ha SQL Serverrel vagy SQLite-tal dolgozol?

| | MySQL | SQL Server (LocalDB) | SQLite |
|---|---|---|---|
| `using` | `MySqlConnector` | `Microsoft.Data.SqlClient` | `Microsoft.Data.Sqlite` |
| Osztály eleje | `MySql…` | `Sql…` | `Sqlite…` |
| Kapcsolati szöveg | `Server=localhost;Database=pastry_shop;User ID=root;Password=;` | `Server=(localdb)\MSSQLLocalDB;Database=pastry_shop;Integrated Security=True` | `Data Source=pastry-shop.db` |
| Az új azonosító | `command.LastInsertedId` | `OUTPUT inserted.id`, `ExecuteScalar` | `RETURNING id`, `ExecuteScalar` |
| `LIMIT 5` | marad | `TOP 5` | marad |

A szerkezet ugyanaz: kapcsolat, parancs, paraméter, olvasó. Az SQLite-csomag az idegen kulcsok ellenőrzését is bekapcsolja.

> **Vigyázz: hol van az SQLite-fájl?** A `Data Source=pastry-shop.db` ahhoz a mappához képest értendő, ahonnan a program fut; Visual Studióból indítva ez a `bin\Debug\net10.0`. Ha a fájl nincs ott, az SQLite **nem jelez hibát, hanem létrehoz egy üreset**, és a hibaüzenet az lesz, hogy *no such table: products*. A `Data Source=…;Mode=ReadWrite` megtiltja a létrehozást.

## 18.7. Entity Framework Core

Az **ORM** (object-relational mapper) megírja helyetted az SQL-t. Az Entity Framework Core-ral ez a fejezet eleje:

```csharp
List<Product> products = db.Products
    .Where(p => p.Price >= 1290)
    .OrderByDescending(p => p.Price)
    .ThenBy(p => p.Name)
    .ToList();
```

MySQL-hez és MariaDB-hez a [`MySql.EntityFrameworkCore`](https://www.nuget.org/packages/MySql.EntityFrameworkCore) csomag kell, a .NET 10-hez a 10.0-s; a beállítása `options.UseMySQL(connectionString)`. A keresők gyakran a Pomelo nevűt ajánlják, annak azonban a jegyzet írásakor nincs EF Core 10-hez való kiadása.

Két irányból lehet elindulni:

| | Honnan indul? | Mikor? |
|---|---|---|
| **database-first** | kész adatbázisból készülnek az osztályok (`Scaffold-DbContext`) | meglévő rendszer |
| **code-first** | osztályokból készül az adatbázis, migrációkkal | új program |

Akkor minek tanultál SQL-t? Mert az EF is SQL-t küld, és ha lassú vagy furcsa, amit csinál, azt SQL-ben kell megérteni. A `ToQueryString()` megmutatja, mit írt helyetted; nézd meg néhányszor. Az EF a gépelést spórolja meg, a gondolkodást nem.

> **Háttér: az objektum és a tábla**
>
> Az objektumok hivatkozásokkal kapcsolódnak, a táblák kulcsokkal. Az objektumnak van viselkedése, öröklődése, a sornak nincs. Ezt a súrlódást *object-relational impedance mismatch*-nek hívják, az elektronikából kölcsönzött szóval: két áramkör, amely nem illik egymáshoz. A 2000-es években annyi keretrendszer próbálta megoldani, hogy Ted Neward 2006-ban „a számítástechnika Vietnamjának” nevezte: könnyű belemenni, nehéz kijönni belőle. Azóta a legtöbb csapat megtalálta a középutat: ORM a mindennapi műveletekre, kézzel írt SQL a kimutatásokra.

## Összefoglalás

- Kapcsolat, parancs, paraméter, olvasó; mindegyik `using`-gal.
- Az SQL a repositoryban van, az űrlapon soha.
- Több módosítás: tranzakció.
- A hibát kapd el, és mondj olyat, amiből a felhasználó megtudja, mit tegyen.

Ismétléshez: [MySqlConnector](https://mysqlconnector.net/), [Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/), [SqlClient](https://learn.microsoft.com/en-us/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace), [EF Core](https://learn.microsoft.com/en-us/ef/core/).

## Mi történik?

1. Kihagyod a `connection.Open()` sort.
2. A paraméter neve az SQL-ben `@minimumPrice`, a kódban `@minPrice`.
3. A `LIKE '%@namePart%'` alakot írod, a paraméter az aposztrófok között van. Hibaüzenetet kapsz, vagy üres listát?
4. A `transaction.Commit()` kimarad.

## Gyakorló feladatok

1. Bővítsd a konzolos programot: menü, benne termék keresése név szerint, és az öt legjobb vevő.
2. Írd át a `ProductRepository`-t SQLite-ra. Mennyi sort kellett módosítani a `Program.cs`-ben?
3. Az asztali programban legyen legördülő lista a kategóriáknak, és az szűrje a rácsot.
4. Új termék felvétele külön ablakban, ellenőrzéssel. Mi történjen, ha már van ilyen nevű? (Az 1062-es hibát fordítsd le.)
5. Rendelésrögzítő ablak: bal oldalon a termékek, jobb oldalon a kosár, alul a végösszeg. A mentés egyetlen tranzakció legyen.

---

# 19. Saját adatbázis, elejétől a végéig

| | |
|---|---|
| **Témakör** | követelmények, terv, diagram, szkript, tesztadat, lekérdezések, dokumentáció, dump |
| **Előfeltétel** | 0–12. fejezet, és amennyi a többiből kell |
| **Becsült idő** | 8–12 tanóra |

Eddig minden feladatnak volt megoldása. Ennek nincs, csak jobb és rosszabb változata. Tervezz és építs meg egy adatbázist, amelyet végig te gondolsz ki.

## 19.1. Válassz témát

Akkora legyen, hogy **5–9 tábla** jöjjön ki belőle. Ötletek:

- **Szobanövények:** növények, fajok, helyek a lakásban, öntözések, átültetések, elpusztulás oka.
- **Hangszerkölcsönző:** hangszerek, típusok, diákok, kölcsönzések, javítások.
- **Tábor:** turnusok, gyerekek, csoportok, programok, foglalkozásvezetők, étkezési igények.
- **Zeneműhely:** zenekarok, tagok, hangszerek, dalok, fellépések, műsorrend.
- **Régiségbolt:** tárgyak, eladók, vevők, becslések, eladások, tárolóhelyek.

A legjobb téma az, amelyet ismersz: a hobbid, a család vállalkozása, az edződ nyilvántartása.

## 19.2. A lépések

```mermaid
flowchart LR
    A["Kérdések<br>a megrendelőnek"] --> B["Egyedek,<br>kapcsolatok"] --> C["ER-diagram"] --> D["Szkript"] --> E["Tesztadat"] --> F["Lekérdezések"] --> G["Leírás,<br>dump"]
    F -->|"hiányzik valami"| C
```

A visszafelé mutató nyíl nem hiba. Mindenki visszamegy.

1. **Kérdések.** Írj le tíz kérdést, amelyre az adatbázisnak válaszolnia kell. *Melyik növényt kell ma öntözni?* Ezek döntik el, mi kell bele, és a végén ezekkel ellenőrzöd.
2. **Terv.** Egyedek, kapcsolatok típusa mindkét irányból (10. fejezet). Legyen benne legalább **egy több-több kapcsolat**, és döntsd el, van-e a párnak saját adata (11. fejezet).
3. **Diagram.** Mermaid, minden táblával, kulccsal és kapcsolattal.
4. **Szkript.** Egyetlen, újrafuttatható `create.sql`: adatbázis, táblák jó sorrendben, megkötések, indexek.
5. **Tesztadat.** Külön `seed.sql`. Kevés, de gondosan kitalált: legyen olyan, aminek nincs párja, legyen benne `NULL`, ékezetes név, holtverseny. Ami a tesztadatban nem fordul elő, azt nem próbáltad ki.
6. **Lekérdezések.** A tíz kérdésre tíz lekérdezés, `queries.sql`, mindegyik fölött megjegyzésben a kérdés.
7. **Ráadás**, amennyire futja: egy nézet, egy tárolt eljárás vagy trigger, egy tranzakció, egy kis C#-program.
8. **Leírás.** `README.md`: mire való, a diagram, táblánként egy mondat, a döntéseid indoklással, telepítés.
9. **Dump**, és **próba egy másik gépen**.

## 19.3. Leadás előtt

**A terv**

- [ ] A 12.9. ellenőrzőlistán végigmentem.
- [ ] A diagram megegyezik azzal, ami tényleg az adatbázisban van.
- [ ] Legalább két döntésemet le tudom írni így: *azért így csináltam, mert…, és az ára az, hogy…*

**A szkript**

- [ ] Kétszer egymás után is hiba nélkül lefut.
- [ ] Szigorú módban is lefut (`STRICT_TRANS_TABLES`).
- [ ] Minden idegen kulcsnak és `CHECK`-nek neve van.
- [ ] Rossz adatot nem fogad el: kipróbáltam három hibás `INSERT`-tel.

**Az átadás**

- [ ] A dump egy üres szerveren visszatölthető, az ékezetek jók. Ha régebbi szerverre viszed (XAMPP), a 17.5. táblázatát is végignéztem.
- [ ] Valódi személyes adat és jelszó nincs benne.
- [ ] Valaki, aki nem ismeri, a README alapján el tudta indítani.

## 19.4. Ha meg kell védened

Kérdések, amelyeket egy vizsgabizottság, egy vezető fejlesztő vagy egy ügyfél biztosan feltesz. Válaszolj rájuk hangosan, mielőtt más kérdezi:

1. Miért ennyi tábla? Melyiket vonnád össze, és miért nem tetted?
2. Mutass egy több-több kapcsolatot. Hol tárolod, mi az elsődleges kulcsa?
3. Mi történik, ha törlök egy (vevőt, növényt, zenekart)?
4. Hol tértél el a harmadik normálformától, és miért?
5. Melyik oszlopon van index, és miért azon?
6. Mi lassul le először, ha ezerszer ennyi adat lesz?
7. Mit csinálnál másképp, ha most kezdenéd?

Az utolsóra a *semmit* mindig rossz válasz.

## Merre tovább?

- **Webes program** az adatbázisod fölé: ASP.NET Core és Entity Framework Core.
- **PostgreSQL**: a harmadik nagy, szabad forráskódú rendszer. Amit itt tanultál, nagyrészt átvihető.
- **[Use The Index, Luke](https://use-the-index-luke.com/)**: mindent az indexekről, fejlesztőknek.
- **[SQLZoo](https://sqlzoo.net/wiki/SQL_Tutorial)** és **[SQLBolt](https://sqlbolt.com/)**: böngészőben futó gyakorló feladatok.

A lekérdezés olyan, mint egy nyelv: használat közben marad meg. Ha legközelebb egy táblázatban kézzel számolgatsz valamit, állj meg egy pillanatra, és kérdezd meg, hogyan szólna ez SQL-ben.

---

# A függelék: nyelvjárás-szótár

Ugyanaz a feladat három rendszeren. A MySQL oszlop a MariaDB-re is érvényes; ahol nem, külön jelöljük. Ha egy sor hiányzik, a megoldás mindháromnál egyforma.

## Szerkezet

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Adatbázis váltása | `USE pastry_shop;` | `USE pastry_shop;` | megnyitod a fájlt |
| Automatikus sorszám | `INT AUTO_INCREMENT PRIMARY KEY` | `INT IDENTITY(1,1) PRIMARY KEY` | `INTEGER PRIMARY KEY` |
| Rövid szöveg | `VARCHAR(60)` | `NVARCHAR(60)` | `TEXT` |
| Hosszú szöveg | `TEXT` | `NVARCHAR(MAX)` | `TEXT` |
| Igaz–hamis | `BOOLEAN` | `BIT` | `INTEGER` |
| Időpont | `DATETIME` | `DATETIME2` | `TEXT` |
| Pénz | `INT`, `DECIMAL(10, 2)` | `INT`, `DECIMAL(10, 2)` | `INTEGER` |
| Név idézése | `` `order` `` | `[order]` | `"order"` |
| Ékezetes szöveg | `'fűszer'` | `N'fűszer'` | `'fűszer'` |
| Alapértelmezett időpont | `DEFAULT CURRENT_TIMESTAMP` | `DEFAULT SYSDATETIME()` | `DEFAULT CURRENT_TIMESTAMP` (UTC) |
| Több `NULL` egyedi oszlopban | lehet | csak egy; szűrt index kell | lehet |
| Létezik-e | `DROP TABLE IF EXISTS t` | `DROP TABLE IF EXISTS t` | `DROP TABLE IF EXISTS t` |
| Újraszámozás nullázása | `TRUNCATE TABLE t` | `TRUNCATE TABLE t` | `DELETE FROM t`, és a kulcs magától 1-ről indul |
| Kötegek vége | `;`, eljárásnál `DELIMITER` | `;`, köteg végén `GO` | `;` |
| Megjegyzés | `-- `, `#`, `/* */` | `-- `, `/* */` | `-- `, `/* */` |

## Lekérdezés

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Első öt | `LIMIT 5` | `SELECT TOP 5` | `LIMIT 5` |
| Lapozás | `LIMIT 5 OFFSET 10` | `OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY` | `LIMIT 5 OFFSET 10` |
| `FULL JOIN` | nincs | van | van |
| Egész osztás | `7 DIV 2` | `7 / 2` | `7 / 2` |
| Tört osztás | `7 / 2` | `7 * 1.0 / 2` | `7 * 1.0 / 2` |
| Rekurzív CTE | `WITH RECURSIVE` | `WITH` | `WITH RECURSIVE` |
| `ALL`, `ANY` | van | van | nincs |
| Csoport összefűzése | `GROUP_CONCAT(x SEPARATOR ', ')` | `STRING_AGG(x, ', ')` | `GROUP_CONCAT(x, ', ')` |

## Függvények

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Összefűzés | `CONCAT(a, b)` | `CONCAT(a, b)` | `a \|\| b` |
| Karakterek száma | `CHAR_LENGTH(s)` | `LEN(s)` | `LENGTH(s)` |
| Részlet | `SUBSTR(s, 1, 3)` | `SUBSTRING(s, 1, 3)` | `SUBSTR(s, 1, 3)` |
| Hol van benne | `LOCATE('a', s)` | `CHARINDEX('a', s)` | `INSTR(s, 'a')` |
| Csonkítás | `TRUNCATE(x, 1)` | `ROUND(x, 1, 1)` | – |
| Most | `NOW()` | `SYSDATETIME()` | `datetime('now', 'localtime')` |
| Ma | `CURDATE()` | `CAST(SYSDATETIME() AS DATE)` | `date('now', 'localtime')` |
| Év, hónap | `YEAR(d)`, `MONTH(d)` | `YEAR(d)`, `MONTH(d)` | `strftime('%Y', d)`, `strftime('%m', d)` |
| Három nap múlva | `DATE_ADD(d, INTERVAL 3 DAY)` | `DATEADD(day, 3, d)` | `date(d, '+3 days')` |
| Napok száma | `DATEDIFF(later, earlier)` | `DATEDIFF(day, earlier, later)` | `julianday(later) - julianday(earlier)` |
| Formázott dátum | `DATE_FORMAT(d, '%Y-%m')` | `FORMAT(d, 'yyyy-MM')` | `strftime('%Y-%m', d)` |
| Ha–akkor | `CASE`, `IF(a, b, c)` | `CASE`, `IIF(a, b, c)` | `CASE`, `IIF(a, b, c)` |
| `NULL` helyett | `COALESCE`, `IFNULL` | `COALESCE`, `ISNULL` | `COALESCE`, `IFNULL` |

## Módosítás, tranzakció, felügyelet

| | MySQL / MariaDB | SQL Server | SQLite |
|---|---|---|---|
| Új azonosító | `LAST_INSERT_ID()` | `SCOPE_IDENTITY()`, `OUTPUT inserted.id` | `last_insert_rowid()`, `RETURNING id` |
| Upsert | `ON DUPLICATE KEY UPDATE` | `UPDATE`, és ha 0 sor, `INSERT` | `ON CONFLICT (…) DO UPDATE` |
| Tranzakció kezdete | `START TRANSACTION` | `BEGIN TRANSACTION` | `BEGIN` |
| Sor lefoglalása | `FOR UPDATE` | `WITH (UPDLOCK)` | `BEGIN IMMEDIATE` |
| Alap izoláció | `REPEATABLE READ` | `READ COMMITTED` | `SERIALIZABLE` |
| Táblák listája | `SHOW TABLES` | `SELECT name FROM sys.tables` | `SELECT name FROM sqlite_master` |
| Tábla szerkezete | `DESCRIBE t` | `EXEC sp_help 't'` | `PRAGMA table_info(t)` |
| Terv | `EXPLAIN` | tényleges végrehajtási terv | `EXPLAIN QUERY PLAN` |
| Mentés | `mariadb-dump`, `mysqldump` | `BACKUP DATABASE` | `VACUUM INTO` |

## Kis- és nagybetű, ékezet

Ugyanarra a keresésre a három rendszer **mást válaszolhat**, mert más a rendezési szabályuk (collation):

| `WHERE name = …` | MySQL, `utf8mb4_hungarian_ci` | SQL Server, alapbeállítás | SQLite |
|---|---|---|---|
| `'KRÉMES'` | megtalálja | megtalálja | nem |
| `'Kremes'` | megtalálja | nem | nem |

Rendezéskor a MySQL magyar szabálya az *Ö*-t az *O* után teszi, külön betűként. Az SQL Server alapbeállítása az *O* közé sorolja, az SQLite pedig az összes ékezetes betűt a *Z* mögé. Magyar névsorhoz SQL Serverben: `ORDER BY name COLLATE Hungarian_CI_AS`.

---

# B függelék: gyakori hibaüzenetek

Az üzenet eleje ijesztő, a vége hasznos. MySQL-ben a szám után az is ott áll, hol akadt el: *near '…'*. A hiba majdnem mindig közvetlenül az idézett rész **előtt** van.

## MySQL, MariaDB

| Szám | Üzenet | Mit jelent, mit tegyél? |
|---|---|---|
| 1020 | Record has changed since last read | közben más módosította a sort; kezdd újra a tranzakciót |
| 1045 | Access denied for user | rossz név vagy jelszó; a jegyzet beállításával `root`, üres jelszóval |
| 1046 | No database selected | kimaradt a `USE pastry_shop;` |
| 1049 | Unknown database | elírt név, vagy nem futott le a szkript |
| 1050 | Table already exists | már létezik; `DROP TABLE IF EXISTS` elé |
| 1052 | Column 'id' in … is ambiguous | két táblában is van ilyen oszlop; írd elé a tábla nevét |
| 1054 | Unknown column | elírás, vagy a `WHERE`-ben álnévre hivatkozol |
| 1055 | … isn't in GROUP BY | a `SELECT`-ben olyan oszlop van, amely szerint nem csoportosítasz |
| 1062 | Duplicate entry … for key | már van ilyen egyedi érték |
| 1064 | You have an error in your SQL syntax | elírás; nézd meg a *near* előtti részt: vessző, zárójel, aposztróf |
| 1111 | Invalid use of group function | `COUNT` vagy `SUM` a `WHERE`-ben; `HAVING` kell |
| 1146 | Table … doesn't exist | elírt táblanév, vagy rossz adatbázis |
| 1175 | You are using safe update mode | nincs kulcs a `WHERE`-ben; ez megvédett |
| 1205 | Lock wait timeout exceeded | egy másik ablakban nyitva maradt egy tranzakció |
| 1213 | Deadlock found | holtpont; indítsd újra a tranzakciót |
| 1215, 1005 | Cannot add foreign key constraint | a két oszlop típusa nem egyezik, vagy a hivatkozott tábla még nincs meg |
| 1242 | Subquery returns more than 1 row | `=` helyett `IN` |
| 1366 | Incorrect … value | nem számot írtál számnak, vagy nem utf8mb4 az oszlop |
| 1406 | Data too long for column | hosszabb a szöveg, mint a `VARCHAR` |
| 1451 | Cannot delete or update a parent row | hivatkoznak rá; előbb a gyerekeket, vagy logikai törlés |
| 1452 | Cannot add or update a child row | nem létező azonosítóra hivatkozol |
| 4025, 3819 | CONSTRAINT … failed / Check constraint … is violated | a `CHECK` elutasította (az első a MariaDB, a második a MySQL) |

**Nem érhető el, vagy nem indul a szerver.** A leggyakoribb okok:

- *Áll a szolgáltatás.* Windows *Szolgáltatások* ablak, **MariaDB**, *Indítás*. XAMPP-ban a vezérlőpult *MySQL* sora.
- *Foglalt a 3306-os port*, mert fut egy másik MySQL vagy MariaDB, például a XAMPP-é. PowerShellben ez mutatja meg, melyik program fogja: `Get-Process -Id (Get-NetTCPConnection -LocalPort 3306 -State Listen).OwningProcess`. Állítsd le az egyiket.
- *A legutóbb szabálytalanul állt le.* Nézd meg a `data` mappában a `.err` végű napló (XAMPP: `mysql_error.log`) végét. **Semmit ne törölj a `data` mappából**, amíg nincs róla másolatod: a neten terjedő „töröld az ibdata1-et” tanács az összes adatbázisodat elviszi.

## SQL Server

| Szám | Üzenet | Mit jelent? |
|---|---|---|
| 102 | Incorrect syntax near | elírás, vagy MySQL-es `LIMIT` |
| 207 | Invalid column name | nincs ilyen oszlop |
| 208 | Invalid object name | nincs ilyen tábla; jó adatbázisban vagy? |
| 245 | Conversion failed | szöveget számként használsz |
| 547 | The … statement conflicted with the … constraint | idegen kulcs vagy `CHECK` |
| 1785 | may cause cycles or multiple cascade paths | két kaszkád ugyanahhoz a táblához |
| 2601, 2627 | Cannot insert duplicate key | már van ilyen egyedi érték |
| 2628 | String or binary data would be truncated | túl hosszú szöveg |
| 8120 | Column … is invalid in the select list | hiányzik a `GROUP BY`-ból |
| 8134 | Divide by zero | `NULLIF(x, 0)` |

## SQLite

| Üzenet | Mit jelent? |
|---|---|
| no such table | rossz fájlt nyitottál meg, és készült egy üres |
| FOREIGN KEY constraint failed | nem létező azonosító, vagy hivatkoznak rá |
| UNIQUE constraint failed: products.name | már van ilyen érték |
| database is locked | egy másik program épp írja |

## Nincs hibaüzenet, de rossz az eredmény

| Tünet | Gyanúsított |
|---|---|
| túl sok sor | kimaradt egy `ON`, vagy rossz oszlopot kapcsol (5. fejezet) |
| minden kétszer szerepel | két „több” oldal egyszerre kapcsolva (11. fejezet) |
| túl nagy összeg | ugyanaz: az összegzés előtt megsokszorozódtak a sorok |
| hiányzó sorok | `INNER JOIN` `LEFT` helyett, vagy `NULL` a feltételben (6., 2. fejezet) |
| üres eredmény `NOT IN`-nel | `NULL` a listában (7. fejezet) |
| az utolsó nap kimarad | `BETWEEN` időponttal (2. fejezet) |
| egész szám tört helyett | egész osztás SQL Serverben, SQLite-ban (3. fejezet) |
| kérdőjelek, *Ă©* az ékezetek helyén | a fájl vagy a kapcsolat nem UTF-8: `SET NAMES utf8mb4;`, SQL Serverben `N'…'` |

---

# C függelék: egyoldalas puska

## Lekérdezés

```sql
SELECT DISTINCT oszlop, COUNT(*) AS nev      -- 5. mit
FROM tabla t                                 -- 1. honnan
JOIN masik m ON m.tabla_id = t.id            --    mivel
LEFT JOIN harmadik h ON h.tabla_id = t.id    --    akkor is, ha nincs párja
WHERE t.ar BETWEEN 100 AND 500               -- 2. mely sorok
GROUP BY oszlop                              -- 3. kupacok
HAVING COUNT(*) > 2                          -- 4. mely kupacok
ORDER BY nev DESC, oszlop                    -- 6. sorrend
LIMIT 10 OFFSET 20;                          -- 7. hány darab
```

| Kérdés | Minta |
|---|---|
| hiányzó érték | `IS NULL`, `COALESCE(x, 'nincs')` |
| részlet | `LIKE '%torta%'` |
| az átlagnál nagyobb | `> (SELECT AVG(ar) FROM tabla)` |
| akinek nincs | `NOT EXISTS (SELECT 1 FROM b WHERE b.a_id = a.id)` |
| mindegyik megvan | `WHERE x IN (…) GROUP BY id HAVING COUNT(*) = n` |
| csoportonként az első | `ROW_NUMBER() OVER (PARTITION BY … ORDER BY …)`, `WITH`-ben |
| feltételes darabszám | `SUM(CASE WHEN … THEN 1 ELSE 0 END)` |
| egy időszak | `d >= '2026-11-01' AND d < '2026-12-01'` |

## Módosítás

```sql
INSERT INTO tabla (a, b) VALUES (1, 'x'), (2, 'y');
UPDATE tabla SET a = a + 1 WHERE id = 5;
DELETE FROM tabla WHERE id = 5;
```

Előbb `SELECT` ugyanazzal a `WHERE`-rel. Fontosnál `START TRANSACTION`, ellenőrzés, `COMMIT`.

## Szerkezet

```sql
CREATE TABLE gyerek (
    id INT AUTO_INCREMENT PRIMARY KEY,
    szulo_id INT NOT NULL,
    nev VARCHAR(60) NOT NULL UNIQUE,
    ar INT NOT NULL CHECK (ar >= 0),
    keszult DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (szulo_id) REFERENCES szulo (id)
);
```

| Kapcsolat | Megvalósítás |
|---|---|
| 1:N | idegen kulcs a „több” oldalon |
| N:N | kapcsolótábla, két idegen kulccsal, `PRIMARY KEY (a_id, b_id)` |
| 1:1 | egy tábla, vagy közös elsődleges kulcs |

**Normálformák:** egy cella egy érték; minden oszlop a teljes kulcstól; és csak a kulcstól.

## Öt mondat, amit érdemes megjegyezni

1. Minden adat egy helyen legyen.
2. Vesszővel elválasztott listát soha ne tárolj.
3. `UPDATE` és `DELETE` előtt nézd meg `SELECT`-tel.
4. Ami a felhasználótól jön, az paraméter.
5. A mentés akkor mentés, ha már visszatöltötted.
