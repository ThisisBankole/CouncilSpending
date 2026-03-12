import { MetadataRoute } from 'next';
import { getCouncils } from '@/lib/api';

export default async function sitemap(): Promise<MetadataRoute.Sitemap> {
  const baseUrl = 'https://publiclistener.uk'; 

  // Static pages
  const staticPages: MetadataRoute.Sitemap = [
    { url: baseUrl, lastModified: new Date(), changeFrequency: 'weekly', priority: 1 },
    { url: `${baseUrl}/council-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
    { url: `${baseUrl}/public-spending`, lastModified: new Date(), changeFrequency: 'daily', priority: 0.9 },
  ];

  // Dynamic council pages
  try {
    const councils = await getCouncils();
    const councilPages: MetadataRoute.Sitemap = councils.map((c) => ({
      url: `${baseUrl}/council-spending/${c.slug}`,
      lastModified: new Date(),
      changeFrequency: 'weekly',
      priority: 0.8,
    }));
    return [...staticPages, ...councilPages];
  } catch {
    return staticPages;
  }
}