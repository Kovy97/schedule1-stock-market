namespace StockMarketMod;

public class SavedIPOStock
{
	public string Symbol { get; set; }

	public string CompanyName { get; set; }

	public float Price { get; set; }

	public float StartPrice { get; set; }

	public float Volatility { get; set; }

	public int RemainingHours { get; set; }
}
