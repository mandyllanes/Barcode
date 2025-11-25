-- SAMPLES
SELECT s.id, m.code market_code, p.code product_code, p.name, s.code item_code, s.control, s.code_complete FROM meats.sample s
INNER JOIN meats.product p ON s.product_id = p.id
INNER JOIN meats.market m ON m.id = p.market_id;

-- ITEMS
SELECT s.id, m.code market_code, p.code product_code, p.name, s.code item_code, s.control, s.code_complete FROM meats.item s
INNER JOIN meats.product p ON s.product_id = p.id
INNER JOIN meats.market m ON m.id = p.market_id;

-- UPDATE meats.sample s
-- INNER JOIN meats.product p ON p.id = s.product_id
-- SET s.code_complete = CONCAT("2", p.code, s.code, s.control);