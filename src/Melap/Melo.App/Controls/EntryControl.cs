namespace Melo.App.Controls;

public class EntryControl : Entry
{
	public EntryControl()
	{
		var app = Application.Current.EnsureNotNull();
		TextColor = (Color)app.Resources["PrimaryTextColor"];
		PlaceholderColor = (Color)app.Resources["SecondaryTextColor"];
	}
}
