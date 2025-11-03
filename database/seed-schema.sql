BEGIN;

DO $$
DECLARE
    salford_id INT;
BEGIN
    SELECT id INTO salford_id FROM councils WHERE slug = 'salford';
    
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES 
    (salford_id, 'Authority Name', 'Authority', 'text', false, false, false, false, false, NOW(), NOW()),
    (salford_id, 'Date of Payment', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW()),
    (salford_id, 'DocumentNo', 'Document Number', 'text', false, false, false, false, false, NOW(), NOW()),
    (salford_id, 'Gross', 'Gross Amount', 'number', false, false, false, false, false, NOW(), NOW()),
    (salford_id, 'VAT', 'VAT', 'number', false, false, false, false, false, NOW(), NOW()),
    (salford_id, 'Net', 'Net Amount', 'number', false, true, false, false, false, NOW(), NOW()),
    (salford_id, 'Vendor Name', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW()),
    (salford_id, 'Service Area', 'Department', 'text', false, false, false, true, false, NOW(), NOW()),
    (salford_id, 'GL Description', 'Account Description', 'text', false, false, false, false, true, NOW(), NOW());
END $$;


DO $$
DECLARE
    manchester_id INT;
BEGIN
    SELECT id INTO manchester_id FROM councils WHERE slug = 'manchester';
    
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES 
    (manchester_id, 'Body Name', 'Authority', 'text', false, false, false, false, false, NOW(), NOW()),
    (manchester_id, 'Service Area', 'Service Area', 'text', false, false, false, false, false, NOW(), NOW()),
    (manchester_id, 'Expenses type', 'Category', 'text', false, false, false, true, true, NOW(), NOW()),
    (manchester_id, 'Invoice Payment Date', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW()),
    (manchester_id, 'Transaction Number', 'Transaction Number', 'text', false, false, false, false, false, NOW(), NOW()),
    (manchester_id, 'Supplier Name', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW()),
    (manchester_id, 'Net Amount', 'Amount', 'number', false, true, false, false, false, NOW(), NOW());
END $$;


DO $$
DECLARE
    bolton_id INT;
BEGIN
    SELECT id INTO bolton_id FROM councils WHERE slug = 'bolton';
    
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES 
    (bolton_id, 'Authority', 'Authority', 'text', false, false, false, false, false, NOW(), NOW()),
    (bolton_id, 'Service Area', 'Service Area', 'text', false, false, false, true, false, NOW(), NOW()),
    (bolton_id, 'Description', 'Description', 'text', false, false, false, false, true, NOW(), NOW()),
    (bolton_id, 'Payment Date (Invoice)', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW()),
    (bolton_id, 'Amount', 'Amount', 'number', false, true, false, false, false, NOW(), NOW()),
    (bolton_id, 'Supplier', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW());
END $$;


DO $$
DECLARE
    bury_id INT;
BEGIN
    SELECT id INTO bury_id FROM councils WHERE slug = 'bury';
    
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES 
    (bury_id, 'Auth', 'Authority', 'text', false, false, false, false, false, NOW(), NOW()),
    (bury_id, 'ProClass', 'Category', 'text', false, false, false, true, false, NOW(), NOW()),
    (bury_id, 'Supplier', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW()),
    (bury_id, 'Date', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW()),
    (bury_id, 'Dept', 'Department', 'text', false, false, false, false, false, NOW(), NOW()),
    (bury_id, 'Cost Code', 'Cost Code', 'text', false, false, false, false, true, NOW(), NOW()),
    (bury_id, 'Invoiced (Amount)', 'Amount', 'number', false, true, false, false, false, NOW(), NOW());
END $$;


DO $$
DECLARE
    wigan_id INT;
BEGIN
    SELECT id INTO wigan_id FROM councils WHERE slug = 'wigan';
    
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES 
    (wigan_id, 'Beneficiary', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW()),
    (wigan_id, 'Date', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW()),
    (wigan_id, 'Merchant Category', 'Category', 'text', false, false, false, true, true, NOW(), NOW()),
    (wigan_id, 'Amount (Net of VAT)', 'Amount', 'number', false, true, false, false, false, NOW(), NOW());
END $$;




-- Show schema counts
SELECT 
    c.id,
    c.slug,
    COUNT(cs.id) as schema_count
FROM councils c
LEFT JOIN council_schemas cs ON cs.council_id = c.id
GROUP BY c.id, c.slug
ORDER BY c.id;

COMMIT;