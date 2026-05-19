using Erp.Application.Abstractions;
using Erp.Application.Commands;
using Erp.Application.Dtos;
using Erp.Application.Exceptions;
using Erp.Application.Mappings;
using Erp.Application.Validation;
using Erp.Domain.Trucks.StateMachine;

namespace Erp.Application.Services;

public class TruckCommandService(
    ITruckRepository repository,
    ITruckStateMachine stateMachine,
    IValidator<CreateTruckCommand> createValidator,
    IValidator<UpdateTruckCommand> updateValidator)
{
    public async Task<TruckDto> CreateAsync(CreateTruckCommand command, CancellationToken ct)
    {
        EnsureValid(createValidator.Validate(command));

        if (await repository.ExistsByCodeAsync(command.Code, null, ct))
            throw new ConflictException("Truck code already exists.");

        var truck = Domain.Trucks.Models.Truck.Create(command.Code, command.Name, command.Description, DateTime.UtcNow);
        await repository.AddAsync(truck, ct);
        await repository.SaveChangesAsync(ct);

        return truck.ToDto();
    }

    public async Task<TruckDto> UpdateAsync(UpdateTruckCommand command, CancellationToken ct)
    {
        EnsureValid(updateValidator.Validate(command));

        var truck = await repository.GetByIdAsync(command.Id, ct) ?? throw new NotFoundException("Truck not found.");

        if (await repository.ExistsByCodeAsync(command.Code, command.Id, ct))
            throw new ConflictException("Truck code already exists.");

        truck.UpdateDetails(command.Code, command.Name, command.Description, DateTime.UtcNow);
        await repository.UpdateAsync(truck, ct);
        await repository.SaveChangesAsync(ct);

        return truck.ToDto();
    }

    public async Task<TruckDto> ChangeStatusAsync(ChangeTruckStatusCommand command, CancellationToken ct)
    {
        var truck = await repository.GetByIdAsync(command.Id, ct) ?? throw new NotFoundException("Truck not found.");
        truck.ChangeStatus(command.Status, stateMachine, DateTime.UtcNow);
        await repository.UpdateAsync(truck, ct);
        await repository.SaveChangesAsync(ct);
        return truck.ToDto();
    }

    public async Task DeleteAsync(DeleteTruckCommand command, CancellationToken ct)
    {
        var truck = await repository.GetByIdAsync(command.Id, ct) ?? throw new NotFoundException("Truck not found.");
        repository.Delete(truck);
        await repository.SaveChangesAsync(ct);
    }

    private static void EnsureValid(ValidationResult result)
    {
        if (result.IsValid)
            return;

        throw new ValidationException(string.Join(" ", result.Errors.Select(x => x.Message)));
    }
}