namespace Notelo.Logic.Models;

public class GameResultModel:IEquatable<GameResultModel>
{
	private GameResultModel(double points)
	{
		Points = points;
	}

	public double Points { get; }

	public static GameResultModel Win => new GameResultModel(1d);
	public static GameResultModel Draw => new GameResultModel(0.5d);
	public static GameResultModel Loss => new GameResultModel(0d);

	public bool Equals(GameResultModel? other)
	{
		if (other is null)
			return false;
		if (ReferenceEquals(this, other))
			return true;
		return
			Points == other.Points;
	}

	public override bool Equals(object? obj)
	{
		if (obj is null)
			return false;
		if (ReferenceEquals(this, obj))
			return true;
		if (obj.GetType() != GetType())
			return false;
		return
			Equals((GameResultModel)obj);
	}

	public override int GetHashCode()
	{
		return Points.GetHashCode();
	}
}