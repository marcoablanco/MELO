namespace Notelo.App.Controls.Validations;

[Flags]
public enum ValidationTypeEnum
{
	None = 0,
	Required = 1,
	MinDate = 2,
	NonNegativeInteger = 4,
}
