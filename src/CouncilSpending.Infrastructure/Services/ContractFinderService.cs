using System.Text;
using System.Text.Json;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services;

public class ContractFinderService : IContractFinderService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ContractFinderService> _logger;

    public ContractFinderService(HttpClient httpClient, ILogger<ContractFinderService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<OcdsSearchResponse> SearchAwardedContractsOcdsAsync(string nextUrl = null, int limit = 100)
    {
        string fullUrl;

        if (!string.IsNullOrEmpty(nextUrl))
        {
            // Use the full URL from Links.Next
            fullUrl = nextUrl;
            _logger.LogInformation("OCDS Request (cursor): {Url}", fullUrl);
        }
        else
        {
            // First request
            fullUrl = $"https://www.contractsfinder.service.gov.uk/Published/Notices/OCDS/Search?stages=award&limit={limit}";
            _logger.LogInformation("OCDS Request (initial): {Url}", fullUrl);
        }

        var response = await _httpClient.GetAsync(fullUrl);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<OcdsSearchResponse>(responseBody)!;
    }
}