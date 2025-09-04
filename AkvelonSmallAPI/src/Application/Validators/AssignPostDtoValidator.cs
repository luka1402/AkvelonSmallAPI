using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using FluentValidation;

namespace AkvelonSmallAPI.src.Application.Validators;

public class AssignPostDtoValidator : AbstractValidator<AssignPostDto>
{
    private readonly IUnitOfWork _uow;

    public AssignPostDtoValidator(IUnitOfWork uow)
    {
        _uow = uow;

        RuleFor(x => x.PersonId).GreaterThan(0);
        RuleFor(x => x.PostId).GreaterThan(0);

        RuleFor(x => x.PersonId)                
            .MustAsync(async (personId, cancellation) =>
            {
                var exists = await _uow.Persons.ExistsAsync(p => p.Id == personId);
                return exists;
            }).WithMessage("Person not found");

        
        RuleFor(x => x.PostId)                
            .MustAsync(async (postId, cancellation) =>
            {
                var exists = await _uow.Posts.ExistsAsync(p => p.Id == postId);
                return exists;
            }).WithMessage("Post not found");

        
        RuleFor(x => x)
            .MustAsync(async (dto, cancellation) =>
            {
                var alreadyAssigned = await _uow.PersonPosts.ExistsAsync(
                    pp => pp.PersonId == dto.PersonId && pp.PostId == dto.PostId
                );
                return !alreadyAssigned;
            }).WithMessage("This person already has this post assigned");

    }
}
