namespace StockMarketMod;

public class NewsEvent
{
	public string Headline { get; }

	public NewsImpact Impact { get; }

	public int DurationHours { get; }

	public NewsEvent(string headline, NewsImpact impact, int durationHours = 6)
	{
		Headline = headline;
		Impact = impact;
		DurationHours = durationHours;
	}
}
