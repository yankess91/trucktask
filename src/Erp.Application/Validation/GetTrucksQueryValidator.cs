using Erp.Application.Queries;

namespace Erp.Application.Validation;

public class GetTrucksQueryValidator : IValidator<GetTrucksQuery>
{
    public ValidationResult Validate(GetTrucksQuery value)
    {
        var errors = new List<ValidationError>();
        if (value.PageNumber < 1)
            errors.Add(new ValidationError("PageNumber must be greater than or equal to 1."));
        if (value.PageSize is < 1 or > 100)
            errors.Add(new ValidationError("PageSize must be between 1 and 100."));
        if (value.Search is { Length: > 100 })
            errors.Add(new ValidationError("Search must be at most 100 characters."));
        return errors.Count == 0 ? ValidationResult.Success : new ValidationResult(errors);
    }
}