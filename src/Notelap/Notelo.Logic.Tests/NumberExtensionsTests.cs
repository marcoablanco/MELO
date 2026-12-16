namespace Notelo.Logic.Tests;

using Notelo.Logic.Extensions;
using Xunit;

public class NumberExtensionsTests
{
	[Fact]
	public void EnsureThatIsPositiveReturnsValue()
	{
		Assert.Equal(42, 42.EnsureThatIsPositive());
		Assert.Equal(0.5m, 0.5m.EnsureThatIsPositive());
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	public void EnsureThatIsPositiveRejectsNonPositiveValue(int value)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(() => value.EnsureThatIsPositive());
		Assert.Equal(nameof(value), exception.ParamName);
	}
}
