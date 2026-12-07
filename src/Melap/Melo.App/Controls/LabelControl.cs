namespace Melo.App.Controls;

using CommunityToolkit.Maui;
using Melo.App.Controls.Styles;

public partial class LabelControl : Label
{
	public LabelControl()
	{
		var app = Application.Current.EnsureNotNull();
		TextColor = (Color)app.Resources["PrimaryTextColor"];
		StyleType = LabelStyle.Body;
	}

	[BindableProperty]
	public partial LabelStyle StyleType { get; set; }

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == StyleTypeProperty.PropertyName)
			StyleTypePropertyChanged();
	}

	private void StyleTypePropertyChanged()
	{
		switch (StyleType)
		{
			case LabelStyle.Title:
				SetStyle(24, FontAttributes.Bold, TextDecorations.None);
				break;
			case LabelStyle.Subtitle:
				SetStyle(18, FontAttributes.None, TextDecorations.Underline);
				break;
			default:
			case LabelStyle.Body:
				SetStyle(14, FontAttributes.None, TextDecorations.None);
				break;
			case LabelStyle.Bold:
				SetStyle(14, FontAttributes.Bold, TextDecorations.None);
				break;
			case LabelStyle.Small:
				SetStyle(10, FontAttributes.None, TextDecorations.None);
				break;
			case LabelStyle.SmallBold:
				SetStyle(10, FontAttributes.Bold, TextDecorations.None);
				break;
		}
	}

	private void SetStyle(int fontSize, FontAttributes fontAttributes, TextDecorations textDecorations)
	{
		FontSize = fontSize;
		FontAttributes = fontAttributes;
		TextDecorations = textDecorations;
	}
}