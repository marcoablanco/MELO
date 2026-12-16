namespace Notelo.Logic.Extensions;

using System.Numerics;
using System.Runtime.CompilerServices;

public static class NumberExtensions
{
	public static T EnsureThatIsPositive<T>(this T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
		where T : INumber<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);
		return value;
	}
}
