namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Controls.Validations;
using ReactiveUI.Primitives.Signals;
using System.Runtime.CompilerServices;

public partial class DatePickerControl : IValidatableControl<DateTime?>
{
	private IDisposable? dateSelectedSubscription;
	private IDisposable? dateFocusedSubscription;
	private List<Func<DateTime?, string>>? predefinedRules;
	private bool hasUserChanges;

	public DatePickerControl()
	{
		InitializeComponent();

		dateSelectedSubscription = Signal.FromEventPattern<EventHandler, EventArgs>(handler => PickerDate.OkButtonClicked += handler, handler => PickerDate.OkButtonClicked -= handler)
										 .Subscribe(_ => UpdateDate(PickerDate.SelectedDate));
		dateFocusedSubscription = Signal.FromEventPattern<EventHandler<FocusEventArgs>, FocusEventArgs>(handler => TxtDate.Focused += handler, handler => TxtDate.Focused -= handler)
										.Subscribe(_ => OpenPicker());
		BtnClear.Command = ReactiveCommand.Create(ClearDate);

		MinimumDate = PickerDate.MinimumDate;
		MaximumDate = PickerDate.MaximumDate;
		InputDate = PickerDate.SelectedDate;
		IsValid = true;
	}

	~DatePickerControl()
	{
		dateSelectedSubscription?.Dispose();
		dateSelectedSubscription = null;
		dateFocusedSubscription?.Dispose();
		dateFocusedSubscription = null;
	}

	[BindableProperty]
	public partial ValidationTypeEnum ValidationType { get; set; }

	[BindableProperty]
	public partial DateTime? InputDate { get; set; }

	[BindableProperty]
	public partial bool IsClearable { get; set; }

	[BindableProperty]
	public partial DateTime? MinimumDate { get; set; }

	[BindableProperty]
	public partial DateTime? MaximumDate { get; set; }

	[BindableProperty]
	public partial bool IsValid { get; set; }

	[BindableProperty]
	public partial object? ValidationParam { get; set; }

	[BindableProperty]
	public partial List<Func<DateTime?, string>>? ValidationRules { get; set; }

	public bool ForceValidate()
	{
		hasUserChanges = true;
		Validate(InputDate);
		return IsValid;
	}

	protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == InputDateProperty.PropertyName)
			InputDatePropertyChanged();
		else if (propertyName == IsClearableProperty.PropertyName)
			UpdateClearButton();
		else if (propertyName == MinimumDateProperty.PropertyName)
			PickerDate.MinimumDate = MinimumDate ?? DateTime.MinValue;
		else if (propertyName == MaximumDateProperty.PropertyName)
			PickerDate.MaximumDate = MaximumDate ?? DateTime.MaxValue;
		else if (propertyName == IsValidProperty.PropertyName)
			HasError = hasUserChanges && !IsValid;
		else if (propertyName == ValidationRulesProperty.PropertyName)
			ValidationRulesPropertyChanged();
		else if (propertyName == ValidationTypeProperty.PropertyName)
			ValidationTypePropertyChanged();
		else if (propertyName == ValidationParamProperty.PropertyName)
			Validate(InputDate);
	}

	private void InputDatePropertyChanged()
	{
		PickerDate.SelectedDate = InputDate;
		TxtDate.Text = InputDate?.ToString("d", System.Globalization.CultureInfo.CurrentUICulture) ?? string.Empty;
		UpdateClearButton();
		Validate(InputDate);
	}

	private void UpdateClearButton()
	{
		BtnClear.IsVisible = IsClearable && InputDate.HasValue;
	}

	private void OpenPicker()
	{
		TxtDate.Unfocus();
		var date = InputDate ?? DateTime.Today;
		if (date < PickerDate.MinimumDate)
			date = PickerDate.MinimumDate;
		if (date > PickerDate.MaximumDate)
			date = PickerDate.MaximumDate;
		PickerDate.SelectedDate = date;
		PickerDate.IsOpen = true;
	}

	private void ClearDate()
	{
		hasUserChanges = true;
		PickerDate.SelectedDate = null;
		InputDate = null;
	}

	private void ValidationRulesPropertyChanged()
	{
		if (ValidationRules.IsNull() && (predefinedRules.IsNull() || predefinedRules.Count == 0))
		{
			ErrorText = string.Empty;
			IsValid = true;
			return;
		}

		Validate(InputDate);
	}

	private void ValidationTypePropertyChanged()
	{
		predefinedRules = new List<Func<DateTime?, string>>();
		if (ValidationType.HasFlag(ValidationTypeEnum.Required))
			predefinedRules.Add(ValidateRequired);
		if (ValidationType.HasFlag(ValidationTypeEnum.MinDate))
			predefinedRules.Add(ValidateMinDate);

		ValidationRulesPropertyChanged();
	}

	private void UpdateDate(DateTime? date)
	{
		bool hadUserChanges = hasUserChanges;
		if (InputDate != date)
			hasUserChanges = true;

		if (InputDate != date)
			InputDate = date;
		else if (!hadUserChanges && hasUserChanges)
			Validate(InputDate);
	}

	private void Validate(DateTime? date)
	{
		if ((predefinedRules.IsNull() || predefinedRules.Count == 0) && ValidationRules.IsNull())
			return;

		var error = ((IValidatableControl<DateTime?>)this).ValidateRules(date, predefinedRules);
		IsValid = !error.IsNotNullOrEmpty();
		ErrorText = hasUserChanges ? error : string.Empty;
		HasError = hasUserChanges && !IsValid;
	}

	private string ValidateRequired(DateTime? date)
	{
		if (!date.HasValue)
			return Strings.Text.RequiredFieldErrorMessage;

		return string.Empty;
	}

	private string ValidateMinDate(DateTime? date)
	{
		if (ValidationParam is not null && ValidationParam is not DateTime)
			throw new ArgumentException("MinDate validation requires a DateTime parameter.", nameof(ValidationParam));

		if (date.HasValue && ValidationParam is DateTime minimum && date.Value.Date < minimum.Date)
			return Strings.Text.MinDateErrorMessage;

		return string.Empty;
	}
}
