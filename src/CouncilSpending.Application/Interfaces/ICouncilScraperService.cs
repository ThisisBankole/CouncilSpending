using System;

namespace CouncilSpending.Application.Interfaces;

public interface ICouncilScraperService
{
    /// <summary>
    /// Scrape a specific month's spending data
    /// </summary>
    /// <param name="month">Month name (e.g., "april", "september")</param>
    /// <param name="year">Year (e.g., 2025)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Path to downloaded file (local temp location)</returns>
    Task<string> ScrapeAsync(
        string month, 
        int year, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if this scraper can handle the specified council
    /// </summary>
    /// <param name="councilSlug">Council slug (e.g., "salford")</param>
    /// <returns>True if this scraper handles this council</returns>
    bool CanHandle(string councilSlug);
}
