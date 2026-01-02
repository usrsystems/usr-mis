using MvvmHelpers;
using QA.Mobile.Converters;
using QA.Mobile.Database;
using QA.Mobile.Translations;
using QA.Mobile.ViewModels;
using System.Globalization;

namespace QA.Mobile.Views;

[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
public partial class RegistrationMemberValidationPage : ContentPage
{
    private List<CRFQuestion> _randomquestions = new();

    private readonly Dictionary<int, View> _inputControls = new();

    private LanguageConverter languageConverter = new LanguageConverter();

    public CultureInfo CurrentCulture = Thread.CurrentThread.CurrentUICulture;

    private RegistrationMemberValidationViewModel vm;

    public RegistrationMemberValidationPage()
    {
        InitializeComponent();
    }

    public string Translate(string curString)
    {
        var translated = curString;
        try
        {
            translated = languageConverter.Convert(curString, CurrentCulture).ToString();
        }
        catch (Exception e)
        {

        }
        return translated;
    }
    private async void LoadAllrandomQuestions()
    {
        try
        {
            Loader.IsVisible = true;
            Loader.IsRunning = true;

            var household = await App.Database.GetTableRowsAsync<Registration>("Registration", "Id", RegistrationId.ToString());
            var householdxtics = await App.Database.GetTableRowsAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", RegistrationId.ToString());
            var householdservice = await App.Database.GetTableRowsAsync<HouseholdService>("HouseholdService", "HouseholdId", RegistrationId.ToString());

            var registration = household.FirstOrDefault();
            var xtics = householdxtics.FirstOrDefault();
            var service = householdservice.FirstOrDefault();

            var allrandomquestions = new List<CRFQuestion>();
            var questions = await App.Database.GetTableRowsAsync<CRFQuestion>("CRFQuestion");
            var allquestions = questions.Where(x => x.IsRandomizable == true && x.ParentQuestionId == null).ToList();
            var validQuestions = new List<CRFQuestion>();
            foreach (var item in allquestions)
            {
                if (!string.IsNullOrWhiteSpace(item.DatabaseColumn))
                {
                    object? value = null;

                    if (registration != null && registration.GetType().GetProperty(item.DatabaseColumn) != null)
                    {
                        value = registration.GetType().GetProperty(item.DatabaseColumn)?.GetValue(registration);
                    }
                    else if (xtics != null && xtics.GetType().GetProperty(item.DatabaseColumn) != null)
                    {
                        value = xtics.GetType().GetProperty(item.DatabaseColumn)?.GetValue(xtics);
                    }
                    else if (service != null && service.GetType().GetProperty(item.DatabaseColumn) != null)
                    {
                        value = service.GetType().GetProperty(item.DatabaseColumn)?.GetValue(service);
                    }

                    if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
                    {
                        if (item.ResponseOptionId != null && item.ResponseOptionId > 0)
                        {
                            item.QuestionType = await App.Database.SystemCodeDetailGetByIdAsync((int)item.QuestionTypeId);
                            item.ResponseOptions = await App.Database.SystemCodeDetailsGetByCodeIdAsync(Convert.ToInt32(item.ResponseOptionId));
                        }

                        validQuestions.Add(item);
                    }
                }
            }


            var random = new Random();
            int questionCount = random.Next(3, 6); // inclusive 3 to 5

            var selectedQuestions = allquestions
                .OrderBy(x => random.Next())   // shuffle
                .Take(questionCount)           // pick random N
                .OrderBy(x => x.Id)            // sort by Id
                .ToList();

            _randomquestions = selectedQuestions;


            RenderQuestions();

            Loader.IsVisible = false;
            Loader.IsRunning = false;
        }
        catch (Exception ex)
        {
            Loader.IsVisible = false;
            Loader.IsRunning = false;
            await DisplayAlert("Error", $"Failed to load questions: {ex.Message}", "OK");
        }
    }

    private void RenderQuestions()
    {
        QuestionsStack.Children.Clear();
        _inputControls.Clear();

        foreach (var q in _randomquestions)
        {
            QuestionsStack.Children.Add(new Label
            {
                Text = Translate(q.QuestionCode),
                FontAttributes = FontAttributes.Bold,
                FontSize = 16
            });

            View input = q.QuestionType?.Code switch
            {
                "TEXT" => new Entry
                {
                    Placeholder = "Enter your answer",
                    HorizontalOptions = LayoutOptions.Fill
                },

                "OPTIONS" => new Picker
                {
                    ItemsSource = q.ResponseOptions?
                    .Select(opt => new SystemCodeDetail
                    {
                        Id = opt.Id,
                        Code = opt.Code,
                        Description = Translate(opt.Code) // translate here
                    })
                    .ToList(),
                    ItemDisplayBinding = new Binding("Description"), // bind to property
                    Title = AppResources.SelectOption,
                    HorizontalOptions = LayoutOptions.Fill
                },

                "DATE" => new DatePicker
                {
                    Format = "yyyy-MM-dd",
                    MaximumDate = DateTime.Today,
                    HorizontalOptions = LayoutOptions.Fill
                },

                _ => new Entry
                {
                    Placeholder = "Enter your answer",
                    HorizontalOptions = LayoutOptions.Fill
                }
            };

            _inputControls[q.Id] = input;
            QuestionsStack.Children.Add(input);
        }
    }


    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        var responses = new List<RandomSurveyResponse>();

        foreach (var question in _randomquestions)
        {
            if (!_inputControls.ContainsKey(question.Id))
                continue;

            var input = _inputControls[question.Id];
            string? value = null;

            switch (input)
            {
                case Entry entry:
                    value = entry.Text?.Trim();
                    break;

                case Picker picker:
                    if (picker.SelectedItem is SystemCodeDetail detail)
                    {
                        value = detail.Id.ToString();
                    }
                    break;

                case DatePicker datePicker:
                    value = datePicker.Date.ToString("yyyy-MM-dd");
                    break;
            }

            // validate answer
            if (string.IsNullOrWhiteSpace(value) || value == "0")
            {
                await DisplayAlert("Missing Answer", $"Please answer: {Translate(question.QuestionCode)}", "OK");
                return;
            }

            var response = new RandomSurveyResponse
            {
                QuestionId = question.Id,
                ResponseValue = value,
                HouseholdId = Convert.ToInt32(RegistrationId),
                CreatedOn = DateTime.UtcNow
            };

            responses.Add(response);
        }

        // delete previous responses for this household
        var previousResponses = await App.Database.GetTableRowsAsync<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", RegistrationId);

        if (previousResponses != null && previousResponses.Any())
        {
            foreach (var item in previousResponses)
            {
                await App.Database.DeleteAsync(item);
            }
        }

        // save new responses
        if (responses != null && responses.Any())
        {
            foreach (var response in responses)
            {
                await App.Database.CreateAsync(response);
            }
        }

        await Shell.Current.GoToAsync($"./{nameof(RegistrationConfirmationPage)}?{nameof(RegistrationConfirmationPage.RegistrationId)}={RegistrationId}");
    }

    private string registrationId { get; set; }

    public string RegistrationId
    {

        get => registrationId;
        set
        {
            registrationId = value;


            BindingContext = vm = new RegistrationMemberValidationViewModel(int.Parse(Uri.UnescapeDataString(value)));

            if (!string.IsNullOrWhiteSpace(RegistrationId))
            {
                LoadAllrandomQuestions();
            }

        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Shell.SetBackButtonBehavior(this, new BackButtonBehavior
        {
            IsEnabled = false,
            IsVisible = false
        });
    }


}