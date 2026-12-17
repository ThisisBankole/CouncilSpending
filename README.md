# Public Listener

**Public Listener** is an open platform for exploring how public money is spent across the UK.

It brings public-sector transparency data into one searchable, understandable view. Instead of navigating disconnected council websites, spreadsheets, PDF releases and central government procurement systems, users can search payments and awarded contracts from one place.

The platform is designed for residents, journalists, researchers, campaigners and public-sector organisations that need a clearer picture of government spending.

## What it covers

### Council spending

Public Listener searches individual payments published by UK local authorities.

Users can:

- Search payments by supplier, council or date
- Compare spending across councils
- Browse fiscal-year and recent transaction records
- View council summaries, top suppliers and transaction details
- Export relevant council spending data

Council records include the payment date, supplier or vendor, amount, council, category and published purpose where available.

### Public sector contracts

Public Listener also brings together awarded contract notices from UK public bodies, including central government departments, councils, NHS organisations and other public-sector organisations.

Users can:

- Search contracts by title, description or supplier
- Filter awards by organisation and date
- Browse contract values and awarding bodies
- Identify awards made to SMEs and voluntary or community sector organisations

Each contract record includes the awarding organisation, supplier, contract title, description, awarded value, award and publication dates, and procurement classification.

## How the platform works

Public Listener collects published transparency data, processes it into a consistent format and makes it available through both a web interface and a public API.

The data pipeline:

1. Finds and downloads published spending records from councils and public-sector sources
2. Parses different spreadsheet and file formats
3. Deduplicates and normalises records
4. Makes the cleaned data searchable and available for analysis

Council datasets vary in format and publishing standards. Public Listener preserves the source information while presenting it consistently, and does not present council category labels or supplier names as if they were universally standardised.

## Platform surfaces

- **Public web application**: Council spending search, contract search, council profiles, coverage information and API documentation
- **Public API**: Machine-readable access to councils, transactions, award notices, coverage and exports
- **Administration application**: Management of councils and schemas, background scraping jobs and data-processing operations
- **Ingestion and processing services**: Scheduled and on-demand collection of council and contract data

## Coverage and limitations

Coverage is expanding as councils and public bodies are added. Different organisations publish data to different thresholds and schedules, so the available history and completeness are not uniform.

The published records are the source of truth. Occasional inconsistencies in amounts, dates, categories or supplier names can originate in the source data. Public Listener preserves and exposes these records rather than claiming to provide an independently audited account of public expenditure.

## API and reuse

The platform provides a public REST API and CSV exports for researchers and developers. The API includes council lists and coverage, council transactions, vendor search, fiscal-year summaries and awarded contracts.

No API key is required. Data is refreshed daily, and bulk analysis should use CSV exports rather than repeatedly requesting paginated JSON.
