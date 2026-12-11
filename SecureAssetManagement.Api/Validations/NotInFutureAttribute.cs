using System.ComponentModel.DataAnnotations;

namespace SecureAssetManagement.Api.Validation;

public class NotInFutureAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not DateTime date)
            return true;

        return date.Date <= DateTime.UtcNow.Date;
    }
}
