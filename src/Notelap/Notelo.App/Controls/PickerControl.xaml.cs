namespace Notelo.App.Controls;

using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using CommunityToolkit.Maui;
using Notelo.App.Controls.Validations;
using ReactiveUI.Primitives.Signals;

public partial class PickerControl : IValidatableControl<int>
{
	private IDisposable? selectionSubscription;
	private IDisposable? focusSubscription;
	private IDisposable? itemsSubscription;
	private List<Func<int, string>>? predefinedRules;
	private bool hasUserChanges;

	public PickerControl()
	{
		InitializeComponent();

		selectionSubscription = Signal.FromEventPattern<EventHandler, EventArgs>(handler => PickerItems.OkButtonClicked += handler, handler => PickerItems.OkButtonClicked -= handler)
									  .Subscribe(_ => UpdateSelection());
		focusSubscription = Signal.FromEventPattern<EventHandler<FocusEventArgs>, FocusEventArgs>(handler => TxtSelection.Focused += handler, handler => TxtSelection.Focused -= handler)
								  .Subscribe(_ => OpenPicker());
		SelectedIndex = -1;
		IsValid = true;
	}

	~PickerControl()
	{
		selectionSubscription?.Dispose();
		focusSubscription?.Dispose();
		itemsSubscription?.Dispose();
	}

	[BindableProperty]
	public partial ValidationTypeEnum ValidationType { get; set; }

	[BindableProperty]
	public partial IList? ItemsSource { get; set; }

	[BindableProperty]
	public partial int SelectedIndex { get; set; }

	[BindableProperty]
	public partial bool IsValid { get; set; }

	[BindableProperty]
	public partial object? ValidationParam { get; set; }

	[BindableProperty]
	public partial List<Func<int, string>>? ValidationRules { get; set; }

	public bool ForceValidate()
	{
		hasUserChanges = true;
		Validate();
		return IsValid;
	}

	protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == ItemsSourceProperty.PropertyName)
			ItemsSourceChanged();
		else if (propertyName == SelectedIndexProperty.PropertyName)
			SelectionChanged();
		else if (propertyName == ValidationTypeProperty.PropertyName)
			ValidationTypeChanged();
		else if (propertyName == ValidationRulesProperty.PropertyName)
			ValidationRulesChanged();
		else if (propertyName == ValidationParamProperty.PropertyName)
			Validate();
		else if (propertyName == IsValidProperty.PropertyName)
			HasError = hasUserChanges && !IsValid;
	}

	private void ItemsSourceChanged()
	{
		itemsSubscription?.Dispose();
		itemsSubscription = null;
		if (ItemsSource is INotifyCollectionChanged observable)
		{
			itemsSubscription = Signal.FromEventPattern<NotifyCollectionChangedEventHandler, NotifyCollectionChangedEventArgs>(
				handler => observable.CollectionChanged += handler,
				handler => observable.CollectionChanged -= handler).Subscribe(_ => RefreshItems());
		}

		ColumnItems.ItemsSource = ItemsSource ?? Array.Empty<string>();
		RefreshItems();
	}

	private void RefreshItems()
	{
		if (SelectedIndex >= (ItemsSource?.Count ?? 0))
			SelectedIndex = -1;
		SelectionChanged();
	}

	private void SelectionChanged()
	{
		if (SelectedIndex < -1 || (ItemsSource is not null && SelectedIndex >= ItemsSource.Count))
			throw new ArgumentOutOfRangeException(nameof(SelectedIndex));

		TxtSelection.Text = SelectedIndex >= 0 && ItemsSource is not null
			? ItemsSource[SelectedIndex]?.ToString() ?? string.Empty
			: string.Empty;
		Validate();
	}

	private void OpenPicker()
	{
		TxtSelection.Unfocus();
		if (ItemsSource is null || ItemsSource.Count == 0)
			return;

		ColumnItems.SelectedIndex = SelectedIndex >= 0 ? SelectedIndex : 0;
		PickerItems.IsOpen = true;
	}

	private void UpdateSelection()
	{
		var index = ColumnItems.SelectedIndex;
		if (index < 0 || ItemsSource is null || index >= ItemsSource.Count)
			throw new InvalidOperationException("The picker returned an invalid selection.");

		if (SelectedIndex != index)
		{
			hasUserChanges = true;
			SelectedIndex = index;
		}
	}

	private void ValidationTypeChanged()
	{
		predefinedRules = new List<Func<int, string>>();
		if (ValidationType.HasFlag(ValidationTypeEnum.Required))
			predefinedRules.Add(ValidateRequired);
		ValidationRulesChanged();
	}

	private void ValidationRulesChanged()
	{
		Validate();
	}

	private void Validate()
	{
		var error = ((IValidatableControl<int>)this).ValidateRules(SelectedIndex, predefinedRules);
		IsValid = !error.IsNotNullOrEmpty();
		ErrorText = hasUserChanges ? error : string.Empty;
		HasError = hasUserChanges && !IsValid;
	}

	private string ValidateRequired(int index)
	{
		return index < 0 || ItemsSource is null || index >= ItemsSource.Count
			? Strings.Text.RequiredFieldErrorMessage
			: string.Empty;
	}
}
