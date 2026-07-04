# Data dictionary

## Transaction fields

| Field | Meaning |
| --- | --- |
| `date` | Payment date as reported by the council |
| `vendor` | Supplier / beneficiary name as published. Names are not normalised — the same company can appear under several spellings |
| `amount` | Payment value in GBP. Usually net of VAT, but this varies by council's published format |
| `currency` | Always `GBP` at present |
| `category` | The council's own category label (e.g. service area, merchant category). Vocabulary differs per council |
| `purpose` | Free-text description of what the payment was for, where the council publishes one |
| `councilName` | The paying authority |

## Things to know before analysing

- **Negative amounts are real** — they are credits and refunds, not errors.
- **Fiscal years run April–March.** `fiscalYear=2025` covers 1 April 2025 to
  31 March 2026. A payment in January 2026 belongs to fiscal year 2025.
- **Thresholds vary.** Most councils publish payments of £500 and over; some
  publish from £250. Absence of small payments is a publishing choice, not
  missing data.
- **Categories are not comparable across councils.** Each council uses its own
  labels; comparing categories between councils requires your own mapping.
- **Occasional date outliers exist** in source data (e.g. clearly wrong years
  on a handful of rows). They are preserved as published.

## Contract fields

| Field | Meaning |
| --- | --- |
| `title` / `description` | The contract notice text |
| `awardedSupplier` | Winning supplier |
| `awardedValue` | Awarded value in GBP |
| `awardedDate` / `publishedDate` | Award and publication dates |
| `organisation` | The awarding public body |
| `awardedToSme` / `awardedToVcse` | Whether the winner is a small/medium enterprise or a voluntary/community organisation |
| `cpvDescription` | Procurement classification (CPV) description |
