using GLMS.Api.Dtos;
using GLMS.Api.Repositories;
using GLMS.Models;

namespace GLMS.Api.Services;

// business rules sit here - controller shouldnt care about dates/client checks etc
public class ContractService : IContractService
{
    private readonly IContractRepository _contracts;
    private readonly SignedAgreementStorageService _pdfStorage;

    public ContractService(IContractRepository contracts, SignedAgreementStorageService pdfStorage)
    {
        _contracts = contracts;
        _pdfStorage = pdfStorage;
    }

    public async Task<IReadOnlyList<ContractResponseDto>> GetContractsAsync(
        ContractStatus? status,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default)
    {
        var rows = await _contracts.GetFilteredAsync(status, from, to, ct);
        return rows.Select(Map).ToList();
    }

    public async Task<ContractResponseDto?> GetContractAsync(int id, CancellationToken ct = default)
    {
        var row = await _contracts.GetByIdAsync(id, ct);
        return row is null ? null : Map(row);
    }

    public async Task<(ContractResponseDto? Result, string? Error)> CreateContractAsync(
        CreateContractRequestDto request,
        CancellationToken ct = default)
    {
        if (request.EndDate.Date < request.StartDate.Date)
            return (null, "End date cannot be before start date.");

        if (!await _contracts.ClientExistsAsync(request.ClientId, ct))
            return (null, $"Client {request.ClientId} was not found.");

        var entity = new Contract
        {
            ClientId = request.ClientId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ServiceLevel = request.ServiceLevel,
            Status = request.Status
        };

        var saved = await _contracts.AddAsync(entity, ct);
        var loaded = await _contracts.GetByIdAsync(saved.ContractId, ct);
        return (loaded is null ? null : Map(loaded), null);
    }

    public async Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UpdateStatusAsync(
        int id,
        UpdateContractStatusRequestDto request,
        CancellationToken ct = default)
    {
        var updated = await _contracts.UpdateStatusAsync(id, request.Status, ct);
        if (updated is null)
            return (null, null, true);

        var loaded = await _contracts.GetByIdAsync(id, ct);
        return (loaded is null ? null : Map(loaded), null, false);
    }

    // full edit from mvc (all fields, not just status patch)
    public async Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UpdateContractAsync(
        int id,
        UpdateContractRequestDto request,
        CancellationToken ct = default)
    {
        if (request.EndDate.Date < request.StartDate.Date)
            return (null, "End date cannot be before start date.", false);

        if (!await _contracts.ClientExistsAsync(request.ClientId, ct))
            return (null, $"Client {request.ClientId} was not found.", false);

        var contract = await _contracts.GetByIdAsync(id, ct);
        if (contract is null)
            return (null, null, true);

        contract.ClientId = request.ClientId;
        contract.StartDate = request.StartDate;
        contract.EndDate = request.EndDate;
        contract.Status = request.Status;
        contract.ServiceLevel = request.ServiceLevel;

        await _contracts.UpdateAsync(contract, ct);
        var loaded = await _contracts.GetByIdAsync(id, ct);
        return (loaded is null ? null : Map(loaded), null, false);
    }

    // save pdf to disk + update filename column (deletes old file if replacing)
    public async Task<(ContractResponseDto? Result, string? Error, bool NotFound)> UploadSignedAgreementAsync(
        int id,
        IFormFile file,
        CancellationToken ct = default)
    {
        var contract = await _contracts.GetByIdAsync(id, ct);
        if (contract is null)
            return (null, null, true);

        try
        {
            var storedName = await _pdfStorage.SavePdfAsync(file, ct);
            _pdfStorage.TryDelete(contract.SignedAgreementFileName);
            await _contracts.SetSignedAgreementFileNameAsync(id, storedName, ct);
        }
        catch (ArgumentException ex)
        {
            return (null, ex.Message, false);
        }

        var loaded = await _contracts.GetByIdAsync(id, ct);
        return (loaded is null ? null : Map(loaded), null, false);
    }

    // entity -> dto so json doesnt leak navigation props everywhere
    private static ContractResponseDto Map(Contract c) =>
        new(
            c.ContractId,
            c.ClientId,
            c.Client?.Name ?? string.Empty,
            c.StartDate,
            c.EndDate,
            c.Status,
            c.ServiceLevel,
            c.SignedAgreementFileName);
}

// References (accessed 4-5 Jun 2026):
// - Service layer pattern overview: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-application-layer-implementation-web-api
// - Repository pattern with EF Core: https://learn.microsoft.com/en-us/ef/core/
// - LINQ Select / ToList: https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/basic-linq-query-operations
// - returning tuples for (result, error) from service: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples
// - IFormFile in services: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
