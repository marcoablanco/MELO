namespace Melo.Logic.Extensions;

public static class StringExtensions
{
	public static string OrEmpty(this string? value)
	{
		return value ?? string.Empty;
	}
}
