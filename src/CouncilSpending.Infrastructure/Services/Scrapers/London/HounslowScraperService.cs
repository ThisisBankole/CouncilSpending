using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;
using OfficeOpenXml;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class HounslowScraperService : ICouncilScraperService
{
    private readonly ILogger<HounslowScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://data.hounslow.gov.uk/@london-borough-of-hounslow/council-spending-over-500";

    public HounslowScraperService(
        ILogger<HounslowScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("hounslow", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Hounslow for {Month} {Year}", month, year);

            var (downloadUrl, fileExtension) = await FindMonthlyDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url} (Type: {Extension})", downloadUrl, fileExtension);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

          
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"hounslow-temp-{month}-{year}{fileExtension}");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);
            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

          
            string finalPath;
            if (fileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation("Converting XLSX to CSV");
                finalPath = Path.Combine(Path.GetTempPath(), "council-spending", $"hounslow-{month}-{year}.csv");
                ConvertExcelToCsv(tempPath, finalPath);
                File.Delete(tempPath);
            }
            else
            {
         
                finalPath = Path.Combine(Path.GetTempPath(), "council-spending", $"hounslow-{month}-{year}.csv");
                File.Move(tempPath, finalPath, true);
            }

            _logger.LogInformation("Final file: {Path}", finalPath);
            return finalPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Hounslow for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<(string? url, string extension)> FindMonthlyDownloadLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

       
        var monthAbbr = char.ToUpper(month[0]) + month.Substring(1, 2).ToLower();

        _logger.LogInformation("Searching for links containing: {Month} {Year}", monthAbbr, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return (null, "");

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            
       
            if (href.Contains(monthAbbr, StringComparison.OrdinalIgnoreCase) &&
                href.Contains(year.ToString()) &&
                href.Contains("blob.datopian.com"))
            {
                var extension = href.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? ".xlsx" : ".csv";
                _logger.LogInformation("Found link: {Url} (Extension: {Extension})", href, extension);
                return (href, extension);
            }
        }

        return (null, "");
    }

    private void ConvertExcelToCsv(string xlsxPath, string csvPath)
    {
        _logger.LogInformation("Converting Excel to CSV: {XlsxPath} -> {CsvPath}", xlsxPath, csvPath);
        
        using var package = new ExcelPackage(new FileInfo(xlsxPath));

         var worksheet = package.Workbook.Worksheets.Count > 1 
        ? package.Workbook.Worksheets[1]  
        : package.Workbook.Worksheets[0];


        using var writer = new StreamWriter(csvPath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

       
        for (int col = 1; col <= worksheet.Dimension.Columns; col++)
        {
            csv.WriteField(worksheet.Cells[1, col].Value?.ToString() ?? "");
        }
        csv.NextRecord();

     
        int row = 2;
        while (row < 1000000)
        {
            var firstCell = worksheet.Cells[row, 1].Value;
            if (firstCell == null)
            {
                bool foundData = false;
                for (int checkRow = row + 1; checkRow <= row + 10; checkRow++)
                {
                    if (worksheet.Cells[checkRow, 1].Value != null)
                    {
                        foundData = true;
                        break;
                    }
                }
                if (!foundData)
                    break;
            }

          
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                var cell = worksheet.Cells[row, col];

               
                if (cell.Value is DateTime dateValue)
                {
                    csv.WriteField(dateValue.ToString("dd/MM/yyyy"));
                }
                else
                {
                    csv.WriteField(cell.Value?.ToString() ?? "");
                }
            }
            csv.NextRecord();
            row++;
        }

        _logger.LogInformation("Converted {Rows} rows to CSV", row - 2);
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}