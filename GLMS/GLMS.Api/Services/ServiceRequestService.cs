using GLMS.Api.Dtos;
using GLMS.Api.Repositories;
using GLMS.Models;

namespace GLMS.Api.Services;

public class ServiceRequestService : IServiceRequestService
{
    private readonly IServiceRequestRepository _requests;
    private readonly ServiceRequestWorkflowService _workflow;
    private readonly UsdZarExchangeService _fx;
    private readonly CurrencyCalculator _currency;

    public ServiceRequestService(
        IServiceRequestRepository requests,
        ServiceRequestWorkflowService workflow,
        UsdZarExchangeService fx,
        CurrencyCalculator currency)
    {
        _requests = requests;
        _workflow = workflow;
        _fx = fx;
        _currency = currency;
    }

    public async Task<(ServiceRequestResponseDto? Result, string? Error)> CreateAsync(
        CreateServiceRequestRequestDto request,
        CancellationToken ct = default)
    {
        try
        {
            await _workflow.EnsureCanCreateServiceRequestAsync(request.ContractId, ct);
        }
        catch (InvalidOperationException ex)
        {
            return (null, ex.Message);
        }

        // re-fetch rate on save (dont trust browser preview only)
        var rate = await _fx.GetUsdToZarAsync(ct);
        if (rate is null)
            return (null, "Exchange rate unavailable. Cannot convert USD to ZAR right now.");

        decimal costZar;
        try
        {
            costZar = _currency.ConvertUsdToZar(request.CostUsd, rate.Value);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return (null, ex.Message);
        }

        var entity = new ServiceRequest
        {
            ContractId = request.ContractId,
            Description = request.Description,
            Cost = costZar,
            Status = request.Status
        };

        var saved = await _requests.AddAsync(entity, ct);
        return (new ServiceRequestResponseDto(
            saved.ServiceRequestId,
            saved.ContractId,
            saved.Description,
            saved.Cost,
            saved.Status), null);
    }
}

// References (accessed 5 Jun 2026):
// - Service layer business rules: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-application-layer-implementation-web-api
