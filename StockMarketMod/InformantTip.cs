namespace StockMarketMod;

public class InformantTip
{
	public string InformantName { get; set; }

	public string Symbol { get; set; }

	public string TeaseText { get; set; }

	public string RevealText { get; set; }

	public float Cost { get; set; }

	public bool IsUnlocked { get; set; }

	public bool IsBullish { get; set; }

	public float TrendStrength { get; set; }

	public int DurationHours { get; set; }

	public float Reliability { get; set; }

	public bool WasAccurate { get; set; }

	public string ReliabilityLabel
	{
		get
		{
			float reliability = Reliability;
			string result = ((reliability >= 0.8f) ? "Trusted" : ((reliability >= 0.65f) ? "Reliable" : ((!(reliability >= 0.5f)) ? "Shady" : "Unverified")));
			return result;
		}
	}

	public string ReliabilityColor
	{
		get
		{
			float reliability = Reliability;
			string result = ((reliability >= 0.8f) ? "00C878" : ((reliability >= 0.65f) ? "E6D040" : ((!(reliability >= 0.5f)) ? "E64050" : "E6A040")));
			return result;
		}
	}

	public InformantTip()
	{
	}

	public InformantTip(string informantName, string symbol, string teaseText, string revealText, float cost, bool isBullish, float trendStrength, int durationHours, float reliability)
	{
		InformantName = informantName;
		Symbol = symbol;
		TeaseText = teaseText;
		RevealText = revealText;
		Cost = cost;
		IsBullish = isBullish;
		TrendStrength = trendStrength;
		DurationHours = durationHours;
		Reliability = reliability;
		IsUnlocked = false;
		WasAccurate = true;
	}
}
