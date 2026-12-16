namespace Notelo.App.Controls.Validations;

public interface IValidatableControl
{
	string Text { get; }
	bool IsValid { get; }
	string ErrorText { get; }

	ValidationTypeEnum ValidationType { get; set; }
	object? ValidationParam { get; set; }

	bool ForceValidate();
}

public interface IValidatableControl<T> : IValidatableControl
{
	List<Func<T, string>>? ValidationRules { get; set; }

	string ValidateRules(T value, List<Func<T, string>>? predefinedRules)
	{
		if (predefinedRules is not null)
		{
			foreach (var rule in predefinedRules)
			{
				var error = rule(value);
				if (!string.IsNullOrEmpty(error))
					return error;
			}
		}

		if (ValidationRules is not null)
		{
			foreach (var rule in ValidationRules)
			{
				var error = rule(value);
				if (!string.IsNullOrEmpty(error))
					return error;
			}
		}

		return string.Empty;
	}
}