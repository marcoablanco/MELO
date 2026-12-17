namespace Notelo.App.Features.Federations.Strings;

using System.Resources;

internal static class Text
{
	private static readonly ResourceManager resourceManager =
		new("Notelo.App.Features.Federations.Strings.Text", typeof(Text).Assembly);

	public static string SearchTitle => resourceManager.GetString("SearchTitle", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string EditTitle => resourceManager.GetString("EditTitle", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string NameHint => resourceManager.GetString("NameHint", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string SelectFederation => resourceManager.GetString("SelectFederation", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string CreateFederation => resourceManager.GetString("CreateFederation", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string EditFederation => resourceManager.GetString("EditFederation", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string DeleteFederation => resourceManager.GetString("DeleteFederation", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string SaveFederation => resourceManager.GetString("SaveFederation", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string DeleteConfirm => resourceManager.GetString("DeleteConfirm", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string DeleteInUse => resourceManager.GetString("DeleteInUse", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string DuplicateError => resourceManager.GetString("DuplicateError", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string LoadError => resourceManager.GetString("LoadError", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string SaveError => resourceManager.GetString("SaveError", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string DeleteError => resourceManager.GetString("DeleteError", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string NameRequired => resourceManager.GetString("NameRequired", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string Dismiss => resourceManager.GetString("Dismiss", System.Globalization.CultureInfo.CurrentUICulture)!;
	public static string Cancel => resourceManager.GetString("Cancel", System.Globalization.CultureInfo.CurrentUICulture)!;
}
