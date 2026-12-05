namespace Melo.Logic.Extensions;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

public static class StringExtensions
{
	public static string EnsureNotNullOrEmpty([NotNull] this string? value,
											  [CallerArgumentExpression(nameof(value))] string? paramName = null)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
		return value;
	}

	public static string OrEmpty(this string? value)
	{
		return value ?? string.Empty;
	}
}
