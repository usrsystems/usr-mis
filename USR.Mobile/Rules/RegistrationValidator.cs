using System;
using FluentValidation;
using USR.Mobile.ViewModels;
using USR.Mobile.Translations;
using USR.Mobile.Database;

namespace USR.Mobile.Rules
{
    public class RegistrationValidator : AbstractValidator<Registration>
    {
        public RegistrationValidator()
        {
            RuleFor(x => x.EnumerationAreaId).NotEmpty().GreaterThan(0).WithMessage(AppResources.MissingRegistrationCentre);
            RuleFor(x => x.NumberOfHouseholdMembers).NotEmpty().GreaterThanOrEqualTo(1).WithMessage(AppResources.NumberofHouseholdMembers);
            RuleFor(x => x.FirstName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.FirstName);
            RuleFor(x => x.LastName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.LastName);
            RuleFor(x => x.MiddleName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.MiddleName);
            RuleFor(x => x.OtherNames).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.MiddleName);
            RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,12}$").MaximumLength(12).MinimumLength(12).WithMessage(AppResources.MobilePhoneNo);
            RuleFor(x => x.Address).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").MaximumLength(255).WithMessage(AppResources.Address);

        }
        public string ValidateFirstName()
        {
            var FirstName = RuleFor(x => x.FirstName).NotEmpty().WithMessage("First Name is Required").ToString();

            return FirstName;
        }
    }
}