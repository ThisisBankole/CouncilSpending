export const dynamic = 'force-dynamic';
import { MetadataRoute } from 'next';

const COUNCIL_SLUGS = [
  'barking-and-dagenham', 'barnet', 'bexley', 'bolton', 'brent',
  'bromley', 'bury', 'camden', 'city-of-london', 'croydon',
  'ealing', 'enfield', 'gmca', 'greenwich', 'hackney',
  'hammersmith-and-fulham', 'haringey', 'harrow', 'havering',
  'hillingdon', 'hounslow', 'islington', 'kingston-upon-thames',
  'lambeth', 'lewisham', 'manchester', 'merton', 'newham',
  'oldham', 'redbridge', 'richmond', 'rochdale', 'salford',
  'southwark', 'stockport', 'sutton', 'tameside', 'tower-hamlets',
  'trafford', 'waltham-forest', 'wandsworth', 'westminster', 'wigan'
];

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const baseUrl = 'https://publiclistener.uk';

  const staticPages: MetadataRoute.Sitemap = [
    { url: baseUrl, lastModified: new Date(), changeFrequency: 'weekly', priority: 1 },
    { url: `${baseUrl}/council-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
    { url: `${baseUrl}/public-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
  ];

  const councilPages: MetadataRoute.Sitemap = COUNCIL_SLUGS.map((slug) => ({
    url: `${baseUrl}/council-spending/${slug}`,
    lastModified: new Date(),
    changeFrequency: 'weekly' as const,
    priority: 0.8,
  }));

  return [...staticPages, ...councilPages];
}