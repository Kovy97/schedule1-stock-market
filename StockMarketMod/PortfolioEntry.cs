namespace StockMarketMod;

public class PortfolioEntry
{
	public string Symbol { get; set; }

	public int Shares { get; set; }

	public float AvgBuyPrice { get; set; }

	/// <summary>Weighted average leverage across all buys (1x, 3x, 5x). Default 1.</summary>
	public float AvgLeverage { get; set; } = 1f;

	public PortfolioEntry()
	{
	}

	public PortfolioEntry(string symbol, int shares, float avgBuyPrice, float leverage = 1f)
	{
		Symbol = symbol;
		Shares = shares;
		AvgBuyPrice = avgBuyPrice;
		AvgLeverage = leverage;
	}

	/// <summary>P/L with leverage: base P/L × leverage multiplier.</summary>
	public float GetProfitLoss(float currentPrice)
	{
		float basePL = (float)Shares * (currentPrice - AvgBuyPrice);
		return basePL * AvgLeverage;
	}

	public float GetSellValue(float currentPrice, int sharesToSell)
	{
		return sharesToSell * currentPrice;
	}
}
