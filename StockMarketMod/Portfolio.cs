using System.Collections.Generic;

namespace StockMarketMod;

public class Portfolio
{
	public Dictionary<string, PortfolioEntry> Holdings { get; set; } = new Dictionary<string, PortfolioEntry>();

	public void Buy(string symbol, int shares, float pricePerShare, float leverage = 1f)
	{
		if (Holdings.TryGetValue(symbol, out var value))
		{
			float totalCost = value.AvgBuyPrice * (float)value.Shares + pricePerShare * (float)shares;
			float totalLev = value.AvgLeverage * (float)value.Shares + leverage * (float)shares;
			value.Shares += shares;
			value.AvgBuyPrice = totalCost / (float)value.Shares;
			value.AvgLeverage = totalLev / (float)value.Shares;
		}
		else
		{
			Holdings[symbol] = new PortfolioEntry(symbol, shares, pricePerShare, leverage);
		}
	}

	public bool Sell(string symbol, int shares)
	{
		if (!Holdings.TryGetValue(symbol, out var value) || value.Shares < shares)
		{
			return false;
		}
		value.Shares -= shares;
		if (value.Shares <= 0)
		{
			Holdings.Remove(symbol);
		}
		return true;
	}

	public int GetShares(string symbol)
	{
		PortfolioEntry value;
		return Holdings.TryGetValue(symbol, out value) ? value.Shares : 0;
	}

	public float GetTotalValue(Dictionary<string, Stock> stocks)
	{
		float num = 0f;
		foreach (KeyValuePair<string, PortfolioEntry> holding in Holdings)
		{
			if (stocks.TryGetValue(holding.Key, out var value))
			{
				num += (float)holding.Value.Shares * value.Price;
			}
			else if (StockManager.ActiveIPO != null && StockManager.ActiveIPO.Symbol == holding.Key)
			{
				num += (float)holding.Value.Shares * StockManager.ActiveIPO.Price;
			}
		}
		return num;
	}

	public float GetTotalProfitLoss(Dictionary<string, Stock> stocks)
	{
		float num = 0f;
		foreach (KeyValuePair<string, PortfolioEntry> holding in Holdings)
		{
			if (stocks.TryGetValue(holding.Key, out var value))
			{
				num += holding.Value.GetProfitLoss(value.Price);
			}
			else if (StockManager.ActiveIPO != null && StockManager.ActiveIPO.Symbol == holding.Key)
			{
				num += holding.Value.GetProfitLoss(StockManager.ActiveIPO.Price);
			}
		}
		return num;
	}
}
