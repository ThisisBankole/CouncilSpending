using HtmlAgilityPack;
using CouncilSpending.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services.Scrapers;

public class TamesideScraperService : ICouncilScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TamesideScraperService> _logger;
    private const string BaseUrl = "https://www.tameside.gov.uk";
    private const string MainPageUrl = "https://www.tameside.gov.uk/Legal/Transparency-in-Local-Government";
    private const string ArchivePageUrl = "https://www.tameside.gov.uk/transparency/archive";

    public TamesideScraperService(
        ILogger<TamesideScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("tameside", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quarter = GetQuarterForMonth(month);
            if (quarter == null)
            {
                throw new InvalidOperationException($"Invalid month: {month}");
            }

            _logger.LogInformation("Scraping Tameside for quarter {Quarter} {Year}", quarter, year);

            _logger.LogInformation("Checking main page for quarter {Quarter}", quarter);
            var downloadUrl = await FindQuarterOnMainPage(quarter, cancellationToken);

    
            if (downloadUrl == null)
            {
                _logger.LogInformation("Quarter {Quarter} not on main page, checking archive", quarter);
                downloadUrl = await FindArchiveQuarterLink(quarter, year, cancellationToken);
            }

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find download link for quarter {quarter} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var localFilePath = await DownloadFileAsync(downloadUrl, quarter, year, cancellationToken);

            return localFilePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Tameside for {Month} {Year}", month, year);
            throw;
        }
    }
    
    private async Task<string?> FindQuarterOnMainPage(
        string quarter,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(MainPageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var hrefLower = href.ToLower();
            
            if (hrefLower.Contains(quarter.ToLower()) &&
                hrefLower.Contains("upload") &&  
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else if (href.StartsWith("/"))
                {
                    return $"{BaseUrl}{href}";
                }
            }
        }

        return null;
    }

    private string? GetQuarterForMonth(string month)
    {
        var monthLower = month.ToLowerInvariant();
        
        if (monthLower is "april" or "may" or "june") return "Q1";
        if (monthLower is "july" or "august" or "september") return "Q2";
        if (monthLower is "october" or "november" or "december") return "Q3";
        if (monthLower is "january" or "february" or "march") return "Q4";

        return null;
    }

    private async Task<string?> FindCurrentQuarterLink(CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(MainPageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

  
        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if (text.Contains("Current", StringComparison.OrdinalIgnoreCase) && 
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else if (href.StartsWith("/"))
                {
                    return $"{BaseUrl}{href}";
                }
            }
        }

     
        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            
            if ((href.Contains("Q1", StringComparison.OrdinalIgnoreCase) ||
                 href.Contains("Q2", StringComparison.OrdinalIgnoreCase) ||
                 href.Contains("Q3", StringComparison.OrdinalIgnoreCase) ||
                 href.Contains("Q4", StringComparison.OrdinalIgnoreCase)) &&
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else if (href.StartsWith("/"))
                {
                    return $"{BaseUrl}{href}";
                }
            }
        }

        return null;
    }

    private async Task<string?> FindArchiveQuarterLink(
    string quarter,
    int year,
    CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(ArchivePageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        var fyShort = $"{year.ToString().Substring(2)}-{(year + 1).ToString().Substring(2)}";
        var fyLong = $"{year}-{year + 1}";

        _logger.LogInformation("Looking for quarter {Quarter} with year patterns: {FyShort} or {FyLong}", 
            quarter, fyShort, fyLong);

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText;

            if (href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                var hrefLower = href.ToLower();
                var textLower = text.ToLower();
                
                bool hasQuarter = hrefLower.Contains(quarter.ToLower()) || textLower.Contains(quarter.ToLower());
                bool hasYear = hrefLower.Contains(fyShort.ToLower()) || 
                            hrefLower.Contains(fyLong.ToLower()) ||
                            textLower.Contains(fyShort) || 
                            textLower.Contains(fyLong);
                
                
                bool isUploadFile = hrefLower.Contains("upload");

                if (hasQuarter && hasYear && isUploadFile)
                {
                    _logger.LogInformation("Found matching upload file: {Text} -> {Href}", text, href);
                    
                    if (href.StartsWith("http"))
                    {
                        return href;
                    }
                    else if (href.StartsWith("/"))
                    {
                        return $"{BaseUrl}{href}";
                    }
                }
            }
        }

        _logger.LogWarning("No matching upload file found for {Quarter} {Year}", quarter, year);
        return null;
    }
    private async Task<string> DownloadFileAsync(
        string url,
        string quarter,
        int year,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file from: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var tempPath = Path.GetTempPath();
        var fileName = $"tameside-{quarter.ToLower()}-{year}.csv";
        var fullPath = Path.Combine(tempPath, fileName);

      
        var tempDownloadPath = Path.Combine(tempPath, $"temp-{Guid.NewGuid()}.csv");

        using (var fileStream = File.Create(tempDownloadPath))
        {
            await response.Content.CopyToAsync(fileStream, cancellationToken);
        }


        if (quarter.Equals("Q1", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Normalizing Q1 headers to match Q2 format");
            NormalizeQ1Headers(tempDownloadPath, fullPath);
            File.Delete(tempDownloadPath); 
        }
        else
        {
         
            File.Move(tempDownloadPath, fullPath, overwrite: true);
        }

        return fullPath;
    }
    
    private void NormalizeQ1Headers(string inputPath, string outputPath)
    {
        var lines = File.ReadAllLines(inputPath);
        
        if (lines.Length == 0)
        {
            File.Copy(inputPath, outputPath, overwrite: true);
            return;
        }

       
        var headerLine = lines[0];
        
        
        var normalizedHeader = headerLine
            .Replace("Schools", "Headserv Name")
            .Replace("Children's Services", "Stratdir Name")
            .Replace("Account Des,", "Account Description,"); 

        lines[0] = normalizedHeader;
        
        File.WriteAllLines(outputPath, lines);
        
        _logger.LogInformation("Normalized headers: {Before} -> {After}", headerLine, normalizedHeader);
    }
}