namespace Melo.Logic.Tests;

using Melo.Logic.Extensions;
using Xunit;

public class StringExtensionsTests
{
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void EnsureNotNullOrEmptyRejectsMissingValues(string? value)
	{
		Assert.ThrowsAny<ArgumentException>(() => value.EnsureNotNullOrEmpty());
	}

	[Fact]
	public void EnsureNotNullOrEmptyReturnsValue()
	{
		Assert.Equal("Profile", "Profile".EnsureNotNullOrEmpty());
	}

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
