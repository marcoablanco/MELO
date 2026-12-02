namespace Melo.Logic.Tests;

using Melo.Logic.Parsers;
using Xunit;

public sealed class ChessResultsParserTests : BaseService
{
	private const string Header = "<tr><th>Nombre</th><th>ID</th><th>FIDE-ID</th><th>Club</th><th>FED</th><td>Torneo</td><td>Fecha</td><th>Rk.</th><th>Rd.</th><td>n</td></tr>";
	private const string Row = "<tr><td><a href='tnr123.aspx?lan=2&amp;art=9'>García, Ana</a></td><td>0</td><td>12345</td><td>A &amp; B</td><td>ESP</td><td><a href='tnr123.aspx?lan=2'>Torneo</a></td><td>2026/01/01</td><td>2</td><td>9</td><td>20</td></tr>";

	[Fact]
	public void ParseHiddenFieldsDecodesValues()
	{
		var parser = new ChessResultsParser();
		var result = parser.ParseHiddenFields("<form id='form1'><input type='hidden' name='__VIEWSTATE' value='a&amp;b'><input type='hidden' name='__EVENTVALIDATION' value='c'></form>");

		Assert.Equal("a&b", result["__VIEWSTATE"]);
	}

	[Fact]
	public void ParseResultsHandlesHeaderAndHtmlEntities()
	{
		var parser = new ChessResultsParser();
		var result = parser.ParseSearchResult($"<div id='F7'><table class='CRs2'>{Header}{Row}</table></div>");

		var entry = Assert.Single(result.Participations);
		Assert.Equal("García, Ana", entry.PlayerName);
		Assert.Equal("A & B", entry.Club);
		Assert.Equal("12345", entry.FideId);
		Assert.Equal("https://s3.chess-results.com/tnr123.aspx?lan=2&art=9", entry.PlayerUrl.ToString());
		Assert.False(result.MayBeTruncated);
	}

	[Fact]
	public void ParseResultsRecognizesEmptyResults()
	{
		var result = new ChessResultsParser().ParseSearchResult("<p>No se encontró ningún jugador con los criterios seleccionados</p>");

		Assert.Empty(result.Participations);
		Assert.False(result.MayBeTruncated);
	}

	[Fact]
	public void ParseResultsFlagsSiteLimit()
	{
		var html = $"<div id='F7'><table class='CRs2'>{Header}{string.Concat(Enumerable.Repeat(Row, 2000))}</table></div>";

		Assert.True(new ChessResultsParser().ParseSearchResult(html).MayBeTruncated);
	}

	[Fact]
	public void ParseResultsRejectsUnexpectedPage()
	{
		Assert.Throws<InvalidDataException>(() => new ChessResultsParser().ParseSearchResult("<html>Error</html>"));
	}

	[Fact]
	public void ParseResultsRejectsExternalLinks()
	{
		var html = $"<div id='F7'><table class='CRs2'>{Header}{Row.Replace("tnr123.aspx?lan=2&amp;art=9", "https://example.com/")}</table></div>";

		Assert.Throws<InvalidDataException>(() => new ChessResultsParser().ParseSearchResult(html));
	}
}
