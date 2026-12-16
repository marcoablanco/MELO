namespace Notelo.App.Controls;

using CommunityToolkit.Maui;
using Notelo.App.Controls.Styles;

public partial class ButtonControl : Button
{
	private bool wasSecondary;
	private bool wasAccent;
	private Color? previousAccentBackgroundColor;
	private Color? previousAccentTextColor;
	private Color? accentBackgroundColor;
	private Color? accentTextColor;

	public ButtonControl()
	{
		var app = Application.Current.EnsureNotNull();
		BackgroundColor = (Color)app.Resources["SurfaceBackgroundColor"];
		TextColor = (Color)app.Resources["PrimaryTextColor"];
		StyleType = ButtonStyle.Default;
		FontImage = null;
		Description = null;
	}

	[BindableProperty]
	public partial ButtonStyle StyleType { get; set; }

	[BindableProperty]
	public partial string? FontImage { get; set; }

	[BindableProperty]
	public partial string? Description { get; set; }

	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == StyleTypeProperty.PropertyName)
			StyleTypePropertyChanged();
		else if (propertyName == FontImageProperty.PropertyName)
			FontImagePropertyChanged();
		else if (propertyName == TextColorProperty.PropertyName)
			TextColorPropertyChanged();
		else if (propertyName == DescriptionProperty.PropertyName)
			SemanticProperties.SetDescription(this, Description);
	}

	private void FontImagePropertyChanged()
	{
		ImageSource = new FontImageSource
					  {
						  Glyph = FontImage.OrEmpty(),
						  FontFamily = "MaterialSymbolsOutlined",
						  Color = TextColor,
						  Size = 18
					  };
	}

	private void TextColorPropertyChanged()
	{
		if (FontImage.IsNotNull() && ImageSource is FontImageSource image)
			image.Color = TextColor;
	}

	private void StyleTypePropertyChanged()
	{
		if (wasAccent && StyleType != ButtonStyle.Accent)
		{
			if (Equals(BackgroundColor, accentBackgroundColor))
				BackgroundColor = previousAccentBackgroundColor;
			if (Equals(TextColor, accentTextColor))
				TextColor = previousAccentTextColor;
			wasAccent = false;
		}

		if (wasSecondary && StyleType != ButtonStyle.Secondary)
		{
			var app = Application.Current.EnsureNotNull();
			BackgroundColor = (Color)app.Resources["SurfaceBackgroundColor"];
			TextColor = (Color)app.Resources["PrimaryTextColor"];
			BorderColor = Colors.Transparent;
			BorderWidth = 0;
			wasSecondary = false;
		}

		switch (StyleType)
		{
			case ButtonStyle.Secondary:
				var app = Application.Current.EnsureNotNull();
				SetStyle("OpenSansRegular", 14, ButtonContentLayout.ImagePosition.Left, 10);
				BackgroundColor = Colors.Transparent;
				TextColor = (Color)app.Resources["PrimaryTextColor"];
				BorderColor = (Color)app.Resources["SurfaceBorderColor"];
				BorderWidth = 1;
				wasSecondary = true;
				break;
			case ButtonStyle.Icon:
				SetStyle("OpenSansRegular", 10, ButtonContentLayout.ImagePosition.Left, 4, 48, 48, LayoutOptions.Center, LayoutOptions.Center);
				break;
			case ButtonStyle.IconTop:
				SetStyle("OpenSansRegular", 10, ButtonContentLayout.ImagePosition.Top, 4);
				break;
			case ButtonStyle.Accent:
				var accentApp = Application.Current.EnsureNotNull();
				SetStyle("OpenSansRegular", 14, ButtonContentLayout.ImagePosition.Left, 10);
				previousAccentBackgroundColor = BackgroundColor;
				previousAccentTextColor = TextColor;
				accentBackgroundColor = (Color)accentApp.Resources["AccentBackgroundColor"];
				accentTextColor = (Color)accentApp.Resources["PrimaryTextColor"];
				BackgroundColor = accentBackgroundColor;
				TextColor = accentTextColor;
				wasAccent = true;
				break;
			default:
				SetStyle("OpenSansRegular", 14, ButtonContentLayout.ImagePosition.Left, 10);
				break;
		}
	}

	private void SetStyle(string fontFamily, int fontSize, ButtonContentLayout.ImagePosition imagePosition, double spacing, double width = -1, double height = -1, LayoutOptions? horizontalOptions = null, LayoutOptions? verticalOptions = null)
	{
		FontFamily = fontFamily;
		FontSize = fontSize;
		ContentLayout = new ButtonContentLayout(imagePosition, spacing);
		WidthRequest = width;
		HeightRequest = height;
		HorizontalOptions = horizontalOptions ?? LayoutOptions.Fill;
		VerticalOptions = verticalOptions ?? LayoutOptions.Fill;
	}
}