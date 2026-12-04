namespace Melo.Logic.Tests;

using Melo.Logic.Extensions;
using Xunit;

public sealed class ObjectExtensionsTests
{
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
