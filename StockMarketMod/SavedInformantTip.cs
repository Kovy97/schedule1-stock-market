namespace StockMarketMod;

public class SavedInformantTip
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
}
