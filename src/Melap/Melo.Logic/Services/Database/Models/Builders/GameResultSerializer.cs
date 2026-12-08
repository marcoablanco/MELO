namespace Melo.Logic.Services.Database.Models.Builders;

using Melo.Logic.Models;

internal static class GameResultSerializer
{
	public static GameResultDb? ToDatabase(GameResultModel? result)
	{
		if (result is null)
			return null;
		if (result.Equals(GameResultModel.Win))
			return GameResultDb.Win;
		if (result.Equals(GameResultModel.Draw))
			return GameResultDb.Draw;
		if (result.Equals(GameResultModel.Loss))
			return GameResultDb.Loss;
		throw new InvalidDataException($"Unrecognized game result: {result.Points}");
	}

	public static GameResultModel? ToModel(GameResultDb? result)
	{
		return result switch
		{
			GameResultDb.Win => GameResultModel.Win,
			GameResultDb.Draw => GameResultModel.Draw,
			GameResultDb.Loss => GameResultModel.Loss,
			null => null,
			_ => throw new InvalidDataException($"Unrecognized stored game result: {result}")
		};
	}
}
