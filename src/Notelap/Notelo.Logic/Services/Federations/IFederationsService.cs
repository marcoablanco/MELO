namespace Notelo.Logic.Services.Federations;

using Notelo.Logic.Models;

public interface IFederationsService
{
	Task<List<FederationModel>> GetAllAsync();
}
