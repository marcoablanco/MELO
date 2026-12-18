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
		var round = BindingContext as RoundUIModel;
		LblTitle.Text = round?.Title;
		LblTitle.IsVisible = !string.IsNullOrEmpty(round?.Title);
		LblDescription.Text = round?.Description ?? string.Empty;
		LblRatingEstimate.Text = round?.RatingEstimate;
		LblRatingEstimate.IsVisible = !string.IsNullOrEmpty(round?.RatingEstimate);
		TapMain.Command = round?.Command;
		TapMain.CommandParameter = round?.Id;
	}
}
