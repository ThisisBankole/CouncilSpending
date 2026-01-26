using System.Text.Json.Serialization;
using CouncilSpending.Application.DTOs;

namespace CouncilSpending.Application.Interfaces;

public interface IContractFinderService
{
    Task<OcdsSearchResponse> SearchAwardedContractsOcdsAsync(string cursor = null, int limit = 100);
}