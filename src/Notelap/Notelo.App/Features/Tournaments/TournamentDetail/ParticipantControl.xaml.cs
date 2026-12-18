namespace Notelo.App.Features.Tournaments.TournamentDetail;

public partial class ParticipantControl
{
	public ParticipantControl()
	{
		InitializeComponent();
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		if (BindingContext is ParticipantUIModel participant)
		{
			LblName.Text = participant.Name;
			LblDescription.Text = participant.Description;
			TapMain.Command = participant.Command;
			TapMain.CommandParameter = participant.Id;
		}
		else
		{
			LblName.Text = string.Empty;
			LblDescription.Text = string.Empty;
			TapMain.Command = null;
			TapMain.CommandParameter = null;
		}
	}
}
