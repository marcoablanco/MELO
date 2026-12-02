namespace Melo.Logic.Parsers;

using HtmlAgilityPack;
using Models;
using System.Net;

public sealed class ChessResultsParser
{
	private static readonly Uri BaseUri = new("https://s3.chess-results.com/");

	public Dictionary<string, string> ParseHiddenFields(string html)
	{
		var document = new HtmlDocument();
		document.LoadHtml(html);
		var form = document.DocumentNode.SelectSingleNode("//form[@id='form1']")
			?? throw new InvalidDataException("Chess-Results no devolvió el formulario de búsqueda esperado.");
		var fields = new Dictionary<string, string>();
		foreach (var input in form.SelectNodes(".//input[@type='hidden' and @name]") ?? Enumerable.Empty<HtmlNode>())
		{
			fields.Add(input.GetAttributeValue("name", ""), WebUtility.HtmlDecode(input.GetAttributeValue("value", "")));
		}

		if (!fields.ContainsKey("__VIEWSTATE") || !fields.ContainsKey("__EVENTVALIDATION"))
		{
			throw new InvalidDataException("El formulario de Chess-Results está incompleto.");
		}

		return fields;
	}

	public PlayerSearchResultModel ParseSearchResult(string html)
	{
		var document = new HtmlDocument();
		document.LoadHtml(html);
		var table = document.DocumentNode.SelectSingleNode("//div[@id='F7']//table[contains(concat(' ', normalize-space(@class), ' '), ' CRs2 ')]");
		if (table is null)
		{
			var content = WebUtility.HtmlDecode(document.DocumentNode.InnerText);
			if (content.Contains("No se encontró ningún jugador con los criterios seleccionados", StringComparison.OrdinalIgnoreCase))
			{
				return new PlayerSearchResultModel(Array.Empty<TournamentParticipationModel>(), false);
			}

			throw new InvalidDataException("Chess-Results no devolvió los resultados esperados.");
		}

		var results = new List<TournamentParticipationModel>();
		foreach (var row in table.SelectNodes("./tr[td and not(th)]") ?? Enumerable.Empty<HtmlNode>())
		{
			var cells = row.SelectNodes("./td");
			if (cells is null || cells.Count != 10)
			{
				throw new InvalidDataException("La tabla de resultados de Chess-Results tiene un formato inesperado.");
			}

			var playerLink = cells[0].SelectSingleNode("./a[@href]");
			var tournamentLink = cells[5].SelectSingleNode("./a[@href]");
			if (playerLink is null || tournamentLink is null)
			{
				throw new InvalidDataException("Falta un enlace en los resultados de Chess-Results.");
			}

			results.Add(new TournamentParticipationModel(
				Text(cells[0]), Text(cells[1]), Text(cells[2]), Text(cells[3]), Text(cells[4]),
				Text(cells[5]), Text(cells[6]), Text(cells[7]), Text(cells[8]), Text(cells[9]),
				ParseLink(playerLink), ParseLink(tournamentLink)));
		}

		if (results.Count == 0)
		{
			throw new InvalidDataException("La tabla de resultados de Chess-Results está vacía.");
		}

		return new PlayerSearchResultModel(results, results.Count >= 2000);
	}

	private static string Text(HtmlNode node) => WebUtility.HtmlDecode(node.InnerText).Trim();

	private static Uri ParseLink(HtmlNode node)
	{
		var href = WebUtility.HtmlDecode(node.GetAttributeValue("href", ""));
		if (!Uri.TryCreate(BaseUri, href, out var uri) || uri.Scheme != Uri.UriSchemeHttps || uri.Host != BaseUri.Host)
		{
			throw new InvalidDataException("Chess-Results devolvió un enlace no válido.");
		}

		return uri;
	}
}
