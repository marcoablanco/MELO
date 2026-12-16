namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Models;
using System.Globalization;

public partial class ResumeTournamentControl
{
	public ResumeTournamentControl()
	{
		InitializeComponent();
		TournamentName = string.Empty;
	}

	[BindableProperty]
	public partial string TournamentName { get; set; }

	[BindableProperty]
	public partial DateOnly StartDate { get; set; }

	[BindableProperty]
	public partial ReactiveCommand<uint, RxVoid>? Command { get; set; }

	[BindableProperty]
	public partial uint CommandParameter { get; set; }

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		if (BindingContext is not ResumeTournamentUIModel model)
			return;

		TournamentName = model.Model.Name;
		StartDate = model.Model.StartDate;
		Command = model.Command;
		CommandParameter = model.Model.Id;
	}

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == TournamentNameProperty.PropertyName)
			TournamentNamePropertyChanged();
		else if (propertyName == StartDateProperty.PropertyName)
			LblStartDate.Text = StartDate.ToString("d", CultureInfo.CurrentUICulture);
		else if (propertyName == CommandProperty.PropertyName)
			TapMain.Command = Command;
		else if (propertyName == CommandParameterProperty.PropertyName)
			TapMain.CommandParameter = CommandParameter;
	}

	private void TournamentNamePropertyChanged()
	{
		LblTournamentName.Text = TournamentName;
		SemanticProperties.SetDescription(this, string.Format(CultureInfo.CurrentUICulture, Strings.Text.OpenNamedTournament, TournamentName));
	}
}
