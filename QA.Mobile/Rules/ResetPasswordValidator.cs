using System;
using FluentValidation;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Rules
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordViewModel>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.OldPin).NotEmpty().Matches(@"^[0-9]{1,6}$").WithMessage("Enter a valid Old PIN.");
            RuleFor(x => x.NewPin).NotEmpty().Matches(@"^[0-9]{1,6}$").WithMessage("Enter a valid New PIN.");

        }
    }
}