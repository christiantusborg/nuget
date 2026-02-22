using FluentValidation;

namespace QuVian.SharedLibrary.Validations.Interfaces;


public interface IValidationRuleApplier<T>
{
    void Apply(AbstractValidator<T> validator, PropertyInfo property);
}

