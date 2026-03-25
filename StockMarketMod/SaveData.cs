using System.Collections.Generic;

namespace StockMarketMod;

public class SaveData
{
	public int SaveVersion { get; set; }

	public Dictionary<string, float> StockPrices { get; set; } = new Dictionary<string, float>();

	public Dictionary<string, float> StockTrends { get; set; } = new Dictionary<string, float>();

	public Dictionary<string, float> StockATH { get; set; } = new Dictionary<string, float>();

	public Dictionary<string, float> StockATL { get; set; } = new Dictionary<string, float>();

	public Dictionary<string, int> PortfolioShares { get; set; } = new Dictionary<string, int>();

	public Dictionary<string, float> PortfolioAvgPrices { get; set; } = new Dictionary<string, float>();

	public Dictionary<string, float> PortfolioLeverages { get; set; } = new Dictionary<string, float>();

	public bool IsNewsSubscribed { get; set; }

	public bool PushNotificationsEnabled { get; set; } = true;

	public bool NewsPopupsEnabled { get; set; } = true;

	public bool WatchlistPopupsEnabled { get; set; } = true;

	public int LastDividendDay { get; set; }

	public float TotalDividendsEarned { get; set; }

	public float TotalFeesSpent { get; set; }

	public float TotalTaxesPaid { get; set; }

	public float TotalDayTradeFees { get; set; }

	public float TotalMarginInterestPaid { get; set; }

	public float TotalLiquidationLosses { get; set; }

	public int LastMarginDay { get; set; } = -1;

	public List<string> WatchlistSymbols { get; set; } = new List<string>();

	public List<SavedNewsItem> RecentNews { get; set; } = new List<SavedNewsItem>();

	public List<SavedTradeRecord> TradeHistory { get; set; } = new List<SavedTradeRecord>();

	public List<SavedPriceAlert> PriceAlerts { get; set; } = new List<SavedPriceAlert>();

	public List<SavedActiveNewsEffect> ActiveEffects { get; set; } = new List<SavedActiveNewsEffect>();

	public int LastIPOCheckDay { get; set; }

	public SavedIPOStock ActiveIPO { get; set; }

	public List<string> ListedReserveSymbols { get; set; } = new List<string>();

	public List<string> BankruptSymbols { get; set; } = new List<string>();

	public Dictionary<string, List<float>> StockPriceHistories { get; set; } = new Dictionary<string, List<float>>();
}
