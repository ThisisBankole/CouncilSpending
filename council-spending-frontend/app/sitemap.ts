import { MetadataRoute } from 'next';

export const dynamic = 'force-dynamic';

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const baseUrl = 'https://publiclistener.uk';

  const staticPages: MetadataRoute.Sitemap = [
    { url: baseUrl, lastModified: new Date(), changeFrequency: 'weekly', priority: 1 },
    { url: `${baseUrl}/council-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
    { url: `${baseUrl}/public-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
  ];

  try {
    const response = await fetch('https://api.councillistener.uk/api/councils', {
      signal: AbortSignal.timeout(15000),
    });
    if (!response.ok) {
      console.error('Sitemap fetch failed:', response.status);
      return staticPages;
    }
    const councils = await response.json();
    console.log('Sitemap councils fetched:', councils.length);
    const councilPages: MetadataRoute.Sitemap = councils.map((c: { slug: string }) => ({
      url: `${baseUrl}/council-spending/${c.slug}`,
      lastModified: new Date(),
      changeFrequency: 'weekly' as const,
      priority: 0.8,
    }));
    return [...staticPages, ...councilPages];
  } catch (error) {
    console.error('Sitemap fetch error:', error);
    return staticPages;
  }
}