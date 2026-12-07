namespace Melo.App.Controls;

using CommunityToolkit.Maui;
using Melo.App.Features.Dashboard;
using Melo.Logic.Models;
using System.Globalization;

public partial class ResumePlayerTournamentControl
{
	public ResumePlayerTournamentControl()
	{
		InitializeComponent();
		TournamentName = string.Empty;
		PlayerName = string.Empty;
	}

	[BindableProperty]
	public partial DateTimeOffset UpdateDate { get; set; }

	[BindableProperty]
	public partial string TournamentName { get; set; }

	[BindableProperty]
	public partial string PlayerName { get; set; }

	[BindableProperty]
	public partial DateOnly? StartTournamentDate { get; set; }

	[BindableProperty]
	public partial KeyValuePair<int, int?> EloFide { get; set; }

	[BindableProperty]
	public partial KeyValuePair<int, int?> EloNational { get; set; }

	[BindableProperty]
	public partial ReactiveCommand<ResumePlayerTournamentModel, RxVoid>? Command { get; set; }

	[BindableProperty]
	public partial ResumePlayerTournamentModel? CommandParameter { get; set; }

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		if (BindingContext is not ResumePlayerTournamentUIModel model)
			return;

		UpdateDate = model.Model.UpdatedAt;
		TournamentName = model.Model.TournamentName;
		PlayerName = model.Model.PlayerName;
		StartTournamentDate = model.Model.StartTournamentDate;
		Command = model.Command;
		CommandParameter = model.Model;
		EloFide = model.Model.EloFide;
		EloNational = model.Model.EloNational;
	}

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == UpdateDateProperty.PropertyName)
			SpanUpdateDate.Text = UpdateDate.ToString("d", CultureInfo.CurrentUICulture);
		else if (propertyName == TournamentNameProperty.PropertyName)
			LblTournamentName.Text = TournamentName;
		else if (propertyName == PlayerNameProperty.PropertyName)
			LblPlayedBy.Text = PlayerName;
		else if (propertyName == StartTournamentDateProperty.PropertyName)
			SpanStartDate.Text = StartTournamentDate.HasValue ? StartTournamentDate.Value.ToString("d", CultureInfo.CurrentUICulture) : "-";
		else if (propertyName == EloFideProperty.PropertyName)
			EloFidePropertyChanged();
		else if (propertyName == EloNationalProperty.PropertyName)
			EloNationalPropertyChanged();
		else if (propertyName == CommandProperty.PropertyName)
			TapMain.Command = Command;
		else if (propertyName == CommandParameterProperty.PropertyName)
			TapMain.CommandParameter = CommandParameter;
	}

	private void EloFidePropertyChanged()
	{
		LblOriginalFide.Text = EloFide.IsNull() ? "-" : EloFide.Key.ToString(CultureInfo.CurrentUICulture);

		if (EloFide.Value.IsNull())
		{
			LblVariationFide.Text = "-";
		}
		else
		{
			char symbol = EloFide.Value.Value >= 0 ? '+' : '-';
			LblVariationFide.Text = $"{symbol}{EloFide.Value.Value.ToString(CultureInfo.CurrentUICulture)}";
		}
	}

	private void EloNationalPropertyChanged()
	{
		LblOriginalNational.Text = EloNational.IsNull() ? "-" : EloNational.Key.ToString(CultureInfo.CurrentUICulture);

		if (EloNational.Value.IsNull())
		{
			LblVariationNational.Text = "-";
		}
		else
		{
			char symbol = EloNational.Value.Value >= 0 ? '+' : '-';
			LblVariationNational.Text = $"{symbol}{EloNational.Value.Value.ToString(CultureInfo.CurrentUICulture)}";
		}
	}
}