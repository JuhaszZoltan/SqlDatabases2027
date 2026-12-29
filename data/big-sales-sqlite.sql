-- Nagy tábla az index-fejezethez (SQLite): 1 000 000 eladás.
-- Külön fájlba futtasd: pastry-big.db

DROP TABLE IF EXISTS sales;
CREATE TABLE digits (d INTEGER PRIMARY KEY);
INSERT INTO digits (d) VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9);

CREATE TABLE sales (
    id INTEGER PRIMARY KEY,
    customer_no INTEGER NOT NULL,
    product_no INTEGER NOT NULL,
    sold_at TEXT NOT NULL,
    quantity INTEGER NOT NULL,
    amount INTEGER NOT NULL,
    coupon TEXT NULL
);

-- Hat számjegy minden kombinációja: 0-tól 999 999-ig minden szám egyszer.
-- A szorzás és a maradék "összekeveri" az értékeket, de mindig ugyanúgy.
INSERT INTO sales (customer_no, product_no, sold_at, quantity, amount, coupon)
SELECT n * 7919 % 50000 + 1,
       n * 31 % 28 + 1,
       datetime('2022-01-01 08:00:00', (n * 157) || ' seconds'),
       n * 13 % 6 + 1,
       (n * 13 % 6 + 1) * (n * 31 % 28 * 40 + 290),
       CASE WHEN n % 1000 = 7 THEN 'KUPON-' || (n % 5000) END
FROM (
    SELECT a.d + b.d * 10 + c.d * 100 + e.d * 1000 + f.d * 10000 + g.d * 100000 AS n
    FROM digits a
    CROSS JOIN digits b
    CROSS JOIN digits c
    CROSS JOIN digits e
    CROSS JOIN digits f
    CROSS JOIN digits g
) numbers
ORDER BY n;

DROP TABLE digits;
ANALYZE;
