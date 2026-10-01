-- Apply only the user-confirmed groups. Original rows and contract references remain untouched.
BEGIN;
SET LOCAL lock_timeout = '10s';
SET LOCAL statement_timeout = '90s';
LOCK TABLE "PublicBodies", "AwardedContracts" IN SHARE ROW EXCLUSIVE MODE;
DO $check$
BEGIN
 IF (SELECT count(*) FROM "PublicBodies") <> 1208 OR
    (SELECT count(*) FROM "AwardedContracts") <> 15573 OR
    (SELECT sum("AwardedValue") FROM "AwardedContracts") <> 509945148990.18 OR
    (SELECT md5(string_agg("Id"::text || ':' || "PublicBodyId"::text || ':' || "AwardedValue"::text, ',' ORDER BY "Id")) FROM "AwardedContracts") <> 'b84eaa045471f31b1346f8d9eebeb1ba'
 THEN RAISE EXCEPTION 'Database changed since rollback snapshot; refresh and review before applying'; END IF;
END $check$;
CREATE TEMP TABLE before_contracts AS SELECT count(*) n, sum("AwardedValue") amount,
 md5(string_agg(md5(to_jsonb(c)::text), '' ORDER BY "Id")) fingerprint FROM "AwardedContracts" c;
CREATE TEMP TABLE before_names AS SELECT "Id", "Name", "NormalizedName" FROM "PublicBodies";


ALTER TABLE "PublicBodies" ADD "CanonicalPublicBodyId" integer;

ALTER TABLE "PublicBodies" ADD "NameVerificationSource" character varying(2000);

ALTER TABLE "PublicBodies" ADD "NameVerifiedAt" timestamp with time zone;

ALTER TABLE "PublicBodies" ADD "PreferredName" character varying(500);

ALTER TABLE "AwardedContracts" ADD "PublishedBuyerId" character varying(500);

ALTER TABLE "AwardedContracts" ADD "PublishedBuyerName" character varying(500);

CREATE INDEX "IX_PublicBodies_CanonicalPublicBodyId" ON "PublicBodies" ("CanonicalPublicBodyId");

ALTER TABLE "PublicBodies" ADD CONSTRAINT "CK_PublicBodies_CanonicalNotSelf" CHECK ("CanonicalPublicBodyId" IS NULL OR "CanonicalPublicBodyId" <> "Id");

ALTER TABLE "PublicBodies" ADD CONSTRAINT "FK_PublicBodies_PublicBodies_CanonicalPublicBodyId" FOREIGN KEY ("CanonicalPublicBodyId") REFERENCES "PublicBodies" ("Id") ON DELETE RESTRICT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261001154838_AddCanonicalPublicBodyNames', '8.0.10');





CREATE TEMP TABLE approved_names(id integer PRIMARY KEY, original_name text, root_id integer, preferred_name text, review_source text);
INSERT INTO approved_names VALUES
(342, 'Animal and Plant Health Agency', 342, 'Animal and Plant Health Agency', 'User-confirmed name group 1, 2026-10-01; Jev-assisted review, not independent register verification'),
(607, 'Animal Plant and Health Agency', 342, 'Animal and Plant Health Agency', 'User-confirmed name group 1, 2026-10-01; Jev-assisted review, not independent register verification'),
(1189, 'Animal and Plant Health Agency (APHA)', 342, 'Animal and Plant Health Agency', 'User-confirmed name group 1, 2026-10-01; Jev-assisted review, not independent register verification'),
(101, 'ASPIRE HOUSING LIMITED', 101, 'ASPIRE HOUSING LIMITED', 'User-confirmed name group 2, 2026-10-01; Jev-assisted review, not independent register verification'),
(373, 'Aspire Housing', 101, 'ASPIRE HOUSING LIMITED', 'User-confirmed name group 2, 2026-10-01; Jev-assisted review, not independent register verification'),
(340, 'Basingstoke & Deane Borough Council', 340, 'Basingstoke & Deane Borough Council', 'User-confirmed name group 3, 2026-10-01; Jev-assisted review, not independent register verification'),
(913, 'Basingstoke and Deane Borough Council', 340, 'Basingstoke & Deane Borough Council', 'User-confirmed name group 3, 2026-10-01; Jev-assisted review, not independent register verification'),
(496, 'Bath and North East Somerset Council', 496, 'Bath and North East Somerset Council', 'User-confirmed name group 4, 2026-10-01; Jev-assisted review, not independent register verification'),
(1049, 'Bath & North East Somerset Council', 496, 'Bath and North East Somerset Council', 'User-confirmed name group 4, 2026-10-01; Jev-assisted review, not independent register verification'),
(747, 'BLUELIGHT COMMERCIAL LIMITED', 747, 'BLUELIGHT COMMERCIAL LIMITED', 'User-confirmed name group 5, 2026-10-01; Jev-assisted review, not independent register verification'),
(830, 'BlueLight Commercial', 747, 'BLUELIGHT COMMERCIAL LIMITED', 'User-confirmed name group 5, 2026-10-01; Jev-assisted review, not independent register verification'),
(658, 'British Business Bank', 658, 'British Business Bank', 'User-confirmed name group 6, 2026-10-01; Jev-assisted review, not independent register verification'),
(973, 'British Business Bank Plc', 658, 'British Business Bank', 'User-confirmed name group 6, 2026-10-01; Jev-assisted review, not independent register verification'),
(750, 'British Business Financial Services Limited', 750, 'British Business Financial Services Limited', 'User-confirmed name group 7, 2026-10-01; Jev-assisted review, not independent register verification'),
(1068, 'British Business Financial Services Ltd', 750, 'British Business Financial Services Limited', 'User-confirmed name group 7, 2026-10-01; Jev-assisted review, not independent register verification'),
(744, 'British Business Investments Ltd', 744, 'British Business Investments Ltd', 'User-confirmed name group 8, 2026-10-01; Jev-assisted review, not independent register verification'),
(1105, 'British Business Investments Limited', 744, 'British Business Investments Ltd', 'User-confirmed name group 8, 2026-10-01; Jev-assisted review, not independent register verification'),
(749, 'British Patient Capital Limited', 749, 'British Patient Capital Limited', 'User-confirmed name group 9, 2026-10-01; Jev-assisted review, not independent register verification'),
(1067, 'British Patient Capital Ltd', 749, 'British Patient Capital Limited', 'User-confirmed name group 9, 2026-10-01; Jev-assisted review, not independent register verification'),
(146, 'Bromsgrove District Council', 146, 'Bromsgrove District Council', 'User-confirmed name group 10, 2026-10-01; Jev-assisted review, not independent register verification'),
(1197, 'Bromsgrove District Councils', 146, 'Bromsgrove District Council', 'User-confirmed name group 10, 2026-10-01; Jev-assisted review, not independent register verification'),
(581, 'Cambridgeshire and Peterborough NHS Foundation Trust', 581, 'Cambridgeshire and Peterborough NHS Foundation Trust', 'User-confirmed name group 11, 2026-10-01; Jev-assisted review, not independent register verification'),
(1087, 'Camrbridgeshire and Peterborough NHS Foundation Trust', 581, 'Cambridgeshire and Peterborough NHS Foundation Trust', 'User-confirmed name group 11, 2026-10-01; Jev-assisted review, not independent register verification'),
(79, 'Cantium Business Solutions Limited', 79, 'Cantium Business Solutions Limited', 'User-confirmed name group 12, 2026-10-01; Jev-assisted review, not independent register verification'),
(775, 'Cantium Business Solutions Ltd', 79, 'Cantium Business Solutions Limited', 'User-confirmed name group 12, 2026-10-01; Jev-assisted review, not independent register verification'),
(481, 'Cheshire East Borough Council', 481, 'Cheshire East Borough Council', 'User-confirmed name group 13, 2026-10-01; Jev-assisted review, not independent register verification'),
(702, 'CHESHIRE EAST COUNCIL', 481, 'Cheshire East Borough Council', 'User-confirmed name group 13, 2026-10-01; Jev-assisted review, not independent register verification'),
(62, 'City of Doncaster Council', 62, 'City of Doncaster Council', 'User-confirmed name group 14, 2026-10-01; Jev-assisted review, not independent register verification'),
(621, 'Doncaster Metropolitan Borough Council', 62, 'City of Doncaster Council', 'User-confirmed name group 14, 2026-10-01; Jev-assisted review, not independent register verification'),
(276, 'Corporate Officer of the House of Commons', 276, 'Corporate Officer of the House of Commons', 'User-confirmed name group 15, 2026-10-01; Jev-assisted review, not independent register verification'),
(279, 'The Corporate Officer of the House of Commons', 276, 'Corporate Officer of the House of Commons', 'User-confirmed name group 15, 2026-10-01; Jev-assisted review, not independent register verification'),
(283, 'The Corporate officer for the House of Commons', 276, 'Corporate Officer of the House of Commons', 'User-confirmed name group 15, 2026-10-01; Jev-assisted review, not independent register verification'),
(287, 'The corporate office for the House of Commons', 276, 'Corporate Officer of the House of Commons', 'User-confirmed name group 15, 2026-10-01; Jev-assisted review, not independent register verification'),
(1030, 'Corporate Officer of the House of Commons UK Parliament', 276, 'Corporate Officer of the House of Commons', 'User-confirmed name group 15, 2026-10-01; Jev-assisted review, not independent register verification'),
(413, 'Coventry and Warwickshire Partnership NHS Trust', 413, 'Coventry and Warwickshire Partnership NHS Trust', 'User-confirmed name group 16, 2026-10-01; Jev-assisted review, not independent register verification'),
(866, 'Coventry And Warwickshire Partnership N H S Trust', 413, 'Coventry and Warwickshire Partnership NHS Trust', 'User-confirmed name group 16, 2026-10-01; Jev-assisted review, not independent register verification'),
(1163, 'Coventry & Warwickshire Partnership NHS Foundation Trust', 413, 'Coventry and Warwickshire Partnership NHS Trust', 'User-confirmed name group 16, 2026-10-01; Jev-assisted review, not independent register verification'),
(499, 'CPI (Centre for Process Innovation)', 499, 'CPI (Centre for Process Innovation)', 'User-confirmed name group 17, 2026-10-01; Jev-assisted review, not independent register verification'),
(1062, 'CENTRE FOR PROCESS INNOVATION LIMITED', 499, 'CPI (Centre for Process Innovation)', 'User-confirmed name group 17, 2026-10-01; Jev-assisted review, not independent register verification'),
(251, 'Department for Environment, Food & Rural Affairs', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(307, 'DEPARTMENT FOR ENVIRONMENT FOOD & RURAL AFFAIRS', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(462, 'DEPARTMENT FOR ENVIRONMENT, FOOD AND RURAL AFFAIRS', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(849, 'Department for Environment, Food, Rural Affairs', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(909, 'Department for the Environment, Food & Rural Affairs', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(1094, 'Department for Environment, Food & Rural Affairs (Defra)', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(1200, 'Department for Environment , Food & Rural affairs', 251, 'Department for Environment, Food & Rural Affairs', 'User-confirmed name group 18, 2026-10-01; Jev-assisted review, not independent register verification'),
(181, 'Department for Work and Pensions', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(364, 'Department for Work & Pensions', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(642, 'The Department for Work and Pensions', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(774, 'Department for Works and Pensions', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(788, 'Department for Work  & Pension', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(807, 'Department of Work and Pensions', 181, 'Department for Work and Pensions', 'User-confirmed name group 19, 2026-10-01; Jev-assisted review, not independent register verification'),
(256, 'Department of Health and Social Care (DHSC)', 256, 'Department of Health and Social Care (DHSC)', 'User-confirmed name group 20, 2026-10-01; Jev-assisted review, not independent register verification'),
(376, 'Department of Health and Social Care', 256, 'Department of Health and Social Care (DHSC)', 'User-confirmed name group 20, 2026-10-01; Jev-assisted review, not independent register verification'),
(1110, 'Department of Health and Social Care (London)', 256, 'Department of Health and Social Care (DHSC)', 'User-confirmed name group 20, 2026-10-01; Jev-assisted review, not independent register verification'),
(161, 'DRIVER & VEHICLE LICENSING AGENCY', 161, 'DRIVER & VEHICLE LICENSING AGENCY', 'User-confirmed name group 21, 2026-10-01; Jev-assisted review, not independent register verification'),
(196, 'DVLA - Driver & Vehicle Licensing Agency', 161, 'DRIVER & VEHICLE LICENSING AGENCY', 'User-confirmed name group 21, 2026-10-01; Jev-assisted review, not independent register verification'),
(449, 'East and North Hertfordshire Teaching NHS Trust', 449, 'East and North Hertfordshire Teaching NHS Trust', 'User-confirmed name group 22, 2026-10-01; Jev-assisted review, not independent register verification'),
(561, 'East & North Hertfordshire Teaching Hospital NHS Trust', 449, 'East and North Hertfordshire Teaching NHS Trust', 'User-confirmed name group 22, 2026-10-01; Jev-assisted review, not independent register verification'),
(687, 'East and North Hertfordshire Teaching Hospitals NHS Trust', 449, 'East and North Hertfordshire Teaching NHS Trust', 'User-confirmed name group 22, 2026-10-01; Jev-assisted review, not independent register verification'),
(1023, 'East and North Hertfordshire Teaching Hospital NHS Trust', 449, 'East and North Hertfordshire Teaching NHS Trust', 'User-confirmed name group 22, 2026-10-01; Jev-assisted review, not independent register verification'),
(5, 'East Suffolk Council', 5, 'East Suffolk Council', 'User-confirmed name group 23, 2026-10-01; Jev-assisted review, not independent register verification'),
(1096, 'East Suffolk District Council', 5, 'East Suffolk Council', 'User-confirmed name group 23, 2026-10-01; Jev-assisted review, not independent register verification'),
(75, 'Environment Agency', 75, 'Environment Agency', 'User-confirmed name group 24, 2026-10-01; Jev-assisted review, not independent register verification'),
(929, 'Environmental Agency', 75, 'Environment Agency', 'User-confirmed name group 24, 2026-10-01; Jev-assisted review, not independent register verification'),
(513, 'Epsom and St Helier University Hospitals NHS Trust', 513, 'Epsom and St Helier University Hospitals NHS Trust', 'User-confirmed name group 25, 2026-10-01; Jev-assisted review, not independent register verification'),
(667, 'Epsom & St Helier University Hospitals NHS Trust', 513, 'Epsom and St Helier University Hospitals NHS Trust', 'User-confirmed name group 25, 2026-10-01; Jev-assisted review, not independent register verification'),
(415, 'Financial Conduct Authority', 415, 'Financial Conduct Authority', 'User-confirmed name group 26, 2026-10-01; Jev-assisted review, not independent register verification'),
(635, 'The Financial Conduct Authority', 415, 'Financial Conduct Authority', 'User-confirmed name group 26, 2026-10-01; Jev-assisted review, not independent register verification'),
(839, 'FINANCIAL OMBUDSMAN SERVICE LIMITED', 839, 'FINANCIAL OMBUDSMAN SERVICE LIMITED', 'User-confirmed name group 27, 2026-10-01; Jev-assisted review, not independent register verification'),
(1040, 'Financial Ombudsman Service', 839, 'FINANCIAL OMBUDSMAN SERVICE LIMITED', 'User-confirmed name group 27, 2026-10-01; Jev-assisted review, not independent register verification'),
(88, 'Foreign Commonwealth and Development Office', 88, 'Foreign Commonwealth and Development Office', 'User-confirmed name group 28, 2026-10-01; Jev-assisted review, not independent register verification'),
(434, 'Foreign, Commonwealth and Development Office', 88, 'Foreign Commonwealth and Development Office', 'User-confirmed name group 28, 2026-10-01; Jev-assisted review, not independent register verification'),
(508, 'GATEWAY HOUSING ASSOCIATION LIMITED', 508, 'GATEWAY HOUSING ASSOCIATION LIMITED', 'User-confirmed name group 29, 2026-10-01; Jev-assisted review, not independent register verification'),
(816, 'Gateway Housing Association', 508, 'GATEWAY HOUSING ASSOCIATION LIMITED', 'User-confirmed name group 29, 2026-10-01; Jev-assisted review, not independent register verification'),
(814, 'Gloucester City Homes', 814, 'Gloucester City Homes', 'User-confirmed name group 30, 2026-10-01; Jev-assisted review, not independent register verification'),
(942, 'GLOUCESTER CITY HOMES LIMITED', 814, 'Gloucester City Homes', 'User-confirmed name group 30, 2026-10-01; Jev-assisted review, not independent register verification'),
(37, 'Gloucestershire Hospitals NHS Foundation Trust', 37, 'Gloucestershire Hospitals NHS Foundation Trust', 'User-confirmed name group 31, 2026-10-01; Jev-assisted review, not independent register verification'),
(1122, 'Gloucestershire Hospital NHS Foundation Trust', 37, 'Gloucestershire Hospitals NHS Foundation Trust', 'User-confirmed name group 31, 2026-10-01; Jev-assisted review, not independent register verification'),
(180, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY COMPANY LIMITED', 180, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY COMPANY LIMITED', 'User-confirmed name group 32, 2026-10-01; Jev-assisted review, not independent register verification'),
(583, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY CO MPANY LIMITED', 180, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY COMPANY LIMITED', 'User-confirmed name group 32, 2026-10-01; Jev-assisted review, not independent register verification'),
(809, 'Gloucestershire Hospitals Subsidiary Company Ltd.', 180, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY COMPANY LIMITED', 'User-confirmed name group 32, 2026-10-01; Jev-assisted review, not independent register verification'),
(970, 'Gloucestershire Hospitals Subsidiary Company Limted', 180, 'GLOUCESTERSHIRE HOSPITALS SUBSIDIARY COMPANY LIMITED', 'User-confirmed name group 32, 2026-10-01; Jev-assisted review, not independent register verification'),
(210, 'Great Ormond Street Hospital For Children NHSFT', 210, 'Great Ormond Street Hospital For Children NHSFT', 'User-confirmed name group 33, 2026-10-01; Jev-assisted review, not independent register verification'),
(479, 'Great Ormond Street Hospital for Children NHS Trust', 210, 'Great Ormond Street Hospital For Children NHSFT', 'User-confirmed name group 33, 2026-10-01; Jev-assisted review, not independent register verification'),
(918, 'Great Ormond Street NHS Hospital Trust', 210, 'Great Ormond Street Hospital For Children NHSFT', 'User-confirmed name group 33, 2026-10-01; Jev-assisted review, not independent register verification'),
(1179, 'Great Ormond Street Hospital', 210, 'Great Ormond Street Hospital For Children NHSFT', 'User-confirmed name group 33, 2026-10-01; Jev-assisted review, not independent register verification'),
(633, 'Greater Manchester Combined Authority', 633, 'Greater Manchester Combined Authority', 'User-confirmed name group 34, 2026-10-01; Jev-assisted review, not independent register verification'),
(920, 'THE GREATER MANCHESTER COMBINED AUTHORITY', 633, 'Greater Manchester Combined Authority', 'User-confirmed name group 34, 2026-10-01; Jev-assisted review, not independent register verification'),
(244, 'GREENSQUAREACCORD LIMITED', 244, 'GREENSQUAREACCORD LIMITED', 'User-confirmed name group 35, 2026-10-01; Jev-assisted review, not independent register verification'),
(1089, 'GreenSquareAccord', 244, 'GREENSQUAREACCORD LIMITED', 'User-confirmed name group 35, 2026-10-01; Jev-assisted review, not independent register verification'),
(961, 'Habinteg Housing Association / Hoyler Development limited', 961, 'Habinteg Housing Association / Hoyler Development limited', 'User-confirmed name group 36, 2026-10-01; Jev-assisted review, not independent register verification'),
(962, 'Habinteg Housing Association / Hoyler Developments Limted', 961, 'Habinteg Housing Association / Hoyler Development limited', 'User-confirmed name group 36, 2026-10-01; Jev-assisted review, not independent register verification'),
(572, 'HISTORIC ENGLAND LIMITED', 572, 'HISTORIC ENGLAND LIMITED', 'User-confirmed name group 37, 2026-10-01; Jev-assisted review, not independent register verification'),
(1002, 'Historic England', 572, 'HISTORIC ENGLAND LIMITED', 'User-confirmed name group 37, 2026-10-01; Jev-assisted review, not independent register verification'),
(810, 'Housing Ombudsman Service', 810, 'Housing Ombudsman Service', 'User-confirmed name group 38, 2026-10-01; Jev-assisted review, not independent register verification'),
(944, 'HOUSING OMBUDSMAN', 810, 'Housing Ombudsman Service', 'User-confirmed name group 38, 2026-10-01; Jev-assisted review, not independent register verification'),
(129, 'Hull University Teaching Hospitals NHS Foundation Trust', 129, 'Hull University Teaching Hospitals NHS Foundation Trust', 'User-confirmed name group 39, 2026-10-01; Jev-assisted review, not independent register verification'),
(330, 'HULL UNIVERSITY TEACHING HOSPITALS NHS TRUST', 129, 'Hull University Teaching Hospitals NHS Foundation Trust', 'User-confirmed name group 39, 2026-10-01; Jev-assisted review, not independent register verification'),
(153, 'INFORMATION COMMISSIONER''S OFFICE', 153, 'INFORMATION COMMISSIONER''S OFFICE', 'User-confirmed name group 40, 2026-10-01; Jev-assisted review, not independent register verification'),
(1055, 'Information Commissioners Office', 153, 'INFORMATION COMMISSIONER''S OFFICE', 'User-confirmed name group 40, 2026-10-01; Jev-assisted review, not independent register verification'),
(381, 'Kent and Medway Mental Health NHS Trust', 381, 'Kent and Medway Mental Health NHS Trust', 'User-confirmed name group 41, 2026-10-01; Jev-assisted review, not independent register verification'),
(455, 'Kent & Medway Mental Health NHS Trust', 381, 'Kent and Medway Mental Health NHS Trust', 'User-confirmed name group 41, 2026-10-01; Jev-assisted review, not independent register verification'),
(446, 'Kent Community Health N H S Foundation Trust', 446, 'Kent Community Health N H S Foundation Trust', 'User-confirmed name group 42, 2026-10-01; Jev-assisted review, not independent register verification'),
(708, 'Kent Community Health NHS Foundation Trust', 446, 'Kent Community Health N H S Foundation Trust', 'User-confirmed name group 42, 2026-10-01; Jev-assisted review, not independent register verification'),
(385, 'KENT COUNTY COUNCIL', 385, 'KENT COUNTY COUNCIL', 'User-confirmed name group 43, 2026-10-01; Jev-assisted review, not independent register verification'),
(959, 'Kent', 385, 'KENT COUNTY COUNCIL', 'User-confirmed name group 43, 2026-10-01; Jev-assisted review, not independent register verification'),
(42, 'Kettering General Hospital NHS Foundation Trust', 42, 'Kettering General Hospital NHS Foundation Trust', 'User-confirmed name group 44, 2026-10-01; Jev-assisted review, not independent register verification'),
(114, 'Kettering General Hospital NHS Trust', 42, 'Kettering General Hospital NHS Foundation Trust', 'User-confirmed name group 44, 2026-10-01; Jev-assisted review, not independent register verification'),
(150, 'Kettering General Hospital', 42, 'Kettering General Hospital NHS Foundation Trust', 'User-confirmed name group 44, 2026-10-01; Jev-assisted review, not independent register verification'),
(925, 'Kettering General Hospital NHS Foundation Trust (KGH)', 42, 'Kettering General Hospital NHS Foundation Trust', 'User-confirmed name group 44, 2026-10-01; Jev-assisted review, not independent register verification'),
(176, 'Knowsley Council', 176, 'Knowsley Council', 'User-confirmed name group 45, 2026-10-01; Jev-assisted review, not independent register verification'),
(1024, 'Knowsley Metropolitan Borough Council', 176, 'Knowsley Council', 'User-confirmed name group 45, 2026-10-01; Jev-assisted review, not independent register verification'),
(589, 'Leeds Teaching Hospitals NHS Trust', 589, 'Leeds Teaching Hospitals NHS Trust', 'User-confirmed name group 46, 2026-10-01; Jev-assisted review, not independent register verification'),
(976, 'Leeds Teaching Hospital NHS Trust', 589, 'Leeds Teaching Hospitals NHS Trust', 'User-confirmed name group 46, 2026-10-01; Jev-assisted review, not independent register verification'),
(1039, 'The Leeds Teaching Hospitals NHS Trust', 589, 'Leeds Teaching Hospitals NHS Trust', 'User-confirmed name group 46, 2026-10-01; Jev-assisted review, not independent register verification'),
(1043, 'Lincolnshire Housing Partnership Limited', 1043, 'Lincolnshire Housing Partnership Limited', 'User-confirmed name group 47, 2026-10-01; Jev-assisted review, not independent register verification'),
(1150, 'Lincolnshire Housing Partnership Ltd', 1043, 'Lincolnshire Housing Partnership Limited', 'User-confirmed name group 47, 2026-10-01; Jev-assisted review, not independent register verification'),
(108, 'Lincolnshire Partnership NHS Foundation Trust', 108, 'Lincolnshire Partnership NHS Foundation Trust', 'User-confirmed name group 48, 2026-10-01; Jev-assisted review, not independent register verification'),
(823, 'Lincolnshire Partnerships NHS Foundation Trust', 108, 'Lincolnshire Partnership NHS Foundation Trust', 'User-confirmed name group 48, 2026-10-01; Jev-assisted review, not independent register verification'),
(67, 'London Ambulance Service', 67, 'London Ambulance Service', 'User-confirmed name group 49, 2026-10-01; Jev-assisted review, not independent register verification'),
(252, 'London Ambulance Service NHS Trust', 67, 'London Ambulance Service', 'User-confirmed name group 49, 2026-10-01; Jev-assisted review, not independent register verification'),
(818, 'London Borough of Barnet Council', 818, 'London Borough of Barnet Council', 'User-confirmed name group 50, 2026-10-01; Jev-assisted review, not independent register verification'),
(1206, 'London Borough of Barnet', 818, 'London Borough of Barnet Council', 'User-confirmed name group 50, 2026-10-01; Jev-assisted review, not independent register verification'),
(575, 'London Borough Of Islington', 575, 'London Borough Of Islington', 'User-confirmed name group 51, 2026-10-01; Jev-assisted review, not independent register verification'),
(614, 'Islington Council', 575, 'London Borough Of Islington', 'User-confirmed name group 51, 2026-10-01; Jev-assisted review, not independent register verification'),
(377, 'Merseyside Fire & Rescue Service', 377, 'Merseyside Fire & Rescue Service', 'User-confirmed name group 52, 2026-10-01; Jev-assisted review, not independent register verification'),
(397, 'MERSEYSIDE FIRE AND RESCUE AUTHORITY', 377, 'Merseyside Fire & Rescue Service', 'User-confirmed name group 52, 2026-10-01; Jev-assisted review, not independent register verification'),
(11, 'Milton Keynes Council', 11, 'Milton Keynes Council', 'User-confirmed name group 53, 2026-10-01; Jev-assisted review, not independent register verification'),
(803, 'Milton Keynes City Council', 11, 'Milton Keynes Council', 'User-confirmed name group 53, 2026-10-01; Jev-assisted review, not independent register verification'),
(550, 'NHS HAMPSHIRE AND ISLE OF WIGHT ICB', 550, 'NHS HAMPSHIRE AND ISLE OF WIGHT ICB', 'User-confirmed name group 54, 2026-10-01; Jev-assisted review, not independent register verification'),
(1131, 'HAMPSHIRE AND ISLE OF WIGHT ICB', 550, 'NHS HAMPSHIRE AND ISLE OF WIGHT ICB', 'User-confirmed name group 54, 2026-10-01; Jev-assisted review, not independent register verification'),
(115, 'NHS PROPERTY SERVICES LIMITED', 115, 'NHS PROPERTY SERVICES LIMITED', 'User-confirmed name group 55, 2026-10-01; Jev-assisted review, not independent register verification'),
(359, 'NHS Property Services', 115, 'NHS PROPERTY SERVICES LIMITED', 'User-confirmed name group 55, 2026-10-01; Jev-assisted review, not independent register verification'),
(91, 'NHS SOUTH, CENTRAL AND WEST COMMISSIONING SUPPORT UNIT', 91, 'NHS SOUTH, CENTRAL AND WEST COMMISSIONING SUPPORT UNIT', 'User-confirmed name group 56, 2026-10-01; Jev-assisted review, not independent register verification'),
(831, 'SOUTH CENTRAL AND WEST COMMISSIONING SUPPORT UNIT', 91, 'NHS SOUTH, CENTRAL AND WEST COMMISSIONING SUPPORT UNIT', 'User-confirmed name group 56, 2026-10-01; Jev-assisted review, not independent register verification'),
(488, 'Norfolk and Norwich University Hospital', 488, 'Norfolk and Norwich University Hospital', 'User-confirmed name group 57, 2026-10-01; Jev-assisted review, not independent register verification'),
(1158, 'Norfolk & Norwich University Hospital', 488, 'Norfolk and Norwich University Hospital', 'User-confirmed name group 57, 2026-10-01; Jev-assisted review, not independent register verification'),
(795, 'Norse Commercial Services Limited', 795, 'Norse Commercial Services Limited', 'User-confirmed name group 58, 2026-10-01; Jev-assisted review, not independent register verification'),
(987, 'Norse Commercial Services Ltd', 795, 'Norse Commercial Services Limited', 'User-confirmed name group 58, 2026-10-01; Jev-assisted review, not independent register verification'),
(272, 'North East Lincolnshire Council', 272, 'North East Lincolnshire Council', 'User-confirmed name group 59, 2026-10-01; Jev-assisted review, not independent register verification'),
(548, 'North East Lincolnshire Borough Council', 272, 'North East Lincolnshire Council', 'User-confirmed name group 59, 2026-10-01; Jev-assisted review, not independent register verification'),
(427, 'North West Anglia NHS Foundation Trust', 427, 'North West Anglia NHS Foundation Trust', 'User-confirmed name group 60, 2026-10-01; Jev-assisted review, not independent register verification'),
(1017, 'North Wes Anglia NHS Foundation Trust', 427, 'North West Anglia NHS Foundation Trust', 'User-confirmed name group 60, 2026-10-01; Jev-assisted review, not independent register verification'),
(731, 'Northumbria Healthcare Facilities Management', 731, 'Northumbria Healthcare Facilities Management', 'User-confirmed name group 61, 2026-10-01; Jev-assisted review, not independent register verification'),
(863, 'Northumbria Healthcare Facilities Management Limited', 731, 'Northumbria Healthcare Facilities Management', 'User-confirmed name group 61, 2026-10-01; Jev-assisted review, not independent register verification'),
(895, 'Northumbria Healthcare Facilities Management Ltd', 731, 'Northumbria Healthcare Facilities Management', 'User-confirmed name group 61, 2026-10-01; Jev-assisted review, not independent register verification'),
(290, 'Nottingham University Hospitals NHS Trust', 290, 'Nottingham University Hospitals NHS Trust', 'User-confirmed name group 62, 2026-10-01; Jev-assisted review, not independent register verification'),
(388, 'Nottingham University Hospital NHS Trust', 290, 'Nottingham University Hospitals NHS Trust', 'User-confirmed name group 62, 2026-10-01; Jev-assisted review, not independent register verification'),
(505, 'Nottingham University Hospitals Trust', 290, 'Nottingham University Hospitals NHS Trust', 'User-confirmed name group 62, 2026-10-01; Jev-assisted review, not independent register verification'),
(955, 'Nottingham University hospitals NHS Trust.', 290, 'Nottingham University Hospitals NHS Trust', 'User-confirmed name group 62, 2026-10-01; Jev-assisted review, not independent register verification'),
(975, 'Nottingham University Hospitals', 290, 'Nottingham University Hospitals NHS Trust', 'User-confirmed name group 62, 2026-10-01; Jev-assisted review, not independent register verification'),
(158, 'Nuclear Decommissioning Authority', 158, 'Nuclear Decommissioning Authority', 'User-confirmed name group 63, 2026-10-01; Jev-assisted review, not independent register verification'),
(408, 'Nuclear Decomissioning Authority', 158, 'Nuclear Decommissioning Authority', 'User-confirmed name group 63, 2026-10-01; Jev-assisted review, not independent register verification'),
(1099, 'Nuclear Decommissioing Authority', 158, 'Nuclear Decommissioning Authority', 'User-confirmed name group 63, 2026-10-01; Jev-assisted review, not independent register verification'),
(110, 'Nuclear Restoration Services Ltd', 110, 'Nuclear Restoration Services Ltd', 'User-confirmed name group 64, 2026-10-01; Jev-assisted review, not independent register verification'),
(437, 'Nuclear Restoration Services', 110, 'Nuclear Restoration Services Ltd', 'User-confirmed name group 64, 2026-10-01; Jev-assisted review, not independent register verification'),
(457, 'Nuclear Restoration Services Limited', 110, 'Nuclear Restoration Services Ltd', 'User-confirmed name group 64, 2026-10-01; Jev-assisted review, not independent register verification'),
(974, 'NUCLEAR RESTORATION LIMITED', 110, 'Nuclear Restoration Services Ltd', 'User-confirmed name group 64, 2026-10-01; Jev-assisted review, not independent register verification'),
(423, 'Nuclear Waste Services', 423, 'Nuclear Waste Services', 'User-confirmed name group 65, 2026-10-01; Jev-assisted review, not independent register verification'),
(732, 'Nuclear Waste Services Limited', 423, 'Nuclear Waste Services', 'User-confirmed name group 65, 2026-10-01; Jev-assisted review, not independent register verification'),
(588, 'Ordnance Survey', 588, 'Ordnance Survey', 'User-confirmed name group 66, 2026-10-01; Jev-assisted review, not independent register verification'),
(692, 'ORDNANCE SURVEY LIMITED', 588, 'Ordnance Survey', 'User-confirmed name group 66, 2026-10-01; Jev-assisted review, not independent register verification'),
(832, 'Pickering and Ferens Homes', 832, 'Pickering and Ferens Homes', 'User-confirmed name group 67, 2026-10-01; Jev-assisted review, not independent register verification'),
(1012, 'Pickering & Ferens Homes', 832, 'Pickering and Ferens Homes', 'User-confirmed name group 67, 2026-10-01; Jev-assisted review, not independent register verification'),
(734, 'Places for People Group Limited', 734, 'Places for People Group Limited', 'User-confirmed name group 68, 2026-10-01; Jev-assisted review, not independent register verification'),
(1202, 'Places for People', 734, 'Places for People Group Limited', 'User-confirmed name group 68, 2026-10-01; Jev-assisted review, not independent register verification'),
(530, 'Plus Dane Housing Limited', 530, 'Plus Dane Housing Limited', 'User-confirmed name group 69, 2026-10-01; Jev-assisted review, not independent register verification'),
(1047, 'Plus Dane Housing Ltd.', 530, 'Plus Dane Housing Limited', 'User-confirmed name group 69, 2026-10-01; Jev-assisted review, not independent register verification'),
(939, 'Police & Crime Commissioner for Cheshire/Cheshire Constabulary', 939, 'Police & Crime Commissioner for Cheshire/Cheshire Constabulary', 'User-confirmed name group 70, 2026-10-01; Jev-assisted review, not independent register verification'),
(1045, 'Police and Crime Commissioner for Cheshire on behalf Cheshire Constabulary', 939, 'Police & Crime Commissioner for Cheshire/Cheshire Constabulary', 'User-confirmed name group 70, 2026-10-01; Jev-assisted review, not independent register verification'),
(1098, 'The Police and Crime Commissioner for Cheshire', 939, 'Police & Crime Commissioner for Cheshire/Cheshire Constabulary', 'User-confirmed name group 70, 2026-10-01; Jev-assisted review, not independent register verification'),
(1170, 'THE POLICE & CRIME COMMISSIONER FOR CHESHIRE', 939, 'Police & Crime Commissioner for Cheshire/Cheshire Constabulary', 'User-confirmed name group 70, 2026-10-01; Jev-assisted review, not independent register verification'),
(487, 'Rail Safety and Standards Board', 487, 'Rail Safety and Standards Board', 'User-confirmed name group 71, 2026-10-01; Jev-assisted review, not independent register verification'),
(1171, 'Rail Safety Standards Board (RSSB)', 487, 'Rail Safety and Standards Board', 'User-confirmed name group 71, 2026-10-01; Jev-assisted review, not independent register verification'),
(74, 'Redditch Borough Council', 74, 'Redditch Borough Council', 'User-confirmed name group 72, 2026-10-01; Jev-assisted review, not independent register verification'),
(167, 'Redditch Borough Councils', 74, 'Redditch Borough Council', 'User-confirmed name group 72, 2026-10-01; Jev-assisted review, not independent register verification'),
(49, 'Sellafield Ltd', 49, 'Sellafield Ltd', 'User-confirmed name group 73, 2026-10-01; Jev-assisted review, not independent register verification'),
(323, 'Sellafield', 49, 'Sellafield Ltd', 'User-confirmed name group 73, 2026-10-01; Jev-assisted review, not independent register verification'),
(549, 'Sellafield Limited', 49, 'Sellafield Ltd', 'User-confirmed name group 73, 2026-10-01; Jev-assisted review, not independent register verification'),
(235, 'Somerset NHS Foundation Trust', 235, 'Somerset NHS Foundation Trust', 'User-confirmed name group 74, 2026-10-01; Jev-assisted review, not independent register verification'),
(579, 'NHS Somerset Foundation Trust', 235, 'Somerset NHS Foundation Trust', 'User-confirmed name group 74, 2026-10-01; Jev-assisted review, not independent register verification'),
(537, 'ST ALBANS CITY AND DISTRICT COUNCIL', 537, 'ST ALBANS CITY AND DISTRICT COUNCIL', 'User-confirmed name group 75, 2026-10-01; Jev-assisted review, not independent register verification'),
(799, 'St Albans City & District', 537, 'ST ALBANS CITY AND DISTRICT COUNCIL', 'User-confirmed name group 75, 2026-10-01; Jev-assisted review, not independent register verification'),
(512, 'St George''s University Hospital NHS Foundation Trust', 512, 'St George''s University Hospital NHS Foundation Trust', 'User-confirmed name group 76, 2026-10-01; Jev-assisted review, not independent register verification'),
(797, 'St George''s University Hospitals NHS Foundation Trust', 512, 'St George''s University Hospital NHS Foundation Trust', 'User-confirmed name group 76, 2026-10-01; Jev-assisted review, not independent register verification'),
(247, 'STAR PROCUREMENT LIMITED', 247, 'STAR PROCUREMENT LIMITED', 'User-confirmed name group 77, 2026-10-01; Jev-assisted review, not independent register verification'),
(1149, 'STAR Procurement', 247, 'STAR PROCUREMENT LIMITED', 'User-confirmed name group 77, 2026-10-01; Jev-assisted review, not independent register verification'),
(293, 'STUDENT LOANS COMPANY LIMITED', 293, 'STUDENT LOANS COMPANY LIMITED', 'User-confirmed name group 78, 2026-10-01; Jev-assisted review, not independent register verification'),
(698, 'Student Loans Company', 293, 'STUDENT LOANS COMPANY LIMITED', 'User-confirmed name group 78, 2026-10-01; Jev-assisted review, not independent register verification'),
(40, 'Surrey and Borders Partnership NHS Foundation Trust', 40, 'Surrey and Borders Partnership NHS Foundation Trust', 'User-confirmed name group 79, 2026-10-01; Jev-assisted review, not independent register verification'),
(634, 'Surrey and Borders Partnership NHS FT', 40, 'Surrey and Borders Partnership NHS Foundation Trust', 'User-confirmed name group 79, 2026-10-01; Jev-assisted review, not independent register verification'),
(1125, 'Surrey and Boarders Partnership NHS Foundation Trust', 40, 'Surrey and Borders Partnership NHS Foundation Trust', 'User-confirmed name group 79, 2026-10-01; Jev-assisted review, not independent register verification'),
(346, 'SUSSEX PARTNERSHIP NHS FOUNDATION TRUST', 346, 'SUSSEX PARTNERSHIP NHS FOUNDATION TRUST', 'User-confirmed name group 80, 2026-10-01; Jev-assisted review, not independent register verification'),
(439, 'Sussex and Partnership NHS Foundation Trust', 346, 'SUSSEX PARTNERSHIP NHS FOUNDATION TRUST', 'User-confirmed name group 80, 2026-10-01; Jev-assisted review, not independent register verification'),
(281, 'The Corporate officer for the House of Commons and The Corporate officer of the house of Lords', 281, 'The Corporate officer for the House of Commons and The Corporate officer of the house of Lords', 'User-confirmed name group 81, 2026-10-01; Jev-assisted review, not independent register verification'),
(288, 'The Corporate Officer of the House of Commons and The Corporate Officer of the House of Lords', 281, 'The Corporate officer for the House of Commons and The Corporate officer of the house of Lords', 'User-confirmed name group 81, 2026-10-01; Jev-assisted review, not independent register verification'),
(592, 'The Hertfordshire Community NHS Trust', 592, 'The Hertfordshire Community NHS Trust', 'User-confirmed name group 82, 2026-10-01; Jev-assisted review, not independent register verification'),
(755, 'Hertfordshire Community NHS Trust', 592, 'The Hertfordshire Community NHS Trust', 'User-confirmed name group 82, 2026-10-01; Jev-assisted review, not independent register verification'),
(213, 'The Hertfordshire Partnership University NHS Foundation Trust', 213, 'The Hertfordshire Partnership University NHS Foundation Trust', 'User-confirmed name group 83, 2026-10-01; Jev-assisted review, not independent register verification'),
(776, 'Hertfordshire Partnership University NHS Trust', 213, 'The Hertfordshire Partnership University NHS Foundation Trust', 'User-confirmed name group 83, 2026-10-01; Jev-assisted review, not independent register verification'),
(1139, 'Hertfordshire Partnership University NHS Foundation Trust', 213, 'The Hertfordshire Partnership University NHS Foundation Trust', 'User-confirmed name group 83, 2026-10-01; Jev-assisted review, not independent register verification'),
(259, 'The Insolvency Service', 259, 'The Insolvency Service', 'User-confirmed name group 84, 2026-10-01; Jev-assisted review, not independent register verification'),
(1085, 'Insolvency Service', 259, 'The Insolvency Service', 'User-confirmed name group 84, 2026-10-01; Jev-assisted review, not independent register verification'),
(662, 'The Mayor''s Office for Policing and Crime (MOPAC)', 662, 'The Mayor''s Office for Policing and Crime (MOPAC)', 'User-confirmed name group 85, 2026-10-01; Jev-assisted review, not independent register verification'),
(769, 'Mayor''s Office for Policing and Crime (MOPAC)', 662, 'The Mayor''s Office for Policing and Crime (MOPAC)', 'User-confirmed name group 85, 2026-10-01; Jev-assisted review, not independent register verification'),
(538, 'The North Yorkshire Council', 538, 'The North Yorkshire Council', 'User-confirmed name group 86, 2026-10-01; Jev-assisted review, not independent register verification'),
(1104, 'North Yorkshire Council', 538, 'The North Yorkshire Council', 'User-confirmed name group 86, 2026-10-01; Jev-assisted review, not independent register verification'),
(861, 'The Police and Crime Commissioner for Hertfordshire.', 861, 'The Police and Crime Commissioner for Hertfordshire.', 'User-confirmed name group 87, 2026-10-01; Jev-assisted review, not independent register verification'),
(862, 'The Police and Crime Commissioner for Hertfordshire', 861, 'The Police and Crime Commissioner for Hertfordshire.', 'User-confirmed name group 87, 2026-10-01; Jev-assisted review, not independent register verification'),
(133, 'The Police, Fire and Crime Commissioner for Essex', 133, 'The Police, Fire and Crime Commissioner for Essex', 'User-confirmed name group 88, 2026-10-01; Jev-assisted review, not independent register verification'),
(398, 'Essex Police, Fire and Crime Commissioner Fire and Rescue Authority', 133, 'The Police, Fire and Crime Commissioner for Essex', 'User-confirmed name group 88, 2026-10-01; Jev-assisted review, not independent register verification'),
(576, 'Essex Police, Fire & Crime Commissioner Fire & Rescue Authority', 133, 'The Police, Fire and Crime Commissioner for Essex', 'User-confirmed name group 88, 2026-10-01; Jev-assisted review, not independent register verification'),
(371, 'The Police, Fire and Crime Commissioner for Northamptonshire', 371, 'The Police, Fire and Crime Commissioner for Northamptonshire', 'User-confirmed name group 89, 2026-10-01; Jev-assisted review, not independent register verification'),
(394, 'Police, Fire and Crime Commissioner for Northamptonshire', 371, 'The Police, Fire and Crime Commissioner for Northamptonshire', 'User-confirmed name group 89, 2026-10-01; Jev-assisted review, not independent register verification'),
(219, 'The Princess Alexandra Hospital NHS Trust', 219, 'The Princess Alexandra Hospital NHS Trust', 'User-confirmed name group 90, 2026-10-01; Jev-assisted review, not independent register verification'),
(594, 'The Princess Alexandra Hospitals NHS Trust', 219, 'The Princess Alexandra Hospital NHS Trust', 'User-confirmed name group 90, 2026-10-01; Jev-assisted review, not independent register verification'),
(898, 'Princess Alexandra Hospital NHS Trust', 219, 'The Princess Alexandra Hospital NHS Trust', 'User-confirmed name group 90, 2026-10-01; Jev-assisted review, not independent register verification'),
(214, 'The Princess Alexandra NHS Trust', 214, 'The Princess Alexandra NHS Trust', 'User-confirmed name group 91, 2026-10-01; Jev-assisted review, not independent register verification'),
(1141, 'Princess Alexandra NHS Trust', 214, 'The Princess Alexandra NHS Trust', 'User-confirmed name group 91, 2026-10-01; Jev-assisted review, not independent register verification'),
(796, 'The Queen Elizabeth Hospital King''s Lynn NHS Foundation Trust', 796, 'The Queen Elizabeth Hospital King''s Lynn NHS Foundation Trust', 'User-confirmed name group 92, 2026-10-01; Jev-assisted review, not independent register verification'),
(820, 'The Queen Elizabeth Hospital, King''s Lynn, NHS Foundation Trust', 796, 'The Queen Elizabeth Hospital King''s Lynn NHS Foundation Trust', 'User-confirmed name group 92, 2026-10-01; Jev-assisted review, not independent register verification'),
(835, 'The Queen Elizabeth Hospital King''s Lynn', 796, 'The Queen Elizabeth Hospital King''s Lynn NHS Foundation Trust', 'User-confirmed name group 92, 2026-10-01; Jev-assisted review, not independent register verification'),
(325, 'The Royal Free London NHS Foundation Trust', 325, 'The Royal Free London NHS Foundation Trust', 'User-confirmed name group 93, 2026-10-01; Jev-assisted review, not independent register verification'),
(1046, 'Royal Free London NHS Foundation Trust', 325, 'The Royal Free London NHS Foundation Trust', 'User-confirmed name group 93, 2026-10-01; Jev-assisted review, not independent register verification'),
(1203, 'Royal Free NHS Foundation Trust', 325, 'The Royal Free London NHS Foundation Trust', 'User-confirmed name group 93, 2026-10-01; Jev-assisted review, not independent register verification'),
(140, 'The Royal Parks Ltd', 140, 'The Royal Parks Ltd', 'User-confirmed name group 94, 2026-10-01; Jev-assisted review, not independent register verification'),
(590, 'The Royal Parks', 140, 'The Royal Parks Ltd', 'User-confirmed name group 94, 2026-10-01; Jev-assisted review, not independent register verification'),
(894, 'The Royal Parks Limited', 140, 'The Royal Parks Ltd', 'User-confirmed name group 94, 2026-10-01; Jev-assisted review, not independent register verification'),
(338, 'THIRTEEN HOUSING GROUP LIMITED', 338, 'THIRTEEN HOUSING GROUP LIMITED', 'User-confirmed name group 95, 2026-10-01; Jev-assisted review, not independent register verification'),
(615, 'Thirteen Housing Group Ltd', 338, 'THIRTEEN HOUSING GROUP LIMITED', 'User-confirmed name group 95, 2026-10-01; Jev-assisted review, not independent register verification'),
(269, 'Thurrock Council', 269, 'Thurrock Council', 'User-confirmed name group 96, 2026-10-01; Jev-assisted review, not independent register verification'),
(877, 'THURROCK BOROUGH COUNCIL', 269, 'Thurrock Council', 'User-confirmed name group 96, 2026-10-01; Jev-assisted review, not independent register verification'),
(477, 'Torus62 Limited', 477, 'Torus62 Limited', 'User-confirmed name group 97, 2026-10-01; Jev-assisted review, not independent register verification'),
(1090, 'Torus 62 Limited', 477, 'Torus62 Limited', 'User-confirmed name group 97, 2026-10-01; Jev-assisted review, not independent register verification'),
(1071, 'UHSUSSEX NHS TRUST', 1071, 'UHSUSSEX NHS TRUST', 'User-confirmed name group 98, 2026-10-01; Jev-assisted review, not independent register verification'),
(1076, 'UHSussex NHS Foundation Trust', 1071, 'UHSUSSEX NHS TRUST', 'User-confirmed name group 98, 2026-10-01; Jev-assisted review, not independent register verification'),
(16, 'UK RESEARCH & INNOVATION', 16, 'UK RESEARCH & INNOVATION', 'User-confirmed name group 99, 2026-10-01; Jev-assisted review, not independent register verification'),
(93, 'UK Research and Innovation', 16, 'UK RESEARCH & INNOVATION', 'User-confirmed name group 99, 2026-10-01; Jev-assisted review, not independent register verification'),
(384, 'N H S Shared Business Services', 384, 'NHS SHARED BUSINESS SERVICES LIMITED', 'User-confirmed name group 100, 2026-10-01; Jev-assisted review, not independent register verification'),
(706, 'NHS SHARED BUSINESS SERVICES LIMITED', 384, 'NHS SHARED BUSINESS SERVICES LIMITED', 'User-confirmed name group 100, 2026-10-01; Jev-assisted review, not independent register verification'),
(979, 'United Kingdom Research and Innovation', 979, 'United Kingdom Research and Innovation', 'User-confirmed name group 101, 2026-10-01; Jev-assisted review, not independent register verification'),
(1006, 'United Kingdom Research and Innovation (UKRI)', 979, 'United Kingdom Research and Innovation', 'User-confirmed name group 101, 2026-10-01; Jev-assisted review, not independent register verification'),
(100, 'United Lincolnshire Teaching Hospitals NHS Trust', 100, 'United Lincolnshire Teaching Hospitals NHS Trust', 'User-confirmed name group 102, 2026-10-01; Jev-assisted review, not independent register verification'),
(792, 'United Lincolnshire Teaching Hospitals Trust', 100, 'United Lincolnshire Teaching Hospitals NHS Trust', 'User-confirmed name group 102, 2026-10-01; Jev-assisted review, not independent register verification'),
(858, 'United Lincolnshire Teaching Hospital NHS Trust', 100, 'United Lincolnshire Teaching Hospitals NHS Trust', 'User-confirmed name group 102, 2026-10-01; Jev-assisted review, not independent register verification'),
(569, 'University Hospitals Dorset NHS Foundation Trust', 569, 'University Hospitals Dorset NHS Foundation Trust', 'User-confirmed name group 103, 2026-10-01; Jev-assisted review, not independent register verification'),
(1188, 'University Hospitals Dorset', 569, 'University Hospitals Dorset NHS Foundation Trust', 'User-confirmed name group 103, 2026-10-01; Jev-assisted review, not independent register verification'),
(370, 'University Hospitals of Derby and Burton NHS Foundation Trust', 370, 'University Hospitals of Derby and Burton NHS Foundation Trust', 'User-confirmed name group 104, 2026-10-01; Jev-assisted review, not independent register verification'),
(905, 'UNIVERSITY HOSPITALS OF DERBY & BURTON NHS FOUNDATION TRUST', 370, 'University Hospitals of Derby and Burton NHS Foundation Trust', 'User-confirmed name group 104, 2026-10-01; Jev-assisted review, not independent register verification'),
(924, 'University Hospitals of Northamptonshire NHS Group (UHN) comprising of Northampton General Hospital NHS Trust (NGH) and Kettering General Hospital NHS Foundation Trust (KGH)', 924, 'University Hospitals of Northamptonshire NHS Group (UHN) comprising of Northampton General Hospital NHS Trust (NGH) and Kettering General Hospital NHS Foundation Trust (KGH)', 'User-confirmed name group 105, 2026-10-01; Jev-assisted review, not independent register verification'),
(930, 'University Hospitals of Northamptonshire NHS Group (UHN) comprising  of Northampton General Hospital NHS Trust (NGH) and Kettering General Hospital NHS Foundation  Trust (KGH)', 924, 'University Hospitals of Northamptonshire NHS Group (UHN) comprising of Northampton General Hospital NHS Trust (NGH) and Kettering General Hospital NHS Foundation Trust (KGH)', 'User-confirmed name group 105, 2026-10-01; Jev-assisted review, not independent register verification'),
(222, 'West Hertfordshire Teaching Hospitals NHS Trust', 222, 'West Hertfordshire Teaching Hospitals NHS Trust', 'User-confirmed name group 106, 2026-10-01; Jev-assisted review, not independent register verification'),
(745, 'West Hertfordshire Teaching Hospital NHS Trust', 222, 'West Hertfordshire Teaching Hospitals NHS Trust', 'User-confirmed name group 106, 2026-10-01; Jev-assisted review, not independent register verification'),
(1000, 'West Midlands Ambulance Service University NHS Trust', 1000, 'West Midlands Ambulance Service University NHS Trust', 'User-confirmed name group 107, 2026-10-01; Jev-assisted review, not independent register verification'),
(1100, 'West Midlands Ambulance Service University NHS Foundation Trust', 1000, 'West Midlands Ambulance Service University NHS Trust', 'User-confirmed name group 107, 2026-10-01; Jev-assisted review, not independent register verification'),
(46, 'West Suffolk NHS Foundation Trust', 46, 'West Suffolk NHS Foundation Trust', 'User-confirmed name group 108, 2026-10-01; Jev-assisted review, not independent register verification'),
(1165, 'West Suffolk Foundation Trust', 46, 'West Suffolk NHS Foundation Trust', 'User-confirmed name group 108, 2026-10-01; Jev-assisted review, not independent register verification'),
(637, 'Whittington Health', 637, 'Whittington Health', 'User-confirmed name group 109, 2026-10-01; Jev-assisted review, not independent register verification'),
(1108, 'Whittington Health NHS Trust', 637, 'Whittington Health', 'User-confirmed name group 109, 2026-10-01; Jev-assisted review, not independent register verification'),
(396, 'Wigan Council', 396, 'Wigan Council', 'User-confirmed name group 110, 2026-10-01; Jev-assisted review, not independent register verification'),
(623, 'Wigan Metropolitan Borough Council', 396, 'Wigan Council', 'User-confirmed name group 110, 2026-10-01; Jev-assisted review, not independent register verification'),
(334, 'York and Scarborough Teaching Hospital NHS Foundation Trust', 334, 'York and Scarborough Teaching Hospital NHS Foundation Trust', 'User-confirmed name group 111, 2026-10-01; Jev-assisted review, not independent register verification'),
(468, 'York and Scarborough Teaching Hospitals NHS Foundation Trust', 334, 'York and Scarborough Teaching Hospital NHS Foundation Trust', 'User-confirmed name group 111, 2026-10-01; Jev-assisted review, not independent register verification'),
(21, 'YORKSHIRE AMBULANCE SERVICE NHS TRUST', 21, 'YORKSHIRE AMBULANCE SERVICE NHS TRUST', 'User-confirmed name group 112, 2026-10-01; Jev-assisted review, not independent register verification'),
(1193, 'Yorkshire Ambulance Service', 21, 'YORKSHIRE AMBULANCE SERVICE NHS TRUST', 'User-confirmed name group 112, 2026-10-01; Jev-assisted review, not independent register verification'),
(301, 'Your Housing Group Ltd', 301, 'Your Housing Group Ltd', 'User-confirmed name group 113, 2026-10-01; Jev-assisted review, not independent register verification'),
(965, 'YOUR HOUSING GROUP LIMITED', 301, 'Your Housing Group Ltd', 'User-confirmed name group 113, 2026-10-01; Jev-assisted review, not independent register verification'),
(285, 'London Borough of Enfield', 285, 'Enfield Council', 'User-confirmed name group Enfield, 2026-10-01; Jev-assisted review, not independent register verification'),
(429, 'The London Borough of  Enfield', 285, 'Enfield Council', 'User-confirmed name group Enfield, 2026-10-01; Jev-assisted review, not independent register verification'),
(431, 'The London Borough of Enfield', 285, 'Enfield Council', 'User-confirmed name group Enfield, 2026-10-01; Jev-assisted review, not independent register verification'),
(453, 'Enfield Council', 285, 'Enfield Council', 'User-confirmed name group Enfield, 2026-10-01; Jev-assisted review, not independent register verification'),
(1190, 'The London of Borough of Enfield', 285, 'Enfield Council', 'User-confirmed name group Enfield, 2026-10-01; Jev-assisted review, not independent register verification');
DO $check$
BEGIN
 IF EXISTS (SELECT 1 FROM approved_names a LEFT JOIN "PublicBodies" p ON p."Id"=a.id WHERE p."Id" IS NULL OR p."Name" <> a.original_name)
 THEN RAISE EXCEPTION 'An approved organisation differs from its source snapshot'; END IF;
END $check$;
UPDATE "PublicBodies" p SET
 "CanonicalPublicBodyId" = CASE WHEN a.id = a.root_id THEN NULL ELSE a.root_id END,
 "PreferredName" = CASE WHEN a.id = a.root_id THEN a.preferred_name ELSE NULL END,
 "NameVerificationSource" = a.review_source,
 "NameVerifiedAt" = NOW(),
 "UpdatedAt" = NOW()
FROM approved_names a WHERE p."Id" = a.id;
DO $check$
BEGIN
 IF (SELECT count(*) FROM "PublicBodies" WHERE "CanonicalPublicBodyId" IS NOT NULL) <> 159
 OR EXISTS(SELECT 1 FROM "PublicBodies" p JOIN "PublicBodies" r ON r."Id"=p."CanonicalPublicBodyId" WHERE r."CanonicalPublicBodyId" IS NOT NULL)
 THEN RAISE EXCEPTION 'Canonical graph is not flat or has unexpected alias count'; END IF;
 IF EXISTS(SELECT 1 FROM before_names b JOIN "PublicBodies" p ON p."Id"=b."Id" WHERE p."Name" <> b."Name" OR p."NormalizedName" <> b."NormalizedName")
 THEN RAISE EXCEPTION 'Published organisation names changed'; END IF;
 IF (SELECT fingerprint FROM before_contracts) <>
 (SELECT md5(string_agg(md5((to_jsonb(c) - 'PublishedBuyerId' - 'PublishedBuyerName')::text), '' ORDER BY "Id")) FROM "AwardedContracts" c)
 THEN RAISE EXCEPTION 'Existing contract data changed'; END IF;
 IF (SELECT count(*) FROM "AwardedContracts") <> (SELECT n FROM before_contracts)
 OR (SELECT sum("AwardedValue") FROM "AwardedContracts") <> (SELECT amount FROM before_contracts)
 OR (SELECT md5(string_agg("Id"::text || ':' || "PublicBodyId"::text || ':' || "AwardedValue"::text, ',' ORDER BY "Id")) FROM "AwardedContracts") <> 'b84eaa045471f31b1346f8d9eebeb1ba'
 THEN RAISE EXCEPTION 'Contract count, value or buyer links changed'; END IF;
END $check$;
SELECT count(*) AS original_organisations, count(*) FILTER(WHERE "CanonicalPublicBodyId" IS NULL) AS canonical_organisations,
 count(*) FILTER(WHERE "CanonicalPublicBodyId" IS NOT NULL) AS aliases FROM "PublicBodies";
COMMIT;
