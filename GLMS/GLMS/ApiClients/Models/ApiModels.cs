using GLMS.Models;

namespace GLMS.ApiClients.Models;

// json shapes from glms.api - kept separate so mvc doesnt reference ef entities for wire data
public record ClientDto(int ClientId, string Name, string? ContactDetails, string? Region);

public record ContractDto(
    int ContractId,
    int ClientId,
    string ClientName,
    DateTime StartDate,
    DateTime EndDate,
    ContractStatus Status,
    string ServiceLevel,
    string? SignedAgreementFileName);

// mvc reads this after POST api/auth/login
public record LoginResponseDto(string Token);

public record ExchangeRateDto(decimal ZarPerUsd);

// References (accessed 5 Jun 2026):
// - record types for json: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
// - System.Text.Json deserialization: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview
