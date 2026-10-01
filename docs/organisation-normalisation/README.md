# Public Spending organisation-name audit

Audit date: 1 October 2026. The audit began read-only; the user subsequently confirmed the name groups and authorised application and deployment.

## Applied user-reviewed mappings

The schema and user-confirmed mappings were committed on 1 October 2026 after a successful rolled-back dry run. 114 groups (the corrected 113-group table plus Enfield) link 159 aliases. The directory now has 1,049 canonical organisations while preserving all 1,208 original organisation records. UK Shared Business Services remains separate from NHS Shared Business Services. Preferred names use an existing published spelling from each confirmed group; Enfield uses the explicitly agreed display name.

Both application builds passed, along with five canonical-name regression tests. The database transaction checked every existing contract field using a full-row hash, original buyer names, contract buyer links, flat canonical relationships, 15,573 contract records and the unchanged raw value sum of 509,945,148,990.18. This is the stored sum, not a validated expenditure total.

The backend is live at Cloudflare version `aff309e2-3141-49df-82a0-e98d4739696f`. Live checks confirmed 1,049 dropdown entries, aggregate dropdown counts of 15,573, one Enfield entry with 34 contracts, and identical canonical results for stable-ID, alias-ID, legacy-name and free-text searches. NHS SBS has 14 contracts and UK SBS has 252, under separate canonical IDs. The runtime image excludes local API-key files. Frontend deployment follows through the existing GitHub/Vercel production pipeline.

- `approved-name-mappings.json`: exact approved members, canonical IDs, display names and prior timestamps.
- `apply-confirmed-names.sql`: guarded schema-and-mapping transaction (one-time apply, not idempotent).
- `rollback-confirmed-names.sql`: restore reviewed links without removing schema or future imports.
- `rollback-before-2026-10-01.json`: complete local pre-change snapshot; excluded from Git and the container image.
- `user-confirmations.json`: user decisions and the UK/NHS exception.

The remaining sections and draft audit files describe the earlier investigation, before user approval and application. They are historical snapshots, not the current deployed-state record. New, unreviewed names remain separate; future imports must not merge them based only on Jev similarity.

## Full-inventory follow-up

The user requested work across all organisations after the pilot. All 1,208 records were screened against one another with case, punctuation, ampersand, edit-distance and distinguishing-token comparisons. This generated 299 candidate pairs involving 361 records. The retrieval heuristic can miss unrelated-looking aliases or acronyms and is not a complete entity-resolution guarantee.

Jev assessed all 299 pairs using only public names: 222 were classified as the same named organisation, 14 as uncertain/related, and 63 as different. These are pair counts, not numbers of approved merges or duplicate organisations. Some output was truncated during collection and those batches were rerun; do not infer billing from the 299 unique results alone.

Public Contracts Finder search recovered source samples for 436 organisations over 22 pages. The other 772 did not have their selected references recovered in that scan. Direct award references are not release IDs, so they cannot be passed unchanged to the release endpoint. Each recovered record includes the public release URL and registered buyer identifier. Some identical database names have multiple buyer identifiers; no candidate pair had a single matching registered buyer identifier on both sides. Identical names, a shared postcode or different registered buyer accounts alone do not establish whether two legal buyers are identical.

Verification is therefore incomplete: no canonical links have been approved or applied. Public-source requests were stopped when the service rate-limited them and resumed only after its cooldown. All originals remain unchanged. Further verification needs correct historical source releases and authoritative organisation/register evidence, particularly for bodies with multiple accounts, shared procurement services and successors.

- `full-candidate-pairs.json`: local candidate retrieval, including IDs that were never sent to Jev.
- `full-jev-assessments.json`: all 299 name-only assessments and probabilities; not a merge list.
- `source-references.json`: selected public award references for every database organisation.
- `source-verification.json`: public buyer evidence recovered for 436 organisations.
- `full-directory-review.json`: a review entry for every organisation, preserving separate identities until verified.
- `tools/organisation-audit.mjs`: read-only verification and Jev runner. It reads the local key directly, emits JSON, performs no database/filesystem writes, validates typed responses and sends only names to Jev.

## Implementation prepared, not deployed

The application now supports optional canonical links and preferred display names while keeping `PublicBody.Name` and contract-to-source-body references unchanged. A reversible EF migration adds the optional fields and a self-link check. No mappings are embedded in the schema migration. Future imports preserve the exact published buyer name and public buyer ID; previously imported exact names cannot be reconstructed from the organisation table and are not falsely backfilled as exact source values.

The Postgres search implementation groups approved aliases, accepts stable organisation IDs, supports legacy name filters and returns the published buyer name separately. The organisation dropdown aggregates counts by canonical ID and uses explicit verified types when present, with a conservative fallback for untyped records. Unknown imports continue to create separate records; Jev is not allowed to silently merge them during ingestion.

Validation: API build and frontend TypeScript checks passed. Five canonical-name tests passed, including Postgres query translation for grouped search and dropdown counts. Tests used major runtime roll-forward because this machine has .NET 10 but no .NET 9 runtime. The test project's EF Core reference was aligned with the infrastructure version. This is not a live application or data-migration test.

No live database schema, organisation data, deployment or search index has been changed. Application deployment requires the migration and verified mappings; backend and frontend must be deployed together because the frontend now filters by organisation ID. Keep unresolved records separate. Before deployment, validate approved mapping IDs against fresh database state, reject chains/cycles or conflicting evidence, retain a reversible mapping audit and compare contract IDs/counts/values before and after.

## Findings

- 1,208 PublicBodies records and 15,573 AwardedContracts records.
- Baseline sum of AwardedValue: 509,945,148,990.18. This is the raw stored sum, not a validated expenditure total; contract records and values may overlap or contain source errors.
- All 1,208 organisation records have null OrganizationType and Region.
- A conservative case/spacing/punctuation/ampersand comparison produced 24 candidate groups containing 50 organisation records, linked to 821 contract records. These are possible duplicates, not confirmed duplicates, and this pass does not detect all abbreviations or alternate names.
- The importer currently resolves buyers using only trimmed uppercase names. It does not retain authoritative buyer identifiers. PublicBody has no alias or canonical-identity relationship; the OCDS party DTO retains id/name/roles but omits structured identifier data.
- The frontend filters by names and separates councils using name keywords. Canonical IDs and explicit organisation types would remove these fragile dependencies.

## Files

- `organisation-inventory.json`: all organisation records, original names, current metadata, contract counts and raw value sums.
- `candidate-groups.json`: deterministic candidate groups for identity review; no model results.
- `canonical-pilot.json`: five proposed source-backed directory entries, linked to existing record IDs and published names. No new alias has been approved or applied.
- `jev-pilot-results.json`: name-level Jev assessments for 24 comparisons, including ambiguous cases and negative controls.
- `jev-pilot-request-response.json`: the exact sanitised request and response for reproducibility. No API key, internal record ID, contract count, value or database credential was sent or recorded in this request.

## Pilot

| Proposed display name | Existing records | Linked contracts | Official evidence |
| --- | ---: | ---: | --- |
| Enfield Council | 5 | 34 | [Enfield Council](https://www.enfield.gov.uk/services/councillors-and-democracy/election-boundaries) |
| Basingstoke and Deane Borough Council | 2 | 23 | [Council contact information](https://www.basingstoke.gov.uk/visitus) |
| Bath and North East Somerset Council | 2 | 32 | [Council contact information](https://www.bathnes.gov.uk/contact-us) |
| Defra | 8 | 143 | [Government organisation directory](https://www.gov.uk/government/organisations/department-for-environment-food-rural-affairs) |
| Redbridge Council | 1 | 4 | [Council news](https://www.redbridge.gov.uk/news/) |

These sources support the preferred names, not the identity of every source contract buyer. Register identifiers and buyer-level evidence still need verification before migration. Website URIs in the draft are directory evidence keys, not legal identifiers. Redbridge is a single-record baseline, not a duplicate claim.

## Establishing the directory

1. Keep a stable internal organisation ID, separate official and display names, organisation type, aliases, authoritative identifiers, evidence URL and verification date.
2. Verify council names and GSS codes against the appropriate [ONS administrative geography registers](https://www.ons.gov.uk/methodology/geography/geographicalproducts/namescodesandlookups/namesandcodeslistings/namesandcodesforadministrativegeography), using the historical register applicable to the buyer/date. A geography code alone does not prove procurement identity. County, district, parish, combined and successor authorities need separate treatment.
3. Verify other public bodies against their official government or NHS directories. For registered companies use [Companies House names and numbers](https://www.gov.uk/guidance/searching-the-companies-house-register). Companies House does not cover every public body.
4. Recover structured buyer identifiers from source notices where available. Use deterministic identifier matching first, then approved alias lookup. Name similarities only generate candidates.
5. Preserve every originally published buyer name at the contract/source-record level. An organisation-level alias list alone cannot reconstruct the original buyer name for each contract.
6. Record effective dates and predecessor/successor or parent/subsidiary relationships separately. Do not treat related entities as identical.

## Jev-assisted review

The [TypeSafe entity-alignment cookbook](https://docs.typesafe.ai/cookbooks/entity_alignment) informs a three-outcome comparison: different entities, uncertain/related entities needing review, or the same entity. Code supplies candidate names and evidence; Jev supplies a typed judgment, not a newly invented name or permission to merge.

For each candidate pair, supply the published buyer name, verified canonical name, register IDs with schemes, location and dated source evidence when available. Distinguish shared purchasing services from legal buyers. Include an explicit insufficient-evidence outcome. Store model/version, evidence, question, probabilities and review decision. Evaluate on labelled examples before allowing any automatic acceptance; model confidence is not identity proof.

The user supplied a key in the Git-ignored API `appsettings.Local.json` and explicitly approved sending only organisation names and public reference information to TypeSafe. The pilot read that file directly; application configuration and production integration were not changed. The key was used only for authentication and was not logged or saved in audit artifacts.

One batched request evaluated 24 comparisons using `jev-latest`, which resolved to `jev-1.13.0`. Recorded usage was 5,907 input tokens and 379 output tokens. All 24 returned typed Score answers with valid three-level distributions. Routing in the report uses the highest-probability level, not an automatic merge threshold.

- All 18 pilot source names were assessed as the same named organisation as their proposed canonical name. These include exact-name baselines, not 18 independently discovered duplicates. The pilot covers five canonical entries: Enfield (5 source records), Basingstoke and Deane (2), Bath and North East Somerset (2), Defra (8), and Redbridge (1).
- The three Defra commercial/group-procurement labels were assessed as uncertain or related, rather than the same organisation.
- Enfield versus Redbridge, Bath and North East Somerset versus North Somerset, and the joint Redditch/Bromsgrove buyer versus Bromsgrove alone were assessed as different. These three controls support the intended separation but do not constitute a representative accuracy benchmark.
- At the pilot stage no source-notice buyer identifiers had been checked. The full-inventory follow-up above records recovered samples, but every mapping remains review-only; confidence is not proof of legal buyer identity. No database changes were made.

The [API reference](https://docs.typesafe.ai/api) and [Score guidance](https://docs.typesafe.ai/primitives/score) were checked before the pilot. The TypeSafe skill informed the typed, three-outcome assessment and the separation between model judgments and database actions.

## Safety and next steps

- Obtain source-notice buyer evidence and identifiers for the pilot and review the proposed aliases alongside the recorded Jev assessments. Do not rerun unchanged comparisons unnecessarily.
- Keep Defra Commercial, Defra group Commercial and GCO - Defra Group Commercial unresolved: these labels may purchase on behalf of other bodies. Keep joint Redditch/Bromsgrove separate from either individual council.
- Implement reversible canonical links and import resolution only after review. Do not delete contracts or modify dates, values or suppliers as part of buyer-name regularisation.
- Before and after any application, compare contract IDs/counts and raw value totals in a consistent snapshot; account for ongoing imports. Rebuild affected search indexes and filter by canonical ID.
- This audit covers council and other organisation buyers in Public Spending. AwardedSupplier names are a separate inventory and matching task.

The initial pilot changed only audit artifacts. The follow-up prepared application changes and an unapplied migration; live database records, deployment and search indexes remain unchanged. The local key is excluded from Git, Docker build context and .NET publish output.
