using System.Collections.Generic;

namespace StockMarketMod;

public class RivalTrader
{
	public string Name { get; set; }

	public string Style { get; set; }

	public float Cash { get; set; }

	public float StartingCash { get; set; }

	public Dictionary<string, int> Holdings { get; set; } = new Dictionary<string, int>();

	public RivalTrader()
	{
	}

	public RivalTrader(string name, string style, float cash)
	{
		Name = name;
		Style = style;
		Cash = cash;
		StartingCash = cash;
	}
}
