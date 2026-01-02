
using Acr.UserDialogs;
using Microsoft.Maui.Controls;
using Mopups.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using USR.Mobile.Database;
using USR.Mobile.Services;
using USR.Mobile.ViewModels;
namespace USR.Mobile.Views
{
    public partial class HouseholdMembersRegistrationPage : PopupPage
    {
        private HouseholdMemberRegistrationViewModel vm;
        public HouseholdMembersRegistrationPage(int registrationId, string memberId)
        {
            InitializeComponent();
            RegistrationId = registrationId;
            MemberId = memberId;
            BindingContext = vm = new HouseholdMemberRegistrationViewModel(RegistrationId, MemberId);

            DateOfBirth.MaximumDate = DateTime.Now.Date;
        }

        private int registrationId { get; set; }

        public int RegistrationId
        {
            get => registrationId;
            set
            {
                registrationId = value;
            }
        }


        private string memberId { get; set; }

        public string MemberId
        {
            get => memberId;
            set
            {
                memberId = value;
            }
        }
        public DateTime GetDefaultDate()
        {
            int year = DateTime.Now.Year;
            return new DateTime(year, 7, 15);
        }


        private void IdentityEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = sender as Entry;
            var text = entry?.Text ?? "";

            if (text.Length > 0 && text.Length < 11)
            {
                IdentityInputLayout.ErrorText ="ID number must be at least 11 digits.";
                IdentityInputLayout.HasError =true;
            }
            else
            {
                IdentityInputLayout.ErrorText = string.Empty;
                IdentityInputLayout.HasError = false;
            }
        }


        private void Validate_Passport_Clicked(object sender, TextChangedEventArgs e)
        {
            var errormessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(txtPassportNumber.Text))
            {
                string pattern = @"^[A-Za-z]\d{9}$"; // Regex for any alphabet followed by 7 digits
                var regex = new Regex(pattern);
                var passport = txtPassportNumber.Text.Trim();

                if (!string.IsNullOrEmpty(passport) && passport.Length < 3 || passport.Length > 9)
                {
                    errormessage = "Passport Number must be 9 characters and start with an alphabet\n";
                    PassportInputLayout.ErrorText = errormessage;
                    PassportInputLayout.HasError = true;
                }
                else
                {
                    errormessage = string.Empty;
                    PassportInputLayout.ErrorText = errormessage;
                    PassportInputLayout.HasError = false;
                }
                if (!regex.IsMatch(passport))
                {
                    errormessage = "The Passport Number should first Start with an Alphabet and remaining 8 numbers\n";
                    PassportInputLayout.ErrorText = errormessage;
                    PassportInputLayout.HasError = true;
                }
                else
                {
                    errormessage = string.Empty;
                    PassportInputLayout.ErrorText = errormessage;
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessagePassport.IsVisible = true;
                    errorMessagePassport.Text = errormessage;
                    PassportInputLayout.ErrorText = errormessage;
                }
                else
                {
                    errorMessagePassport.IsVisible = false;
                    PassportInputLayout.ErrorText = errormessage;
                    errorMessagePassport.Text = string.Empty; ;
                }
            }
        }
        private void ValidateFirstName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFirstName.Text))
            {
                bool IsValid = false;
                var tfirstname = txtFirstName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tfirstname) && tfirstname.Length < 3 || tfirstname.Length > 100)
                {
                    errormessage = "Member First Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tfirstname.Any(char.IsDigit))
                {
                    errormessage = "Member First Name should not have integers\n";
                }
                if (hasSpecialChar(tfirstname))
                {
                    errormessage = "Member First Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageFirstName.IsVisible = true;
                    errorMessageFirstName.Text = errormessage;
                }
                else
                {
                    errorMessageFirstName.IsVisible = false;
                    errorMessageFirstName.Text = string.Empty; ;
                }
            }
        }

        private void ValidateMiddleName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMiddleName.Text))
            {
                bool IsValid = false;
                var tMiddleName = txtMiddleName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tMiddleName) && tMiddleName.Length < 3 || tMiddleName.Length > 100)
                {
                    errormessage = "Member Middle Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tMiddleName.Any(char.IsDigit))
                {
                    errormessage = "Member Middle Name should not have integers\n";
                }
                if (hasSpecialChar(tMiddleName))
                {
                    errormessage = "Member Middle Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageMiddleName.IsVisible = true;
                    errorMessageMiddleName.Text = errormessage;
                }
                else
                {
                    errorMessageMiddleName.IsVisible = false;
                    errorMessageMiddleName.Text = string.Empty; ;
                }
            }
        }
        private void ValidateLastName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLastName.Text))
            {
                bool IsValid = false;
                var tLastName = txtLastName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tLastName) && tLastName.Length < 3 || tLastName.Length > 100)
                {
                    errormessage = "Member Last Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tLastName.Any(char.IsDigit))
                {
                    errormessage = "Member Last Name should not have integers\n";
                }
                if (hasSpecialChar(tLastName))
                {
                    errormessage = "Member Middle Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageLastName.IsVisible = true;
                    errorMessageLastName.Text = errormessage;
                }
                else
                {
                    errorMessageLastName.IsVisible = false;
                    errorMessageLastName.Text = string.Empty; ;
                }
            }
        }


       

        private void ValidateFourthName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFourthName.Text))
            {
                bool IsValid = false;
                var tFourthName = txtFourthName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tFourthName) && tFourthName.Length < 3 || tFourthName.Length > 100)
                {
                    errormessage = "Member Fourth Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tFourthName.Any(char.IsDigit))
                {
                    errormessage = "Member Fourth Name should not have integers\n";
                }
                if (hasSpecialChar(tFourthName))
                {
                    errormessage = "Member Fourth Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageFourthName.IsVisible = true;
                    errorMessageFourthName.Text = errormessage;
                }
                else
                {
                    errorMessageFourthName.IsVisible = false;
                    errorMessageFourthName.Text = string.Empty; ;
                }
            }
        }


         
        private void ValidateMotherFirstName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(motherFirstName.Text))
            {
                bool IsValid = false;
                var tfirstname = motherFirstName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tfirstname) && tfirstname.Length < 3 || tfirstname.Length > 100)
                {
                    errormessage = "Mother First Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tfirstname.Any(char.IsDigit))
                {
                    errormessage = "Mother First Name should not have integers\n";
                }
                if (hasSpecialChar(tfirstname))
                {
                    errormessage = "Mother First Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageMotherFirstName.IsVisible = true;
                    errorMessageMotherFirstName.Text = errormessage;
                }
                else
                {
                    errorMessageMotherFirstName.IsVisible = false;
                    errorMessageMotherFirstName.Text = string.Empty; ;
                }
            }
        }
      

        private void ValidateMotherMiddleName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(motherMiddleName.Text))
            {
                bool IsValid = false;
                var tMiddleName = motherMiddleName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tMiddleName) && tMiddleName.Length < 3 || tMiddleName.Length > 100)
                {
                    errormessage = "Mother Middle Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tMiddleName.Any(char.IsDigit))
                {
                    errormessage = "Mother Middle Name should not have integers\n";
                }
                if (hasSpecialChar(tMiddleName))
                {
                    errormessage = "Mother Middle Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageMotherMiddleName.IsVisible = true;
                    errorMessageMotherMiddleName.Text = errormessage;
                }
                else
                {
                    errorMessageMotherMiddleName.IsVisible = false;
                    errorMessageMotherMiddleName.Text = string.Empty; ;
                }
            }
        }

        
        private void ValidateMotherLastName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(motherLastName.Text))
            {
                bool IsValid = false;
                var tLastName = motherLastName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tLastName) && tLastName.Length < 3 || tLastName.Length > 100)
                {
                    errormessage = "Mother Last Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tLastName.Any(char.IsDigit))
                {
                    errormessage = "Mother Last Name should not have integers\n";
                }
                if (hasSpecialChar(tLastName))
                {
                    errormessage = "Mother Middle Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageMotherLastName.IsVisible = true;
                    errorMessageMotherLastName.Text = errormessage;
                }
                else
                {
                    errorMessageMotherLastName.IsVisible = false;
                    errorMessageMotherLastName.Text = string.Empty; ;
                }
            }
        }

        private void ValidateMotherFourthName_Clicked(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(motherFourthName.Text))
            {
                bool IsValid = false;
                var tFourthName = motherFourthName.Text.Trim();
                var errormessage = string.Empty;
                if (!string.IsNullOrEmpty(tFourthName) && tFourthName.Length < 3 || tFourthName.Length > 100)
                {
                    errormessage = "Mother Fourth Name should have at least 2 Characters and should not exceed 100 Characters\n";
                }
                if (tFourthName.Any(char.IsDigit))
                {
                    errormessage = "Mother Fourth Name should not have integers\n";
                }
                if (hasSpecialChar(tFourthName))
                {
                    errormessage = "Mother Fourth Name should not have special characters\n";
                }
                if (!string.IsNullOrEmpty(errormessage))
                {
                    errorMessageMotherFourthName.IsVisible = true;
                    errorMessageMotherFourthName.Text = errormessage;
                }
                else
                {
                    errorMessageMotherFourthName.IsVisible = false;
                    errorMessageMotherFourthName.Text = string.Empty; ;
                }
            }
        }

        public static bool hasSpecialChar(string input)
        {
            string specialChar = @"\|!#$%&/()=?»«@£§€{}.-;'<>_,";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public void SwitchHandleToggled(object sender, ToggledEventArgs e)
        {
            var item = e.Value;

            var missinghands = vm.GetSelectedHands();
            if (missinghands.Count > 0)
            {
                foreach (var hand in missinghands)
                {
                    if (hand.Code == "LEFT")
                    {
                        vm.IsFingerMissingLeftHand = false;
                    }
                    if (hand.Code == "RIGHT")
                    {
                        vm.IsFingerMissingRightHand = false;
                    }
                    if (missinghands.Count  > 1)
                    {
                        vm.IsFingerMissingBothHands = false;
                    }
                }
            }
        }

        public void SwitchFingersToggled(object sender, ToggledEventArgs args)
        {
            var missingfingers = vm.GetSelectedMissingFingers();

            var item = args.Value;

            if (missingfingers.Count > 0)
            {
                foreach (var finger in missingfingers)
                {
                    if (vm.IsFingerMissingLeftHand == true)
                    {
                        if (finger.Code == "RING")
                        {
                            vm.MissingLeftRingFinger = false;
                        }
                        else if (finger.Code == "PINKY")
                        {
                            vm.MissingLeftPinkyFinger = false;
                        }
                        else if (finger.Code == "MIDDLE")
                        {
                            vm.MissingLeftMiddleFinger = false;
                        }
                        else if (finger.Code == "INDEX")
                        {
                            vm.MissingLeftIndexFinger = false;
                        }
                       else  if (finger.Code == "THUMB")
                        {
                            vm.MissingLeftThumbFinger = false;
                        }
                    }

                    if (vm.IsFingerMissingRightHand == true)
                    {
                        if (finger.Code == "RING")
                        {
                            vm.MissingRightRingFinger = false;
                        }
                        else if (finger.Code == "PINKY")
                        {
                            vm.MissingRightPinkyFinger = false;
                        }
                        else if (finger.Code == "MIDDLE")
                        {
                            vm.MissingRightMiddleFinger = false;
                        }
                        else if (finger.Code == "INDEX")
                        {
                            vm.MissingRightIndexFinger = false;
                        }
                        else if (finger.Code == "THUMB")
                        {
                            vm.MissingRightThumbFinger = false;
                        }
                    }
                }
            }
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is HouseholdMemberRegistrationViewModel bindingContext)
            {
                
                UserDialogs.Instance.ShowLoading("Preparing form...");
                bindingContext.OnAppearing();
                await vm.InitializeAsync(RegistrationId,Uri.UnescapeDataString(MemberId));
                UserDialogs.Instance.HideLoading();

            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

        }
    }
}
