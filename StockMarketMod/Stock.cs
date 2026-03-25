using System;
using System.Collections.Generic;

namespace StockMarketMod;

public class Stock
{
	public string Symbol { get; }

	public string CompanyName { get; }

	public float Price { get; set; }

	public float PreviousPrice { get; set; }

	public float Volatility { get; }

	public float Trend { get; set; }

	public List<float> PriceHistory { get; } = new List<float>();

	public float AllTimeHigh { get; set; }

	public float AllTimeLow { get; set; }

	public float DividendYield { get; set; }

	public float StartPrice { get; }

	public bool IsBankrupt { get; set; }

	public float ChangePercent => (PreviousPrice > 0f) ? ((Price - PreviousPrice) / PreviousPrice * 100f) : 0f;

	public float ChangeAbsolute => Price - PreviousPrice;

	public bool IsUp => Price >= PreviousPrice;

	public Stock(string symbol, string companyName, float startPrice, float volatility, float dividendYield = 0f)
	{
		Symbol = symbol;
		CompanyName = companyName;
		Price = startPrice;
		PreviousPrice = startPrice;
		StartPrice = startPrice;
		Volatility = volatility;
		DividendYield = dividendYield;
		Trend = 0f;
		AllTimeHigh = startPrice;
		AllTimeLow = startPrice;
		PriceHistory.Add(startPrice);
	}

	// Updates happen every 20 in-game minutes (3x per hour).
	// All per-tick values are scaled down by ~3x to preserve hourly behavior.
	public void UpdatePrice(Random rng)
	{
		if (IsBankrupt)
		{
			PreviousPrice = Price;
			Price = 0f;
			return;
		}
		PreviousPrice = Price;

		// Noise: random walk scaled by volatility
		float noise = ((float)rng.NextDouble() * 2f - 1f) * Volatility * 0.85f;

		// Clamp trend to bounds
		Trend = MathF.Max(-15f, MathF.Min(15f, Trend));

		// Trend contribution per tick
		float trendContrib = Trend * 0.005f;

		// Mean reversion: scales quadratically with divergence for stronger pull at extremes
		float divergence = (StartPrice - Price) / StartPrice;
		float meanRevert = divergence * MathF.Abs(divergence) * 0.08f;

		// Volatility compensation: counteracts the multiplicative downward bias
		// A symmetric ±V% random walk loses V²/2 per step on average — add it back
		float volCompensation = Volatility * Volatility * 0.85f * 0.85f * 0.5f;

		float change = noise + trendContrib + meanRevert + volCompensation;
		Price = Price * (1f + change);

		// Price floor at 15% of start price (prevents penny stock death spiral)
		float priceFloor = StartPrice * 0.15f;
		float priceCeil = StartPrice * 10f;
		Price = MathF.Max(priceFloor, MathF.Min(priceCeil, Price));
		Price = MathF.Round(Price, 2);

		if (Price > AllTimeHigh)
		{
			AllTimeHigh = Price;
		}
		if (Price < AllTimeLow)
		{
			AllTimeLow = Price;
		}
		PriceHistory.Add(Price);
		// 2016 ticks = 4 weeks × 7 days × 24h × 3 ticks/hour
		if (PriceHistory.Count > 2016)
		{
			PriceHistory.RemoveAt(0);
		}
		// Trend decay: slower so news impact lasts longer
		Trend *= 0.985f;
	}
}
