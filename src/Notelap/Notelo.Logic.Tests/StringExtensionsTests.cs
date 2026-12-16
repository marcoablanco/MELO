namespace Notelo.Logic.Tests;

using Notelo.Logic.Extensions;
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
	[InlineData(null, false)]
	[InlineData("", false)]
	[InlineData("  ", true)]
	[InlineData("Profile", true)]
	public void IsNotNullOrEmptyChecksTheValue(string? value, bool expected)
	{
		Assert.Equal(expected, value.IsNotNullOrEmpty());
	}

	[Theory]
	[InlineData(null, true)]
	[InlineData("", true)]
	[InlineData("  ", true)]
	[InlineData("\t\r\n", true)]
	[InlineData(" Profile ", false)]
	public void IsNullOrWhiteSpaceChecksTheValue(string? value, bool expected)
	{
		Assert.Equal(expected, value.IsNullOrWhiteSpace());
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
