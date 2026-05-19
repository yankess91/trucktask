namespace Erp.Application.Validation;

public class ValidationResult
{
    public static ValidationResult Success { get; } = new([]);
    public IReadOnlyCollection<ValidationError> Errors { get; }
    public bool IsValid => Errors.Count == 0;

    public ValidationResult(IReadOnlyCollection<ValidationError> errors) => Errors = errors;
}