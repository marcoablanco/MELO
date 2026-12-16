namespace Notelo.App.Tests;

using Notelo.Logic.Extensions;
using Xunit;

public class NumericStringExtensionsTests
{
	[Theory]
	[InlineData("0", 0)]
	[InlineData("05", 5)]
	[InlineData("2147483647", int.MaxValue)]
	public void ParsesValidValues(string text, int expected)
	{
		Assert.Equal(expected, text.ParseNonNegativeInteger());
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("-1")]
	[InlineData("2147483648")]
	[InlineData("1.5")]
	[InlineData("abc")]
	public void RejectsInvalidValues(string? text)
	{
		Assert.Null(text.ParseNonNegativeInteger());
	}

	[Theory]
	[InlineData(null, true)]
	[InlineData("", true)]
	[InlineData("  ", true)]
	[InlineData("0", true)]
	[InlineData("2147483647", true)]
	[InlineData("-1", false)]
	[InlineData("2147483648", false)]
	[InlineData("1.5", false)]
	public void ValidatesOptionalValues(string? text, bool expected)
	{
		Assert.Equal(expected, text.IsNonNegativeInteger());
	}
}
