using GLMS.Api.Dtos;
using GLMS.Models;

namespace GLMS.Api.Services;

// interface so controller depends on abstraction not concrete class (di + easier to test later)
public interface IContractService
{
    Task<IReadOnlyList<ContractResponseDto>> GetContractsAsync(
        ContractStatus? status,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default);

    Task<ContractResponseDto?> GetContractAsync(int id, CancellationToken ct = default);

    Task<(ContractResponseDto? Result, string? Error)> CreateContractAsync(
        CreateContractRequestDto request,
        CancellationToken ct = default);

    Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UpdateStatusAsync(
        int id,
        UpdateContractStatusRequestDto request,
        CancellationToken ct = default);

    // PUT full contract update (mvc edit page)
    Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UpdateContractAsync(
        int id,
        UpdateContractRequestDto request,
        CancellationToken ct = default);

    // POST multipart pdf for create/edit
    Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UploadSignedAgreementAsync(
        int id,
        IFormFile file,
        CancellationToken ct = default);
}

// References (accessed 4 Jun 2026):
// - Dependency injection interfaces in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection
// - Registering services with interfaces: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection#register-services-for-dependency-injection
