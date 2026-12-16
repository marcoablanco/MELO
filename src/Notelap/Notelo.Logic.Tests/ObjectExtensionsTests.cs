namespace Notelo.Logic.Tests;

using Notelo.Logic.Extensions;
using Xunit;

public class ObjectExtensionsTests
{
	[Fact]
	public void EnsureThatReturnsObjectWhenConditionIsMet()
	{
		var value = "profile";
		Assert.Same(value, value.EnsureThat(text => text.Length == 7, "Invalid state."));
	}

	[Fact]
	public void EnsureThatThrowsWhenConditionIsNotMet()
	{
		var exception = Assert.Throws<InvalidOperationException>(() => "profile".EnsureThat(text => text.Length == 0, "Invalid state."));
		Assert.Equal("Invalid state.", exception.Message);
	}

	[Fact]
	public void EnsureNotNullAcceptsNonNullValues()
	{
		string? value = "profile";

		value.EnsureNotNull();

		Assert.Equal(7, value.Length);
	}

	[Fact]
	public void EnsureNotNullThrowsWithArgumentNameForNullValues()
	{
		object? profile = null;

		var exception = Assert.Throws<ArgumentNullException>(() => profile.EnsureNotNull());

		Assert.Equal(nameof(profile), exception.ParamName);
	}

	[Fact]
	public void EnsureNotNullThrowsForNullNullableValues()
	{
		int? value = null;

		var exception = Assert.Throws<ArgumentNullException>(() => value.EnsureNotNull());

		Assert.Equal(nameof(value), exception.ParamName);
	}
}
