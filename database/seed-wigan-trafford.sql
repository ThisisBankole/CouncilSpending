BEGIN;

-- ============================================================================
-- INSERT WIGAN COUNCIL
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
    'wigan',
    'Wigan Metropolitan Borough Council',
    'https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/',
    330000,
    1, -- CSV
    3, -- RollingCumulative
    1, -- DirectDownload
    NOW(),
    NOW()
);

-- Add Wigan schemas
DO $$
DECLARE
    wigan_id INT;
BEGIN
    SELECT id INTO wigan_id FROM councils WHERE slug = 'wigan';
    
    -- Beneficiary (VENDOR)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (wigan_id, 'Beneficiary', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW());
    
    -- Date (DATE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (wigan_id, 'Date', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW());
    
    -- Merchant Category (CATEGORY & PURPOSE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (wigan_id, 'Merchant Category', 'Category', 'text', false, false, false, true, true, NOW(), NOW());
    
    -- Amount (Net of VAT) (AMOUNT)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (wigan_id, 'Amount (Net of VAT)', 'Amount', 'number', false, true, false, false, false, NOW(), NOW());
END $$;

-- ============================================================================
-- INSERT TRAFFORD COUNCIL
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
    'trafford',
    'Trafford Metropolitan Borough Council',
    'https://www.trafford.gov.uk/about-your-council/open-data/docs/',
    237000,
    1, -- CSV
    3, -- RollingCumulative
    1, -- DirectDownload
    NOW(),
    NOW()
);

-- Add Trafford schemas
DO $$
DECLARE
    trafford_id INT;
BEGIN
    SELECT id INTO trafford_id FROM councils WHERE slug = 'trafford';
    
    -- OrganisationLabel
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'OrganisationLabel', 'Organisation', 'text', false, false, false, false, false, NOW(), NOW());
    
    -- OrganisationalUnit
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'OrganisationalUnit', 'Department', 'text', false, false, false, false, false, NOW(), NOW());
    
    -- BeneficiaryName (VENDOR)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'BeneficiaryName', 'Supplier', 'text', true, false, false, false, false, NOW(), NOW());
    
    -- PaymentDate (DATE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'PaymentDate', 'Payment Date', 'date', false, false, true, false, false, NOW(), NOW());
    
    -- TransactionNumber
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'TransactionNumber', 'Transaction Number', 'text', false, false, false, false, false, NOW(), NOW());
    
    -- Amount (AMOUNT)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'Amount', 'Amount', 'number', false, true, false, false, false, NOW(), NOW());
    
    -- Purpose (PURPOSE)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'Purpose', 'Purpose', 'text', false, false, false, false, true, NOW(), NOW());
    
    -- ProclassLabel (CATEGORY)
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'ProclassLabel', 'Category', 'text', false, false, false, true, false, NOW(), NOW());
    
    -- ProclassCode
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'ProclassCode', 'Category Code', 'text', false, false, false, false, false, NOW(), NOW());
    
    -- InvoiceNumber
    INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
    VALUES (trafford_id, 'InvoiceNumber', 'Invoice Number', 'text', false, false, false, false, false, NOW(), NOW());
END $$;

COMMIT;