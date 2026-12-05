namespace Melo.App.Features.Tournaments.TournamentDetail;

using Melo.App.Controls;
using Melo.Logic.Models;

public partial class TournamentDetailPage
{
	public TournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnPlayer.Command = ViewModel.OpenPlayerCommand;
		BtnAssociate.Command = ViewModel.AssociateCommand;
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Tournament).Subscribe(ShowTournament));
	}

	private void ShowTournament(TournamentDetailsModel? tournament)
	{
		StackDemo.IsVisible = tournament is null;
		LblTournament.Text = tournament?.Name ?? string.Empty;
		StackDetails.Children.Clear();

		if (tournament is null)
			return;

		foreach (var detail in tournament.Details)
			StackDetails.Children.Add(new LabelControl { Text = detail });
	}
}
