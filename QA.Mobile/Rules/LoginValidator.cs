using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Rules
{
    public class LoginValidator : AbstractValidator<LoginViewModel>
    {
        public LoginValidator()
        {
            RuleFor(x => x.UserNameId).NotEmpty().Matches(@"^[0-9]{1,8}$").WithMessage("Enter a valid  UserName ID.");
            RuleFor(x => x.Pin).NotEmpty().Matches(@"^[0-9]{1,6}$").WithMessage("Enter a valid PIN.");
        }
    }
}