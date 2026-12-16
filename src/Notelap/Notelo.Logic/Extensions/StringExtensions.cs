namespace Notelo.Logic.Extensions;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

public static class StringExtensions
{
	public static string EnsureNotNullOrEmpty([NotNull] this string? value,
											  [CallerArgumentExpression(nameof(value))] string? paramName = null)
	{
		value.EnsureNotNull(paramName);
		if (value.IsNullOrWhiteSpace())
			throw new ArgumentException("The value cannot be empty or whitespace.", paramName);
		return value;
	}

	public static bool IsNotNullOrEmpty([NotNullWhen(true)] this string? value)
	{
		return !string.IsNullOrEmpty(value);
	}

	public static bool IsNullOrWhiteSpace([NotNullWhen(false)] this string? value)
	{
		return string.IsNullOrWhiteSpace(value);
	}

	public static bool IsNumeric(this string? value)
	{
		return value.IsNullOrWhiteSpace() ||
			   decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
									   NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
				   CultureInfo.CurrentUICulture, out _);
	}

	public static bool IsNonNegativeInteger(this string? value)
	{
		return value.IsNullOrWhiteSpace() || value.ParseNonNegativeInteger().HasValue;
	}

	public static int? ParseNonNegativeInteger(this string? value)
	{
		if (int.TryParse(value, NumberStyles.None, CultureInfo.CurrentUICulture, out var number))
			return number;
		return null;
	}

	public static string OrEmpty(this string? value)
	{
		return value ?? string.Empty;
	}
}
