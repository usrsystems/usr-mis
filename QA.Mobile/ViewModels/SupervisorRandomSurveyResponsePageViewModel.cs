using MvvmHelpers;
using QA.Mobile.Database;
using QA.Mobile.ViewModels.DataDownload;

namespace QA.Mobile.ViewModels
{
    public class SupervisorRandomSurveyResponsePageViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<RandomSurveyResponse> SurveyRandomResponses = new();
        public SupervisorRandomSurveyResponsePageViewModel(int id)
        {
            var registration = App.Database.GetTableRow<Registration>("Registration", "Id", id.ToString());
            var householdxtics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", id.ToString());
            var householdservice = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", id.ToString());

            var randomsurveyResponses = App.Database.GetTableRows<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", id.ToString());

            if (randomsurveyResponses != null && randomsurveyResponses.Any())
            {
                int index = 0;

                foreach (var item in randomsurveyResponses)
                {
                    item.Question = App.Database.GetTableRow<CRFQuestion>("CRFQuestion", "Id", item.QuestionId.ToString());
                    item.Question.QuestionName = $"({index + 1}) {Translate(item.Question.QuestionCode)}";
                    index++;

                    if (!string.IsNullOrEmpty(item.Question.DatabaseColumn))
                    {
                        //To resolve property from registration, xtics, or service
                        string? regValue = null;

                        regValue ??= GetValueFromObject(registration, item.Question.DatabaseColumn);
                        regValue ??= GetValueFromObject(householdxtics, item.Question.DatabaseColumn);
                        regValue ??= GetValueFromObject(householdservice, item.Question.DatabaseColumn);

                        var responseValue = item.ResponseValue?.Trim().ToUpper();
                        item.IsAccurate = Normalize(regValue) == Normalize(responseValue);

                        // If response is code-based (OPTIONS), resolve description
                        if (item.Question != null && item.Question.QuestionCode != "HouseholdTelephoneNumber"
                            && item.Question.QuestionCode != "AlternatePhoneNumberOwnershipHead"
                            && item.Question.QuestionCode != "NumberofHouseholdMembers"
                            && item.Question.QuestionCode != "HealthFacilityDistance"
                            && item.Question.QuestionCode != "NumberofPlots"
                            && item.Question.QuestionCode != "TotalPlotArea"
                            && int.TryParse(item.ResponseValue, out int codeId))
                        {
                            var responseDetail = App.Database.GetTableRow<SystemCodeDetail>("SystemCodeDetail", "Id", codeId.ToString());
                            item.ResponseValue = responseDetail?.Description ?? item.ResponseValue;

                            // Correct value also might be a code id → check SystemCodeDetail
                            if (int.TryParse(regValue, out int correctCodeId))
                            {
                                var correctDetail = App.Database.GetTableRow<SystemCodeDetail>("SystemCodeDetail", "Id", correctCodeId.ToString());
                                item.CorrectValue = correctDetail != null ? $"Correct Value is {correctDetail.Description}" : $"Correct Value is {regValue}";
                            }
                            else
                            {
                                item.ResponseValue = item.ResponseValue ?? "NONE OF THE ABOVE";
                                item.CorrectValue = $"Correct Value is {regValue ?? "NONE OF THE ABOVE"}";
                            }
                        }
                        else
                        {
                            if (item.Question != null && item.Question.QuestionCode == "HouseholdTelephoneNumber" || item.Question.QuestionCode == "AlternatePhoneNumberOwnershipHead")
                            {
                                responseValue = item.ResponseValue?.Trim().ToUpper();
                                if(!string.IsNullOrEmpty(responseValue))
                                {
                                    responseValue = ToFullPhone(responseValue);
                                    item.ResponseValue = ToFullPhone(responseValue);
                                    item.IsAccurate = Normalize(regValue) == Normalize(responseValue);
                                }
                            }
                            else
                            {
                                item.ResponseValue = item.ResponseValue ?? "NONE OF THE ABOVE";
                                item.CorrectValue = $"Correct Value is {regValue ?? "NONE OF THE ABOVE"}";
                            }
                        
                        }
                    }
                    else
                    {
                        item.IsAccurate = false;
                        item.ResponseValue = item.ResponseValue ?? "N/A";
                        item.CorrectValue = "N/A";
                    }

                    LoadedRandomQuestionsResponses.Add(item);
                }
            }
        }
        private string? ToFullPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var digits = new string(normalized.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("252"))
                return digits;

            return $"252{digits}";
        }
        public ObservableRangeCollection<RandomSurveyResponse> LoadedRandomQuestionsResponses
        {
            get => SurveyRandomResponses;
            set => SetProperty(ref SurveyRandomResponses, value);
        }

        private static string? GetValueFromObject(object? obj, string propertyName)
        {
            if (obj == null) return null;

            var prop = obj.GetType().GetProperty(propertyName);
            if (prop == null) return null;

            var value = prop.GetValue(obj);
            return value?.ToString()?.Trim().ToUpper();
        }
    }
}
