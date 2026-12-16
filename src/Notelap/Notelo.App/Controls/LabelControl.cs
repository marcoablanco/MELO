namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Controls.Styles;

public partial class LabelControl : Label
{
	private Color? previousTextColor;
	private Color? styledTextColor;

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
		if (styledTextColor.IsNotNull())
		{
			if (Equals(TextColor, styledTextColor))
				TextColor = previousTextColor;
			styledTextColor = null;
			previousTextColor = null;
		}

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
			case LabelStyle.Secondary:
				SetStyle(14, FontAttributes.None, TextDecorations.None);
				SetTextColor("SecondaryTextColor");
				break;
			case LabelStyle.BodyDark:
				SetStyle(14, FontAttributes.None, TextDecorations.None);
				SetTextColor("HeaderTextColor");
				break;
			case LabelStyle.HeadingDark:
				SetStyle(18, FontAttributes.Bold, TextDecorations.None);
				SetTextColor("HeaderTextColor");
				break;
			case LabelStyle.CaptionDark:
				SetStyle(10, FontAttributes.Bold, TextDecorations.None);
				SetTextColor("HeaderTextColor");
				break;
		}
	}

	private void SetTextColor(string resourceKey)
	{
		var app = Application.Current.EnsureNotNull();
		previousTextColor = TextColor;
		styledTextColor = (Color)app.Resources[resourceKey];
		TextColor = styledTextColor;
	}

	private void SetStyle(int fontSize, FontAttributes fontAttributes, TextDecorations textDecorations)
	{
		FontSize = fontSize;
		FontAttributes = fontAttributes;
		TextDecorations = textDecorations;
	}
}