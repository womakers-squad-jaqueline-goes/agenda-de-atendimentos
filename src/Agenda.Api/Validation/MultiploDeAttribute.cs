using System.ComponentModel.DataAnnotations;

namespace Agenda.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class MultiploDeAttribute : ValidationAttribute
{
    private readonly int _divisor;

    public MultiploDeAttribute(int divisor)
    {
        _divisor = divisor;
    }

    public override bool IsValid(object? value) =>
        value is null || (value is int numero && numero % _divisor == 0);
}