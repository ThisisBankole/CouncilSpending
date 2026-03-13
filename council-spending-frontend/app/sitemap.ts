import { MetadataRoute } from 'next';

export const dynamic = 'force-dynamic';

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const baseUrl = 'https://publiclistener.uk';
  const apiBase = process.env.NEXT_PUBLIC_API_BASE_LOCAL ?? process.env.NEXT_PUBLIC_API_BASE_PROD;

  const staticPages: MetadataRoute.Sitemap = [
    { url: baseUrl, lastModified: new Date(), changeFrequency: 'weekly', priority: 1 },
    { url: `${baseUrl}/council-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
    { url: `${baseUrl}/public-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
  ];

  try {
    const response = await fetch(`${apiBase}/councils`, {
      signal: AbortSignal.timeout(15000),
    });
    if (!response.ok) {
      console.error('Sitemap fetch failed:', response.status);
      return staticPages;
    }
    const councils = await response.json();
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