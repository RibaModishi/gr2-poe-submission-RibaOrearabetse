using GLMS.Api.Repositories;
using GLMS.Models;

namespace GLMS.Api.Services;

// brief rule: cant create service request on expired/on-hold contract
public class ServiceRequestWorkflowService
{
    private readonly IContractRepository _contracts;

    public ServiceRequestWorkflowService(IContractRepository contracts) => _contracts = contracts;

    public async Task EnsureCanCreateServiceRequestAsync(int contractId, CancellationToken ct = default)
    {
        var contract = await _contracts.GetByIdAsync(contractId, ct);
        if (contract is null)
            throw new InvalidOperationException($"Contract with ID {contractId} does not exist.");

        // part 2 brief rule - same check, just reads contract via repo now
        if (contract.Status is ContractStatus.Expired or ContractStatus.OnHold)
            throw new InvalidOperationException(
                $"Cannot create a service request for contract with ID {contractId} because its status is {contract.Status}.");
    }
}

// References (accessed 5 Jun 2026):
// - Business rules in service layer: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-application-layer-implementation-web-api

