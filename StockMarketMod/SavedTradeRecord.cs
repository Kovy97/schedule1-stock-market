namespace StockMarketMod;

public class SavedTradeRecord
{
	public string Symbol { get; set; }

	public int Shares { get; set; }

	public float Price { get; set; }

	public float Fee { get; set; }

	public bool IsBuy { get; set; }

	public int GameDay { get; set; }

	public int GameHour { get; set; }
}
