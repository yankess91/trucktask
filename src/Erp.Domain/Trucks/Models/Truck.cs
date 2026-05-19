using Erp.Domain.Exceptions;
using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.StateMachine;

namespace Erp.Domain.Trucks.Models;

public class Truck
{
    public Guid Id { get; }

    public string Code { get; private set; }

    public string Name { get; private set; }

    public TruckStatus Status { get; private set; }

    public string? Description { get; private set; }

    public DateTime CreatedAtUtc { get; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private Truck(
       Guid id,
       string code,
       string name,
       TruckStatus status,
       string? description,
       DateTime createdAtUtc,
       DateTime? updatedAtUtc)
    {
        Id = id;
        Code = code;
        Name = name;
        Status = status;
        Description = description;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public static Truck Create(
        string code,
        string name,
        string? description,
        DateTime createdAtUtc)
    {
        ValidateBasicInfo(code, name);

        return new Truck(
            Guid.NewGuid(),
            code.Trim(),
            name.Trim(),
            TruckStatus.OutOfService,
            NormalizeDescription(description),
            createdAtUtc,
            null);
    }

    public static Truck Restore(
        Guid id,
        string code,
        string name,
        TruckStatus status,
        string? description,
        DateTime createdAtUtc,
        DateTime? updatedAtUtc)
    {
        return new Truck(
            id,
            code,
            name,
            status,
            description,
            createdAtUtc,
            updatedAtUtc);
    }

    public void UpdateDetails(
        string code,
        string name,
        string? description,
        DateTime updatedAtUtc)
    {
        ValidateBasicInfo(code, name);

        Code = code.Trim();
        Name = name.Trim();
        Description = NormalizeDescription(description);
        UpdatedAtUtc = updatedAtUtc;
    }

    public void ChangeStatus(
        TruckStatus nextStatus,
        ITruckStateMachine stateMachine,
        DateTime changedAtUtc)
    {
        stateMachine.ChangeStatus(this, nextStatus, changedAtUtc);
    }

    internal void SetStatus(
        TruckStatus status,
        DateTime updatedAtUtc)
    {
        Status = status;
        UpdatedAtUtc = updatedAtUtc;
    }

    private static void ValidateBasicInfo(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Truck code is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Truck name is required.");
        }
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
}