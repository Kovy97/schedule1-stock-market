namespace StockMarketMod;

public class ActiveNewsEffect
{
	public string Symbol { get; }

	public string Headline { get; }

	public float TrendPerHour { get; }

	public int RemainingHours { get; set; }

	public int TotalHours { get; }

	public int DelayHours { get; set; }

	public ActiveNewsEffect(string symbol, string headline, float trendPerHour, int durationHours, int delayHours = 0)
	{
		Symbol = symbol;
		Headline = headline;
		TrendPerHour = trendPerHour;
		RemainingHours = durationHours;
		TotalHours = durationHours;
		DelayHours = delayHours;
	}
}
