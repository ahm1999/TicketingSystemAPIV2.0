using APPLICATION.UseCases.Organizations.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INFRASTRUCTURE.validators
{
    public class CreateOrganizationValidator:AbstractValidator<AddOrganizationCommand>
    {
        public CreateOrganizationValidator()
        {
            RuleFor(x => x.name).NotEmpty();
            RuleFor(x => x.description).NotEmpty();
            RuleFor(x => x.OrganizationStatus)
                                .IsInEnum()
                                .WithMessage("Invalid organization status.");
        }
    }
}
