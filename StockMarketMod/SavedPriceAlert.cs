namespace StockMarketMod;

public class SavedPriceAlert
{
	public string Symbol { get; set; }

	public float TargetPrice { get; set; }

	public bool WhenAbove { get; set; }
}
