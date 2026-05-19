using Erp.Application.Commands;
using System.Text.RegularExpressions;

namespace Erp.Application.Validation;

public partial class UpdateTruckCommandValidator : IValidator<UpdateTruckCommand>
{
    public ValidationResult Validate(UpdateTruckCommand value)
    {
        var errors = new List<ValidationError>();
        if (value.Id == Guid.Empty)
            errors.Add(new ValidationError("Id is required."));
        if (string.IsNullOrWhiteSpace(value.Code))
            errors.Add(new ValidationError("Code is required."));
        else if (!CodeRegex().IsMatch(value.Code))
            errors.Add(new ValidationError("Code must be alphanumeric."));
        if (string.IsNullOrWhiteSpace(value.Name))
            errors.Add(new ValidationError("Name is required."));
        if (value.Description is { Length: > 500 })
            errors.Add(new ValidationError("Description must be at most 500 characters."));
        return errors.Count == 0 ? ValidationResult.Success : new ValidationResult(errors);
    }

    [GeneratedRegex("^[a-zA-Z0-9]+$")]
    private static partial Regex CodeRegex();
}