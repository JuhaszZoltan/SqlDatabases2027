-- Nagy tábla az index-fejezethez (SQL Server, LocalDB is): 1 000 000 eladás.
-- Külön adatbázis, a pastry_shop nem változik.

USE master;
GO
IF DB_ID(N'pastry_big') IS NOT NULL DROP DATABASE pastry_big;
GO
CREATE DATABASE pastry_big;
GO
USE pastry_big;
GO

CREATE TABLE digits (d INT PRIMARY KEY);
INSERT INTO digits (d) VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9);
GO

CREATE TABLE sales (
    id INT IDENTITY(1,1) PRIMARY KEY,
    customer_no INT NOT NULL,
    product_no INT NOT NULL,
    sold_at DATETIME2(0) NOT NULL,
    quantity INT NOT NULL,
    amount INT NOT NULL,
    coupon VARCHAR(12) NULL
);
GO

-- Hat számjegy minden kombinációja: 0-tól 999 999-ig minden szám egyszer.
-- A szorzás és a maradék "összekeveri" az értékeket, de mindig ugyanúgy.
INSERT INTO sales (customer_no, product_no, sold_at, quantity, amount, coupon)
SELECT CAST(n AS BIGINT) * 7919 % 50000 + 1,
       n * 31 % 28 + 1,
       DATEADD(second, n * 157, CAST('2022-01-01 08:00:00' AS DATETIME2(0))),
       n * 13 % 6 + 1,
       (n * 13 % 6 + 1) * (n * 31 % 28 * 40 + 290),
       CASE WHEN n % 1000 = 7 THEN CONCAT('KUPON-', n % 5000) END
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
GO

DROP TABLE digits;
UPDATE STATISTICS sales;
