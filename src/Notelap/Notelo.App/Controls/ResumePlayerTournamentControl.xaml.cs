namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Features.Dashboard;
using Notelo.Logic.Models;
using System.Globalization;

public partial class ResumePlayerTournamentControl
{
	private readonly Color goodColor;
	private readonly Color badColor;
	private readonly Color primaryTextColor;

	public ResumePlayerTournamentControl()
	{
		var app = Application.Current.EnsureNotNull();
		goodColor = (Color)app.Resources["GoodColor"];
		badColor = (Color)app.Resources["BadColor"];
		primaryTextColor = (Color)app.Resources["PrimaryTextColor"];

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
	public partial bool? IsFide { get; set; }

	[BindableProperty]
	public partial KeyValuePair<int, decimal?>? EloFide { get; set; }

	[BindableProperty]
	public partial KeyValuePair<int, decimal?>? EloNational { get; set; }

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
		IsFide = model.Model.IsFide;
		Command = model.Command;
		CommandParameter = model.Model;
		EloFide = model.Model.EloFide;
		EloNational = model.Model.EloNational;
		EloFidePropertyChanged();
		EloNationalPropertyChanged();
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
		else if (propertyName == IsFideProperty.PropertyName)
			GridFide.IsVisible = IsFide != false;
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
		if (EloFide.HasValue)
		{
			var eloFide = EloFide.Value;
			LblOriginalFide.Text = eloFide.Key.ToString(CultureInfo.CurrentUICulture);

			if (eloFide.Value.IsNull())
			{
				LblVariationFide.Text = "-";
			}
			else
			{
				string symbol;
				if (eloFide.Value > 0)
				{
					LblVariationFide.TextColor = goodColor;
					symbol = "+";
				}
				else if (eloFide.Value == 0)
				{
					LblVariationFide.TextColor = primaryTextColor;
					symbol = string.Empty;
				}
				else
				{
					LblVariationFide.TextColor = badColor;
					symbol = "-";
				}

				LblVariationFide.Text = $"({symbol}{Math.Abs(eloFide.Value.Value).ToString("0.##", CultureInfo.CurrentUICulture)})";
			}
		}
		else
		{
			LblOriginalFide.Text = "-";
			LblVariationFide.Text = "-";
		}
	}

	private void EloNationalPropertyChanged()
	{
		if (EloNational.HasValue)
		{
			var eloNational = EloNational.Value;
			LblOriginalNational.Text = eloNational.Key.ToString(CultureInfo.CurrentUICulture);

			if (eloNational.Value.IsNull())
			{
				LblVariationNational.Text = "-";
			}
			else
			{
				string symbol;
				if (eloNational.Value > 0)
				{
					LblVariationNational.TextColor = goodColor;
					symbol = "+";
				}
				else if (eloNational.Value == 0)
				{
					LblVariationNational.TextColor = primaryTextColor;
					symbol = string.Empty;
				}
				else
				{
					LblVariationNational.TextColor = badColor;
					symbol = "-";
				}

				LblVariationNational.Text = $"({symbol}{Math.Abs(eloNational.Value.Value).ToString("0.##", CultureInfo.CurrentUICulture)})";
			}
		}
		else
		{
			LblOriginalNational.Text = "-";
			LblVariationNational.Text = "-";
		}
	}
}