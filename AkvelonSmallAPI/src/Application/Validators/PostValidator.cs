using AkvelonSmallAPI.src.Application.Dtos;
using AkvelonSmallAPI.src.Application.Interfaces;
using FluentValidation;

namespace AkvelonSmallAPI.src.Application.Validators;

public class PostValidator : AbstractValidator<CreatePostDto>
{
    private readonly IUnitOfWork _uow;
    public PostValidator(IUnitOfWork uow)
    {
        _uow = uow;
        RuleFor(p => p.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title too long");

        RuleFor(p => p.Title)
            .MustAsync(async (title, cancellation) =>
            {
                var exists = await _uow.Posts.ExistsAsync(p => p.Title == title);
                return !exists;
            })
            .WithMessage("A post with the same title already exists.");

    }
}
