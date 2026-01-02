using System;
using FluentValidation;
using USR.Mobile.Database;
using USR.Mobile.Translations;

namespace USR.Mobile.Rules
{
    public class RegistrationMemberValidator : AbstractValidator<RegistrationMember>
    {
        public RegistrationMemberValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.FirstName);
            RuleFor(x => x.LastName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.LastName);
            RuleFor(x => x.MiddleName).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.MiddleName);
            RuleFor(x => x.OtherNames).NotEmpty().Matches(@"^[A-Za-z0-9_'-- ]{1,100}$").WithMessage(AppResources.OtherNames);
            //RuleFor(x => x.RelationshipId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateMemberRelationship);
            // RuleFor(x => x.SexId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateGender);
            //RuleFor(x => x.IdentityTypeId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.MemberTypeofIdenitification);
            //RuleFor(x => x.IsMotherResidentId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateMotherResident);
            //RuleFor(x => x.IsFatherResidentId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateFatherResident);
            //RuleFor(x => x.MemberCanReadId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateRead);
            //RuleFor(x => x.MemberCanWriteId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateWrite);
            //RuleFor(x => x.IsAttendingSchoolId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateMemberAttendingSchool);
            //RuleFor(x => x.IsMalnutritionedId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateMalnutrition);
            //RuleFor(x => x.HasReceivedVaccineId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateVaccincation);
            //RuleFor(x => x.HasDisabilityId).NotNull().GreaterThan(0).WithMessage(AppResources.ValidateDisability);
            //RuleFor(x => x.HasChronicIllnessId).NotNull().GreaterThan(0).WithMessage(AppResources.ValidateChronicIllness);
            //RuleFor(x => x.HasHealthInsuranceId).NotNull().GreaterThan(0).WithMessage(AppResources.ValidateHealthInsurance);
            //RuleFor(x => x.HasWorkedInMonthId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateWorked30Days);
            //RuleFor(x => x.HasWorkedInYearId).NotNull().GreaterThan(0).WithMessage(Resources.AppResources.ValidateHasMemberWorked12Months);
        }
    }
}