namespace Melo.Logic.Tests;

using Melo.Logic.Extensions;
using Xunit;

public sealed class StringExtensionsTests
{
	[Theory]
	[InlineData(null, "")]
	[InlineData("", "")]
	[InlineData("  ", "  ")]
	[InlineData("Profile", "Profile")]
	public void OrEmptyReturnsTheValueOrAnEmptyString(string? value, string expected)
	{
		Assert.Equal(expected, value.OrEmpty());
	}
}
