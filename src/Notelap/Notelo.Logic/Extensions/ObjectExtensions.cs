namespace Notelo.Logic.Extensions;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

public static class ObjectExtensions
{
	public static T EnsureThat<T>(this T value, Func<T, bool> condition, string? message = null)
	{
		if (!condition(value))
			throw new InvalidOperationException(message);
		return value;
	}

	[return: NotNull]
	public static T EnsureNotNull<T>([NotNull] this T? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	{
		ArgumentNullException.ThrowIfNull(value, paramName);
		return value;
	}

	public static bool IsNull<T>([NotNullWhen(false)] this T? value)
	{
		return value is null;
	}

	public static bool IsNotNull<T>([NotNullWhen(true)] this T? value)
	{
		return value is not null;
	}
}