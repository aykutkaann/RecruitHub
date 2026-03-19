using FluentValidation;
using RecruitHub.Core.DTOs;

namespace RecruitHub.Api.Validators
{
    public class CreateCompanyRequestValidator :  AbstractValidator<CreateCompanyRequest>
    {

        public CreateCompanyRequestValidator()
        {
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Company name is required")
                .MaximumLength(100).WithMessage("Maximum length for company name is 100 characters");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.").MaximumLength(200);
            RuleFor(x => x.Field)
                .NotEmpty().WithMessage("Field is required.").MaximumLength(200);
            
                

        }
    }
}
