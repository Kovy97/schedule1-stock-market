namespace StockMarketMod;

public class TradeRecord
{
	public string Symbol { get; set; }

	public int Shares { get; set; }

	public float Price { get; set; }

	public float Fee { get; set; }

	public bool IsBuy { get; set; }

	public int GameDay { get; set; }

	public int GameHour { get; set; }

	public TradeRecord()
	{
	}

	public TradeRecord(string symbol, int shares, float price, float fee, bool isBuy, int gameDay, int gameHour)
	{
		Symbol = symbol;
		Shares = shares;
		Price = price;
		Fee = fee;
		IsBuy = isBuy;
		GameDay = gameDay;
		GameHour = gameHour;
	}
}
