namespace StockMarketMod;

public class SavedActiveNewsEffect
{
	public string Symbol { get; set; }

	public string Headline { get; set; }

	public float TrendPerHour { get; set; }

	public int RemainingHours { get; set; }

	public int TotalHours { get; set; }

	public int DelayHours { get; set; }
}
