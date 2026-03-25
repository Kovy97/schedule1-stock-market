using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Il2CppScheduleOne.Persistence;
using MelonLoader.Utils;
using S1API.GameTime;
using S1API.Money;

namespace StockMarketMod;

public static class StockManager
{
	private static int _lastIPOCheckDay = -1;

	public const float TRADE_FEE_PERCENT = 0.015f;

	public const int SAVE_VERSION = 10;
	public const int TICKS_PER_HOUR = 3;
	public const int MINUTES_PER_TICK = 20;

	private static Random _rng;

	private static bool _isDirty;

	private static int _lastDividendDay = -1;

	private static int _lastRivalRecoveryDay = -1;

	private static readonly Dictionary<string, string[]> Sectors = new Dictionary<string, string[]>
	{
		{ "Substance", new string[] { "HYL", "GRN", "DLV" } },
		{ "Property", new string[] { "MCR", "NVD" } },
		{ "Luxury", new string[] { "BLU", "CRB" } },
		{ "Penny", new string[] { "PPR", "SWP" } },
		{ "Tech", new string[] { "APEX", "SYNC", "DATA", "CHIP", "NEON", "BYTE" } },
		{ "Energy", new string[] { "COAL", "WIND", "FUEL", "NUKE", "VOLT" } },
		{ "Healthcare", new string[] { "CURE", "PILL", "ROBO", "GENE", "VAXX" } },
		{ "Consumer", new string[] { "MALL", "FOOD", "SHOP", "BREW", "DRIP" } },
		{ "Media", new string[] { "FILM", "MEME", "STRM", "BUZZ" } },
		{ "Finance", new string[] { "BANK", "COIN", "SAFE", "LEND" } },
		{ "Industrial", new string[] { "BOLT", "HAUL", "WELD", "GEAR" } },
		{ "Transport", new string[] { "WING", "SHIP", "RIDE" } },
		{ "Agriculture", new string[] { "FARM", "FERT", "GRUB" } },
		{ "Defense", new string[] { "HAWK", "SPYR", "TANK" } },
		{ "Crypto", new string[] { "DOGE", "MOON", "RUGP" } },
	};

	public static readonly Dictionary<string, string> CompanyDescriptions = new Dictionary<string, string>
	{
		{ "PPR", "Shady fintech startup. Payday loans, crypto, 'no questions asked' transfers. Penny stock, extreme volatility. PUMP & DUMP TARGET." },
		{ "SWP", "Budget streetwear from a garage to malls nationwide. Hype-driven penny stock. PUMP & DUMP TARGET." },
		{ "GRN", "Organic herbs & high-yield growing. Benefits from legalization. Correlated with HYL, DLV (Substance sector)." },
		{ "DLV", "Vape & smoke shop franchise. Strong brand, regulatory risk. Correlated with HYL, GRN (Substance sector)." },
		{ "MCR", "Highway motel chain. Steady occupancy. Dividend payer. Correlated with NVD (Property sector)." },
		{ "HYL", "Chemical manufacturing. Government contracts. FDA-dependent. Correlated with GRN, DLV (Substance sector)." },
		{ "NVD", "Real estate developer. Tied to interest rates. Dividend payer. Correlated with MCR (Property sector)." },
		{ "CRB", "Luxury Caribbean cruises. Premium pricing. Correlated with BLU (Luxury sector)." },
		{ "BLU", "High-end luxury brand. Celebrity-driven. Correlated with CRB (Luxury sector)." },
		{ "PHX", "Defense contractor. Pentagon contracts. Safest stock. Highest dividend. Independent sector." },
		// Tech
		{ "APEX", "Indie game publisher turned AAA studio. Volatile, hype-driven. Tech sector." },
		{ "SYNC", "Enterprise cybersecurity. Booms after every data breach. Steady grower. Tech sector." },
		{ "DATA", "Cloud analytics platform. SaaS darling. Moderate dividend. Tech sector." },
		{ "CHIP", "Semiconductor foundry. Supply chain bottlenecks = price spikes. Tech sector." },
		{ "NEON", "Social media platform for Gen-Z. Ad revenue rollercoaster. Tech sector." },
		{ "BYTE", "AI startup. Promises everything, delivers hype. No profit yet. Tech sector." },
		// Energy
		{ "COAL", "Old-school coal mining. High dividend, ESG controversy. Energy sector." },
		{ "WIND", "Wind farm operator. Government subsidies keep it alive. Energy sector." },
		{ "FUEL", "Oil refinery chain. Tied to crude prices. Solid dividend. Energy sector." },
		{ "NUKE", "Nuclear energy startup. Long-term play, regulatory headaches. Energy sector." },
		{ "VOLT", "Battery tech manufacturer. EV boom beneficiary. Energy sector." },
		// Healthcare
		{ "CURE", "Biotech vaccine company. FDA roulette. Massive swings. Healthcare sector." },
		{ "PILL", "Traditional pharma giant. Patent cliff risk. Dividend payer. Healthcare sector." },
		{ "ROBO", "Surgical robot manufacturer. Premium pricing, hospital contracts. Healthcare sector." },
		{ "GENE", "Genetic testing startup. Privacy controversies. High growth. Healthcare sector." },
		{ "VAXX", "Pandemic preparedness company. Spikes on health scares. Healthcare sector." },
		// Consumer
		{ "MALL", "Shopping center REIT. Brick-and-mortar survivor. Dividend play. Consumer sector." },
		{ "FOOD", "Fast-food franchise empire. Recession-proof comfort food. Consumer sector." },
		{ "SHOP", "E-commerce disruptor. Burns cash for market share. Consumer sector." },
		{ "BREW", "Craft brewery chain. Hipster favorite. Seasonal demand. Consumer sector." },
		{ "DRIP", "Streetwear brand. Drop culture hype machine. Consumer sector." },
		// Media
		{ "FILM", "Movie studio. Box office roulette. Streaming pivot. Media sector." },
		{ "MEME", "Influencer holding company. Viral or worthless. Media sector." },
		{ "STRM", "Streaming platform. Subscriber wars. Content spending arms race. Media sector." },
		{ "BUZZ", "Digital news network. Ad revenue dependent. Clickbait factory. Media sector." },
		// Finance
		{ "BANK", "Regional bank chain. Interest rate sensitive. Steady dividend. Finance sector." },
		{ "COIN", "Crypto exchange. Volume-dependent. Regulatory target. Finance sector." },
		{ "SAFE", "Insurance conglomerate. Boring but profitable. High dividend. Finance sector." },
		{ "LEND", "Fintech lending platform. Disrupting banks. Growth play. Finance sector." },
		// Industrial
		{ "BOLT", "Aerospace component manufacturer. Defense adjacent. Industrial sector." },
		{ "HAUL", "Logistics and freight network. E-commerce backbone. Industrial sector." },
		{ "WELD", "Construction materials supplier. Housing market dependent. Industrial sector." },
		{ "GEAR", "Industrial automation. Robot arms for factories. Industrial sector." },
		// Transport
		{ "WING", "Budget airline. Fuel costs make or break it. Transport sector." },
		{ "SHIP", "Container shipping company. Global trade bellwether. Transport sector." },
		{ "RIDE", "Ride-sharing platform. Still burning cash. Transport sector." },
		// Agriculture
		{ "FARM", "Industrial farming conglomerate. Commodity prices. Agriculture sector." },
		{ "FERT", "Fertilizer manufacturer. Seasonal demand spikes. Agriculture sector." },
		{ "GRUB", "Food processing company. From farm to shelf. Agriculture sector." },
		// Defense
		{ "HAWK", "Drone manufacturer. Military contracts. Defense sector." },
		{ "SPYR", "Surveillance tech company. Government deals. Privacy backlash. Defense sector." },
		{ "TANK", "Armored vehicle manufacturer. War = profits. Defense sector." },
		// Crypto/Speculative
		{ "DOGE", "Meme coin mining operation. Pure gambling. PUMP & DUMP TARGET. Crypto sector." },
		{ "MOON", "DeFi yield farming platform. Ponzi vibes. Crypto sector." },
		{ "RUGP", "NFT marketplace. 'Trust us bro.' EXTREME RISK. Crypto sector." }
	};

	private static readonly string[][] IPOPool = new string[8][]
	{
		new string[3] { "WLD", "Weedlands Corp", "Cannabis tourism startup" },
		new string[3] { "SKY", "SkyHigh Airlines", "Budget airline for 'special cargo'" },
		new string[3] { "DRK", "DarkNet Solutions", "Anonymous payment processor" },
		new string[3] { "ZAP", "ZapChain Crypto", "Blockchain-based escrow service" },
		new string[3] { "FRZ", "FrozenFresh Logistics", "Cold storage & transport" },
		new string[3] { "NIT", "NiteOwl Security", "Nightclub security firm" },
		new string[3] { "RKT", "Rocket Delivery Co", "Same-day delivery for 'anything'" },
		new string[3] { "VLT", "Vault Storage Inc", "Secure storage solutions" }
	};

	private static readonly (string Symbol, string Name, string Desc, string Sector, float Price, float Vol, float Div, int Supply)[] ReservePool = new[]
	{
		// Substance
		("MDF", "MudFlat Distillery", "Backwoods moonshine operation gone legal. High margins, regulatory risk.", "Substance", 18f, 0.06f, 0f, 25000),
		("TCH", "TeraChem Labs", "Research chemical manufacturer. Government contracts & gray market.", "Substance", 35f, 0.05f, 0.003f, 18000),
		("KLR", "Killer Kush Gardens", "Industrial-scale cannabis cultivation. Legalization play.", "Substance", 12f, 0.07f, 0f, 35000),
		("VPR", "Vapor Kingdom", "Vape hardware & liquid manufacturer. Youth market controversy.", "Substance", 8f, 0.08f, 0f, 40000),
		// Property
		("BRK", "BrickHouse Properties", "Affordable housing developer. Steady rental income.", "Property", 40f, 0.03f, 0.005f, 20000),
		("SLT", "Saltlake Holdings", "Commercial real estate in suburban areas.", "Property", 55f, 0.025f, 0.004f, 15000),
		("HVN", "Haven Estates", "Luxury condo developer. Premium market exposure.", "Property", 75f, 0.04f, 0.006f, 10000),
		// Luxury
		("DIM", "Diamond Mile Fashion", "High-end streetwear brand. Celebrity endorsements.", "Luxury", 85f, 0.045f, 0f, 12000),
		("VLV", "Velvet Lounge Group", "Nightclub & bar chain. Nightlife economy.", "Luxury", 50f, 0.05f, 0f, 18000),
		("ROY", "Royal Imports", "Exotic luxury car importer. Niche market.", "Luxury", 110f, 0.04f, 0.003f, 8000),
		// Penny
		("BZZ", "BuzzCoin Exchange", "Sketchy crypto exchange. Extreme volatility. PUMP & DUMP TARGET.", "Penny", 4f, 0.09f, 0f, 60000),
		("SNK", "Sneaker Flip Co", "Resale marketplace startup. Hype-driven.", "Penny", 7f, 0.08f, 0f, 45000),
		("MLT", "MeltDown Ice Cream", "Food truck franchise. Seasonal business.", "Penny", 5.5f, 0.07f, 0f, 50000),
		("WRK", "WorkAroundIt LLC", "Gig economy platform. Legal gray area.", "Penny", 3.5f, 0.09f, 0f, 55000),
		// Independent
		("IRN", "Iron Gate Security", "Private military contractor. Government deals.", null, 130f, 0.03f, 0.007f, 8000),
		("MED", "MediQuick Urgent Care", "Walk-in clinic chain. Recession-proof.", null, 90f, 0.035f, 0.004f, 12000),
		("LOG", "LogiTrack Freight", "Long-haul trucking fleet. Infrastructure play.", null, 42f, 0.03f, 0.004f, 22000),
		("NXS", "NexusTech AI", "AI startup. High growth, no profit yet.", null, 65f, 0.06f, 0f, 15000),
		("QBT", "QuBit Computing", "Quantum computing R&D. Speculative.", null, 200f, 0.055f, 0f, 6000),
		("CYB", "CyberVault Systems", "Cybersecurity services. Data breach boom.", null, 48f, 0.04f, 0.003f, 20000),
		// === NEW STOCKS - Big Immersion Expansion v3.0 ===
		// Tech
		("APEX", "Apex Games Interactive", "Indie game publisher turned AAA studio.", "Tech", 38f, 0.06f, 0f, 22000),
		("SYNC", "SyncShield Cybersecurity", "Enterprise cybersecurity provider.", "Tech", 72f, 0.04f, 0.003f, 14000),
		("DATA", "DataVault Cloud", "Cloud analytics SaaS platform.", "Tech", 55f, 0.05f, 0.002f, 16000),
		("CHIP", "ChipForge Semiconductors", "Semiconductor foundry. Supply chain king.", "Tech", 145f, 0.045f, 0.004f, 8000),
		("NEON", "NeonFeed Social", "Gen-Z social media platform.", "Tech", 25f, 0.07f, 0f, 30000),
		("BYTE", "ByteStorm AI", "AI startup. All hype, no profit.", "Tech", 82f, 0.065f, 0f, 12000),
		// Energy
		("COAL", "BlackRock Mining Corp", "Old-school coal mining. ESG controversy.", "Energy", 32f, 0.04f, 0.008f, 20000),
		("WIND", "GreenWind Renewables", "Wind farm operator. Subsidy dependent.", "Energy", 48f, 0.055f, 0.002f, 18000),
		("FUEL", "PetroPeak Refining", "Oil refinery. Tied to crude prices.", "Energy", 67f, 0.05f, 0.006f, 14000),
		("NUKE", "AtomCore Energy", "Nuclear power startup. Regulatory maze.", "Energy", 95f, 0.04f, 0.003f, 10000),
		("VOLT", "VoltDrive Batteries", "EV battery manufacturer.", "Energy", 58f, 0.055f, 0f, 16000),
		// Healthcare
		("CURE", "CureTech Biomedical", "Biotech vaccine company. FDA roulette.", "Healthcare", 85f, 0.07f, 0f, 12000),
		("PILL", "PharmaCore Industries", "Traditional pharma giant.", "Healthcare", 110f, 0.035f, 0.005f, 9000),
		("ROBO", "MediBot Surgical", "Surgical robot manufacturer.", "Healthcare", 175f, 0.05f, 0f, 6000),
		("GENE", "GeneKey Diagnostics", "Genetic testing startup.", "Healthcare", 42f, 0.06f, 0f, 20000),
		("VAXX", "PandemicShield Corp", "Pandemic preparedness. Spikes on scares.", "Healthcare", 65f, 0.055f, 0.002f, 15000),
		// Consumer
		("MALL", "MegaMall Holdings", "Shopping center REIT. Dividend play.", "Consumer", 42f, 0.035f, 0.006f, 20000),
		("FOOD", "FastFeast Restaurants", "Fast-food empire. Recession-proof.", "Consumer", 28f, 0.05f, 0.003f, 25000),
		("SHOP", "QuickCart Commerce", "E-commerce disruptor.", "Consumer", 58f, 0.06f, 0f, 16000),
		("BREW", "HopHead Breweries", "Craft brewery chain. Hipster favorite.", "Consumer", 22f, 0.05f, 0.002f, 28000),
		("DRIP", "DripDrop Streetwear", "Hype streetwear brand. Drop culture.", "Consumer", 15f, 0.075f, 0f, 35000),
		// Media
		("FILM", "DreamFrame Studios", "Movie studio. Box office roulette.", "Media", 65f, 0.055f, 0.002f, 14000),
		("MEME", "ViralVentures Media", "Influencer holding company.", "Media", 12f, 0.085f, 0f, 40000),
		("STRM", "StreamKing Platform", "Streaming service. Subscriber wars.", "Media", 48f, 0.05f, 0f, 18000),
		("BUZZ", "BuzzFeed Digital", "Digital news. Clickbait factory.", "Media", 8f, 0.07f, 0f, 45000),
		// Finance
		("BANK", "FirstNational Bancorp", "Regional bank chain. Rate sensitive.", "Finance", 75f, 0.03f, 0.006f, 12000),
		("COIN", "CoinVault Exchange", "Crypto exchange. Volume dependent.", "Finance", 35f, 0.07f, 0f, 22000),
		("SAFE", "SafeHaven Insurance", "Insurance conglomerate. Boring profit.", "Finance", 120f, 0.025f, 0.007f, 8000),
		("LEND", "QuickLend Fintech", "P2P lending platform.", "Finance", 28f, 0.06f, 0f, 25000),
		// Industrial
		("BOLT", "BoltAero Components", "Aerospace parts manufacturer.", "Industrial", 88f, 0.035f, 0.004f, 10000),
		("HAUL", "HaulMaster Logistics", "Freight and logistics network.", "Industrial", 52f, 0.03f, 0.004f, 16000),
		("WELD", "SteelForge Materials", "Construction materials supplier.", "Industrial", 38f, 0.04f, 0.005f, 20000),
		("GEAR", "AutoGear Robotics", "Factory automation systems.", "Industrial", 95f, 0.04f, 0.003f, 10000),
		// Transport
		("WING", "SkyBudget Airlines", "Ultra-low-cost carrier.", "Transport", 22f, 0.055f, 0f, 30000),
		("SHIP", "DeepSea Shipping Co", "Container shipping. Trade bellwether.", "Transport", 68f, 0.04f, 0.005f, 14000),
		("RIDE", "ZipRide Mobility", "Ride-sharing platform. Cash burner.", "Transport", 18f, 0.06f, 0f, 35000),
		// Agriculture
		("FARM", "HarvestKing Agri", "Industrial farming conglomerate.", "Agriculture", 45f, 0.04f, 0.005f, 18000),
		("FERT", "GrowMax Fertilizers", "Fertilizer manufacturer. Seasonal.", "Agriculture", 32f, 0.045f, 0.004f, 22000),
		("GRUB", "FarmToFork Processing", "Food processing. Commodity play.", "Agriculture", 28f, 0.04f, 0.003f, 25000),
		// Defense (expanded)
		("HAWK", "HawkEye Drones", "Military drone manufacturer.", "Defense", 135f, 0.03f, 0.006f, 8000),
		("SPYR", "SpyderTech Surveillance", "Surveillance tech. Government deals.", "Defense", 98f, 0.035f, 0.005f, 10000),
		("TANK", "IronClad Vehicles", "Armored vehicle manufacturer.", "Defense", 185f, 0.025f, 0.008f, 6000),
		// Crypto/Speculative
		("DOGE", "DogeHash Mining", "Meme coin mining rig farm. PUMP TARGET.", "Crypto", 5f, 0.09f, 0f, 50000),
		("MOON", "MoonYield DeFi", "DeFi yield farming. Ponzi adjacent.", "Crypto", 8f, 0.085f, 0f, 45000),
		("RUGP", "RugPull NFT Market", "NFT marketplace. Trust issues.", "Crypto", 3f, 0.09f, 0f, 60000),
	};

	private static List<string> _listedReserveSymbols = new List<string>();
	public const int MIN_ACTIVE_STOCKS = 16;
	public const int MAX_ACTIVE_STOCKS = 30;

	public static int ActiveStockCount => Stocks.Values.Count(s => !s.IsBankrupt);

	public static Dictionary<string, Stock> Stocks { get; private set; } = new Dictionary<string, Stock>();

	public static Portfolio PlayerPortfolio { get; private set; } = new Portfolio();

	public static List<ActiveNewsEffect> ActiveEffects { get; private set; } = new List<ActiveNewsEffect>();

	public static List<PublishedNews> NewsFeed { get; private set; } = new List<PublishedNews>();

	public static List<TradeRecord> TradeHistory { get; private set; } = new List<TradeRecord>();

	public static HashSet<string> Watchlist { get; private set; } = new HashSet<string>();

	public static List<string> Notifications { get; private set; } = new List<string>();

	public static bool NewsPopupsEnabled { get; set; } = true;
	public static bool WatchlistPopupsEnabled { get; set; } = true;

	public static List<float> PortfolioValueHistory { get; private set; } = new List<float>();

	public static List<PriceAlert> PriceAlerts { get; private set; } = new List<PriceAlert>();

	public static List<RivalTrader> RivalTraders { get; private set; } = new List<RivalTrader>();

	public static IPOStock ActiveIPO { get; private set; } = null;

	public static bool IsNewsSubscribed { get; set; } = false;

	public static string LastMarketNews { get; set; } = "Market is open.";

	public static bool IsMarketOpen { get; private set; } = true;

	public static bool DebugFastMode { get; set; } = false;

	public static float TotalDividendsEarned { get; set; } = 0f;

	public static float TotalFeesSpent { get; set; } = 0f;

	public static float TotalTaxesPaid { get; set; } = 0f;
	public static float TotalDayTradeFees { get; set; } = 0f;
	public const float CAPITAL_GAINS_TAX = 0.15f;
	public const float DAY_TRADE_FEE = 0.03f;

	// Leverage balance: liquidation threshold + daily margin interest
	public const float LEVERAGE_LIQUIDATION_THRESHOLD = 0.80f; // Liquidate when loss >= 80% of investment
	public const float MARGIN_INTEREST_3X = 0.005f;  // 0.5% per day on position value
	public const float MARGIN_INTEREST_5X = 0.01f;   // 1.0% per day on position value
	public static float TotalMarginInterestPaid { get; set; } = 0f;
	public static float TotalLiquidationLosses { get; set; } = 0f;
	private static int _lastMarginDay = -1;
	private static Dictionary<string, int> _lastBuyDay = new Dictionary<string, int>();
	private static Dictionary<string, int> _totalShareSupply = new Dictionary<string, int>();

	private static string _cachedGameFolderPath;
	private static bool _saveDirCreated;

	private static string? SaveFilePath
	{
		get
		{
			try
			{
				if (string.IsNullOrEmpty(_cachedGameFolderPath))
					_cachedGameFolderPath = LoadManager.Instance?.LoadedGameFolderPath;

				if (!string.IsNullOrEmpty(_cachedGameFolderPath))
				{
					string modFolder = Path.Combine(_cachedGameFolderPath, "Modded", "TheHighExchange");
					if (!_saveDirCreated)
					{
						Directory.CreateDirectory(modFolder);
						_saveDirCreated = true;
					}
					return Path.Combine(modFolder, "save.json");
				}
			}
			catch (Exception ex)
			{
				StockMarketMelon.Log.Warning($"SaveFilePath error: {ex.Message}");
			}
			StockMarketMelon.Log.Warning("Save path unavailable — LoadManager not ready yet.");
			return null;
		}
	}

	private static string GetSector(string symbol)
	{
		foreach (KeyValuePair<string, string[]> sector in Sectors)
		{
			if (sector.Value.Contains(symbol))
			{
				return sector.Key;
			}
		}
		return null;
	}

	private static string[] GetSectorPeers(string symbol)
	{
		string sector = GetSector(symbol);
		if (sector == null)
		{
			return Array.Empty<string>();
		}
		return Sectors[sector].Where((string s) => s != symbol).ToArray();
	}

	public static void Initialize()
	{
		_rng = new Random();
		Stocks["PPR"] = new Stock("PPR", "Paper Trail Financial", 6.5f, 0.08f);
		Stocks["SWP"] = new Stock("SWP", "Sweatpants Supply Co", 9.25f, 0.07f);
		Stocks["GRN"] = new Stock("GRN", "Green Thumb Agri", 15.75f, 0.06f);
		Stocks["DLV"] = new Stock("DLV", "DeliVape Industries", 22f, 0.05f);
		Stocks["MCR"] = new Stock("MCR", "Motel Corp Realty", 28.5f, 0.025f, 0.008f);
		Stocks["HYL"] = new Stock("HYL", "Hyland Chemicals", 45f, 0.04f, 0.005f);
		Stocks["NVD"] = new Stock("NVD", "Northville Dev", 62f, 0.03f, 0.006f);
		Stocks["CRB"] = new Stock("CRB", "Caribana Cruises", 95f, 0.035f, 0.003f);
		Stocks["BLU"] = new Stock("BLU", "Bleuball Luxury", 120f, 0.05f, 0.004f);
		Stocks["PHX"] = new Stock("PHX", "Phoenix Defense Corp", 248f, 0.02f, 0.01f);
		// Initialize share supply (limited shares available)
		_totalShareSupply["PPR"] = 50000;
		_totalShareSupply["SWP"] = 40000;
		_totalShareSupply["GRN"] = 30000;
		_totalShareSupply["DLV"] = 25000;
		_totalShareSupply["MCR"] = 20000;
		_totalShareSupply["HYL"] = 15000;
		_totalShareSupply["NVD"] = 12000;
		_totalShareSupply["CRB"] = 10000;
		_totalShareSupply["BLU"] = 8000;
		_totalShareSupply["PHX"] = 5000;
		RivalTraders.Add(new RivalTrader("BigShark", "BluechipWhale", 50000f));
		RivalTraders.Add(new RivalTrader("PennyKing", "PennyGambler", 8000f));
		RivalTraders.Add(new RivalTrader("SteadyEddie", "Conservative", 25000f));
		// NOTE: Don't LoadState() here — LoadManager isn't ready yet.
		// State is loaded in ReloadState() from OnSceneWasLoaded.
		StockMarketMelon.Log.Msg($"StockManager initialized with {Stocks.Count} stocks");
	}

	public static int GetAvailableShares(string symbol)
	{
		if (!_totalShareSupply.TryGetValue(symbol, out int total)) return 99999;
		int playerOwned = PlayerPortfolio.GetShares(symbol);
		int rivalOwned = 0;
		foreach (var rival in RivalTraders)
			rivalOwned += rival.Holdings.GetValueOrDefault(symbol, 0);
		return Math.Max(0, total - playerOwned - rivalOwned);
	}

	public static void CheckMarketHours()
	{
		int currentTime = TimeManager.CurrentTime;
		bool isMarketOpen = IsMarketOpen;
		IsMarketOpen = currentTime >= 800 && currentTime < 2200;
		if (!IsMarketOpen && isMarketOpen)
		{
			LastMarketNews = "Market closed. Opens at 8:00 AM.";
		}
		else if (IsMarketOpen && !isMarketOpen)
		{
			LastMarketNews = "Market is now open!";
		}
	}

	public static void UpdatePrices()
	{
		if (!IsMarketOpen)
		{
			return;
		}
		// Effects still use "hours" for duration, but are applied per tick (3x/hr).
		// TrendPerHour is divided by TICKS_PER_HOUR for per-tick application.
		// Delay/Remaining counters tick down by 1 per tick (so multiply durations by 3 when creating).
		Dictionary<string, float> accumulatedTrend = new Dictionary<string, float>();
		for (int num = ActiveEffects.Count - 1; num >= 0; num--)
		{
			ActiveNewsEffect activeNewsEffect = ActiveEffects[num];
			if (activeNewsEffect.DelayHours > 0)
			{
				activeNewsEffect.DelayHours--;
			}
			else
			{
				if (Stocks.TryGetValue(activeNewsEffect.Symbol, out var value))
				{
					accumulatedTrend.TryGetValue(activeNewsEffect.Symbol, out float current);
					// Apply 1/2 of TrendPerHour per tick for stronger news impact
					accumulatedTrend[activeNewsEffect.Symbol] = current + activeNewsEffect.TrendPerHour / 2f;
				}
				activeNewsEffect.RemainingHours--;
				if (activeNewsEffect.RemainingHours <= 0)
				{
					ActiveEffects.RemoveAt(num);
				}
			}
		}
		foreach (KeyValuePair<string, float> kvp in accumulatedTrend)
		{
			if (Stocks.TryGetValue(kvp.Key, out var stock))
			{
				float clampedEffect = Math.Clamp(kvp.Value, -8f, 8f);
				stock.Trend += clampedEffect;
			}
		}
		foreach (Stock value3 in Stocks.Values)
		{
			value3.UpdatePrice(_rng);
		}
		// Leverage liquidation check: auto-sell positions that lost too much
		CheckLeverageLiquidations();
		// Daily margin interest for leveraged positions
		CheckMarginInterest();
		if (PlayerPortfolio.Holdings.Count > 0)
		{
			float totalValue = PlayerPortfolio.GetTotalValue(Stocks);
			PortfolioValueHistory.Add(totalValue);
			if (PortfolioValueHistory.Count > 144)  // 48h × 3 ticks/hr
			{
				PortfolioValueHistory.RemoveAt(0);
			}
		}
		// Event probabilities — "Exciting Markets" balance
		foreach (Stock value4 in Stocks.Values)
		{
			if (value4.IsBankrupt) continue;
			if (_rng.NextDouble() < 0.03)  // 3% per tick — frequent news
			{
				GenerateNewsForStock(value4.Symbol);
			}
		}
		if (_rng.NextDouble() < 0.01)  // 1% per tick — regular global events
		{
			GenerateMarketWideNews();
		}
		if (_rng.NextDouble() < 0.005)  // 0.5% per tick — crashes/rallies happen
		{
			TriggerCrashOrRally();
		}
		if (_rng.NextDouble() < 0.01)  // 1% per tick — pump&dumps are exciting
		{
			TriggerPumpAndDump();
		}
		if (_rng.NextDouble() < 0.0005)  // 0.05% per tick — rare but real
		{
			TriggerBlackSwan();
		}
		if (_rng.NextDouble() < 0.0002)  // 0.02% per tick — very rare
		{
			TriggerBankruptcy();
		}
		if (_rng.NextDouble() < 0.0002)  // 0.02% per tick — positive counterpart to bankruptcy
		{
			TriggerAcquisitionBoom();
		}
		if (_rng.NextDouble() < 0.02)  // 2% per tick — lots of rumors
		{
			GenerateInsiderRumor();
		}
		// SimulateRivalTraders(); // Disabled — disrupts natural market flow
		UpdateIPO();
		CheckPriceAlerts();
		CheckMarketBalance();
		// Large price change notifications — only for watchlisted stocks
		if (WatchlistPopupsEnabled)
		{
			foreach (Stock value5 in Stocks.Values)
			{
				if (MathF.Abs(value5.ChangePercent) > 5f && Watchlist.Contains(value5.Symbol))
				{
					string value2 = (value5.IsUp ? "up" : "down");
					AddNotification($"{value5.Symbol} is {value2} {value5.ChangePercent:F1}%!");
				}
			}
		}
		// Watchlist push notifications — show price updates for favorited stocks
		if (WatchlistPopupsEnabled && NotificationOverlay.Enabled && Watchlist.Count > 0)
		{
			try
			{
				foreach (string wSym in Watchlist)
				{
					if (Stocks.TryGetValue(wSym, out var wStock) && !wStock.IsBankrupt)
					{
						string wSign = wStock.IsUp ? "+" : "";
						string wMsg = $"★ {wSym}: ${wStock.Price:N2} ({wSign}{wStock.ChangePercent:F1}%)";
						if (wStock.IsUp)
							KowyxUI.Toast.Success(wMsg);
						else
							KowyxUI.Toast.Error(wMsg);
					}
				}
			}
			catch { }
		}
		_isDirty = true;
	}

	public static void CatchUpSkippedTicks(int ticks)
	{
		if (ticks <= 0)
		{
			return;
		}
		ticks = Math.Min(ticks, 72);  // max 24 hours × 3 ticks
		int hours = ticks;  // variable name kept for minimal downstream changes
		for (int i = 0; i < hours; i++)
		{
			for (int num = ActiveEffects.Count - 1; num >= 0; num--)
			{
				ActiveNewsEffect activeNewsEffect = ActiveEffects[num];
				if (activeNewsEffect.DelayHours > 0)
				{
					activeNewsEffect.DelayHours--;
				}
				else
				{
					if (Stocks.TryGetValue(activeNewsEffect.Symbol, out var value))
					{
						value.Trend += activeNewsEffect.TrendPerHour;
					}
					activeNewsEffect.RemainingHours--;
					if (activeNewsEffect.RemainingHours <= 0)
					{
						ActiveEffects.RemoveAt(num);
					}
				}
			}
			if (IsMarketOpen)
			{
				foreach (Stock value2 in Stocks.Values)
				{
					value2.UpdatePrice(_rng);
				}
				if (ActiveIPO == null)
				{
					continue;
				}
				ActiveIPO.RemainingHours--;
				if (ActiveIPO.RemainingHours > 0)
				{
					continue;
				}
				int shares = PlayerPortfolio.GetShares(ActiveIPO.Symbol);
				if (shares > 0)
				{
					PortfolioEntry portfolioEntry = PlayerPortfolio.Holdings[ActiveIPO.Symbol];
					float sellValue = portfolioEntry.GetSellValue(ActiveIPO.Price, shares);
					float fee = MathF.Round(MathF.Abs(sellValue) * TRADE_FEE_PERCENT, 2);
					float netValue = sellValue - fee;
					if (netValue > 0f)
					{
						Money.CreateOnlineTransaction("IPO END " + ActiveIPO.Symbol, netValue, 1f, "IPO delisted: " + ActiveIPO.CompanyName);
					}
					else
					{
						StockMarketMelon.Log.Msg($"IPO {ActiveIPO.Symbol} delisted with zero value. {shares} shares lost.");
					}
					TotalFeesSpent += fee;
					PlayerPortfolio.Holdings.Remove(ActiveIPO.Symbol);
					AddNotification($"IPO {ActiveIPO.Symbol} delisted during sleep. {shares} shares sold at ${ActiveIPO.Price:N2} (fee: ${fee:N2}).");
				}
				ActiveIPO = null;
				_isDirty = true;
			}
		}
		StockMarketMelon.Log.Msg($"Caught up {hours} skipped hours.");
	}

	private static void TriggerPumpAndDump()
	{
		// Pump & Dump targets: Penny stocks + Crypto
		string[] pumpTargets = new string[] { "PPR", "SWP", "BZZ", "DOGE", "MOON", "RUGP", "MEME" };
		// Filter to only active stocks
		var activePumpTargets = pumpTargets.Where(s => Stocks.ContainsKey(s) && !Stocks[s].IsBankrupt).ToArray();
		if (activePumpTargets.Length == 0) return;
		string text = activePumpTargets[_rng.Next(activePumpTargets.Length)];
		if (Stocks.TryGetValue(text, out var value))
		{
			int gameHour = 0;
			int gameDay = 0;
			try
			{
				gameHour = TimeManager.CurrentTime / 100;
				gameDay = TimeManager.ElapsedDays;
			}
			catch (Exception ex)
			{
				StockMarketMelon.Log.Warning($"Pump and dump TimeManager access failed: {ex.Message}");
			}
			int num = _rng.Next(4, 9);
			float num2 = 3f + (float)_rng.NextDouble() * 3f;
			float trendPerHour = num2 / (float)num;
			string[] array2 = new string[5]
			{
				"ALERT: Anonymous group buying massive " + text + " positions!",
				"Social media frenzy: '" + text + " TO THE MOON' trending everywhere!",
				"Mysterious investor accumulating " + value.CompanyName + " shares aggressively!",
				"Forum buzz: Insiders say " + text + " has 'huge announcement coming'!",
				"Retail traders pile into " + text + " on viral tip!"
			};
			string text2 = array2[_rng.Next(array2.Length)];
			AddActiveEffect(new ActiveNewsEffect(text, text2, trendPerHour, num));
			NewsFeed.Insert(0, new PublishedNews(text, value.CompanyName, text2, NewsImpact.VeryBullish, gameHour, gameDay));
			int num3 = _rng.Next(2, 5);
			float num4 = num2 * 0.95f; // dump slightly weaker than pump (was 1.5x = always net negative)
			float trendPerHour2 = (0f - num4) / (float)num3;
			string headline = "SELL-OFF: " + text + " crashes as early buyers dump shares!";
			AddActiveEffect(new ActiveNewsEffect(text, headline, trendPerHour2, num3, num));
			LastMarketNews = text2;
			AddNotification("PUMP ALERT: " + text + " is being pumped!", isNews: true);
			StockMarketMelon.Log.Msg("Pump & Dump triggered for " + text);
		}
	}

	private static void ApplySectorCorrelation(string symbol, float trendPerHour, int duration)
	{
		string[] sectorPeers = GetSectorPeers(symbol);
		string[] array = sectorPeers;
		foreach (string symbol2 in array)
		{
			AddActiveEffect(new ActiveNewsEffect(symbol2, "Sector correlation from " + symbol, trendPerHour * 0.3f, duration));
		}
	}



	public static void CheckDividends()
	{
		int num = 0;
		try
		{
			num = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Dividend check ElapsedDays access failed: {ex.Message}");
			return;
		}
		if (_lastDividendDay < 0)
		{
			_lastDividendDay = num;
		}
		if (num - _lastDividendDay >= 7)
		{
			_lastDividendDay = num;
			PayDividends();
		}
	}

	private static void PayDividends()
	{
		float num = 0f;
		foreach (KeyValuePair<string, PortfolioEntry> holding in PlayerPortfolio.Holdings)
		{
			if (!Stocks.TryGetValue(holding.Key, out var value) || value.DividendYield <= 0f)
			{
				continue;
			}
			int shares = holding.Value.Shares;
			if (shares > 0)
			{
				float x = (float)shares * value.Price * (value.DividendYield / 100f);
				x = MathF.Round(x, 2);
				if (!(x < 0.01f))
				{
					try
					{
						Money.CreateOnlineTransaction("DIV " + value.Symbol, x, 1f, "Dividend: " + value.CompanyName);
						num += x;
					}
					catch (Exception ex)
					{
						StockMarketMelon.Log.Error($"Failed to pay dividend for {value.Symbol}: {ex.Message}");
					}
				}
			}
		}
		if (num > 0f)
		{
			TotalDividendsEarned += num;
			AddNotification($"Dividends paid: ${num:N2}");
			LastMarketNews = $"Dividend payout: ${num:N2} received!";
			_isDirty = true;
		}
	}

	/// <summary>
	/// Auto-liquidate leveraged positions that have lost too much.
	/// Triggers when loss >= LEVERAGE_LIQUIDATION_THRESHOLD (80%) of investment.
	/// </summary>
	private static void CheckLeverageLiquidations()
	{
		if (PlayerPortfolio.Holdings.Count == 0) return;
		var toSell = new List<string>();
		foreach (var kvp in PlayerPortfolio.Holdings)
		{
			if (kvp.Value.AvgLeverage <= 1.01f) continue; // Only leveraged positions
			if (!Stocks.TryGetValue(kvp.Key, out var stock)) continue;
			float investment = kvp.Value.AvgBuyPrice * kvp.Value.Shares;
			float basePL = (stock.Price - kvp.Value.AvgBuyPrice) * kvp.Value.Shares;
			float leveragedPL = basePL * kvp.Value.AvgLeverage;
			if (leveragedPL <= -investment * LEVERAGE_LIQUIDATION_THRESHOLD)
				toSell.Add(kvp.Key);
		}
		foreach (string symbol in toSell)
		{
			if (!PlayerPortfolio.Holdings.TryGetValue(symbol, out var entry)) continue;
			int shares = entry.Shares;
			float investment = entry.AvgBuyPrice * shares;
			float payout = MathF.Round(investment * (1f - LEVERAGE_LIQUIDATION_THRESHOLD), 2); // 20% of investment returned
			try
			{
				if (payout > 0.01f)
					Money.CreateOnlineTransaction($"LIQUIDATED {symbol} [{entry.AvgLeverage:F0}x]", payout, 1f, "Margin call liquidation");
				float loss = investment - payout;
				TotalLiquidationLosses += loss;
			}
			catch (Exception ex)
			{
				StockMarketMelon.Log.Error($"Liquidation payout failed for {symbol}: {ex.Message}");
			}
			PlayerPortfolio.Sell(symbol, shares);
			AddNotification($"MARGIN CALL: {symbol} [{entry.AvgLeverage:F0}x] liquidated! Lost ${investment - payout:N2}");
			LastMarketNews = $"Your {symbol} position was liquidated due to excessive losses!";
			_isDirty = true;
		}
	}

	/// <summary>
	/// Charge daily margin interest on leveraged positions.
	/// 3x = 0.5%/day, 5x = 1.0%/day of current position value.
	/// </summary>
	private static void CheckMarginInterest()
	{
		int today = 0;
		try { today = TimeManager.ElapsedDays; } catch { return; }
		if (_lastMarginDay < 0) _lastMarginDay = today;
		if (today <= _lastMarginDay) return;
		_lastMarginDay = today;

		float totalInterest = 0f;
		foreach (var kvp in PlayerPortfolio.Holdings)
		{
			if (kvp.Value.AvgLeverage <= 1.01f) continue;
			if (!Stocks.TryGetValue(kvp.Key, out var stock)) continue;
			float rate = kvp.Value.AvgLeverage >= 4.5f ? MARGIN_INTEREST_5X : MARGIN_INTEREST_3X;
			float positionValue = kvp.Value.Shares * stock.Price;
			float interest = MathF.Round(positionValue * rate, 2);
			if (interest > 0.01f) totalInterest += interest;
		}
		if (totalInterest > 0.01f)
		{
			try
			{
				Money.CreateOnlineTransaction("MARGIN INTEREST", -totalInterest, 1f, "Daily leverage borrowing cost");
				TotalMarginInterestPaid += totalInterest;
				AddNotification($"Margin interest charged: ${totalInterest:N2}");
			}
			catch (Exception ex)
			{
				StockMarketMelon.Log.Error($"Margin interest charge failed: {ex.Message}");
			}
			_isDirty = true;
		}
	}

	public static void DeliverScheduledNews(int hour)
	{
		if (IsNewsSubscribed)
		{
			int num = _rng.Next(1, 4);
			List<Stock> list = Stocks.Values.ToList();
			for (int i = 0; i < num; i++)
			{
				Stock stock = list[_rng.Next(list.Count)];
				GenerateNewsForStock(stock.Symbol);
			}
		}
	}

	private static void GenerateNewsForStock(string symbol)
	{
		NewsEvent randomNewsForStock = NewsDatabase.GetRandomNewsForStock(symbol);
		if (randomNewsForStock != null && Stocks.TryGetValue(symbol, out var value))
		{
			float trendPerHour = NewsDatabase.GetTrendForImpact(randomNewsForStock.Impact) / (float)randomNewsForStock.DurationHours;
			AddActiveEffect(new ActiveNewsEffect(symbol, randomNewsForStock.Headline, trendPerHour, randomNewsForStock.DurationHours));
			ApplySectorCorrelation(symbol, trendPerHour, randomNewsForStock.DurationHours);
			int gameHour = 0;
			int gameDay = 0;
			try
			{
				gameHour = TimeManager.CurrentTime / 100;
				gameDay = TimeManager.ElapsedDays;
			}
			catch (Exception ex)
			{
				StockMarketMelon.Log.Warning($"News generation TimeManager access failed: {ex.Message}");
			}
			NewsFeed.Insert(0, new PublishedNews(symbol, value.CompanyName, randomNewsForStock.Headline, randomNewsForStock.Impact, gameHour, gameDay));
			if (NewsFeed.Count > 50)
			{
				NewsFeed.RemoveAt(NewsFeed.Count - 1);
			}
			LastMarketNews = "[" + symbol + "] " + randomNewsForStock.Headline;
			StockMarketMelon.Log.Msg("News: " + LastMarketNews);
			_isDirty = true;
		}
	}

	private static void GenerateMarketWideNews()
	{
		NewsEvent randomMarketWideNews = NewsDatabase.GetRandomMarketWideNews();
		foreach (Stock value in Stocks.Values)
		{
			float num = NewsDatabase.GetTrendForImpact(randomMarketWideNews.Impact) / (float)randomMarketWideNews.DurationHours;
			AddActiveEffect(new ActiveNewsEffect(value.Symbol, randomMarketWideNews.Headline, num * 0.6f, randomMarketWideNews.DurationHours));
		}
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Market-wide news TimeManager access failed: {ex.Message}");
		}
		NewsFeed.Insert(0, new PublishedNews("MKT", "Market Wide", randomMarketWideNews.Headline, randomMarketWideNews.Impact, gameHour, gameDay));
		if (NewsFeed.Count > 50)
		{
			NewsFeed.RemoveAt(NewsFeed.Count - 1);
		}
		LastMarketNews = "[MARKET] " + randomMarketWideNews.Headline;
		StockMarketMelon.Log.Msg("Market News: " + randomMarketWideNews.Headline);
		_isDirty = true;
	}

	private static void TriggerCrashOrRally()
	{
		bool flag = _rng.NextDouble() < 0.5;
		float num = 0.15f + (float)_rng.NextDouble() * 0.25f;
		string text = (flag ? "MARKET CRASH: Panic selling across all sectors!" : "MARKET RALLY: Euphoric buying lifts all stocks!");
		foreach (Stock value in Stocks.Values)
		{
			value.Trend += (flag ? ((0f - num) * 8f) : (num * 8f));
		}
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Crash/rally event TimeManager access failed: {ex.Message}");
		}
		NewsFeed.Insert(0, new PublishedNews("MKT", "Market Wide", text, flag ? NewsImpact.VeryBearish : NewsImpact.VeryBullish, gameHour, gameDay));
		LastMarketNews = text;
		AddNotification(text, isNews: true);
	}

	private static void TriggerBlackSwan()
	{
		// Massive market event — 50% chance crash, 50% chance boom
		float severity = 0.3f + (float)_rng.NextDouble() * 0.4f; // 30-70% magnitude
		bool isCrash = _rng.NextDouble() < 0.5;
		string[] crashHeadlines = new string[]
		{
			"BLACK SWAN: Global financial system in freefall!",
			"CRISIS: Unprecedented market collapse — all sectors devastated!",
			"PANIC: Markets crash as systemic risk event unfolds!",
			"MELTDOWN: Flash crash wipes billions in minutes!"
		};
		string[] boomHeadlines = new string[]
		{
			"GOLDEN AGE: Markets explode as global confidence soars!",
			"BOOM: Historic stimulus floods markets — all sectors surge!",
			"EUPHORIA: Breakthrough innovation sparks market-wide rally!",
			"SURGE: Unprecedented capital inflows lift every sector!"
		};
		string headline = isCrash
			? crashHeadlines[_rng.Next(crashHeadlines.Length)]
			: boomHeadlines[_rng.Next(boomHeadlines.Length)];
		float trendChange = severity * 15f * (isCrash ? -1f : 1f);
		foreach (Stock stock in Stocks.Values)
		{
			if (!stock.IsBankrupt)
			{
				stock.Trend += trendChange;
			}
		}
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch { }
		var impact = isCrash ? NewsImpact.VeryBearish : NewsImpact.VeryBullish;
		NewsFeed.Insert(0, new PublishedNews("MKT", "Market Wide", headline, impact, gameHour, gameDay));
		LastMarketNews = headline;
		AddNotification(headline, isNews: true);
		StockMarketMelon.Log.Msg($"BLACK SWAN triggered: severity {severity:F2}, {(isCrash ? "CRASH" : "BOOM")}");
	}

	private static int _lastListingCheckDay = -1;

	private static void ListNewStock()
	{
		// Find reserve stocks not yet listed
		var available = ReservePool.Where(r => !Stocks.ContainsKey(r.Symbol) && !_listedReserveSymbols.Contains(r.Symbol)).ToArray();
		if (available.Length == 0) return;
		if (ActiveStockCount >= MAX_ACTIVE_STOCKS) return;

		var pick = available[_rng.Next(available.Length)];
		var stock = new Stock(pick.Symbol, pick.Name, pick.Price, pick.Vol, pick.Div);
		Stocks[pick.Symbol] = stock;
		_listedReserveSymbols.Add(pick.Symbol);
		_totalShareSupply[pick.Symbol] = pick.Supply;

		// Add to sector if applicable
		if (pick.Sector != null && Sectors.TryGetValue(pick.Sector, out var sectorStocks))
		{
			var newArr = new string[sectorStocks.Length + 1];
			sectorStocks.CopyTo(newArr, 0);
			newArr[sectorStocks.Length] = pick.Symbol;
			Sectors[pick.Sector] = newArr;
		}

		// Add company description
		CompanyDescriptions[pick.Symbol] = pick.Desc;

		int gameHour = 0, gameDay = 0;
		try { gameHour = TimeManager.CurrentTime / 100; gameDay = TimeManager.ElapsedDays; } catch { }

		string headline = $"NEW LISTING: {pick.Name} ({pick.Symbol}) enters the market at ${pick.Price:N2}! {pick.Desc}";
		NewsFeed.Insert(0, new PublishedNews(pick.Symbol, pick.Name, headline, NewsImpact.Neutral, gameHour, gameDay));
		LastMarketNews = headline;
		AddNotification($"NEW STOCK: {pick.Symbol} ({pick.Name}) listed at ${pick.Price:N2}!", isNews: true);
		_isDirty = true;
		StockMarketMelon.Log.Msg($"New stock listed: {pick.Symbol} ({pick.Name}) at ${pick.Price:N2}");
	}

	public static void CheckMarketBalance()
	{
		int activeCount = ActiveStockCount;

		// Emergency: below minimum, force list new stocks
		while (ActiveStockCount < MIN_ACTIVE_STOCKS)
		{
			var available = ReservePool.Where(r => !Stocks.ContainsKey(r.Symbol)).ToArray();
			if (available.Length == 0) break;
			ListNewStock();
		}

		// Normal: small daily chance to list a new stock (if under max)
		int currentDay = -1;
		try { currentDay = TimeManager.ElapsedDays; } catch { return; }
		if (currentDay == _lastListingCheckDay) return;
		_lastListingCheckDay = currentDay;

		if (activeCount < MAX_ACTIVE_STOCKS && _rng.NextDouble() < 0.15)
		{
			ListNewStock();
		}
	}

	private static void TriggerBankruptcy()
	{
		// Don't bankrupt if we'd go below minimum
		if (ActiveStockCount <= MIN_ACTIVE_STOCKS) return;

		// Pick a random non-bankrupt stock (prefer low-price stocks)
		var candidates = Stocks.Values.Where(s => !s.IsBankrupt && s.Price < s.StartPrice * 0.5f).ToList();
		if (candidates.Count == 0)
			candidates = Stocks.Values.Where(s => !s.IsBankrupt).ToList();
		if (candidates.Count == 0) return;

		Stock victim = candidates[_rng.Next(candidates.Count)];
		victim.IsBankrupt = true;
		victim.Price = 0f;
		victim.Trend = 0f;
		victim.DividendYield = 0f;

		// Player loses all shares
		int playerShares = PlayerPortfolio.GetShares(victim.Symbol);
		if (playerShares > 0)
		{
			PlayerPortfolio.Holdings.Remove(victim.Symbol);
			AddNotification($"BANKRUPT: {victim.CompanyName} is worthless! You lost {playerShares} shares!");
		}

		// Rivals lose shares too
		foreach (var rival in RivalTraders)
		{
			rival.Holdings.Remove(victim.Symbol);
		}

		string bkHeadline = $"BANKRUPTCY: {victim.CompanyName} ({victim.Symbol}) files for bankruptcy — stock worthless!";
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch { }
		NewsFeed.Insert(0, new PublishedNews(victim.Symbol, victim.CompanyName, bkHeadline, NewsImpact.VeryBearish, gameHour, gameDay));
		LastMarketNews = bkHeadline;
		AddNotification(bkHeadline, isNews: true);

		// Sector peers get hit too
		string[] peers = GetSectorPeers(victim.Symbol);
		foreach (string peer in peers)
		{
			if (Stocks.TryGetValue(peer, out var peerStock) && !peerStock.IsBankrupt)
			{
				peerStock.Trend -= 5f;
			}
		}
		StockMarketMelon.Log.Msg($"BANKRUPTCY: {victim.Symbol} ({victim.CompanyName})");
	}

	private static void TriggerAcquisitionBoom()
	{
		// Positive counterpart to bankruptcy — a stock gets acquired at a premium, boosting its sector
		var candidates = Stocks.Values.Where(s => !s.IsBankrupt && s.Price > s.StartPrice * 0.3f).ToList();
		if (candidates.Count == 0) return;

		Stock target = candidates[_rng.Next(candidates.Count)];
		// Big positive trend for the target
		target.Trend += 12f;

		string[] headlines = new string[]
		{
			$"ACQUISITION: Major conglomerate bids premium for {target.CompanyName}!",
			$"BUYOUT OFFER: {target.CompanyName} receives unsolicited takeover bid at 30% premium!",
			$"DEAL: Private equity firm announces plans to acquire {target.Symbol}!",
			$"SURGE: {target.CompanyName} shares soar on acquisition rumors from industry giant!"
		};
		string headline = headlines[_rng.Next(headlines.Length)];

		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch { }
		NewsFeed.Insert(0, new PublishedNews(target.Symbol, target.CompanyName, headline, NewsImpact.VeryBullish, gameHour, gameDay));
		LastMarketNews = headline;
		AddNotification(headline, isNews: true);

		// Sector peers benefit too
		string[] peers = GetSectorPeers(target.Symbol);
		foreach (string peer in peers)
		{
			if (Stocks.TryGetValue(peer, out var peerStock) && !peerStock.IsBankrupt)
			{
				peerStock.Trend += 4f;
			}
		}
		StockMarketMelon.Log.Msg($"ACQUISITION BOOM: {target.Symbol} ({target.CompanyName})");
	}

	private static void GenerateInsiderRumor()
	{
		List<Stock> list = Stocks.Values.ToList();
		Stock stock = list[_rng.Next(list.Count)];
		string[] array = new string[8]
		{
			"Whispers suggest something big is coming for " + stock.CompanyName + "...",
			"An insider source hints at major changes at " + stock.CompanyName + ".",
			"Unusual trading activity detected around " + stock.Symbol + ".",
			"Someone close to " + stock.CompanyName + " says 'watch this space'.",
			"Rumor mill: " + stock.CompanyName + " may be in talks about something significant.",
			"Anonymous tip: Keep your eye on " + stock.Symbol + " this week.",
			"Sources say " + stock.CompanyName + " board met in emergency session.",
			"Street chatter about " + stock.Symbol + " is heating up."
		};
		string headline = array[_rng.Next(array.Length)];
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Insider rumor TimeManager access failed: {ex.Message}");
		}
		NewsFeed.Insert(0, new PublishedNews(stock.Symbol, stock.CompanyName, headline, NewsImpact.Neutral, gameHour, gameDay));
		NewsEvent randomNewsForStock = NewsDatabase.GetRandomNewsForStock(stock.Symbol);
		if (randomNewsForStock != null)
		{
			int delayHours = _rng.Next(2, 7);
			float trendPerHour = NewsDatabase.GetTrendForImpact(randomNewsForStock.Impact) / (float)randomNewsForStock.DurationHours;
			AddActiveEffect(new ActiveNewsEffect(stock.Symbol, randomNewsForStock.Headline, trendPerHour, randomNewsForStock.DurationHours, delayHours));
		}
		if (NewsFeed.Count > 50)
		{
			NewsFeed.RemoveAt(NewsFeed.Count - 1);
		}
	}

	public static void AddNotification(string message, bool isNews = false)
	{
		// Always add to the in-app notification list
		Notifications.Insert(0, message);
		if (Notifications.Count > 10)
		{
			Notifications.RemoveAt(Notifications.Count - 1);
		}
		if (!NotificationOverlay.Enabled) return;
		// Skip toast popup if this is a news notification and news popups are off
		if (isNews && !NewsPopupsEnabled) return;
		// KowyxUI Toast push notification
		try
		{
			if (message.Contains("BANKRUPT") || message.Contains("CRASH") || message.Contains("BLACK SWAN"))
				KowyxUI.Toast.Error(message);
			else if (message.Contains("Dividend") || message.Contains("NEW STOCK") || message.Contains("NEW IPO"))
				KowyxUI.Toast.Success(message);
			else if (message.Contains("PUMP") || message.Contains("ALERT"))
				KowyxUI.Toast.Warning(message);
			else
				KowyxUI.Toast.Info(message);
		}
		catch { }
	}


	private const int MAX_ACTIVE_EFFECTS = 50;

	private static void AddActiveEffect(ActiveNewsEffect effect)
	{
		if (ActiveEffects.Count >= MAX_ACTIVE_EFFECTS)
		{
			// Remove oldest expired effects first
			for (int i = ActiveEffects.Count - 1; i >= 0 && ActiveEffects.Count >= MAX_ACTIVE_EFFECTS; i--)
			{
				if (ActiveEffects[i].RemainingHours <= 0)
				{
					ActiveEffects.RemoveAt(i);
				}
			}
			// If still at cap, remove oldest entries
			while (ActiveEffects.Count >= MAX_ACTIVE_EFFECTS)
			{
				ActiveEffects.RemoveAt(0);
			}
		}
		ActiveEffects.Add(effect);

		// Immediate price jump on news — like real markets reacting instantly
		if (effect.DelayHours <= 0 && Stocks.TryGetValue(effect.Symbol, out var stock))
		{
			float jumpPercent = 0f;
			float trendPerHour = effect.TrendPerHour;
			if (trendPerHour >= 3f) jumpPercent = 0.05f;       // VeryBullish: +5%
			else if (trendPerHour >= 1f) jumpPercent = 0.02f;   // Bullish: +2%
			else if (trendPerHour <= -3f) jumpPercent = -0.05f;  // VeryBearish: -5%
			else if (trendPerHour <= -1f) jumpPercent = -0.02f;  // Bearish: -2%

			if (Math.Abs(jumpPercent) > 0.001f)
			{
				float oldPrice = stock.Price;
				stock.Price *= (1f + jumpPercent);
				stock.Price = MathF.Max(0.01f, MathF.Round(stock.Price, 2));
				stock.PriceHistory.Add(stock.Price);
				StockMarketMelon.Log.Msg($"[THE] News price jump: {stock.Symbol} {oldPrice:F2} → {stock.Price:F2} ({jumpPercent:+0.0%;-0.0%})");
			}
		}
	}

	public static void AddPriceAlert(string symbol, float targetPrice, bool whenAbove)
	{
		if (PriceAlerts.Count >= 10)
		{
			PriceAlerts.RemoveAt(0);
		}
		PriceAlerts.Add(new PriceAlert(symbol, targetPrice, whenAbove));
		_isDirty = true;
	}

	public static void RemovePriceAlert(int index)
	{
		if (index >= 0 && index < PriceAlerts.Count)
		{
			PriceAlerts.RemoveAt(index);
			_isDirty = true;
		}
	}

	private static void CheckPriceAlerts()
	{
		for (int num = PriceAlerts.Count - 1; num >= 0; num--)
		{
			PriceAlert priceAlert = PriceAlerts[num];
			float currentPrice;
			if (Stocks.TryGetValue(priceAlert.Symbol, out var value))
			{
				currentPrice = value.Price;
			}
			else if (ActiveIPO != null && ActiveIPO.Symbol == priceAlert.Symbol)
			{
				currentPrice = ActiveIPO.Price;
			}
			else
			{
				continue;
			}
			if (priceAlert.WhenAbove ? (currentPrice >= priceAlert.TargetPrice) : (currentPrice <= priceAlert.TargetPrice))
			{
				string value2 = (priceAlert.WhenAbove ? "above" : "below");
				AddNotification($"ALERT: {priceAlert.Symbol} hit ${currentPrice:N2} ({value2} ${priceAlert.TargetPrice:N2})!");
				PriceAlerts.RemoveAt(num);
				_isDirty = true;
			}
		}
	}

	private static void SimulateRivalTraders()
	{
		int currentDay = -1;
		try { currentDay = TimeManager.ElapsedDays; }
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"[SimulateRivalTraders] {ex.Message}");
		}

		bool canRecoverToday = currentDay >= 0 && currentDay != _lastRivalRecoveryDay;

		foreach (RivalTrader rivalTrader in RivalTraders)
		{
			// Rival manipulation: occasionally target player holdings
			// Scaled for 20-min ticks: 1.7% per tick ≈ 5% per hour (was 5% per hour)
			if (_rng.NextDouble() < 0.017 && PlayerPortfolio.Holdings.Count > 0)
			{
				var playerSymbols = PlayerPortfolio.Holdings.Keys.ToList();
				string targetSym = playerSymbols[_rng.Next(playerSymbols.Count)];
				if (Stocks.TryGetValue(targetSym, out var targetStock))
				{
					// Trend impact scaled down by 3x for tick frequency
					targetStock.Trend -= 0.5f + (float)_rng.NextDouble() * 0.7f;
					LastMarketNews = $"[RIVAL] {rivalTrader.Name} is shorting {targetSym}!";
				}
			}

			if (rivalTrader.StartingCash > 0f && rivalTrader.Cash < rivalTrader.StartingCash * 0.2f && canRecoverToday)
			{
				rivalTrader.Cash = rivalTrader.StartingCash * 0.3f;
				_lastRivalRecoveryDay = currentDay;
			}
			if (_rng.NextDouble() > 0.05)  // was 0.15/hr → 0.05/tick (same hourly rate)
			{
				continue;
			}
			string style = rivalTrader.Style;
			string[] array = style switch
			{
				"PennyGambler" => new string[2] { "PPR", "SWP" }, 
				"BluechipWhale" => new string[4] { "PHX", "BLU", "CRB", "NVD" }, 
				"Conservative" => new string[4] { "MCR", "NVD", "PHX", "HYL" }, 
				_ => Stocks.Keys.ToArray(), 
			};
			string[] array2 = array;
			string text = array2[_rng.Next(array2.Length)];
			if (!Stocks.TryGetValue(text, out var value))
			{
				continue;
			}
			bool flag;
			int num;
			if (rivalTrader.Holdings.TryGetValue(text, out var value2) && value2 > 0 && _rng.NextDouble() < 0.4)
			{
				flag = false;
				num = _rng.Next(1, Math.Min(value2 + 1, (rivalTrader.Style == "BluechipWhale") ? 20 : 50));
			}
			else
			{
				flag = true;
				int num2 = (int)(rivalTrader.Cash / value.Price);
				if (num2 < 1)
				{
					continue;
				}
				string style2 = rivalTrader.Style;
				int num3 = ((style2 == "BluechipWhale") ? _rng.Next(1, Math.Min(num2 + 1, 30)) : ((!(style2 == "PennyGambler")) ? _rng.Next(1, Math.Min(num2 + 1, 20)) : _rng.Next(5, Math.Min(num2 + 1, 200))));
				num = num3;
			}
			if (flag)
			{
				float num4 = value.Price * (float)num;
				if (rivalTrader.Cash < num4)
				{
					continue;
				}
				rivalTrader.Cash -= num4;
				rivalTrader.Holdings[text] = rivalTrader.Holdings.GetValueOrDefault(text, 0) + num;
				// Rivals affect market price (scaled for 20-min ticks)
				value.Trend += num * 0.007f;
			}
			else
			{
				rivalTrader.Holdings[text] = value2 - num;
				if (rivalTrader.Holdings[text] <= 0)
				{
					rivalTrader.Holdings.Remove(text);
				}
				rivalTrader.Cash += value.Price * (float)num;
				// Rivals affect market price (scaled for 20-min ticks)
				value.Trend -= num * 0.007f;
			}
			if (_rng.NextDouble() < 0.3)
			{
				string value3 = (flag ? "buying" : "selling");
				LastMarketNews = $"[RIVAL] {rivalTrader.Name} spotted {value3} {num}x {text}!";
			}
		}
	}

	public static void CheckIPO()
	{
		int num = 0;
		try
		{
			num = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"IPO check ElapsedDays access failed: {ex.Message}");
			return;
		}
		if (_lastIPOCheckDay < 0)
		{
			_lastIPOCheckDay = num;
		}
		if (num != _lastIPOCheckDay)
		{
			_lastIPOCheckDay = num;
			if (ActiveIPO == null && _rng.NextDouble() < 0.2)
			{
				SpawnIPO();
			}
		}
	}

	private static void SpawnIPO()
	{
		string[] array = IPOPool[_rng.Next(IPOPool.Length)];
		float x = 5f + (float)_rng.NextDouble() * 40f;
		x = MathF.Round(x, 2);
		int durationHours = _rng.Next(28, 42);
		// RemainingHours stored in ticks (3 per hour) for 20-min update cycle
		int durationTicks = durationHours * TICKS_PER_HOUR;
		ActiveIPO = new IPOStock(array[0], array[1], x, 0.08f + (float)_rng.NextDouble() * 0.06f, durationTicks);
		ActiveIPO.PriceHistory.Add(x);
		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"IPO spawn TimeManager access failed: {ex.Message}");
		}
		string text = $"IPO ALERT: {array[1]} ({array[0]}) hits the market at ${x:N2}! {array[2]}. Limited time!";
		NewsFeed.Insert(0, new PublishedNews(array[0], array[1], text, NewsImpact.Neutral, gameHour, gameDay));
		LastMarketNews = text;
		AddNotification($"NEW IPO: {array[0]} at ${x:N2}!");
	}

	private static void UpdateIPO()
	{
		if (ActiveIPO == null)
		{
			return;
		}
		// IPO volatility scaled by 1/sqrt(3) for 20-min ticks
		float num = ((float)_rng.NextDouble() - 0.45f) * ActiveIPO.Volatility * ActiveIPO.Price * 0.577f;
		ActiveIPO.Price = MathF.Max(0.5f, MathF.Round(ActiveIPO.Price + num, 2));
		ActiveIPO.PriceHistory.Add(ActiveIPO.Price);
		if (ActiveIPO.PriceHistory.Count > 90)  // 30h × 3 ticks
		{
			ActiveIPO.PriceHistory.RemoveAt(0);
		}
		ActiveIPO.RemainingHours--;
		if (ActiveIPO.RemainingHours > 0)
		{
			return;
		}
		int shares = PlayerPortfolio.GetShares(ActiveIPO.Symbol);
		if (shares > 0)
		{
			PortfolioEntry portfolioEntry = PlayerPortfolio.Holdings[ActiveIPO.Symbol];
			float sellValue = portfolioEntry.GetSellValue(ActiveIPO.Price, shares);
			float fee = MathF.Round(MathF.Abs(sellValue) * TRADE_FEE_PERCENT, 2);
			float netValue = sellValue - fee;
			if (netValue > 0f)
			{
				Money.CreateOnlineTransaction("IPO END " + ActiveIPO.Symbol, netValue, 1f, "IPO delisted: " + ActiveIPO.CompanyName);
			}
			else
			{
				StockMarketMelon.Log.Msg($"IPO {ActiveIPO.Symbol} delisted with zero value. {shares} shares lost.");
			}
			TotalFeesSpent += fee;
			PlayerPortfolio.Holdings.Remove(ActiveIPO.Symbol);
			AddNotification($"IPO {ActiveIPO.Symbol} delisted. {shares} shares sold at ${ActiveIPO.Price:N2} (fee: ${fee:N2}).");
		}
		AddNotification($"IPO ended: {ActiveIPO.Symbol} ({ActiveIPO.CompanyName}) delisted.");
		ActiveIPO = null;
		_isDirty = true;
	}

	public static (bool success, string message) BuyIPO(int shares)
	{
		if (shares <= 0)
		{
			return (success: false, message: "Invalid share amount.");
		}
		if (ActiveIPO == null)
		{
			return (success: false, message: "No active IPO.");
		}
		if (!IsMarketOpen)
		{
			return (success: false, message: "Market is closed.");
		}
		float num = ActiveIPO.Price * (float)shares;
		float num2 = MathF.Round(num * TRADE_FEE_PERCENT, 2);
		float num3 = num + num2;
		float onlineBalance = Money.GetOnlineBalance();
		if (onlineBalance < num3)
		{
			return (success: false, message: $"Need ${num3:N2}, have ${onlineBalance:N2}.");
		}
		Money.CreateOnlineTransaction($"IPO BUY {shares}x {ActiveIPO.Symbol}", 0f - num, 1f, "IPO purchase: " + ActiveIPO.CompanyName);
		if (num2 > 0.01f)
		{
			Money.CreateOnlineTransaction("FEE " + ActiveIPO.Symbol, 0f - num2, 1f, "IPO trading fee: " + ActiveIPO.CompanyName);
		}
		PlayerPortfolio.Buy(ActiveIPO.Symbol, shares, ActiveIPO.Price);
		TotalFeesSpent += num2;
		_isDirty = true;
		return (success: true, message: $"Bought {shares}x {ActiveIPO.Symbol} IPO @ ${ActiveIPO.Price:N2}");
	}

	public static (bool success, string message) SellIPO(int shares)
	{
		if (shares <= 0)
		{
			return (success: false, message: "Invalid share amount.");
		}
		if (ActiveIPO == null)
		{
			return (success: false, message: "No active IPO.");
		}
		if (!IsMarketOpen)
		{
			return (success: false, message: "Market is closed.");
		}
		int shares2 = PlayerPortfolio.GetShares(ActiveIPO.Symbol);
		if (shares2 < shares)
		{
			return (success: false, message: $"Only own {shares2} IPO shares.");
		}
		PortfolioEntry portfolioEntry = PlayerPortfolio.Holdings[ActiveIPO.Symbol];
		float sellValue = portfolioEntry.GetSellValue(ActiveIPO.Price, shares);
		float num = MathF.Round(MathF.Abs(sellValue) * TRADE_FEE_PERCENT, 2);
		float num2 = sellValue - num;
		if (num2 > 0f)
		{
			Money.CreateOnlineTransaction($"IPO SELL {shares}x {ActiveIPO.Symbol}", num2, 1f, "IPO sale: " + ActiveIPO.CompanyName);
		}
		else if (num2 < 0f)
		{
			Money.CreateOnlineTransaction($"IPO SELL {shares}x {ActiveIPO.Symbol} (loss)", num2, 1f, "IPO sale (loss): " + ActiveIPO.CompanyName);
		}
		// num2 == 0: no transaction needed, fee exactly equals value
		PlayerPortfolio.Sell(ActiveIPO.Symbol, shares);
		TotalFeesSpent += num;
		_isDirty = true;
		return (success: true, message: $"Sold {shares}x {ActiveIPO.Symbol} @ ${ActiveIPO.Price:N2} = ${num2:N2}");
	}

	public static void DebugSpawnIPO()
	{
		ActiveIPO = null;
		SpawnIPO();
	}

	public static void DebugSpawnRandomNews()
	{
		List<Stock> list = Stocks.Values.ToList();
		Stock stock = list[_rng.Next(list.Count)];
		GenerateNewsForStock(stock.Symbol);
	}

	public static (bool success, string message) BuyStock(string symbol, int shares, float leverage = 1f)
	{
		if (shares <= 0)
		{
			return (success: false, message: "Invalid share amount.");
		}
		if (!IsMarketOpen)
		{
			return (success: false, message: "Market is closed (10PM-8AM).");
		}
		if (!Stocks.TryGetValue(symbol, out var value))
		{
			return (success: false, message: "Stock not found.");
		}
		if (value.IsBankrupt)
		{
			return (success: false, message: $"{symbol} is bankrupt — cannot trade.");
		}
		int available = GetAvailableShares(symbol);
		if (available < shares)
		{
			return (success: false, message: $"Only {available} shares available (supply limited).");
		}
		// Fee scales with leverage: 1.5% × leverage (1x=1.5%, 3x=4.5%, 5x=7.5%)
		float leveragedFeeRate = TRADE_FEE_PERCENT * leverage;
		float num = value.Price * (float)shares;
		float num2 = MathF.Round(num * leveragedFeeRate, 2);
		float num4 = num + num2;
		float onlineBalance = Money.GetOnlineBalance();
		if (onlineBalance < num4)
		{
			return (success: false, message: $"Not enough funds. Need ${num4:N2} (incl. fees), have ${onlineBalance:N2}.");
		}
		float totalCost = value.Price * shares;
		string levLabel = leverage > 1f ? $" [{leverage:N0}x]" : "";
		Money.CreateOnlineTransaction($"BUY {shares}x {symbol}{levLabel}", 0f - totalCost, 1f, "Stock purchase: " + value.CompanyName);
		if (num2 > 0.01f)
		{
			Money.CreateOnlineTransaction($"FEE {symbol}{levLabel}", 0f - num2, 1f, "Trading fee: " + value.CompanyName);
		}
		PlayerPortfolio.Buy(symbol, shares, value.Price, leverage);
		TotalFeesSpent += num2;

		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Buy stock trade record TimeManager access failed: {ex.Message}");
		}
		TradeHistory.Insert(0, new TradeRecord(symbol, shares, value.Price, num2, isBuy: true, gameDay, gameHour));
		if (TradeHistory.Count > 50)
		{
			TradeHistory.RemoveAt(TradeHistory.Count - 1);
		}
		try { _lastBuyDay[symbol] = TimeManager.ElapsedDays; } catch { }
		_isDirty = true;
		string levMsg = leverage > 1f ? $" ({leverage:N0}x leverage)" : "";
		return (success: true, message: $"Bought {shares}x {symbol} @ ${value.Price:N2}{levMsg} = ${num:N2} + ${num2:N2} fees");
	}

	public static (bool success, string message) SellStock(string symbol, int shares)
	{
		if (shares <= 0)
		{
			return (success: false, message: "Invalid share amount.");
		}
		if (!IsMarketOpen)
		{
			return (success: false, message: "Market is closed (10PM-8AM).");
		}
		if (!Stocks.TryGetValue(symbol, out var value))
		{
			return (success: false, message: "Stock not found.");
		}
		if (value.IsBankrupt)
		{
			return (success: false, message: $"{symbol} is bankrupt — cannot trade.");
		}
		int shares2 = PlayerPortfolio.GetShares(symbol);
		if (shares2 < shares)
		{
			return (success: false, message: $"You only own {shares2} shares of {symbol}.");
		}
		PortfolioEntry portfolioEntry = PlayerPortfolio.Holdings[symbol];
		float leverage = portfolioEntry.AvgLeverage;

		// Leveraged payout: investment + leveraged P/L
		// = shares × avgBuyPrice + leverage × shares × (currentPrice - avgBuyPrice)
		float investment = portfolioEntry.AvgBuyPrice * shares;
		float basePL = (value.Price - portfolioEntry.AvgBuyPrice) * shares;
		float leveragedPL = basePL * leverage;
		float leveragedSellValue = MathF.Max(0f, investment + leveragedPL); // can't go below 0
		float fee = MathF.Round(MathF.Abs(leveragedSellValue) * TRADE_FEE_PERCENT, 2);
		float payout = leveragedSellValue - fee;

		if (payout < 0f)
		{
			float onlineBalance = Money.GetOnlineBalance();
			if (onlineBalance < MathF.Abs(payout))
			{
				return (success: false, message: $"Can't cover loss of ${MathF.Abs(payout):N2}. Balance: ${onlineBalance:N2}.");
			}
		}
		string levLabel = leverage > 1.01f ? $" [{leverage:F1}x]" : "";
		if (payout > 0f)
		{
			Money.CreateOnlineTransaction($"SELL {shares}x {symbol}{levLabel}", payout, 1f, "Stock sale: " + value.CompanyName);
		}
		else if (payout < 0f)
		{
			Money.CreateOnlineTransaction($"SELL {shares}x {symbol}{levLabel} (LOSS)", payout, 1f, "Stock loss: " + value.CompanyName);
		}
		PlayerPortfolio.Sell(symbol, shares);
		TotalFeesSpent += fee;

		// Capital gains tax on leveraged profit
		float tax = 0f;
		if (leveragedPL > 0f)
		{
			tax = MathF.Round(leveragedPL * CAPITAL_GAINS_TAX, 2);
			Money.CreateOnlineTransaction($"TAX {symbol}", -tax, 1f, "Capital gains tax: " + value.CompanyName);
			TotalTaxesPaid += tax;
		}

		// Day-trading fee (same-day buy+sell)
		float dayTradeFee = 0f;
		try
		{
			int today = TimeManager.ElapsedDays;
			if (_lastBuyDay.TryGetValue(symbol, out int buyDay) && buyDay == today)
			{
				dayTradeFee = MathF.Round(MathF.Abs(leveragedSellValue) * DAY_TRADE_FEE, 2);
				Money.CreateOnlineTransaction($"DAYTRADE FEE {symbol}", -dayTradeFee, 1f, "Day-trading fee: " + value.CompanyName);
				TotalDayTradeFees += dayTradeFee;
			}
		}
		catch { }

		int gameHour = 0;
		int gameDay = 0;
		try
		{
			gameHour = TimeManager.CurrentTime / 100;
			gameDay = TimeManager.ElapsedDays;
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning($"Sell stock trade record TimeManager access failed: {ex.Message}");
		}
		TradeHistory.Insert(0, new TradeRecord(symbol, shares, value.Price, fee, isBuy: false, gameDay, gameHour));
		if (TradeHistory.Count > 50)
		{
			TradeHistory.RemoveAt(TradeHistory.Count - 1);
		}
		_isDirty = true;
		string taxInfo = tax > 0f ? $" | Tax: ${tax:N2}" : "";
		string dayTradeInfo = dayTradeFee > 0f ? $" | DayTrade: ${dayTradeFee:N2}" : "";
		string levInfo = leverage > 1.01f ? $" [{leverage:F1}x]" : "";
		string plInfo = leveragedPL >= 0f ? $"+${leveragedPL:N2}" : $"-${MathF.Abs(leveragedPL):N2}";
		return (success: true, message: $"Sold {shares}x {symbol}{levInfo} P/L: {plInfo} → ${payout:N2}{taxInfo}{dayTradeInfo}");
	}

	public static void ToggleWatchlist(string symbol)
	{
		if (Watchlist.Contains(symbol))
		{
			Watchlist.Remove(symbol);
		}
		else
		{
			Watchlist.Add(symbol);
		}
		_isDirty = true;
	}

	public static void OnGameSave()
	{
		if (_isDirty)
		{
			SaveState();
			_isDirty = false;
		}
	}

	private static void SaveState()
	{
		try
		{
			var path = SaveFilePath;
			if (path == null)
			{
				StockMarketMelon.Log.Warning("Cannot save — save path not available yet.");
				return;
			}
			SaveData saveData = new SaveData();
			saveData.SaveVersion = 9;
			foreach (KeyValuePair<string, Stock> stock in Stocks)
			{
				saveData.StockPrices[stock.Key] = stock.Value.Price;
				saveData.StockTrends[stock.Key] = stock.Value.Trend;
				saveData.StockATH[stock.Key] = stock.Value.AllTimeHigh;
				saveData.StockATL[stock.Key] = stock.Value.AllTimeLow;
				if (stock.Value.PriceHistory.Count > 0)
					saveData.StockPriceHistories[stock.Key] = new List<float>(stock.Value.PriceHistory);
				if (stock.Value.IsBankrupt)
				{
					if (saveData.BankruptSymbols == null) saveData.BankruptSymbols = new List<string>();
					saveData.BankruptSymbols.Add(stock.Key);
				}
			}
			foreach (KeyValuePair<string, PortfolioEntry> holding in PlayerPortfolio.Holdings)
			{
				saveData.PortfolioShares[holding.Key] = holding.Value.Shares;
				saveData.PortfolioAvgPrices[holding.Key] = holding.Value.AvgBuyPrice;
				if (holding.Value.AvgLeverage > 1f)
					saveData.PortfolioLeverages[holding.Key] = holding.Value.AvgLeverage;
			}
			saveData.IsNewsSubscribed = IsNewsSubscribed;
			saveData.PushNotificationsEnabled = NotificationOverlay.Enabled;
			saveData.NewsPopupsEnabled = NewsPopupsEnabled;
			saveData.WatchlistPopupsEnabled = WatchlistPopupsEnabled;
			saveData.LastDividendDay = _lastDividendDay;
			saveData.TotalDividendsEarned = TotalDividendsEarned;
			saveData.TotalFeesSpent = TotalFeesSpent;
			saveData.TotalTaxesPaid = TotalTaxesPaid;
			saveData.TotalDayTradeFees = TotalDayTradeFees;
			saveData.TotalMarginInterestPaid = TotalMarginInterestPaid;
			saveData.TotalLiquidationLosses = TotalLiquidationLosses;
			saveData.LastMarginDay = _lastMarginDay;
			saveData.WatchlistSymbols = Watchlist.ToList();
			foreach (PublishedNews item in NewsFeed.Take(20))
			{
				saveData.RecentNews.Add(new SavedNewsItem
				{
					Symbol = item.Symbol,
					Headline = item.Headline,
					ImpactValue = (int)item.Impact,
					GameHour = item.GameHour,
					GameDay = item.GameDay
				});
			}
			foreach (TradeRecord item2 in TradeHistory.Take(30))
			{
				saveData.TradeHistory.Add(new SavedTradeRecord
				{
					Symbol = item2.Symbol,
					Shares = item2.Shares,
					Price = item2.Price,
					Fee = item2.Fee,
					IsBuy = item2.IsBuy,
					GameDay = item2.GameDay,
					GameHour = item2.GameHour
				});
			}
			foreach (PriceAlert priceAlert in PriceAlerts)
			{
				saveData.PriceAlerts.Add(new SavedPriceAlert
				{
					Symbol = priceAlert.Symbol,
					TargetPrice = priceAlert.TargetPrice,
					WhenAbove = priceAlert.WhenAbove
				});
			}
			foreach (ActiveNewsEffect effect in ActiveEffects)
			{
				saveData.ActiveEffects.Add(new SavedActiveNewsEffect
				{
					Symbol = effect.Symbol,
					Headline = effect.Headline,
					TrendPerHour = effect.TrendPerHour,
					RemainingHours = effect.RemainingHours,
					TotalHours = effect.TotalHours,
					DelayHours = effect.DelayHours
				});
			}
			// Save listed reserve stocks
			saveData.ListedReserveSymbols = _listedReserveSymbols.ToList();

			saveData.LastIPOCheckDay = _lastIPOCheckDay;
			if (ActiveIPO != null)
			{
				saveData.ActiveIPO = new SavedIPOStock
				{
					Symbol = ActiveIPO.Symbol,
					CompanyName = ActiveIPO.CompanyName,
					Price = ActiveIPO.Price,
					StartPrice = ActiveIPO.StartPrice,
					Volatility = ActiveIPO.Volatility,
					RemainingHours = ActiveIPO.RemainingHours
				};
			}
			string contents = JsonSerializer.Serialize(saveData, new JsonSerializerOptions
			{
				WriteIndented = true
			});
			File.WriteAllText(path, contents);
			StockMarketMelon.Log.Msg("TheHighExchange state saved.");
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Error("Failed to save: " + ex.Message);
		}
	}

	public static void ReloadState()
	{
		_cachedGameFolderPath = null;
		_saveDirCreated = false;

		// === FULL RESET — wipe EVERYTHING back to fresh game state ===
		PlayerPortfolio.Holdings.Clear();
		PortfolioValueHistory.Clear();
		TradeHistory.Clear();
		Watchlist.Clear();
		Notifications.Clear();
		ActiveEffects.Clear();
		NewsFeed.Clear();
		_isDirty = false;

		// Remove ALL stocks and re-create only the 10 base stocks
		Stocks.Clear();
		_totalShareSupply.Clear();
		_lastBuyDay.Clear();
		Stocks["PPR"] = new Stock("PPR", "Paper Trail Financial", 6.5f, 0.08f);
		Stocks["SWP"] = new Stock("SWP", "Sweatpants Supply Co", 9.25f, 0.07f);
		Stocks["GRN"] = new Stock("GRN", "Green Thumb Agri", 15.75f, 0.06f);
		Stocks["DLV"] = new Stock("DLV", "DeliVape Industries", 22f, 0.05f);
		Stocks["MCR"] = new Stock("MCR", "Motel Corp Realty", 28.5f, 0.025f, 0.008f);
		Stocks["HYL"] = new Stock("HYL", "Hyland Chemicals", 45f, 0.04f, 0.005f);
		Stocks["NVD"] = new Stock("NVD", "Northville Dev", 62f, 0.03f, 0.006f);
		Stocks["CRB"] = new Stock("CRB", "Caribana Cruises", 95f, 0.035f, 0.003f);
		Stocks["BLU"] = new Stock("BLU", "Bleuball Luxury", 120f, 0.05f, 0.004f);
		Stocks["PHX"] = new Stock("PHX", "Phoenix Defense Corp", 248f, 0.02f, 0.01f);
		_totalShareSupply["PPR"] = 50000;
		_totalShareSupply["SWP"] = 40000;
		_totalShareSupply["GRN"] = 30000;
		_totalShareSupply["DLV"] = 25000;
		_totalShareSupply["MCR"] = 20000;
		_totalShareSupply["HYL"] = 15000;
		_totalShareSupply["NVD"] = 12000;
		_totalShareSupply["CRB"] = 10000;
		_totalShareSupply["BLU"] = 8000;
		_totalShareSupply["PHX"] = 5000;

		// Reset rival traders
		foreach (var rival in RivalTraders)
		{
			rival.Cash = rival.StartingCash;
			rival.Holdings.Clear();
		}

		// Reset IPO
		ActiveIPO = null;

		StockMarketMelon.Log.Msg($"[THE] ReloadState: FULL reset done. {Stocks.Count} base stocks. Loading save...");
		LoadState();
	}

	private static void LoadState()
	{
		try
		{
			var path = SaveFilePath;
			StockMarketMelon.Log.Msg($"[THE] LoadState: SaveFilePath = '{path ?? "NULL"}'");
			if (path == null)
			{
				StockMarketMelon.Log.Warning("Cannot load — save path not available yet.");
				return;
			}
			StockMarketMelon.Log.Msg($"[THE] LoadState: File.Exists = {File.Exists(path)}");
			if (!File.Exists(path))
			{
				StockMarketMelon.Log.Msg("[THE] LoadState: No save file found — starting fresh.");
				return;
			}
			string json = File.ReadAllText(path);
			SaveData saveData = JsonSerializer.Deserialize<SaveData>(json);
			if (saveData == null)
			{
				return;
			}
			if (saveData.SaveVersion != 9)
			{
				StockMarketMelon.Log.Msg($"Save version {saveData.SaveVersion} -> {9}. Loading with defaults for new fields.");
			}
			foreach (KeyValuePair<string, Stock> stock in Stocks)
			{
				if (saveData.StockPrices.TryGetValue(stock.Key, out var value) && value > 0f)
				{
					stock.Value.Price = value;
					stock.Value.PreviousPrice = value;
					stock.Value.PriceHistory.Clear();
					// Restore full price history if available
					if (saveData.StockPriceHistories != null &&
						saveData.StockPriceHistories.TryGetValue(stock.Key, out var hist) && hist.Count > 0)
					{
						stock.Value.PriceHistory.AddRange(hist);
					}
					else
					{
						stock.Value.PriceHistory.Add(value);
					}
				}
				if (saveData.StockTrends.TryGetValue(stock.Key, out var value2))
				{
					stock.Value.Trend = value2;
				}
				if (saveData.StockATH.TryGetValue(stock.Key, out var value3) && value3 > 0f)
				{
					stock.Value.AllTimeHigh = value3;
				}
				if (saveData.StockATL.TryGetValue(stock.Key, out var value4) && value4 > 0f)
				{
					stock.Value.AllTimeLow = value4;
				}
			}
			// Restore bankrupt state for original stocks
			if (saveData.BankruptSymbols != null)
			{
				foreach (string sym in saveData.BankruptSymbols)
				{
					if (Stocks.TryGetValue(sym, out var bStock))
					{
						bStock.IsBankrupt = true;
						bStock.Price = 0f;
						bStock.DividendYield = 0f;
					}
				}
			}
			PlayerPortfolio.Holdings.Clear();
			foreach (string key in Stocks.Keys)
			{
				if (saveData.PortfolioShares.TryGetValue(key, out var value5) && value5 > 0)
				{
					float valueOrDefault = saveData.PortfolioAvgPrices.GetValueOrDefault(key, 0f);
					float lev = saveData.PortfolioLeverages != null ? saveData.PortfolioLeverages.GetValueOrDefault(key, 1f) : 1f;
					PlayerPortfolio.Holdings[key] = new PortfolioEntry(key, value5, valueOrDefault, lev);
				}
			}
			IsNewsSubscribed = saveData.IsNewsSubscribed;
			NotificationOverlay.Enabled = saveData.PushNotificationsEnabled;
			NewsPopupsEnabled = saveData.NewsPopupsEnabled;
			WatchlistPopupsEnabled = saveData.WatchlistPopupsEnabled;
			_lastDividendDay = saveData.LastDividendDay;
			TotalDividendsEarned = saveData.TotalDividendsEarned;
			TotalFeesSpent = saveData.TotalFeesSpent;
			TotalTaxesPaid = saveData.TotalTaxesPaid;
			TotalDayTradeFees = saveData.TotalDayTradeFees;
			TotalMarginInterestPaid = saveData.TotalMarginInterestPaid;
			TotalLiquidationLosses = saveData.TotalLiquidationLosses;
			_lastMarginDay = saveData.LastMarginDay;
			Watchlist.Clear();
			if (saveData.WatchlistSymbols != null)
			{
				foreach (string watchlistSymbol in saveData.WatchlistSymbols)
				{
					Watchlist.Add(watchlistSymbol);
				}
			}
			NewsFeed.Clear();
			if (saveData.RecentNews != null)
			{
				foreach (SavedNewsItem item in saveData.RecentNews)
				{
					Stock value6;
					string companyName = (Stocks.TryGetValue(item.Symbol, out value6) ? value6.CompanyName : "Market Wide");
					NewsFeed.Add(new PublishedNews(item.Symbol, companyName, item.Headline, (NewsImpact)item.ImpactValue, item.GameHour, item.GameDay));
				}
			}
			TradeHistory.Clear();
			if (saveData.TradeHistory != null)
			{
				foreach (SavedTradeRecord item2 in saveData.TradeHistory)
				{
					TradeHistory.Add(new TradeRecord(item2.Symbol, item2.Shares, item2.Price, item2.Fee, item2.IsBuy, item2.GameDay, item2.GameHour));
				}
			}
			PriceAlerts.Clear();
			if (saveData.PriceAlerts != null)
			{
				foreach (SavedPriceAlert priceAlert in saveData.PriceAlerts)
				{
					PriceAlerts.Add(new PriceAlert(priceAlert.Symbol, priceAlert.TargetPrice, priceAlert.WhenAbove));
				}
			}
			ActiveEffects.Clear();
			if (saveData.ActiveEffects != null)
			{
				foreach (SavedActiveNewsEffect savedEffect in saveData.ActiveEffects)
				{
					var effect = new ActiveNewsEffect(savedEffect.Symbol, savedEffect.Headline, savedEffect.TrendPerHour, savedEffect.RemainingHours, savedEffect.DelayHours);
					AddActiveEffect(effect);
				}
			}
			// Restore listed reserve stocks
			_listedReserveSymbols.Clear();
			if (saveData.ListedReserveSymbols != null)
			{
				foreach (string sym in saveData.ListedReserveSymbols)
				{
					// Find in reserve pool and re-list
					var match = ReservePool.FirstOrDefault(r => r.Symbol == sym);
					if (match.Symbol != null && !Stocks.ContainsKey(sym))
					{
						var stock = new Stock(match.Symbol, match.Name, match.Price, match.Vol, match.Div);
						Stocks[sym] = stock;
						_totalShareSupply[sym] = match.Supply;
						if (match.Sector != null && Sectors.TryGetValue(match.Sector, out var sArr) && !sArr.Contains(sym))
						{
							var newArr = new string[sArr.Length + 1];
							sArr.CopyTo(newArr, 0);
							newArr[sArr.Length] = sym;
							Sectors[match.Sector] = newArr;
						}
						CompanyDescriptions[sym] = match.Desc;
					}
					_listedReserveSymbols.Add(sym);
				}
				// Restore prices/trends for dynamic stocks
				foreach (string sym in _listedReserveSymbols)
				{
					if (Stocks.TryGetValue(sym, out var stock2))
					{
						if (saveData.StockPrices.TryGetValue(sym, out float p) && p > 0f) { stock2.Price = p; stock2.PreviousPrice = p; stock2.PriceHistory.Clear(); if (saveData.StockPriceHistories != null && saveData.StockPriceHistories.TryGetValue(sym, out var rHist) && rHist.Count > 0) stock2.PriceHistory.AddRange(rHist); else stock2.PriceHistory.Add(p); }
						if (saveData.StockTrends.TryGetValue(sym, out float t)) stock2.Trend = t;
						if (saveData.StockATH.TryGetValue(sym, out float h) && h > 0f) stock2.AllTimeHigh = h;
						if (saveData.StockATL.TryGetValue(sym, out float l) && l > 0f) stock2.AllTimeLow = l;
						if (saveData.BankruptSymbols != null && saveData.BankruptSymbols.Contains(sym))
						{
							stock2.IsBankrupt = true;
							stock2.Price = 0f;
							stock2.DividendYield = 0f;
						}
					}
				}
				// Restore portfolio for dynamic stocks
				foreach (string sym in _listedReserveSymbols)
				{
					if (saveData.PortfolioShares.TryGetValue(sym, out int sh) && sh > 0)
					{
						float avg = saveData.PortfolioAvgPrices.GetValueOrDefault(sym, 0f);
						PlayerPortfolio.Holdings[sym] = new PortfolioEntry(sym, sh, avg);
					}
				}
			}

			_lastIPOCheckDay = saveData.LastIPOCheckDay;
			if (saveData.ActiveIPO != null)
			{
				SavedIPOStock activeIPO = saveData.ActiveIPO;
				ActiveIPO = new IPOStock(activeIPO.Symbol, activeIPO.CompanyName, activeIPO.Price, activeIPO.Volatility, activeIPO.RemainingHours);
				ActiveIPO.StartPrice = activeIPO.StartPrice;
				ActiveIPO.PriceHistory.Clear();
				ActiveIPO.PriceHistory.Add(activeIPO.Price);
			}
			// Restore IPO holdings if active (IPO symbols are not in Stocks.Keys)
			if (ActiveIPO != null && saveData.PortfolioShares.TryGetValue(ActiveIPO.Symbol, out var ipoShares) && ipoShares > 0)
			{
				float avgPrice = saveData.PortfolioAvgPrices.GetValueOrDefault(ActiveIPO.Symbol, ActiveIPO.Price);
				PlayerPortfolio.Holdings[ActiveIPO.Symbol] = new PortfolioEntry(ActiveIPO.Symbol, ipoShares, avgPrice);
			}
			StockMarketMelon.Log.Msg("State loaded from file.");
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log.Warning("Could not load saved state: " + ex.Message);
		}
	}
}
