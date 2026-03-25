namespace StockMarketMod;

public class PublishedNews
{
	public string Symbol { get; }

	public string CompanyName { get; }

	public string Headline { get; }

	public NewsImpact Impact { get; }

	public int GameHour { get; }

	public int GameDay { get; }

	public PublishedNews(string symbol, string companyName, string headline, NewsImpact impact, int gameHour, int gameDay)
	{
		Symbol = symbol;
		CompanyName = companyName;
		Headline = headline;
		Impact = impact;
		GameHour = gameHour;
		GameDay = gameDay;
	}
}
