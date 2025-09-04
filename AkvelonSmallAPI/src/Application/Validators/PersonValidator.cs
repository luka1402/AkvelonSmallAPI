using AkvelonSmallAPI.src.Domain;
using FluentValidation;

namespace AkvelonSmallAPI.src.Application.Validators;

public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        RuleFor(p => p.FirstName).NotEmpty();
        RuleFor(p => p.LastName).NotEmpty();
    }
}
