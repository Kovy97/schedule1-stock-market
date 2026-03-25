using System.Collections.Generic;

namespace StockMarketMod;

public class IPOStock
{
	public string Symbol { get; set; }

	public string CompanyName { get; set; }

	public float Price { get; set; }

	public float StartPrice { get; set; }

	public float Volatility { get; set; }

	public int RemainingHours { get; set; }

	public List<float> PriceHistory { get; set; } = new List<float>();

	public float ChangePercent => (StartPrice > 0f) ? ((Price - StartPrice) / StartPrice * 100f) : 0f;

	public bool IsUp => Price >= StartPrice;

	public IPOStock()
	{
	}

	public IPOStock(string symbol, string companyName, float price, float volatility, int durationHours)
	{
		Symbol = symbol;
		CompanyName = companyName;
		Price = price;
		StartPrice = price;
		Volatility = volatility;
		RemainingHours = durationHours;
	}
}
