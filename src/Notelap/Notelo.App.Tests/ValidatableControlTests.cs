namespace Notelo.App.Tests;

using Notelo.App.Controls.Validations;
using Notelo.Logic.Extensions;
using Xunit;

public class ValidatableControlTests
{
	[Theory]
	[InlineData(null, true)]
	[InlineData("", true)]
	[InlineData("123", true)]
	[InlineData("-4", true)]
	[InlineData("abc", false)]
	[InlineData("1-2", false)]
	public void NumericStyleValidationAcceptsOnlyNumbersOrEmptyValues(string? value, bool expected)
	{
		Assert.Equal(expected, value.IsNumeric());
	}

	[Fact]
	public void NumericValidationUsesUiCulture()
	{
		var previousCulture = System.Globalization.CultureInfo.CurrentUICulture;
		try
		{
			System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("es-ES");
			Assert.True("1,5".IsNumeric());
			Assert.False("1.5".IsNumeric());
		}
		finally
		{
			System.Globalization.CultureInfo.CurrentUICulture = previousCulture;
		}
	}

	[Fact]
	public void PredefinedRulesRunBeforeCustomRulesAndReturnFirstError()
	{
		var calls = new List<string>();
		var predefined = new List<Func<string, string>>
		{
			_ => { calls.Add("first"); return string.Empty; },
			_ => { calls.Add("second"); return "required"; }
		};
		var custom = new List<Func<string, string>>
		{
			_ => { calls.Add("custom"); return "custom error"; }
		};
		IValidatableControl<string> control = new TestControl<string> { ValidationRules = custom };
		Assert.Equal("required", control.ValidateRules("", predefined));
		Assert.Equal(new[] { "first", "second" }, calls);
	}

	[Fact]
	public void CustomRulesRunWhenPredefinedRulesPass()
	{
		var predefined = new List<Func<int, string>> { _ => string.Empty };
		var custom = new List<Func<int, string>> { value => value == 0 ? "invalid" : string.Empty };
		IValidatableControl<int> control = new TestControl<int> { ValidationRules = custom };
		Assert.Equal("invalid", control.ValidateRules(0, predefined));
		Assert.Equal(string.Empty, control.ValidateRules(1, predefined));
		control.ValidationRules = null;
		Assert.Equal(string.Empty, control.ValidateRules(1, null));
	}

	private sealed class TestControl<T> : IValidatableControl<T>
	{
		public string Text { get; } = string.Empty;
		public bool IsValid { get; } = true;
		public string ErrorText { get; } = string.Empty;
		public ValidationTypeEnum ValidationType { get; set; }
		public object? ValidationParam { get; set; }
		public List<Func<T, string>>? ValidationRules { get; set; }

		public bool ForceValidate()
		{
			return true;
		}
	}
}
