namespace Melo.App.Controls;

using CommunityToolkit.Maui;
using Melo.App.Controls.Styles;

public partial class ButtonControl : Button
{
	public ButtonControl()
	{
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
		else if (propertyName == DescriptionProperty.PropertyName)
			SemanticProperties.SetDescription(this, Description);
	}

	private void FontImagePropertyChanged()
	{
		ImageSource = new FontImageSource
					  {
						  Glyph = FontImage.OrEmpty(),
						  FontFamily = "MaterialSymbolsOutlined",
						  Size = 24
					  };
	}

	private void StyleTypePropertyChanged()
	{
		switch (StyleType)
		{
			case ButtonStyle.Icon:
				SetStyle("OpenSansRegular", 10, ButtonContentLayout.ImagePosition.Left, 10);
				break;
			case ButtonStyle.IconTop:
				SetStyle("OpenSansRegular", 10, ButtonContentLayout.ImagePosition.Top, 4);
				break;
			default:
				SetStyle("OpenSansRegular", 14, ButtonContentLayout.ImagePosition.Left, 10);
				break;
		}
	}

	private void SetStyle(string fontFamily, int fontSize, ButtonContentLayout.ImagePosition imagePosition, double spacing)
	{
		FontFamily = fontFamily;
		FontSize = fontSize;
		ContentLayout = new ButtonContentLayout(imagePosition, spacing);
	}
}