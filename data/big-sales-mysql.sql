-- Nagy tábla az index-fejezethez (MySQL vagy MariaDB): 1 000 000 eladás.
-- Külön adatbázis, a pastry_shop nem változik. A futása gépenként változó: néhány másodperc vagy egy-két perc.

SET NAMES utf8mb4;

DROP DATABASE IF EXISTS pastry_big;
CREATE DATABASE pastry_big
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_hungarian_ci;
USE pastry_big;

CREATE TABLE digits (d INT PRIMARY KEY);
INSERT INTO digits (d) VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9);

CREATE TABLE sales (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customer_no INT NOT NULL,
    product_no INT NOT NULL,
    sold_at DATETIME NOT NULL,
    quantity INT NOT NULL,
    amount INT NOT NULL,
    coupon VARCHAR(12) NULL
);

-- Hat számjegy minden kombinációja: 0-tól 999 999-ig minden szám egyszer.
-- A szorzás és a maradék "összekeveri" az értékeket, de mindig ugyanúgy.
INSERT INTO sales (customer_no, product_no, sold_at, quantity, amount, coupon)
SELECT n * 7919 % 50000 + 1,
       n * 31 % 28 + 1,
       DATE_ADD('2022-01-01 08:00:00', INTERVAL n * 157 SECOND),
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

DROP TABLE digits;
ANALYZE TABLE sales;
