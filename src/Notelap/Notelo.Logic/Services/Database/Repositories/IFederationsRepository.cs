namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Models;

internal interface IFederationsRepository
{
	Task<List<FederationModel>> GetAllAsync();
}
