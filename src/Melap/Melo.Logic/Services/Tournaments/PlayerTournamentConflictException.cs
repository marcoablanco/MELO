namespace Melo.Logic.Services.Tournaments;

using Melo.Logic.Models;

public class PlayerTournamentConflictException : InvalidOperationException
{
	public PlayerTournamentConflictException(PlayerTournamentModel existing, PlayerTournamentModel replacement)
		: base("The profile is already associated with another player in this tournament.")
	{
		Existing = existing;
		Replacement = replacement;
	}

	public PlayerTournamentModel Existing { get; }
	public PlayerTournamentModel Replacement { get; }
}
