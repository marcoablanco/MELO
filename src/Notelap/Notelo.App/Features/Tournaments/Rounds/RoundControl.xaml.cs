namespace Notelo.App.Features.Tournaments.Rounds;

public partial class RoundControl
{
	public RoundControl()
	{
		InitializeComponent();
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		if (BindingContext is RoundUIModel round)
		{
			LblDescription.Text = round.Description;
			TapMain.Command = round.Command;
			TapMain.CommandParameter = round.Id;
		}
		else
		{
			LblDescription.Text = string.Empty;
			TapMain.Command = null;
			TapMain.CommandParameter = null;
		}
	}
}
