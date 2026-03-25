namespace StockMarketMod;

public class PriceAlert
{
	public string Symbol { get; set; }

	public float TargetPrice { get; set; }

	public bool WhenAbove { get; set; }

	public PriceAlert()
	{
	}

	public PriceAlert(string symbol, float targetPrice, bool whenAbove)
	{
		Symbol = symbol;
		TargetPrice = targetPrice;
		WhenAbove = whenAbove;
	}
}
