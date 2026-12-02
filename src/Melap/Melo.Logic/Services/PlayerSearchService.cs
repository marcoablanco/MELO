namespace Melo.Logic.Services;

using Models;
using Parsers;

public sealed class PlayerSearchService : IPlayerSearchService
{
	private static readonly Uri SearchUri = new("https://s3.chess-results.com/SpielerSuche.aspx?lan=2&SNode=S0");
	private readonly ChessResultsParser parser;

	public PlayerSearchService()
	{
		parser = new ChessResultsParser();
	}

	public Task<PlayerSearchResultModel> SearchBySurnameAsync(string surname, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(surname);
		surname = surname.Trim();
		if (surname.Length > 30)
		{
			throw new ArgumentException("El apellido no puede superar los 30 caracteres.", nameof(surname));
		}

		return SearchAsync("ctl00$P1$txt_nachname", surname, cancellationToken);
	}

	public Task<PlayerSearchResultModel> SearchByFideIdAsync(string fideId, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(fideId);
		if (fideId.Length > 11 || !fideId.All(char.IsAsciiDigit) || fideId.All(c => c == '0'))
		{
			throw new ArgumentException("El identificador FIDE no es válido.", nameof(fideId));
		}

		return SearchAsync("ctl00$P1$txt_fideID", fideId, cancellationToken);
	}

	private async Task<PlayerSearchResultModel> SearchAsync(string field, string value, CancellationToken cancellationToken)
	{
		// Each search needs its own cookies and ASP.NET form state.
		using var client = new HttpClient(new HttpClientHandler());
		using var response = await client.GetAsync(SearchUri, cancellationToken);
		response.EnsureSuccessStatusCode();
		var form = parser.ParseHiddenFields(await response.Content.ReadAsStringAsync(cancellationToken));
		form[field] = value;
		form["ctl00$P1$combo_Sort"] = "0";
		form["ctl00$P1$combo_anzahl_zeilen"] = "5";
		form["ctl00$P1$cb_suchen"] = "Buscar";
		using var content = new FormUrlEncodedContent(form);
		using var result = await client.PostAsync(SearchUri, content, cancellationToken);
		result.EnsureSuccessStatusCode();
		return parser.ParseSearchResult(await result.Content.ReadAsStringAsync(cancellationToken));
	}
}
