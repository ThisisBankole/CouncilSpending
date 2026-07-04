# REST API

All endpoints are `GET` and return JSON. Councils are identified by their slug
(e.g. `manchester`, `tower-hamlets`) — get the full list from `/councils`.
Fiscal years follow the UK convention (April–March): `fiscalYear=2025` means
April 2025 – March 2026.

## Councils

### GET /councils

All covered councils with slug, display name, population and publishing details.

```bash
curl "https://council-api.arrakis.house/api/councils"
```

### GET /councils/coverage

Per-council data coverage: date range and transaction count. This is what the
[Coverage](/docs/coverage) page renders.

```bash
curl "https://council-api.arrakis.house/api/councils/coverage"
```

## Transactions

### GET /transactions

The main listing. Filter and page through payments.

| Parameter | Type | Notes |
| --- | --- | --- |
| `council` | string | council slug |
| `fiscalYear` | int | e.g. `2025` for FY 2025/26 |
| `vendorSearch` | string | case-insensitive supplier match |
| `startDate` / `endDate` | date | ISO dates, inclusive |
| `page` / `pageSize` | int | defaults 1 / 50 |

```bash
curl "https://council-api.arrakis.house/api/transactions?council=manchester&fiscalYear=2025&pageSize=2"
```

```json
{
  "council": "Manchester City Council",
  "totalCount": 95613,
  "page": 1,
  "pageSize": 2,
  "totalPages": 47807,
  "transactions": [
    {
      "id": 1550259,
      "date": "2025-12-02T00:00:00",
      "vendor": "Master Moves Ltd",
      "amount": 1577.59,
      "currency": "GBP",
      "category": "Equipment",
      "purpose": "Removal Services",
      "councilName": "Manchester City Council"
    }
  ]
}
```

### GET /transactions/search

Quick vendor search, optionally scoped to a council.

```bash
curl "https://council-api.arrakis.house/api/transactions/search?vendor=Amazon&council=hackney"
```

### GET /transactions/summary

Totals for one council: `?council=<slug>`.

### GET /transactions/fiscal-years

Which fiscal years have data, optionally per council.

### GET /transactions/export

Same filters as `/transactions`, returns a CSV download.

```bash
curl -o spending.csv "https://council-api.arrakis.house/api/transactions/export?council=salford&fiscalYear=2025"
```

## Awarded contracts

### GET /awardedcontracts

Search public contract awards.

| Parameter | Type | Notes |
| --- | --- | --- |
| `search` | string | matches title, description, supplier |
| `organisation` | string | exact awarding body name |
| `minValue` / `maxValue` | decimal | awarded value range (GBP) |
| `awardedFrom` / `awardedTo` | date | award date range |
| `page` / `pageSize` | int | defaults 1 / 50 |

```bash
curl "https://council-api.arrakis.house/api/awardedcontracts?search=housing&minValue=100000"
```

### GET /awardedcontracts/organisations

The awarding bodies present in the data.

### GET /awardedcontracts/stats

Headline statistics across the contracts dataset.
