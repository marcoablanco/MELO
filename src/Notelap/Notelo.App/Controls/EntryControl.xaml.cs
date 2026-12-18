namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Controls.Styles;
using Notelo.App.Controls.Validations;
using ReactiveUI.Primitives.Signals;
using System.Runtime.CompilerServices;

public partial class EntryControl : IValidatableControl<string?>
{
	public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(EntryControl), string.Empty);
	private IDisposable? textChangedSubscription;
	private List<Func<string?, string>>? predefinedRules;
	private bool hasUserChanges;

	public EntryControl()
	{
		InitializeComponent();
		Hint = Strings.Text.DefaultEntryHint;
		Keyboard = Microsoft.Maui.Keyboard.Default;
		IsValid = true;
		Text = string.Empty;
		Placeholder = string.Empty;

		textChangedSubscription = TxtInput.WhenAnyValue(e => e.Text)
									  .Subscribe(UpdateText);
	}

	~EntryControl()
	{
		textChangedSubscription?.Dispose();
		textChangedSubscription = null;
	}


	public new string Text
	{
		get => (string)GetValue(TextProperty);
		set => SetValue(TextProperty, value);
	}

	[BindableProperty]
	public partial EntryStyle StyleType { get; set; }

	[BindableProperty]
	public partial ValidationTypeEnum ValidationType { get; set; }

	[BindableProperty]
	public partial object? ValidationParam { get; set; }


	[BindableProperty]
	public partial string Placeholder { get; set; }

	[BindableProperty]
	public partial Keyboard Keyboard { get; set; }

	[BindableProperty]
	public partial bool IsPassword { get; set; }

	[BindableProperty]
	public partial bool IsValid { get; set; }

	[BindableProperty]
	public partial List<Func<string?, string>>? ValidationRules { get; set; }

	public bool ForceValidate()
	{
		hasUserChanges = true;
		Validate(Text);
		return IsValid;
	}

	protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == StyleTypeProperty.PropertyName)
			StyleTypePropertyChanged();
		else if (propertyName == TextProperty.PropertyName)
			TextPropertyChanged();
		else if (propertyName == PlaceholderProperty.PropertyName)
			TxtInput.Placeholder = Placeholder.OrEmpty();
		else if (propertyName == KeyboardProperty.PropertyName)
			TxtInput.Keyboard = Keyboard;
		else if (propertyName == IsPasswordProperty.PropertyName)
			TxtInput.IsPassword = IsPassword;
		else if (propertyName == SemanticProperties.DescriptionProperty.PropertyName)
			SemanticProperties.SetDescription(TxtInput, SemanticProperties.GetDescription(this));
		else if (propertyName == IsValidProperty.PropertyName)
			HasError = hasUserChanges && !IsValid;
		else if (propertyName == ValidationRulesProperty.PropertyName)
			ValidationRulesPropertyChanged();
		else if (propertyName == ValidationTypeProperty.PropertyName)
			ValidationTypePropertyChanged();
	}

	private void StyleTypePropertyChanged()
	{
		Keyboard = StyleType switch
				   {
					   EntryStyle.Default => Microsoft.Maui.Keyboard.Default,
					   EntryStyle.Numeric => Microsoft.Maui.Keyboard.Numeric,
					   _ => throw new ArgumentOutOfRangeException(nameof(StyleType), StyleType, null)
				   };
		ValidationTypePropertyChanged();
	}

	private void ValidationTypePropertyChanged()
	{
		predefinedRules = new List<Func<string?, string>>();
		if (ValidationType.HasFlag(ValidationTypeEnum.Required))
			predefinedRules.Add(ValidateRequired);
		if (StyleType == EntryStyle.Numeric)
			predefinedRules.Add(ValidateNumeric);
		if (ValidationType.HasFlag(ValidationTypeEnum.NonNegativeInteger))
			predefinedRules.Add(ValidateNonNegativeInteger);

		ValidationRulesPropertyChanged();
	}

	private void ValidationRulesPropertyChanged()
	{
		if (ValidationRules.IsNull() && (predefinedRules.IsNull() || predefinedRules.Count == 0))
		{
			ErrorText = string.Empty;
			IsValid = true;
			return;
		}

		Validate(Text);
	}

	private void TextPropertyChanged()
	{
		TxtInput.Text = Text.OrEmpty();
		Validate(Text);
	}

	private void UpdateText(string? text)
	{
		if (TxtInput.IsFocused)
			hasUserChanges = true;

		var newText = text.OrEmpty();
		Text = newText;

		if (hasUserChanges)
			Validate(Text);
	}

	private void Validate(string? text)
	{
		if ((predefinedRules.IsNull() || predefinedRules.Count == 0) && ValidationRules.IsNull())
			return;

		var error = ((IValidatableControl<string?>)this).ValidateRules(text, predefinedRules);
		IsValid = !error.IsNotNullOrEmpty();
		ErrorText = hasUserChanges ? error : string.Empty;
		HasError = hasUserChanges && !IsValid;
	}

	private string ValidateRequired(string? text)
	{
		if (text.IsNullOrWhiteSpace())
			return Strings.Text.RequiredFieldErrorMessage;

		return string.Empty;
	}

	private string ValidateNonNegativeInteger(string? text)
	{
		if (!text.IsNonNegativeInteger())
			return Strings.Text.NonNegativeIntegerRequired;
		return string.Empty;
	}

	private string ValidateNumeric(string? text)
	{
		if (!text.IsNumeric())
			return Strings.Text.NumericRequired;
		return string.Empty;
	}
}