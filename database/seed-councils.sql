

BEGIN;

-- ============================================================================
-- INSERT MANCHESTER CITY COUNCIL
-- ============================================================================

INSERT INTO councils (
    slug,
    display_name,
    website_url,
    population,
    file_format,
    temporal_pattern,
    access_pattern,
    created_at,
    updated_at
) VALUES (
    'manchester',
    'Manchester City Council',
    'https://www.manchester.gov.uk/downloads/500397/current_expenditure_exceeding_500_download',
    552000,
    2, -- XLSX
    1, -- Monthly
    1, -- DirectDownload
    NOW(),
    NOW()
);

-- Add Manchester schemas
DO $$
DECLARE
    manchester_id INT;
BEGIN
    SELECT id INTO manchester_id FROM councils WHERE slug = 'manchester';
    
    -- Body Name
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Body Name', 'Authority', 'text', false, false, false, false, NOW(), NOW());
    
    -- Service Area
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Service Area', 'Service Area', 'text', false, false, false, false, NOW(), NOW());
    
    -- Expenses type (CATEGORY)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Expenses type', 'Category', 'text', false, false, false, true, NOW(), NOW());
    
    -- Invoice Payment Date (DATE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Invoice Payment Date', 'Payment Date', 'date', false, false, true, false, NOW(), NOW());
    
    -- Transaction Number
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Transaction Number', 'Transaction Number', 'text', false, false, false, false, NOW(), NOW());
    
    -- Supplier Name (VENDOR)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Supplier Name', 'Supplier', 'text', true, false, false, false, NOW(), NOW());
    
    -- Net Amount (AMOUNT)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (manchester_id, 'Net Amount', 'Amount', 'number', false, true, false, false, NOW(), NOW());
END $$;

-- ============================================================================
-- INSERT BOLTON METROPOLITAN BOROUGH COUNCIL
-- ============================================================================

INSERT INTO councils (
    slug,
    display_name,
    website_url,
    population,
    file_format,
    temporal_pattern,
    access_pattern,
    created_at,
    updated_at
) VALUES (
    'bolton',
    'Bolton Metropolitan Borough Council',
    'https://www.bolton.gov.uk/downloads/download/196/expenditure_reports',
    288000,
    1, -- CSV
    1, -- Monthly
    1, -- DirectDownload
    NOW(),
    NOW()
);

-- Add Bolton schemas
DO $$
DECLARE
    bolton_id INT;
BEGIN
    SELECT id INTO bolton_id FROM councils WHERE slug = 'bolton';
    
    -- Authority
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Authority', 'Authority', 'text', false, false, false, false, NOW(), NOW());
    
    -- Service Area (CATEGORY)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Service Area', 'Service Area', 'text', false, false, false, true, NOW(), NOW());
    
    -- Description
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Description', 'Description', 'text', false, false, false, false, NOW(), NOW());
    
    -- Payment Date (Invoice) (DATE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Payment Date (Invoice)', 'Payment Date', 'date', false, false, true, false, NOW(), NOW());
    
    -- Amount (AMOUNT)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Amount', 'Amount', 'number', false, true, false, false, NOW(), NOW());
    
    -- Supplier (VENDOR)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bolton_id, 'Supplier', 'Supplier', 'text', true, false, false, false, NOW(), NOW());
END $$;

-- ============================================================================
-- INSERT BURY METROPOLITAN BOROUGH COUNCIL
-- ============================================================================

INSERT INTO councils (
    slug,
    display_name,
    website_url,
    population,
    file_format,
    temporal_pattern,
    access_pattern,
    created_at,
    updated_at
) VALUES (
    'bury',
    'Bury Metropolitan Borough Council',
    'https://www.bury.gov.uk/council-and-democracy/budgets-and-spending/payments-to-suppliers',
    194000,
    2, -- XLSX
    1, -- Monthly
    1, -- DirectDownload
    NOW(),
    NOW()
);

-- Add Bury schemas
DO $$
DECLARE
    bury_id INT;
BEGIN
    SELECT id INTO bury_id FROM councils WHERE slug = 'bury';
    
    -- Auth
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Auth', 'Authority', 'text', false, false, false, false, NOW(), NOW());
    
    -- ProClass (CATEGORY)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'ProClass', 'Category', 'text', false, false, false, true, NOW(), NOW());
    
    -- Supplier (VENDOR)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Supplier', 'Supplier', 'text', true, false, false, false, NOW(), NOW());
    
    -- Date (DATE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Date', 'Payment Date', 'date', false, false, true, false, NOW(), NOW());
    
    -- Dept
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Dept', 'Department', 'text', false, false, false, false, NOW(), NOW());
    
    -- Cost Code
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Cost Code', 'Cost Code', 'text', false, false, false, false, NOW(), NOW());
    
    -- Invoiced (Amount) (AMOUNT)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, created_at, updated_at)
    VALUES (bury_id, 'Invoiced (Amount)', 'Amount', 'number', false, true, false, false, NOW(), NOW());
END $$;

-- ============================================================================
-- VERIFY SEEDING
-- ============================================================================

-- Show all councils
SELECT 
    id, 
    slug, 
    display_name,
    file_format,
    temporal_pattern
FROM councils 
ORDER BY id;



SELECT 
    c.id,
    c.slug,
    COUNT(cs.id) as schema_count
FROM councils c
LEFT JOIN council_schemas cs ON cs.council_id = c.id
GROUP BY c.id, c.slug
ORDER BY c.id;

COMMIT;