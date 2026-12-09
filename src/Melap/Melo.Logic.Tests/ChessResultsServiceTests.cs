namespace Melo.Logic.Tests;

using Melo.Logic.Services.Downloads;
using Melo.Logic.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Xunit;

public class ChessResultsServiceTests
{
	[Theory]
	[InlineData("https://s2.chess-results.com/tnr123.aspx?lan=2", false)]
	[InlineData("https://s2.chess-results.com/tnr123.aspx?lan=2&art=9&snr=15", true)]
	public void RecognizesTournamentAndPlayerLinks(string url, bool isPlayerTournament)
	{
		var service = CreateService();
		var result = service.CreateRequestUrl(url, "es-ES");

		Assert.Equal(isPlayerTournament, result.IsPlayerTournament);
		Assert.Contains("lan=2", result.RequestUrl.Query);
		Assert.Contains(isPlayerTournament ? "art=9&snr=15" : "turdet=YES", result.RequestUrl.Query);
	}

	[Theory]
	[InlineData("")]
	[InlineData("https://chess-results.com.example.org/tnr123.aspx")]
	[InlineData("https://chess-results.com/other.aspx")]
	[InlineData("https://chess-results.com/tnr123.aspx?art=9")]
	[InlineData("https://chess-results.com/tnr123.aspx?art=9&snr=0")]
	[InlineData("https://chess-results.com/tnr123.aspx?art=9&art=1&snr=2")]
	public void RejectsUnsupportedLinks(string url)
	{
		var service = CreateService();

		Assert.Throws<ArgumentException>(() => service.CreateRequestUrl(url, "en"));
	}

	[Fact]
	public async Task RejectsTournamentLinksBeforeMakingARequest()
	{
		var service = CreateService();

		await Assert.ThrowsAsync<ArgumentException>(() => service.GetAsync("https://s2.chess-results.com/tnr123.aspx"));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task CancelsDownload(bool cancelPost)
	{
		using var cancellation = new CancellationTokenSource();
		var handler = new CancellationHttpMessageHandler(
			ReadFixture("marco-blanco-chiclana-sin-detalles.html"), cancelPost);
		var service = CreateService(new HttpClient(handler));
		var download = service.GetAsync("https://s2.chess-results.com/tnr1403730.aspx?art=9&snr=42",
			cancellation.Token);

		await handler.RequestStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
		cancellation.Cancel();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => download);
		Assert.Equal(cancelPost ? 2 : 1, handler.RequestCount);
	}

	[Fact]
	public async Task OpensTournamentDetailsWhenButtonIsPresent()
	{
		var hidden = ReadFixture("marco-blanco-chiclana-sin-detalles.html");
		var details = ReadFixture("marco-blanco-chiclana-con-detalles.html");
		var requests = new List<(HttpMethod Method, Uri? Url, string Body)>();
		var handler = new TestHttpMessageHandler(async request =>
		{
			var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync();
			requests.Add((request.Method, request.RequestUri, body));
			return new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(requests.Count == 1 ? hidden : details),
				RequestMessage = request
			};
		});
		var service = CreateService(new HttpClient(handler));

		var player = await service.GetAsync("https://s2.chess-results.com/tnr1403730.aspx?lan=2&art=9&snr=42");

		Assert.Equal(new DateOnly(2026, 5, 23), player.StartDate);
		Assert.Equal("Chiclana", player.Location);
		Assert.Equal(TimeSpan.FromMinutes(8), player.GameDuration);
		Assert.Equal(TimeSpan.FromSeconds(3), player.GameIncrement);
		Assert.Equal(player.StartDate, player.EndDate);
		Assert.Equal("tnr1403730", player.ChrTournamentId);
		Assert.Equal("42", player.ChrPlayerNumber);
		Assert.Equal("https://s2.chess-results.com/tnr1403730.aspx?lan=2&art=9&snr=42", player.ChrUrl);
		Assert.NotNull(player.UpdatedAt);
		Assert.Equal(2, requests.Count);
		Assert.Equal(HttpMethod.Get, requests[0].Method);
		Assert.Equal(HttpMethod.Post, requests[1].Method);
		Assert.Equal("s2.chess-results.com", requests[0].Url!.Host);
		Assert.Equal("s2.chess-results.com", requests[1].Url!.Host);
		Assert.Equal("/tnr1403730.aspx", requests[1].Url!.AbsolutePath);
		Assert.Contains("__VIEWSTATE=", requests[1].Body);
		Assert.Contains("__EVENTVALIDATION=", requests[1].Body);
		Assert.Contains("cb_alleDetails=", requests[1].Body);
	}

	[Theory]
	[InlineData("https://chess-results.com/tnr1403730.aspx?art=9&snr=42")]
	[InlineData("https://s1.chess-results.com/tnr1403730.aspx?lan=2&art=9&snr=42&flag=30")]
	[InlineData("https://s2.chess-results.com/tnr1403730.aspx?art=9&snr=42")]
	public async Task PreservesOriginalUrlWhenDownloadingAgain(string url)
	{
		var requests = new List<Uri>();
		var handler = new TestHttpMessageHandler(request =>
		{
			requests.Add(request.RequestUri!);
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(ReadFixture("marco-blanco-chiclana-con-detalles.html")),
				RequestMessage = request
			});
		});
		var service = CreateService(new HttpClient(handler));

		var player = await service.GetAsync($" {url} ");
		var updated = await service.GetAsync(player.ChrUrl);

		Assert.Equal(url, player.ChrUrl);
		Assert.Equal(url, updated.ChrUrl);
		Assert.Equal(new Uri(url).Host, requests[0].Host);
		Assert.Equal(new Uri(url).Host, requests[1].Host);
	}

	[Fact]
	public async Task DoesNotPostWhenDetailsButtonIsAbsent()
	{
		var calls = 0;
		var handler = new TestHttpMessageHandler(request =>
		{
			calls++;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(ReadFixture("marco-blanco-chiclana-con-detalles.html")),
				RequestMessage = request
			});
		});

		await CreateService(new HttpClient(handler)).GetAsync("https://s2.chess-results.com/tnr1403730.aspx?art=9&snr=42");

		Assert.Equal(1, calls);
	}

	[Fact]
	public async Task RejectsDetailsFormForAnotherHost()
	{
		var html = ReadFixture("marco-blanco-chiclana-sin-detalles.html")
			.Replace("action=\"./tnr1403730.aspx?", "action=\"https://example.com/tnr1403730.aspx?");
		var calls = 0;
		var handler = new TestHttpMessageHandler(request =>
		{
			calls++;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(html),
				RequestMessage = request
			});
		});

		await Assert.ThrowsAsync<InvalidDataException>(() =>
			CreateService(new HttpClient(handler)).GetAsync("https://s2.chess-results.com/tnr1403730.aspx?art=9&snr=42"));
		Assert.Equal(1, calls);
	}

	[Fact]
	public void MissingTournamentLocationDoesNotUsePlayerClub()
	{
		const string html = """
			<div id="F7"><div><h2>Open</h2></div>
			<table class="CRs1"><tr><td>Name</td><td>Player</td></tr><tr><td>Club/Ciudad</td><td>Club</td></tr></table></div>
			""";

		Assert.Null(CreateService().Parse(html).Location);
	}

	[Theory]
	[InlineData("Location", "  Chess Hall  ", "Chess Hall")]
	[InlineData("Lugar", "  ", null)]
	public void ParsesOptionalTournamentLocation(string label, string value, string? expected)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2><table><tr><td>{label}</td><td>{value}</td></tr></table></div>
			<table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table></div>
			""";

		Assert.Equal(expected, CreateService().Parse(html).Location);
	}

	[Fact]
	public void ParsesPlayerDetailsAndGames()
	{
		var service = CreateService();
		const string html = """
			<div id="F7">
			  <div><h2>Example Open</h2></div>
			  <div><h2>Player info</h2>
			    <table class="CRs1"><tr><td>Name</td><td>Example player</td></tr></table>
			    <table class="CRs1">
			      <tr><th>Rd.</th><th>Name</th><th>FIDE</th><th>EloN</th><th>Res.</th></tr>
			      <tr><td>1</td><td>Opponent</td><td>1782</td><td>1750</td><td><table><tr><td>1</td></tr></table></td></tr>
			    </table>
			  </div>
			</div>
			""";

		var tournament = service.Parse(html);

		Assert.Equal("Example player", tournament.PlayerName);
		var game = Assert.Single(tournament.Games);
		Assert.Same(tournament, game.PlayerTournament);
		Assert.Equal(1, game.Round);
		Assert.Equal("Opponent", game.Opponent);
		Assert.Equal(1782, game.OpponentFideRating);
		Assert.Equal(1750, game.OpponentNationalRating);
		Assert.Equal(GameResultModel.Win, game.Result);
	}

	[Fact]
	public void PreservesZeroRatingsForPlayerAndOpponent()
	{
		const string html = """
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1">
			    <tr><td>Name</td><td>Player</td></tr>
			    <tr><td>Rating international</td><td>0</td></tr>
			    <tr><td>Rating national</td><td>0</td></tr>
			  </table>
			  <table class="CRs1">
			    <tr><th>Rd.</th><th>Name</th><th>FIDE</th><th>EloN</th><th>Res.</th></tr>
			    <tr><td>1</td><td>Opponent</td><td>0</td><td>0</td><td>1</td></tr>
			  </table>
			</div>
			""";

		var player = CreateService().Parse(html);
		var game = Assert.Single(player.Games);
		Assert.Equal(0, player.FideRating);
		Assert.Equal(0, player.NationalRating);
		Assert.Equal(0, game.OpponentFideRating);
		Assert.Equal(0, game.OpponentNationalRating);
	}

	[Fact]
	public void ParsesSpanishGameColumnsAndEmptyFields()
	{
		var service = CreateService();
		const string html = """
			<div id="F7">
			  <div><h2>Open</h2></div>
			  <div><table class="CRs1"><tr><td>Nombre</td><td>Jugador</td></tr></table>
			    <table class="CRs1">
			      <tr><th>Rd.</th><th>M.</th><th>Nombre</th><th>Elo</th><th>Res.</th></tr>
			      <tr><td>2</td><td></td><td></td><td></td><td>&frac12;</td></tr>
			    </table>
			  </div>
			</div>
			""";

		var tournament = service.Parse(html);
		var game = Assert.Single(tournament.Games);

		Assert.Equal(2, game.Round);
		Assert.Equal(string.Empty, game.Opponent);
		Assert.Null(game.OpponentFideRating);
		Assert.Null(game.OpponentNationalRating);
		Assert.Equal(GameResultModel.Draw, game.Result);
	}

	[Theory]
	[InlineData("1", 1.0)]
	[InlineData("0", 0.0)]
	[InlineData("½", 0.5)]
	[InlineData("1/2", 0.5)]
	[InlineData("", null)]
	[InlineData("+", null)]
	[InlineData("-", null)]
	[InlineData("+/-", null)]
	[InlineData("-/+", null)]
	[InlineData("- ½", null)]
	[InlineData("- 0", null)]
	[InlineData("- 1", null)]
	public void ParsesGameResult(string value, double? points)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table>
			  <table class="CRs1">
			    <tr><th>Rd.</th><th>Name</th><th>Res.</th></tr>
			    <tr><td>1</td><td>Opponent</td><td>{value}</td></tr>
			  </table>
			</div>
			""";

		Assert.Equal(points, Assert.Single(CreateService().Parse(html).Games).Result?.Points);
	}

	[Fact]
	public void RejectsUnrecognizedGameResult()
	{
		const string html = """
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table>
			  <table class="CRs1">
			    <tr><th>Rd.</th><th>Name</th><th>Res.</th></tr>
			    <tr><td>1</td><td>Opponent</td><td>unknown</td></tr>
			  </table>
			</div>
			""";
		Assert.Throws<InvalidDataException>(() => CreateService().Parse(html));
	}

	[Theory]
	[InlineData("Rtg", "", "", "1600", null, 1600)]
	[InlineData("Elo", "", "", "1600", null, 1600)]
	[InlineData("Rtg", "1700", "", "1600", 1700, 1600)]
	[InlineData("Rtg", "", "1500", "1600", 1600, 1500)]
	[InlineData("Rtg", "1700", "1500", "1600", 1700, 1500)]
	[InlineData("Rtg", "", "", "0", null, 0)]
	public void AssignsGenericRatingToMissingRating(string header, string fide, string national, string rating,
												   int? expectedFide, int? expectedNational)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table>
			  <table class="CRs1">
			    <tr><th>Rd.</th><th>Name</th><th>FIDE</th><th>EloN</th><th>{header}</th><th>Res.</th></tr>
			    <tr><td>1</td><td>Opponent</td><td>{fide}</td><td>{national}</td><td>{rating}</td><td>1</td></tr>
			  </table>
			</div>
			""";

		var game = Assert.Single(CreateService().Parse(html).Games);

		Assert.Equal(expectedFide, game.OpponentFideRating);
		Assert.Equal(expectedNational, game.OpponentNationalRating);
	}

	[Theory]
	[InlineData("")]
	[InlineData("0")]
	[InlineData("-1")]
	[InlineData("1.2")]
	[InlineData("abc")]
	public void RejectsInvalidGameRound(string round)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table>
			  <table class="CRs1">
			    <tr><th>Rd.</th><th>Name</th><th>Res.</th></tr>
			    <tr><td>{round}</td><td>Opponent</td><td>1</td></tr>
			  </table>
			</div>
			""";

		Assert.Throws<InvalidDataException>(() => CreateService().Parse(html));
	}

	[Fact]
	public void RejectsGamesWithoutRequiredColumns()
	{
		var service = CreateService();
		const string html = """
			<div id="F7"><div><h2>Open</h2></div>
			  <table class="CRs1"><tr><td>Name</td><td>Player</td></tr></table>
			  <table class="CRs1"><tr><th>Rd.</th><th>Name</th></tr></table>
			</div>
			""";

		Assert.Throws<InvalidDataException>(() => service.Parse(html));
	}

	[Theory]
	[InlineData("nimay-agrawal-blue-chevaliers.html", 2291, 0, null, 0)]
	[InlineData("sion-galaviz-aguascalientes.html", 2522, 2522, 1993, 2015)]
	public void ParsesSavedPlayerPages(string file, int? fideRating, int? nationalRating,
									   int? opponentFideRating, int? opponentNationalRating)
	{
		var html = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ChessResults", file));
		var player = CreateService().Parse(html);

		Assert.Equal(fideRating, player.FideRating);
		Assert.Equal(nationalRating, player.NationalRating);
		Assert.Equal(opponentFideRating, player.Games[0].OpponentFideRating);
		Assert.Equal(opponentNationalRating, player.Games[0].OpponentNationalRating);
	}

	[Theory]
	[InlineData("20,8", "20.8")]
	[InlineData("-16,125", "-16.125")]
	[InlineData("+0.25", "0.25")]
	public void ParsesFideRatingChange(string text, string expected)
	{
		var html = ReadFixture("nimay-agrawal-blue-chevaliers.html").Replace("20,8", text);

		var player = CreateService().Parse(html);

		Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), player.FideRatingChange);
	}

	[Fact]
	public void MissingFideRatingChangeRemainsUnknown()
	{
		var player = CreateService().Parse(ReadFixture("marco-blanco-chiclana-con-detalles.html"));

		Assert.Null(player.FideRatingChange);
	}

	[Theory]
	[InlineData("Control de tiempo (Rapid)", "8 min + 3 seg.", 8, 3)]
	[InlineData("Time control (Rapid)", "10 minutes + 5 seconds", 10, 5)]
	[InlineData("Time control (Rapid)", "Rapid: 10 minutes for game with 3 seconds increment from move 1", 10, 3)]
	[InlineData("Time control (Rapid)", "10 minutes with 5 seconds cumulative increment for each move starting from first move.", 10, 5)]
	[InlineData("Control de tiempo", "90 minutos + 0 segundos", 90, 0)]
	public void ParsesTournamentTimeControl(string label, string value, int minutes, int seconds)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2><table><tr><td>{label}</td><td>{value}</td></tr></table></div>
			<table class="CRs1"><tr><td>Nombre</td><td>Jugador</td></tr></table></div>
			""";

		var player = CreateService().Parse(html);

		Assert.Equal(TimeSpan.FromMinutes(minutes), player.GameDuration);
		Assert.Equal(TimeSpan.FromSeconds(seconds), player.GameIncrement);
	}

	[Theory]
	[InlineData("")]
	[InlineData("90 min + 30 seg after move 40")]
	[InlineData("999999999999999999999 min + 3 seg")]
	[InlineData("0 min + 3 seg")]
	public void UnknownTournamentTimeControlRemainsNull(string value)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2><table><tr><td>Control de tiempo (Rapid)</td><td>{value}</td></tr></table></div>
			<table class="CRs1"><tr><td>Nombre</td><td>Jugador</td></tr></table></div>
			""";

		var player = CreateService().Parse(html);

		Assert.Null(player.GameDuration);
		Assert.Null(player.GameIncrement);
	}

	[Theory]
	[InlineData("2026/09/04 al 2026/09/13", 2026, 9, 4, 2026, 9, 13)]
	[InlineData("2026/09/04", 2026, 9, 4, 2026, 9, 4)]
	public void ParsesTournamentDates(string value, int startYear, int startMonth, int startDay,
									  int endYear, int endMonth, int endDay)
	{
		var html = $"""
			<div id="F7"><div><h2>Open</h2><table><tr><td>Fecha</td><td>{value}</td></tr></table></div>
			<table class="CRs1"><tr><td>Nombre</td><td>Jugador</td></tr></table></div>
			""";

		var player = CreateService().Parse(html);

		Assert.Equal(new DateOnly(startYear, startMonth, startDay), player.StartDate);
		Assert.Equal(new DateOnly(endYear, endMonth, endDay), player.EndDate);
	}

	[Fact]
	public void RejectsMissingPlayerDetails()
	{
		var service = CreateService();

		Assert.Throws<InvalidDataException>(() => service.Parse("<div id='F7'><div><h2>Open</h2></div></div>"));
	}

	private string ReadFixture(string file)
	{
		return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "ChessResults", file));
	}

	private ChessResultsService CreateService(HttpClient? client = null)
	{
		var services = new ServiceCollection()
			.AddSingleton(client ?? new HttpClient())
			.BuildServiceProvider();
		return new ChessResultsService(services);
	}

	private class TestHttpMessageHandler : HttpMessageHandler
	{
		private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> send;

		public TestHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> send)
		{
			this.send = send;
		}

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return send(request);
		}
	}

	private class CancellationHttpMessageHandler : HttpMessageHandler
	{
		private readonly string html;
		private readonly bool cancelPost;

		public CancellationHttpMessageHandler(string html, bool cancelPost)
		{
			this.html = html;
			this.cancelPost = cancelPost;
			RequestStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		}

		public TaskCompletionSource RequestStarted { get; }
		public int RequestCount { get; private set; }

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			RequestCount++;
			if (!cancelPost || request.Method == HttpMethod.Post)
			{
				RequestStarted.TrySetResult();
				await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
			}

			return new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(html),
				RequestMessage = request
			};
		}
	}
}
