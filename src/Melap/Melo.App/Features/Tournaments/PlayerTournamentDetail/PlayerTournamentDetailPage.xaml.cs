namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

using Melo.App.Controls;
using Melo.App.Features.Tournaments.PlayerTournamentDetail.Strings;
using Melo.Logic.Models;
using System.Globalization;

public partial class PlayerTournamentDetailPage
{
	public PlayerTournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		BtnRefresh.Command = ViewModel.RefreshCommand;
		BtnCalculateTournament.Command = ViewModel.CalculateTournamentCommand;
		disposables.Add(this.Bind(ViewModel, vm => vm.GameMinutes, v => v.TxtGameMinutes.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.IncrementSeconds, v => v.TxtIncrementSeconds.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NeedsTimeControl, v => v.TxtGameMinutes.IsEnabled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NeedsTimeControl, v => v.TxtIncrementSeconds.IsEnabled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.TournamentName, v => v.LblTournament.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PlayerName, v => v.LblPlayer.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CanRefresh, v => v.BtnRefresh.IsVisible));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.PlayerTournament).Subscribe(ShowPlayerTournament));
	}

	private void ShowPlayerTournament(PlayerTournamentModel? playerTournament)
	{
		LblPlaceholder.IsVisible = playerTournament is null;
		LblGames.IsVisible = playerTournament is not null;
		LblNoGames.IsVisible = playerTournament is not null && playerTournament.Games.Count == 0;
		BtnCalculateTournament.IsEnabled = playerTournament is not null && playerTournament.Games.Count > 0;
		StackDetails.Children.Clear();
		StackGames.Children.Clear();

		if (playerTournament is null)
			return;

		foreach (var game in playerTournament.Games)
			StackGames.Children.Add(CreateGameCard(game));
	}

	private Border CreateGameCard(TournamentGameModel game)
	{
		var opponent = string.IsNullOrWhiteSpace(game.Opponent) ? Text.Unavailable : game.Opponent;
		var fideRating = game.OpponentFideRating?.ToString() ?? Text.Unavailable;
		var nationalRating = game.OpponentNationalRating?.ToString() ?? Text.Unavailable;
		var variation = game.NationalRatingChange?.ToString("+0.##;-0.##;0", CultureInfo.CurrentUICulture) ?? Text.Unavailable;
		var result = game.Result?.Points switch
		{
			1 => "1",
			0.5 => "½",
			0 => "0",
			null => Text.Unavailable,
			_ => throw new InvalidOperationException("Unrecognized game result.")
		};
		var app = Application.Current.EnsureNotNull();

		return new Border
		{
			Padding = 12,
			BackgroundColor = (Color)app.Resources["SurfaceBackgroundColor"],
			Stroke = (Brush)app.Resources["SurfaceBorderBrush"],
			Content = new VerticalStackLayout
			{
				Spacing = 4,
				Children =
				{
					new LabelControl { Text = string.Format(Text.RoundFormat, game.Round), FontAttributes = FontAttributes.Bold },
					new LabelControl { Text = string.Format(Text.OpponentFormat, opponent) },
					new LabelControl { Text = string.Format(Text.FideRatingFormat, fideRating) },
					new LabelControl { Text = string.Format(Text.NationalRatingFormat, nationalRating) },
					new LabelControl { Text = string.Format(Text.ResultFormat, result) },
					new LabelControl { Text = string.Format(Text.VariationFormat, variation) },
					new ButtonControl { Text = Text.CalculateGame, Command = ViewModel.CalculateGameCommand, CommandParameter = game }
				}
			}
		};

	}
}
