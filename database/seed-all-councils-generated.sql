BEGIN;

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'barking-and-dagenham', 'Barking and Dagenham', 'https://www.lbbd.gov.uk/council-spending', 220000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'barking-and-dagenham');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'barking-and-dagenham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barking-and-dagenham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Gross', 'Gross Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'barking-and-dagenham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Gross');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Category', 'Supplier Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'barking-and-dagenham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Description', 'Cost Centre Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'barking-and-dagenham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'barnet', 'Barnet', 'https://open.barnet.gov.uk/dataset/expenditure-over-500', 400000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'barnet');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Distribution Amount', 'Amount', 'text', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Distribution Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expenditure Type', 'Expenditure Type', 'text', False, False, False, True, True, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expenditure Type');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Hierarchy - Department', 'Department', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Hierarchy - Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Hierarchy - Directorate', 'Directorate', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Hierarchy - Directorate');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Reference Number', 'Payment Reference', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Reference Number');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Number', 'Payment Number', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'barnet'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Number');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'bexley', 'Bexley', 'https://www.bexley.gov.uk/about-council/spending-and-budget-information/payments-over-ps500', 250000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'bexley');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expense Type', 'Expense Type', 'text', False, False, False, True, True, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expense Type');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service Area', 'Service Area', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service Area');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Directorate', 'Directorate', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Directorate');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Number', 'Transaction Number', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Number');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Number', 'Supplier Number', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Number');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Non Recoverable VAT', 'Non Recoverable VAT', 'number', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bexley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Non Recoverable VAT');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'brent', 'Brent', 'https://data.brent.gov.uk/dataset/what-we-spend-vq756', 340000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'brent');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Vendor Name 2', 'Vendor Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Vendor Name 2');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Vendor Name', 'Vendor Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Vendor Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Description', 'Cost Centre Description', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Description');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Subjective desctiption', 'Subjective Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Subjective desctiption');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Subjective description', 'Subjective Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Subjective description');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Code', 'Cost Centre Code', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Code');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Subjective Code', 'Subjective Code', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Subjective Code');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Non Recoverable VAT', 'Non Recoverable VAT', 'number', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'brent'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Non Recoverable VAT');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'bromley', 'Bromley', 'https://www.bromley.gov.uk/council-democracy/council-spending/2', 330000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'bromley');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT_DATE', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT_DATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'SUPPLIER_NAME_REDACTED', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'SUPPLIER_NAME_REDACTED');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Net Amount', 'text', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'SUBJ_DESCRIPTION', 'Subject Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'SUBJ_DESCRIPTION');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'SERVICE_AREA', 'Service Area', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'SERVICE_AREA');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PORTFOLIO', 'Portfolio', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PORTFOLIO');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT_NUMBER', 'Payment Number', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT_NUMBER');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'VENDOR_TYPE_LOOKUP_CODE', 'Vendor Type', 'text', False, False, False, False, False, now(), now()
FROM councils WHERE slug = 'bromley'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'VENDOR_TYPE_LOOKUP_CODE');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'camden', 'Camden', 'https://opendata.camden.gov.uk/Finance/Camden-Council-Spend-Over-500-GBP/3ixw-qvb8/data_preview', 330000, 1, 1, 3, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'camden');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'payment_date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'camden'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'payment_date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'beneficiary_name', 'Beneficiary Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'camden'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'beneficiary_name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'amount_gbp', 'Amount (GBP)', 'decimal', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'camden'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'amount_gbp');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'purpose', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'camden'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'purpose');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'organisational_unit', 'Organisational Unit', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'camden'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'organisational_unit');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'croydon', 'Croydon', 'https://www.croydon.gov.uk/democracy/budgets-and-spending/council-spending-over-500', 380000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'croydon');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'croydon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Vendor Name', 'Vendor Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'croydon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Vendor Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'croydon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cost Centre Description', 'Cost Centre Description', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'croydon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cost Centre Description');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Subjective Description', 'Subjective Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'croydon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Subjective Description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'ealing', 'Ealing', 'https://www.ealing.gov.uk/transparency', 367000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'ealing');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amended Supplier Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amended Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Net Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service Label', 'Service', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service Label');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expenditure Category', 'Expenditure Category', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'ealing'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expenditure Category');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'enfield', 'Enfield', 'https://www.enfield.gov.uk/transparency', 333000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'enfield');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'enfield'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'enfield'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Net Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'enfield'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service Area Categorisation', 'Service Area', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'enfield'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service Area Categorisation');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expenses Type', 'Expense Type', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'enfield'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expenses Type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'greenwich', 'Greenwich', 'https://www.royalgreenwich.gov.uk/transparency', 290000, 2, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'greenwich');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment_Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'greenwich'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment_Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Creditor_Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'greenwich'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Creditor_Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Invoice Line Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'greenwich'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Invoice Line Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'LA Department', 'Department', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'greenwich'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'LA Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expenditure Category/Description', 'Expenditure Category', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'greenwich'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expenditure Category/Description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'hackney', 'Hackney', 'https://hackney.gov.uk/transparency', 280000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'hackney');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, '4. DATE PAID', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'hackney'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = '4. DATE PAID');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, '5. BENEFICIARY', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'hackney'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = '5. BENEFICIARY');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Total', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'hackney'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Total');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, '9. MERCHANT CATEGORY', 'Merchant Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'hackney'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = '9. MERCHANT CATEGORY');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, '8. PURPOSE OF EXPENDITURE', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'hackney'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = '8. PURPOSE OF EXPENDITURE');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'hammersmith-and-fulham', 'Hammersmith and Fulham', 'https://www.lbhf.gov.uk/transparency', 185000, 2, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'hammersmith-and-fulham');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'hammersmith-and-fulham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'hammersmith-and-fulham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, ' Amount £ (Ex VAT) ', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'hammersmith-and-fulham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = ' Amount £ (Ex VAT) ');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service Area/Capital Project Description', 'Service Area', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'hammersmith-and-fulham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service Area/Capital Project Description');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'GL Account Description', 'GL Account', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'hammersmith-and-fulham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'GL Account Description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'haringey', 'Haringey', 'https://www.haringey.gov.uk/transparency', 270000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'haringey');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'haringey'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'haringey'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'haringey'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Department', 'Department', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'haringey'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'haringey'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'harrow', 'Harrow', 'https://www.harrow.gov.uk/transparency', 260000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'harrow');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Date incurred - Payment date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'harrow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Date incurred - Payment date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Beneficiary', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'harrow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Beneficiary');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Gross', 'Gross Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'harrow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Gross');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Department', 'Department', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'harrow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Category/Purpose', 'Category/Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'harrow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Category/Purpose');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'havering', 'Havering', 'https://www.havering.gov.uk/transparency', 260000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'havering');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Date', 'Transaction Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'havering'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Beneficiary', 'Beneficiary', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'havering'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Beneficiary');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount (excluding VAT)', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'havering'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount (excluding VAT)');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Merchant Category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'havering'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Merchant Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose of Expenditure', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'havering'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose of Expenditure');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'hillingdon', 'Hillingdon', 'https://www.hillingdon.gov.uk/transparency', 310000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'hillingdon');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Paym Acc Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Paym Acc Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Actual Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Actual Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Vendor Name', 'Vendor Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Vendor Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Distrib Amount SUM', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Distrib Amount SUM');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Cclvl4 Desc', 'Department', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Cclvl4 Desc');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Account Desc', 'Account Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'hillingdon'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Account Desc');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'hounslow', 'Hounslow', 'https://www.hounslow.gov.uk/transparency', 290000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'hounslow');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PaymentDate', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'hounslow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PaymentDate');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'BeneficiaryName', 'Beneficiary Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'hounslow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'BeneficiaryName');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'hounslow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'CategoryInternalName', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'hounslow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'CategoryInternalName');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'hounslow'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'islington', 'Islington', 'https://www.islington.gov.uk/transparency', 240000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'islington');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Date', 'Transaction Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'islington'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier Name', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'islington'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Net Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'islington'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Department', 'Department', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'islington'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Spend Type', 'Spend Type', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'islington'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Spend Type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'kingston-upon-thames', 'Kingston upon Thames', 'https://www.kingston.gov.uk/your-council/privacy-and-data/local-government-transparency-code/finance', 177000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'kingston-upon-thames');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'kingston-upon-thames'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'kingston-upon-thames'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount £ (Excl VAT)', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'kingston-upon-thames'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount £ (Excl VAT)');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'kingston-upon-thames'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expense Type', 'Expense Type', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'kingston-upon-thames'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expense Type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'lambeth', 'Lambeth', 'https://www.lambeth.gov.uk/about-council/transparency-open-data/financial-information/expenditure-over-ps500', 317000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'lambeth');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT_DATE', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'lambeth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT_DATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name *******', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'lambeth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name *******');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'lambeth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Directorate', 'Directorate', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'lambeth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Directorate');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Subjective Description', 'Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'lambeth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Subjective Description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'lewisham', 'Lewisham', 'https://lewisham.gov.uk/', 305000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'lewisham');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT DATE', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'lewisham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT DATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'SUPPLIER', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'lewisham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'SUPPLIER');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, '£ SPEND (EXCLUDING VAT)', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'lewisham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = '£ SPEND (EXCLUDING VAT)');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'SERVICE', 'Service', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'lewisham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'SERVICE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'DESCRIPTION', 'Description', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'lewisham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'DESCRIPTION');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'merton', 'Merton', 'https://www.merton.gov.uk/', 206000, 1, 3, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'merton');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Payment Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'merton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'merton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Gross Invoice Value', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'merton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Gross Invoice Value');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Directorate', 'Directorate', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'merton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Directorate');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose of Expenditure', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'merton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose of Expenditure');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'newham', 'Newham', 'https://www.newham.gov.uk/', 353000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'newham');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Date', 'Transaction Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'newham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'BENEFICIARY', 'Beneficiary', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'newham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'BENEFICIARY');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'newham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Merchant Category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'newham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Merchant Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'newham'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'redbridge', 'Redbridge', 'https://data.redbridge.gov.uk/', 305000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'redbridge');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Date', 'Transaction Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'redbridge'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier description', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'redbridge'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier description');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'redbridge'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'redbridge'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Account description', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'redbridge'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Account description');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'richmond', 'Richmond', 'https://www.richmond.gov.uk/', 198000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'richmond');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT DATE', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'richmond'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT DATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYEE', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'richmond'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYEE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT AMOUNT', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'richmond'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT AMOUNT');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'DIRECTORATE', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'richmond'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'DIRECTORATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'ACTIVITY', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'richmond'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'ACTIVITY');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'southwark', 'Southwark', 'https://www.southwark.gov.uk/', 318000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'southwark');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'southwark'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'beneficiary', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'southwark'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'beneficiary');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'southwark'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'southwark'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'summary of purpose', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'southwark'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'summary of purpose');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'sutton', 'Sutton', 'https://www.sutton.gov.uk/', 206000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'sutton');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'sutton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'sutton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount £ (Excl VAT)', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'sutton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount £ (Excl VAT)');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'sutton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expense Type', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'sutton'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expense Type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'tower-hamlets', 'Tower Hamlets', 'https://www.towerhamlets.gov.uk/', 319000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'tower-hamlets');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'tower-hamlets'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'tower-hamlets'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'tower-hamlets'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'tower-hamlets'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expense Type', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'tower-hamlets'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expense Type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'waltham-forest', 'Waltham Forest', 'https://www.walthamforest.gov.uk/', 276000, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'waltham-forest');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'waltham-forest'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'waltham-forest'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Invoice Amount ', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'waltham-forest'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Invoice Amount ');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Division', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'waltham-forest'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Division');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Service', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'waltham-forest'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Service');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'wandsworth', 'Wandsworth', 'https://www.wandsworth.gov.uk/', 329000, 1, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'wandsworth');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT DATE', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'wandsworth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT DATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYEE', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'wandsworth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYEE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'PAYMENT AMOUNT', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'wandsworth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'PAYMENT AMOUNT');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'DIRECTORATE', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'wandsworth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'DIRECTORATE');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'ACTIVITY', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'wandsworth'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'ACTIVITY');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'westminster', 'Westminster', 'https://www.westminster.gov.uk/', 261000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'westminster');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Posting date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'westminster'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Posting date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'westminster'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'westminster'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Department', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'westminster'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Expense type', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'westminster'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Expense type');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'city-of-london', 'City of London', 'https://www.cityoflondon.gov.uk/', 8600, 2, 1, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'city-of-london');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Payment Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'city-of-london'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Payment Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Supplier Name', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'city-of-london'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Supplier Name');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Net Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'city-of-london'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Net Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Department', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'city-of-london'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Department');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose of Expenditure', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'city-of-london'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose of Expenditure');

INSERT INTO councils (slug, display_name, website_url, population, file_format, temporal_pattern, access_pattern, created_at, updated_at)
SELECT 'gmca', 'Greater Manchester Combined Authority', 'https://www.greatermanchester-ca.gov.uk/', 2800000, 1, 2, 1, now(), now()
WHERE NOT EXISTS (SELECT 1 FROM councils WHERE slug = 'gmca');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Transaction Date', 'Date', 'date', False, False, True, False, False, now(), now()
FROM councils WHERE slug = 'gmca'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Transaction Date');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Beneficiary', 'Supplier', 'text', True, False, False, False, False, now(), now()
FROM councils WHERE slug = 'gmca'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Beneficiary');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Amount', 'Amount', 'number', False, True, False, False, False, now(), now()
FROM councils WHERE slug = 'gmca'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Amount');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Procurement Category', 'Category', 'text', False, False, False, True, False, now(), now()
FROM councils WHERE slug = 'gmca'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Procurement Category');

INSERT INTO council_schemas (council_id, column_name, display_name, column_type, is_vendor_field, is_amount_field, is_date_field, is_category_field, is_purpose_field, created_at, updated_at)
SELECT id, 'Purpose of Spend', 'Purpose', 'text', False, False, False, False, True, now(), now()
FROM councils WHERE slug = 'gmca'
AND NOT EXISTS (SELECT 1 FROM council_schemas cs WHERE cs.council_id = councils.id AND cs.column_name = 'Purpose of Spend');
COMMIT;