using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using FluentValidation;

namespace AkvelonSmallAPI.src.Application.Validators;

public class CreatePersonDtoValidator : AbstractValidator<CreatePersonDto>
{
    private readonly IUnitOfWork _uow;
    public CreatePersonDtoValidator(IUnitOfWork uow)
    {
        _uow = uow;

        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();

        RuleFor(x => x)
       .MustAsync(async (dto, cancellation) =>
       {
           var exists = await _uow.Persons.ExistsAsync(
               p => p.FirstName == dto.FirstName && p.LastName == dto.LastName
           );
           return !exists;
       })
       .WithMessage("A person with the same first and last name already exists.");
    }
}
