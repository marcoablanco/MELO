namespace Notelo.App.Features.Tournaments.ParticipationDetail;

public partial class ParticipationDetailPage
{
	public ParticipationDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnEdit.Command = ViewModel.EditCommand;
	}
}
