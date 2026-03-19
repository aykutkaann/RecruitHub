using FluentValidation;
using RecruitHub.Core.DTOs;

namespace RecruitHub.Api.Validators
{
    public class CreateJobRequestValidator : AbstractValidator<CreateJobRequest>
    {

        public CreateJobRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.").MaximumLength(2000);

            RuleFor(x => x.Requirements)
                .NotEmpty().WithMessage("Requirements is required.").MaximumLength(500);
            RuleFor(x => x.CompanyId)
                .NotEmpty().WithMessage("Company Id is required");

        }
    }
}
