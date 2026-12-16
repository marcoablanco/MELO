namespace Notelo.Logic.Services.Downloads;

using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using Notelo.Logic.Models;
using Microsoft.Extensions.DependencyInjection;

internal class ChessResultsService : IChessResultsService
{
	private readonly HttpClient httpClient;

	public ChessResultsService(IServiceProvider serviceProvider)
	{
		httpClient = serviceProvider.GetRequiredService<HttpClient>();
	}

	public async Task<PlayerTournamentModel> GetAsync(string url, CancellationToken cancellationToken = default)
	{
		var (requestUrl, isPlayerTournament) = CreateRequestUrl(url, CultureInfo.CurrentUICulture.Name);
		if (!isPlayerTournament)
			throw new ArgumentException("The URL must identify a player in a tournament.", nameof(url));

		var html = await DownloadPageAsync(requestUrl, cancellationToken);
		var playerTournament = Parse(html);
		var playerNumber = requestUrl.Query.TrimStart('?').Split('&')
			.Select(part => part.Split('=', 2))
			.Single(part => part[0] == "snr")[1];
		playerTournament.ChrTournamentId = Path.GetFileNameWithoutExtension(requestUrl.AbsolutePath).ToLowerInvariant();
		playerTournament.ChrPlayerNumber = uint.Parse(playerNumber, CultureInfo.InvariantCulture)
			.ToString(CultureInfo.InvariantCulture);
		playerTournament.ChrUrl = url.Trim();
		playerTournament.UpdatedAt = DateTimeOffset.UtcNow;
		return playerTournament;
	}

	private async Task<string> DownloadPageAsync(Uri requestUrl, CancellationToken cancellationToken)
	{
		using var response = await httpClient.GetAsync(requestUrl, cancellationToken);
		response.EnsureSuccessStatusCode();
		var html = await response.Content.ReadAsStringAsync(cancellationToken);
		var document = new HtmlDocument();
		document.LoadHtml(html);
		var button = document.DocumentNode.SelectSingleNode("//input[@id='cb_alleDetails']");

		if (!button.IsNotNull())
			return html;

		var responseUrl = response.RequestMessage?.RequestUri
						  ?? throw new InvalidDataException("The tournament response URL is missing.");
		return await DownloadTournamentDetailsAsync(button, responseUrl, cancellationToken);
	}

	private async Task<string> DownloadTournamentDetailsAsync(HtmlNode button, Uri responseUrl,
															  CancellationToken cancellationToken)
	{
		var form = button.Ancestors("form").FirstOrDefault()
				   ?? throw new InvalidDataException("The tournament details form is missing.");
		if (!form.GetAttributeValue("method", "").Equals("post", StringComparison.OrdinalIgnoreCase))
			throw new InvalidDataException("The tournament details form method is invalid.");

		var fields = ReadFormFields(form, button);
		var formUrl = GetFormUrl(form, responseUrl);
		using var content = new FormUrlEncodedContent(fields);
		using var response = await httpClient.PostAsync(formUrl, content, cancellationToken);
		response.EnsureSuccessStatusCode();
		var html = await response.Content.ReadAsStringAsync(cancellationToken);
		var document = new HtmlDocument();
		document.LoadHtml(html);
		if (document.DocumentNode.SelectSingleNode("//input[@id='cb_alleDetails']").IsNotNull())
			throw new InvalidDataException("The tournament details could not be opened.");

		return html;
	}

	private List<KeyValuePair<string, string>> ReadFormFields(HtmlNode form, HtmlNode button)
	{
		var fields = new List<KeyValuePair<string, string>>();
		foreach (var input in form.SelectNodes(".//input[@type='hidden']") ?? Enumerable.Empty<HtmlNode>())
		{
			var fieldName = input.GetAttributeValue("name", "");
			if (!string.IsNullOrEmpty(fieldName))
				fields.Add(new KeyValuePair<string, string>(fieldName,
					WebUtility.HtmlDecode(input.GetAttributeValue("value", ""))));
		}

		var buttonName = button.GetAttributeValue("name", "");
		if (string.IsNullOrWhiteSpace(buttonName))
			throw new InvalidDataException("The tournament details button name is missing.");
		fields.Add(new KeyValuePair<string, string>(buttonName, WebUtility.HtmlDecode(button.GetAttributeValue("value", ""))));
		return fields;
	}

	private Uri GetFormUrl(HtmlNode form, Uri responseUrl)
	{
		var action = WebUtility.HtmlDecode(form.GetAttributeValue("action", ""));
		var formUrl = new Uri(responseUrl, action);
		if (formUrl.Scheme != Uri.UriSchemeHttps
			|| !formUrl.Host.Equals(responseUrl.Host, StringComparison.OrdinalIgnoreCase)
			|| formUrl.Port != responseUrl.Port
			|| !string.IsNullOrEmpty(formUrl.UserInfo)
			|| !formUrl.AbsolutePath.Equals(responseUrl.AbsolutePath, StringComparison.OrdinalIgnoreCase))
			throw new InvalidDataException("The tournament details form URL is invalid.");

		return formUrl;
	}

	internal (Uri RequestUrl, bool IsPlayerTournament) CreateRequestUrl(string url, string language)
	{
		if (!Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri)
			|| (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
			|| !uri.IsDefaultPort
			|| !string.IsNullOrEmpty(uri.UserInfo)
			|| !Regex.IsMatch(uri.Host, @"^(?:s\d+\.)?chess-results\.com$", RegexOptions.IgnoreCase)
			|| !Regex.IsMatch(uri.AbsolutePath, @"^/tnr\d+\.aspx$", RegexOptions.IgnoreCase))
			throw new ArgumentException("The URL is not a supported Chess-Results tournament link.", nameof(url));

		var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var part in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
		{
			var pair = part.Split('=', 2);
			var key = WebUtility.UrlDecode(pair[0]);
			var value = pair.Length == 2 ? WebUtility.UrlDecode(pair[1]) : string.Empty;
			if (!parameters.TryAdd(key, value))
				throw new ArgumentException("The URL contains duplicate parameters.", nameof(url));
		}

		var isPlayerTournament = parameters.TryGetValue("art", out var article) && article == "9";
		var playerNumber = string.Empty;
		if (isPlayerTournament
			&& (!parameters.TryGetValue("snr", out playerNumber)
				|| !uint.TryParse(playerNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
				|| number == 0))
			throw new ArgumentException("The player link does not contain a valid player number.", nameof(url));

		var languageCode = language.StartsWith("es", StringComparison.OrdinalIgnoreCase) ? "2" : "1";
		var query = isPlayerTournament
			? $"lan={languageCode}&art=9&snr={playerNumber}&turdet=YES"
			: $"lan={languageCode}&turdet=YES";
		return (new UriBuilder(Uri.UriSchemeHttps, uri.Host) { Path = uri.AbsolutePath, Query = query }.Uri,
			isPlayerTournament);
	}

	internal PlayerTournamentModel Parse(string html)
	{
		var document = new HtmlDocument();
		document.LoadHtml(html);
		var content = document.GetElementbyId("F7")
					  ?? throw new InvalidDataException("The tournament page has an unexpected format.");
		var title = content.SelectSingleNode(".//div[h2]/h2");
		var tournamentName = title is null ? string.Empty : ReadText(title);
		if (string.IsNullOrWhiteSpace(tournamentName))
			throw new InvalidDataException("The tournament name is missing.");

		var tables = content.SelectNodes(".//table[contains(concat(' ', normalize-space(@class), ' '), ' CRs1 ')]");
		if (tables is null || tables.Count == 0)
			throw new InvalidDataException("The player details are missing.");

		var playerName = ReadField(tables[0], "Name", "Nombre") ?? string.Empty;
		if (string.IsNullOrWhiteSpace(playerName))
			throw new InvalidDataException("The player name is missing.");

		var fideRating = ReadRating(ReadField(tables[0], "Rating international", "Elo internacional"));
		var nationalRating = ReadRating(ReadField(tables[0], "Rating national", "Elo nacional"));
		var fideRatingChange = ReadRatingChange(ReadField(tables[0], "FIDE elo +/-"));
		var tournament = title!.ParentNode ?? throw new InvalidDataException("The tournament page has an unexpected format.");
		var (startDate, endDate) = ReadDates(tournament);
		var location = ReadField(tournament, "Location", "Lugar");
		var (gameDuration, gameIncrement) = ReadTimeControl(tournament);
		if (string.IsNullOrWhiteSpace(location))
			location = null;
		var playerTournament = new PlayerTournamentModel(tournamentName, playerName,
			fideRating, nationalRating, startDate, endDate, location: location)
		{
			FideRatingChange = fideRatingChange,
			GameDuration = gameDuration,
			GameIncrement = gameIncrement
		};
		if (tables.Count > 1)
			ReadGames(tables[1], playerTournament);
		return playerTournament;
	}

	private (TimeSpan? Duration, TimeSpan? Increment) ReadTimeControl(HtmlNode tournament)
	{
		foreach (var row in tournament.SelectNodes(".//tr") ?? Enumerable.Empty<HtmlNode>())
		{
			var cells = row.SelectNodes("./td");
			if (cells is not { Count: 2 })
				continue;

			var label = ReadText(cells[0]);
			if (!Regex.IsMatch(label, @"^(?:Control de tiempo|Time control)(?:\s*\([^)]*\))?$",
							   RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
				continue;

			var value = ReadText(cells[1]);
			var match = Regex.Match(value,
				@"^\s*(?<minutes>\d+)\s*(?:min(?:ute|uto)?s?)\.?\s*\+\s*(?<seconds>\d+)\s*(?:seg(?:undo)?s?|sec(?:ond)?s?)\.?\s*$",
				RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			if (!match.Success)
				match = Regex.Match(value,
					@"^\s*(?:Rapid:\s*)?(?<minutes>\d+)\s+minutes?\s+(?:for (?:the )?game\s+)?with\s+(?<seconds>\d+)\s+seconds?\s+(?:cumulative\s+)?increment\s+(?:from move 1|for each move starting from first move)\.?\s*$",
					RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			if (!match.Success
				|| !int.TryParse(match.Groups["minutes"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes)
				|| !int.TryParse(match.Groups["seconds"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
				|| minutes <= 0)
				return (null, null);

			return (TimeSpan.FromMinutes(minutes), TimeSpan.FromSeconds(seconds));
		}

		return (null, null);
	}

	private decimal? ReadRatingChange(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;

		if (!decimal.TryParse(value.Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
							  CultureInfo.InvariantCulture, out var change))
			throw new InvalidDataException("The FIDE rating change has an unexpected format.");

		return change;
	}

	private string? ReadField(HtmlNode container, params string[] labels)
	{
		foreach (var row in container.SelectNodes(".//tr") ?? Enumerable.Empty<HtmlNode>())
		{
			var cells = row.SelectNodes("./td");
			if (cells is { Count: 2 } && labels.Contains(ReadText(cells[0]), StringComparer.OrdinalIgnoreCase))
				return ReadText(cells[1]);
		}

		return null;
	}

	private int? ReadRating(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;
		if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var rating) || rating < 0)
			throw new InvalidDataException("The player rating has an unexpected format.");

		return rating;
	}

	private (DateOnly? StartDate, DateOnly? EndDate) ReadDates(HtmlNode tournament)
	{
		var value = ReadField(tournament, "Date", "Fecha");
		if (string.IsNullOrWhiteSpace(value))
			return (null, null);

		var parts = Regex.Split(value, @"\s+(?:to|al|-)\s+", RegexOptions.IgnoreCase);
		if (parts.Length is < 1 or > 2
			|| !DateOnly.TryParseExact(parts[0], "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
			throw new InvalidDataException("The tournament date has an unexpected format.");
		if (parts.Length == 1)
			return (start, start);
		if (!DateOnly.TryParseExact(parts[1], "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end)
			|| end < start)
			throw new InvalidDataException("The tournament end date has an unexpected format.");
		return (start, end);
	}

	private void ReadGames(HtmlNode table, PlayerTournamentModel playerTournament)
	{
		var headers = table.SelectNodes("./tr[1]/*[self::th or self::td]")
					  ?? throw new InvalidDataException("The player games have an unexpected format.");
		var columnNames = headers.Select(ReadText).ToList();
		var roundIndex = FindColumn(columnNames, "Rd.");
		var opponentIndex = FindColumn(columnNames, "Name", "Nombre");
		var fideRatingIndex = columnNames.FindIndex(header => header.Equals("FIDE", StringComparison.OrdinalIgnoreCase));
		var nationalRatingIndex = columnNames.FindIndex(header => header.Equals("EloN", StringComparison.OrdinalIgnoreCase)
																  || header.Equals("RtgN", StringComparison.OrdinalIgnoreCase));
		var ratingIndex = columnNames.FindIndex(header => header.Equals("Elo", StringComparison.OrdinalIgnoreCase)
														 || header.Equals("Rtg", StringComparison.OrdinalIgnoreCase));
		var resultIndex = FindColumn(columnNames, "Res.");

		foreach (var row in table.SelectNodes("./tr[position()>1]") ?? Enumerable.Empty<HtmlNode>())
		{
			var cells = row.SelectNodes("./td");
			if (cells is null || cells.Count != headers.Count)
				throw new InvalidDataException("A player game has an unexpected format.");

			var roundText = ReadText(cells[roundIndex]);
			if (!int.TryParse(roundText, NumberStyles.None, CultureInfo.InvariantCulture, out var round) || round <= 0)
				throw new InvalidDataException("The game round has an unexpected format.");

			var fideRating = fideRatingIndex < 0 ? null : ReadRating(ReadText(cells[fideRatingIndex]));
			var nationalRating = nationalRatingIndex < 0 ? null : ReadRating(ReadText(cells[nationalRatingIndex]));
			if (ratingIndex >= 0 && (fideRating is null || nationalRating is null))
			{
				var rating = ReadRating(ReadText(cells[ratingIndex]));
				if (nationalRating is null)
					nationalRating = rating;
				else
					fideRating = rating;
			}

			playerTournament.AddGame(new TournamentGameModel(
				playerTournament,
				round,
				ReadText(cells[opponentIndex]),
				ReadGameResult(ReadText(cells[resultIndex])),
				fideRating,
				nationalRating));
		}
	}

	private GameResultModel? ReadGameResult(string result)
	{
		return result switch
		{
			"1" => GameResultModel.Win,
			"½" or "1/2" => GameResultModel.Draw,
			"0" => GameResultModel.Loss,
			"" or "+" or "-" or "+/-" or "-/+" or "- ½" or "- 0" or "- 1" => null,
			_ => throw new InvalidDataException($"Unrecognized game result: {result}")
		};
	}

	private int FindColumn(List<string> headers, params string[] names)
	{
		var index = headers.FindIndex(header => names.Contains(header, StringComparer.OrdinalIgnoreCase));
		if (index < 0)
			throw new InvalidDataException("A required player game column is missing.");

		return index;
	}

	private string ReadText(HtmlNode node)
	{
		return WebUtility.HtmlDecode(node.InnerText).Trim();
	}
}