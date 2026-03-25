using System;
using System.Collections.Generic;
using System.Linq;
using S1API.Money;
using S1API.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using KowyxUI;

namespace StockMarketMod;

public class StockMarketApp : WindowApp
{
	public static StockMarketApp Instance;

	private GameObject _container;
	private string _selectedStock;
	private int _tradeAmount = 1;
	private string _statusMessage = "";
	private int _currentTab = 0;
	private bool _showCompanyInfo = false;
	private static int _sortMode = 0;
	private int _chartFilter = 0; // 0=1D (72 ticks), 1=1W (504 ticks), 2=4W (2016 ticks)
	private float _leverage = 1f; // 1x, 3x, or 5x

	protected override string AppName => "TheHighExchange";
	protected override string AppTitle => "The High Exchange";
	protected override string IconLabel => "T.H.E.";
	protected override string IconFileName => "StockMarketMod_icon.png";
	protected override string WindowId => "THE_StockMarket";

	protected override void OnCreated()
	{
		base.OnCreated();
		Instance = this;
	}

	protected override void OnBuildWindow(GameObject content)
	{
		_container = content;
		RefreshUI();
	}

	public void RefreshUI()
	{
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;
		UI.ClearChildren(_container);
		try
		{
			if (_selectedStock == "__IPO__")
				ShowIPODetailView();
			else if (_selectedStock != null)
				ShowDetailView(_selectedStock);
			else if (_currentTab == 1)
				ShowNewsFeedView();
			else if (_currentTab == 2)
				ShowPortfolioView();
			else
				ShowMainView();
		}
		catch (Exception ex)
		{
			StockMarketMelon.Log?.Error($"RefreshUI error: {ex}");
		}
	}

	// ═══════════════════════════════════════════════════════════════════════
	// SHARED HEADER — Title + Stats + TabBar + Ticker (used by 3 main tabs)
	// ═══════════════════════════════════════════════════════════════════════
	private void BuildSharedHeader(Transform root, int activeTab)
	{
		_currentTab = activeTab;

		float balance = Money.GetOnlineBalance();
		float portValue = StockManager.PlayerPortfolio.GetTotalValue(StockManager.Stocks);
		float portPL = StockManager.PlayerPortfolio.GetTotalProfitLoss(StockManager.Stocks);
		bool isOpen = StockManager.IsMarketOpen;

		// Combined header panel: Title + Stats in one block (70px)
		var header = UI.SizedPanel(root, Theme.Bg0, 70f, "Header");
		FixH(header, 70f);
		Effects.ApplyRounded(header, Theme.Bg0, Theme.RadiusMD);
		// Title row (top half)
		Txt("Title", "THE HIGH EXCHANGE", header.transform, 20, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.02f, 0.50f, 0.65f, 1f, 10f);
		string statusLabel = isOpen ? "OPEN" : "CLOSED";
		Color statusBg = isOpen ? Theme.SuccessDark : Theme.DangerDark;
		string statusHex = isOpen ? "00E085" : "FF4D54";
		Txt("Status", $"<color=#{statusHex}>{statusLabel}</color>", header.transform, 14, FontStyle.Bold,
			TextAnchor.MiddleRight, 0.65f, 0.55f, 0.98f, 0.95f, 0f, 10f);
		// Stats row (bottom half) — inline, no StatCards
		Color plColor = portPL >= 0f ? Theme.Success : Theme.Danger;
		string plSign = portPL >= 0f ? "+" : "";
		string plHex = portPL >= 0f ? "00E085" : "FF4D54";
		Txt("Bal", $"<color=#888>Bal:</color> ${balance:N2}", header.transform, 13, FontStyle.Normal,
			TextAnchor.MiddleLeft, 0.02f, 0.05f, 0.33f, 0.50f, 10f);
		Txt("Port", $"<color=#888>Port:</color> ${portValue:N2}", header.transform, 13, FontStyle.Normal,
			TextAnchor.MiddleCenter, 0.33f, 0.05f, 0.66f, 0.50f);
		Txt("PL", $"<color=#888>P/L:</color> <color=#{plHex}>{plSign}${Math.Abs(portPL):N2}</color>",
			header.transform, 13, FontStyle.Normal, TextAnchor.MiddleRight, 0.66f, 0.05f, 0.98f, 0.50f, 0f, 10f);

		// Tab bar — clear visual separation
		Layout.Spacer(root, 2f);
		var tabBar = TabBarBuilder.Create(root, new[] { "STOCKS", "NEWS", "PORTFOLIO" }, activeTab, idx =>
		{
			try { Sound.Click(); } catch { }
			_currentTab = idx;
			_selectedStock = null;
			RefreshUI();
		});
		FixH(tabBar, 34f);

		// Ticker
		var ticker = UI.SizedPanel(root, new Color(0.08f, 0.08f, 0.12f, 1f), 22f, "Ticker");
		FixH(ticker, 22f);
		string tickerHex = isOpen ? "CCCCCC" : "E6A040";
		Txt("TickerTxt", $"<color=#{tickerHex}>{StockManager.LastMarketNews}</color>",
			ticker.transform, 11, FontStyle.Italic, TextAnchor.MiddleCenter, 0.01f, 0f, 0.99f, 1f, 8f);
	}

	// ═══════════════════════════════════════════════════════════════════════
	// MAIN VIEW — Stock List (DataList, single column with mini sparklines)
	// ═══════════════════════════════════════════════════════════════════════
	private void ShowMainView()
	{
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;

		var root = Layout.FluidContainer(_container.transform, 8f, 5f);
		BuildSharedHeader(root.transform, 0);

		// Sort stocks
		var stocks = StockManager.Stocks.Values.Where(s => !s.IsBankrupt).ToList();
		switch (_sortMode)
		{
			case 1: stocks = stocks.OrderByDescending(s => s.Price).ToList(); break;
			case 2: stocks = stocks.OrderByDescending(s => s.ChangePercent).ToList(); break;
			case 3: stocks = stocks.OrderBy(s => s.ChangePercent).ToList(); break;
			case 4: stocks = stocks.OrderByDescending(s => s.DividendYield).ToList(); break;
			default:
				stocks = stocks
					.OrderByDescending(s => StockManager.Watchlist.Contains(s.Symbol))
					.ThenBy(s => s.Symbol).ToList();
				break;
		}

		var list = DataList.Create(root.transform, new DataListConfig
		{
			ItemHeight = 66f,
			Spacing = 3f,
			SortLabels = new[] { "DEFAULT", "PRICE", "BEST", "WORST", "DIV" },
			ActiveSortIndex = _sortMode,
			OnSortChanged = idx => { _sortMode = idx; RefreshUI(); },
			EmptyMessage = "No stocks available"
		});

		if (stocks.Count == 0)
		{
			list.ShowEmpty();
		}
		else
		{
			foreach (var stock in stocks)
				BuildStockItem(list, stock);
		}

		// Bankrupt stocks
		foreach (var bk in StockManager.Stocks.Values.Where(s => s.IsBankrupt))
		{
			var item = list.AddItem(Theme.Danger);
			Txt("BK", $"BANKRUPT  {bk.Symbol} — {bk.CompanyName}",
				item.transform, 14, FontStyle.Bold, TextAnchor.MiddleLeft, 0.02f, 0f, 0.98f, 1f, 8f);
		}

		// Active IPO
		if (StockManager.ActiveIPO != null)
			BuildIPOListItem(list);
	}

	private void BuildStockItem(DataListHandle list, Stock stock)
	{
		Color sectorCol = GetSectorColor(GetSectorForUI(stock.Symbol));
		string sym = stock.Symbol;
		var item = list.AddItem(sectorCol, () =>
		{
			_selectedStock = sym;
			_showCompanyInfo = false;
			RefreshUI();
		});

		// Watchlist star — shifted right to not overlap sector accent bar
		bool isWatched = StockManager.Watchlist.Contains(sym);
		string starHex = isWatched ? "FFD700" : "4A5068";
		var starText = Txt("Star", $"<color=#{starHex}>★</color>",
			item.transform, 16, FontStyle.Bold, TextAnchor.MiddleCenter, 0.02f, 0.45f, 0.055f, 1f);
		if (isWatched) Effects.AddShadow(((Component)starText).gameObject, Theme.Alpha(Theme.Gold, 0.6f), 0f, 0f);
		var starBtn = ((Component)starText).gameObject.AddComponent<Button>();
		((UnityEvent)starBtn.onClick).AddListener((UnityAction)(() =>
		{
			StockManager.ToggleWatchlist(sym);
			RefreshUI();
		}));

		// Symbol — bigger
		var symText = Txt("Sym", sym, item.transform, 20, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.065f, 0.50f, 0.22f, 1f, 4f);
		Effects.AddShadow(((Component)symText).gameObject, Theme.ShadowLight, 1f, -1f);

		// Company name — bigger
		Txt("Name", stock.CompanyName, item.transform, 14, FontStyle.Normal,
			TextAnchor.MiddleLeft, 0.065f, 0.05f, 0.34f, 0.52f, 4f);

		// Price — bigger
		var priceText = Txt("Price", $"${stock.Price:N2}", item.transform, 18, FontStyle.Bold,
			TextAnchor.MiddleRight, 0.22f, 0.50f, 0.46f, 1f, 0f, 4f);
		Effects.AddShadow(((Component)priceText).gameObject, Theme.ShadowLight, 1f, -1f);

		// Change %
		string arrow = stock.IsUp ? "▲" : "▼";
		string sign = stock.IsUp ? "+" : "";
		string changeHex = stock.IsUp ? "00E085" : "FF4D54";
		Color changeColor = stock.IsUp ? Theme.Success : Theme.Danger;
		var chgText = Txt("Chg", $"<color=#{changeHex}>{arrow}{sign}{stock.ChangePercent:F1}%</color>",
			item.transform, 15, FontStyle.Bold, TextAnchor.MiddleRight, 0.46f, 0.50f, 0.72f, 1f, 0f, 4f);
		if (MathF.Abs(stock.ChangePercent) > 3f)
			Effects.AddShadow(((Component)chgText).gameObject, Theme.Alpha(changeColor, 0.5f), 0f, 0f);

		// Mini sparkline with grid lines + price labels (sharper: higher resolution texture)
		if (stock.PriceHistory.Count >= 2)
		{
			Color lineCol = stock.IsUp ? Theme.Success : Theme.Danger;
			Color fillCol = Theme.Alpha(lineCol, 0.2f);
			// Chart area (right side)
			var chartArea = UI.Panel(item.transform, Color.clear, 0.74f, 0.0f, 0.98f, 1f);
			// Sparkline — higher res for sharper look
			var sparkBg = UI.Panel(chartArea.transform, Color.clear, 0f, 0.18f, 1f, 0.92f);
			var spark = Sparkline.Create(sparkBg.transform, stock.PriceHistory, 160f, 50f, lineCol, fillCol);
			UI.StretchFull(((Component)spark).gameObject);
			// Vertical grid lines (3 lines dividing into 4 quarters)
			Color miniGrid = new Color(0.35f, 0.35f, 0.45f, 0.35f);
			for (int g = 1; g <= 3; g++)
			{
				float gx = g / 4f;
				UI.Panel(chartArea.transform, miniGrid, gx - 0.005f, 0.18f, gx + 0.005f, 0.92f);
			}
			// Price labels: first, middle, last
			float firstP = stock.PriceHistory[0];
			float midP = stock.PriceHistory[stock.PriceHistory.Count / 2];
			float lastP = stock.PriceHistory[stock.PriceHistory.Count - 1];
			Txt("P0", $"${firstP:N0}", chartArea.transform, 8, FontStyle.Normal,
				TextAnchor.LowerLeft, 0.0f, 0f, 0.33f, 0.18f);
			Txt("PM", $"${midP:N0}", chartArea.transform, 8, FontStyle.Normal,
				TextAnchor.LowerCenter, 0.33f, 0f, 0.66f, 0.18f);
			Txt("PN", $"${lastP:N0}", chartArea.transform, 8, FontStyle.Normal,
				TextAnchor.LowerRight, 0.66f, 0f, 1f, 0.18f);
		}

		// Holdings or dividend — shifted for wider chart
		int shares = StockManager.PlayerPortfolio.GetShares(sym);
		if (shares > 0)
		{
			var entry = StockManager.PlayerPortfolio.Holdings[sym];
			float pl = entry.GetProfitLoss(stock.Price);
			string plHex = pl >= 0f ? "00E085" : "FF4D54";
			string plSign = pl >= 0f ? "+" : "";
			Txt("Own", $"{shares}x  <color=#{plHex}>{plSign}${pl:N2}</color>",
				item.transform, 13, FontStyle.Normal, TextAnchor.MiddleLeft, 0.34f, 0.05f, 0.72f, 0.52f, 4f);
		}
		else if (stock.DividendYield > 0f)
		{
			Txt("Div", $"Div {stock.DividendYield:F1}%/wk",
				item.transform, 13, FontStyle.Italic, TextAnchor.MiddleLeft, 0.34f, 0.05f, 0.72f, 0.52f, 4f);
		}
	}

	private void BuildIPOListItem(DataListHandle list)
	{
		var ipo = StockManager.ActiveIPO;
		var item = list.AddItem(Theme.Purple, () =>
		{
			_selectedStock = "__IPO__";
			_showCompanyInfo = false;
			RefreshUI();
		});

		Txt("IPOBadge", "<color=#A66FFF>IPO</color>", item.transform, 15, FontStyle.Bold,
			TextAnchor.MiddleCenter, 0.005f, 0.45f, 0.06f, 1f);
		Txt("IPOSym", $"{ipo.Symbol}  {ipo.CompanyName}", item.transform, 16, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.07f, 0.45f, 0.48f, 1f, 4f);

		string ipoArrow = ipo.IsUp ? "▲" : "▼";
		string ipoSign = ipo.IsUp ? "+" : "";
		string ipoHex = ipo.IsUp ? "00C878" : "E64050";
		Txt("IPOPrice", $"${ipo.Price:N2}  <color=#{ipoHex}>{ipoArrow}{ipoSign}{ipo.ChangePercent:F1}%</color>",
			item.transform, 16, FontStyle.Bold, TextAnchor.MiddleRight, 0.48f, 0.45f, 0.98f, 1f, 0f, 8f);

		int ipoShares = StockManager.PlayerPortfolio.GetShares(ipo.Symbol);
		string ipoInfo = ipoShares > 0 ? $"{ipoShares} shares owned" : $"{ipo.RemainingHours / 3}h remaining";
		Txt("IPOInfo", ipoInfo, item.transform, 12, FontStyle.Normal,
			TextAnchor.MiddleLeft, 0.07f, 0.05f, 0.48f, 0.48f, 4f);
		Txt("IPOTime", $"<color=#A66FFF>Ends in {ipo.RemainingHours / 3}h</color>",
			item.transform, 12, FontStyle.Bold, TextAnchor.MiddleRight, 0.48f, 0.05f, 0.98f, 0.48f, 0f, 8f);
	}

	// ═══════════════════════════════════════════════════════════════════════
	// DETAIL VIEW — Stock Trading (Sidebar: Chart + Trade Panel)
	// ═══════════════════════════════════════════════════════════════════════
	private void ShowDetailView(string symbol)
	{
		if (!StockManager.Stocks.TryGetValue(symbol, out var stock)) return;
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;

		var root = Layout.FluidContainer(_container.transform, 10f, 5f);

		// NavBar
		Layout.NavBar(root.transform, $"{stock.Symbol} — {stock.CompanyName}", () =>
		{
			_selectedStock = null;
			_tradeAmount = 1;
			_statusMessage = "";
			_showCompanyInfo = false;
			RefreshUI();
		});

		// Price + sector row
		var priceRow = UI.SizedPanel(root.transform, Theme.Bg2, 42f, "PriceRow");
		FixH(priceRow, 42f);
		Effects.ApplyRounded(priceRow, Theme.Bg2, Theme.RadiusMD);
		string priceHex = stock.IsUp ? "00E085" : "FF4D54";
		string arrow = stock.IsUp ? "▲" : "▼";
		string sign = stock.IsUp ? "+" : "";
		Txt("Price", $"${stock.Price:N2}", priceRow.transform, 24, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.02f, 0f, 0.28f, 1f, 8f);
		Txt("Change", $"<color=#{priceHex}>{arrow} {sign}{stock.ChangePercent:F1}%</color>",
			priceRow.transform, 18, FontStyle.Bold, TextAnchor.MiddleLeft, 0.28f, 0f, 0.52f, 1f);
		string sector = GetSectorForUI(symbol);
		var sectorBadge = UI.Badge(priceRow.transform, sector, GetSectorColor(sector), 11);
		UI.Anchor(sectorBadge, 0.54f, 0.2f, 0.70f, 0.8f);
		// Info toggle
		Color ibg = _showCompanyInfo ? Theme.Info : Theme.Bg3;
		var iPanel = UI.Panel(priceRow.transform, ibg, 0.90f, 0.15f, 0.98f, 0.85f);
		Effects.ApplyRounded(iPanel, ibg, Theme.RadiusSM);
		Txt("IBtn", "i", iPanel.transform, 18, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		var iBtnComp = iPanel.AddComponent<Button>();
		((UnityEvent)iBtnComp.onClick).AddListener((UnityAction)(() =>
		{
			_showCompanyInfo = !_showCompanyInfo;
			RefreshUI();
		}));

		// Stats row
		var statsRow = Layout.Row(root.transform, 46, 4f);
		FixH(statsRow, 46f);
		Layout.StatCard(statsRow.transform, "ATH", $"${stock.AllTimeHigh:N2}");
		Layout.StatCard(statsRow.transform, "ATL", $"${stock.AllTimeLow:N2}");
		if (stock.DividendYield > 0f)
			Layout.StatCard(statsRow.transform, "DIVIDEND", $"{stock.DividendYield:F1}%/wk", Theme.Gold);
		int shares = StockManager.PlayerPortfolio.GetShares(symbol);
		if (shares > 0)
		{
			var entry = StockManager.PlayerPortfolio.Holdings[symbol];
			float pl = entry.GetProfitLoss(stock.Price);
			Color plColor = pl >= 0f ? Theme.Success : Theme.Danger;
			string plSign = pl >= 0f ? "+" : "";
			float holdVal = (float)entry.Shares * entry.AvgBuyPrice + pl;
			Layout.StatCard(statsRow.transform, $"{shares} SHARES", $"{plSign}${pl:N2}", plColor);
		}

		// Company info (conditional)
		if (_showCompanyInfo)
		{
			var infoCard = Layout.Card(root.transform, 70, "Company Info");
			string desc = StockManager.CompanyDescriptions.GetValueOrDefault(symbol, "No information available.");
			UI.Text(infoCard.transform, desc, 13, FontStyle.Normal, TextAnchor.UpperLeft, Theme.TextSecondary);
		}

		// Chart + Trade Panel (sidebar layout)
		var (chartArea, tradeArea) = Layout.SidebarLayout(root.transform, 0.58f, 8f);

		// === CHART (left 58%) ===
		var chartCard = Layout.Card(chartArea.transform, 0); // no title, we build our own header

		// Header row: "Price History" label + 1D/1W/4W filter buttons
		string[] filterLabels = { "1D", "1W", "4W" };
		int[] filterTicks = { 72, 504, 2016 };
		var filterBar = UI.SizedPanel(chartCard.transform, Theme.Bg1, 28f, "FilterBar");
		FixH(filterBar, 28f);
		Effects.ApplyRounded(filterBar, Theme.Bg1, Theme.RadiusSM);
		Txt("ChartTitle", "Price History", filterBar.transform, 13, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.02f, 0f, 0.45f, 1f, 6f);
		// Filter buttons anchored right
		for (int fi = 0; fi < filterLabels.Length; fi++)
		{
			int idx = fi;
			float bx0 = 0.52f + fi * 0.16f;
			float bx1 = bx0 + 0.14f;
			Color fbg = (_chartFilter == fi) ? Theme.Info : Theme.Bg3;
			var fbtn = UI.Panel(filterBar.transform, fbg, bx0, 0.1f, bx1, 0.9f);
			Effects.ApplyRounded(fbtn, fbg, Theme.RadiusSM);
			Txt($"F{fi}", filterLabels[fi], fbtn.transform, 11, FontStyle.Bold,
				TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
			var btn = fbtn.AddComponent<Button>();
			((UnityEvent)btn.onClick).AddListener((UnityAction)(() =>
			{
				_chartFilter = idx;
				RefreshUI();
			}));
		}

		if (stock.PriceHistory.Count >= 2)
		{
			// Slice history based on filter
			int maxTicks = filterTicks[_chartFilter];
			var fullHistory = stock.PriceHistory;
			List<float> filtered;
			if (fullHistory.Count <= maxTicks)
				filtered = fullHistory;
			else
				filtered = fullHistory.GetRange(fullHistory.Count - maxTicks, maxTicks);

			BuildDetailChart(chartCard, filtered, stock.IsUp, stock.Price);
		}
		else
		{
			UI.Text(chartCard.transform, "No chart data yet", 16, FontStyle.Normal,
				TextAnchor.MiddleCenter, Theme.TextMuted);
		}

		// === TRADE PANEL (right 42%) ===
		var tradeScroll = Layout.ScrollContainer(tradeArea.transform, 4f);

		if (!StockManager.IsMarketOpen)
		{
			var closedPanel = UI.SizedPanel(tradeScroll.transform, Theme.WarningDark, 30f, "Closed");
			Effects.ApplyRounded(closedPanel, Theme.WarningDark, Theme.RadiusSM);
			Txt("ClosedTxt", "MARKET CLOSED", closedPanel.transform, 14, FontStyle.Bold,
				TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		}

		// Amount controls
		BuildAmountControls(tradeScroll.transform, stock.Price);

		// Leverage selector: 1x / 3x / 5x
		var levBar = UI.SizedPanel(tradeScroll.transform, Theme.Bg1, 28f, "LevBar");
		FixH(levBar, 28f);
		Effects.ApplyRounded(levBar, Theme.Bg1, Theme.RadiusSM);
		Txt("LevLabel", "Leverage:", levBar.transform, 12, FontStyle.Bold,
			TextAnchor.MiddleLeft, 0.03f, 0f, 0.35f, 1f, 4f);
		float[] leverages = { 1f, 3f, 5f };
		for (int li = 0; li < leverages.Length; li++)
		{
			float lev = leverages[li];
			float lx0 = 0.38f + li * 0.20f;
			float lx1 = lx0 + 0.18f;
			Color lbg = (MathF.Abs(_leverage - lev) < 0.1f) ? Theme.Warning : Theme.Bg3;
			var lBtn = UI.Panel(levBar.transform, lbg, lx0, 0.1f, lx1, 0.9f);
			Effects.ApplyRounded(lBtn, lbg, Theme.RadiusSM);
			Txt($"L{li}", $"{lev:N0}x", lBtn.transform, 12, FontStyle.Bold,
				TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
			var btn = lBtn.AddComponent<Button>();
			float capturedLev = lev;
			((UnityEvent)btn.onClick).AddListener((UnityAction)(() =>
			{
				_leverage = capturedLev;
				RefreshUI();
			}));
		}

		// Leverage info hint (only shown when leverage > 1x)
		if (_leverage > 1f)
		{
			string marginRate = _leverage >= 4.5f ? "1.0" : "0.5";
			float liqDrop = (StockManager.LEVERAGE_LIQUIDATION_THRESHOLD / _leverage) * 100f;
			var levInfo = UI.SizedPanel(tradeScroll.transform, Theme.Alpha(Theme.Warning, 0.15f), 36f, "LevInfo");
			FixH(levInfo, 36f);
			Effects.ApplyRounded(levInfo, Theme.Alpha(Theme.Warning, 0.15f), Theme.RadiusSM);
			Txt("LevWarn", $"<color=#FFB347>⚠ {_leverage:N0}x: Fee {_leverage * 1.5f:F1}%  |  Interest {marginRate}%/day  |  Liquidation at ~{liqDrop:F0}% drop</color>",
				levInfo.transform, 10, FontStyle.Normal, TextAnchor.MiddleCenter, 0.02f, 0f, 0.98f, 1f, 2f);
		}

		// Fee info (fee scales with leverage)
		float subtotal = stock.Price * _tradeAmount;
		float feeRate = StockManager.TRADE_FEE_PERCENT * _leverage;
		float fee = MathF.Round(subtotal * feeRate, 2);
		string feeLabel = _leverage > 1f ? $"Fee ({feeRate * 100f:F1}%): ${fee:N2}" : $"Fee (1.5%): ${fee:N2}";
		var feePanel = UI.SizedPanel(tradeScroll.transform, Theme.Bg1, 50f, "FeeInfo");
		Effects.ApplyRounded(feePanel, Theme.Bg1, Theme.RadiusSM);
		Txt("Sub", $"Subtotal: ${subtotal:N2}", feePanel.transform, 12, FontStyle.Normal,
			TextAnchor.MiddleLeft, 0.03f, 0.5f, 0.55f, 1f, 4f);
		Txt("Fee", $"<color=#FFB347>{feeLabel}</color>", feePanel.transform, 12, FontStyle.Normal,
			TextAnchor.MiddleLeft, 0.03f, 0f, 0.55f, 0.5f, 4f);
		Txt("BuyCost", $"Buy: ${subtotal + fee:N2}", feePanel.transform, 13, FontStyle.Bold,
			TextAnchor.MiddleRight, 0.55f, 0.5f, 0.97f, 1f, 0f, 4f);
		Txt("SellVal", $"Sell: ${subtotal - fee:N2}", feePanel.transform, 13, FontStyle.Bold,
			TextAnchor.MiddleRight, 0.55f, 0f, 0.97f, 0.5f, 0f, 4f);

		// BUY button (with leverage)
		string capturedSym = symbol;
		float capturedBuyLev = _leverage;
		string levSuffix = _leverage > 1f ? $"  [{_leverage:N0}x]" : "";
		UI.BtnSuccess(tradeScroll.transform, $"BUY  ${subtotal + fee:N2}{levSuffix}", () =>
		{
			var result = StockManager.BuyStock(capturedSym, _tradeAmount, capturedBuyLev);
			_statusMessage = result.message;
			if (result.success) { try { Sound.CashRegister(); Toast.Success(result.message); } catch { } }
			else { try { Sound.Error(); Toast.Error(result.message); } catch { } }
			RefreshUI();
		}, 38);

		// SELL button (leverage is applied automatically from stored AvgLeverage)
		UI.BtnDanger(tradeScroll.transform, $"SELL  ${subtotal - fee:N2}", () =>
		{
			var result = StockManager.SellStock(capturedSym, _tradeAmount);
			_statusMessage = result.message;
			if (result.success) { try { Sound.CashRegister(); Toast.Success(result.message); } catch { } }
			else { try { Sound.Error(); Toast.Error(result.message); } catch { } }
			RefreshUI();
		}, 38);

		// SELL ALL
		if (shares > 0)
		{
			int capturedShares = shares;
			UI.BtnDanger(tradeScroll.transform, $"SELL ALL ({shares})", () =>
			{
				var result = StockManager.SellStock(capturedSym, capturedShares);
				_statusMessage = result.message;
				if (result.success) { try { Sound.CashRegister(); Toast.Success(result.message); } catch { } }
				else { try { Sound.Error(); Toast.Error(result.message); } catch { } }
				RefreshUI();
			}, 30);
		}

		// Price Alerts
		Layout.Spacer(tradeScroll.transform, 4f);
		float alertPrice = stock.Price;
		UI.BtnGhost(tradeScroll.transform, $"Alert Above (${alertPrice * 1.05f:N2})", () =>
		{
			StockManager.AddPriceAlert(capturedSym, alertPrice * 1.05f, true);
			Toast.Info($"Alert: {capturedSym} above ${alertPrice * 1.05f:N2}");
		}, 28);
		UI.BtnGhost(tradeScroll.transform, $"Alert Below (${alertPrice * 0.95f:N2})", () =>
		{
			StockManager.AddPriceAlert(capturedSym, alertPrice * 0.95f, false);
			Toast.Info($"Alert: {capturedSym} below ${alertPrice * 0.95f:N2}");
		}, 28);

		// Status message
		if (!string.IsNullOrEmpty(_statusMessage))
		{
			UI.Text(tradeScroll.transform, _statusMessage, 12, FontStyle.Italic,
				TextAnchor.MiddleCenter, Theme.TextSecondary);
		}
	}

	// ═══════════════════════════════════════════════════════════════════════
	// IPO DETAIL VIEW
	// ═══════════════════════════════════════════════════════════════════════
	private void ShowIPODetailView()
	{
		var ipo = StockManager.ActiveIPO;
		if (ipo == null) { _selectedStock = null; RefreshUI(); return; }
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;

		var root = Layout.FluidContainer(_container.transform, 10f, 5f);

		// NavBar
		Layout.NavBar(root.transform, $"IPO — {ipo.Symbol} — {ipo.CompanyName}", () =>
		{
			_selectedStock = null;
			_tradeAmount = 1;
			_statusMessage = "";
			RefreshUI();
		});

		// IPO header (purple theme)
		Color ipoBg = new Color(0.2f, 0.15f, 0.3f, 1f);
		var headerPanel = UI.SizedPanel(root.transform, ipoBg, 42f, "IPOHeader");
		FixH(headerPanel, 42f);
		Effects.ApplyRounded(headerPanel, ipoBg, Theme.RadiusMD);
		string ipoArrow = ipo.IsUp ? "▲" : "▼";
		string ipoSign = ipo.IsUp ? "+" : "";
		string ipoHex = ipo.IsUp ? "00C878" : "E64050";
		Txt("IPOPrice", $"<color=#A66FFF>IPO</color>  ${ipo.Price:N2}  <color=#{ipoHex}>{ipoArrow}{ipoSign}{ipo.ChangePercent:F1}%</color>",
			headerPanel.transform, 20, FontStyle.Bold, TextAnchor.MiddleLeft, 0.02f, 0f, 0.65f, 1f, 8f);
		int ipoShares = StockManager.PlayerPortfolio.GetShares(ipo.Symbol);
		string holdStr = ipoShares > 0 ? $"  |  Own: {ipoShares}" : "";
		Txt("IPOTimer", $"<color=#A66FFF>Delists in {ipo.RemainingHours / 3}h</color>{holdStr}",
			headerPanel.transform, 14, FontStyle.Bold, TextAnchor.MiddleRight, 0.5f, 0f, 0.98f, 1f, 0f, 8f);

		// Chart + Trade
		var (chartArea, tradeArea) = Layout.SidebarLayout(root.transform, 0.55f, 8f);

		// IPO Chart — same design as stock detail chart
		var chartCard = Layout.Card(chartArea.transform, 0);

		// IPO chart header bar
		var ipoChartBar = UI.SizedPanel(chartCard.transform, Theme.Bg1, 28f, "IPOChartBar");
		FixH(ipoChartBar, 28f);
		Effects.ApplyRounded(ipoChartBar, Theme.Bg1, Theme.RadiusSM);
		Txt("IPOChartTitle", $"<color=#A66FFF>IPO</color> Price Chart  —  {ipo.RemainingHours / 3}h remaining",
			ipoChartBar.transform, 13, FontStyle.Bold, TextAnchor.MiddleLeft, 0.02f, 0f, 0.98f, 1f, 6f);

		if (ipo.PriceHistory.Count >= 2)
		{
			BuildDetailChart(chartCard, ipo.PriceHistory, ipo.IsUp, ipo.Price);
		}
		else
		{
			UI.Text(chartCard.transform, "Chart loading...", 16, FontStyle.Normal,
				TextAnchor.MiddleCenter, Theme.TextMuted);
		}

		// IPO Trading panel
		var tradeScroll = Layout.ScrollContainer(tradeArea.transform, 4f);

		if (!StockManager.IsMarketOpen)
		{
			var closedPanel = UI.SizedPanel(tradeScroll.transform, Theme.WarningDark, 28f, "Closed");
			Effects.ApplyRounded(closedPanel, Theme.WarningDark, Theme.RadiusSM);
			Txt("ClosedTxt", "MARKET CLOSED", closedPanel.transform, 14, FontStyle.Bold,
				TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		}

		BuildAmountControls(tradeScroll.transform, ipo.Price);

		float subtotal = ipo.Price * _tradeAmount;
		float fee = MathF.Round(subtotal * StockManager.TRADE_FEE_PERCENT, 2);

		UI.BtnSuccess(tradeScroll.transform, $"BUY IPO  ${subtotal + fee:N2}", () =>
		{
			_statusMessage = StockManager.BuyIPO(_tradeAmount).message;
			RefreshUI();
		}, 36);

		if (ipoShares > 0)
		{
			int capturedIPOShares = ipoShares;
			UI.BtnDanger(tradeScroll.transform, $"SELL IPO ({ipoShares})", () =>
			{
				_statusMessage = StockManager.SellIPO(capturedIPOShares).message;
				RefreshUI();
			}, 36);
		}

		UI.Text(tradeScroll.transform, "Auto-sells when IPO ends!", 12, FontStyle.Italic,
			TextAnchor.MiddleCenter, Theme.Purple);

		if (!string.IsNullOrEmpty(_statusMessage))
		{
			UI.Text(tradeScroll.transform, _statusMessage, 12, FontStyle.Italic,
				TextAnchor.MiddleCenter, Theme.TextSecondary);
		}

		// Rival Traders
		Layout.Divider(root.transform);
		var rivalsScroll = Layout.ScrollContainer(root.transform, 2f);
		UI.Text(rivalsScroll.transform, "RIVAL TRADERS", 16, FontStyle.Bold,
			TextAnchor.MiddleLeft, Theme.TextPrimary);

		foreach (var rival in StockManager.RivalTraders)
		{
			string positions = string.Join(", ",
				rival.Holdings.Where(h => h.Value > 0).Select(h => $"{h.Value}x{h.Key}"));
			if (string.IsNullOrEmpty(positions)) positions = "No positions";

			var rivalPanel = UI.SizedPanel(rivalsScroll.transform, Theme.Bg1, 24f, $"R_{rival.Name}");
			Txt("RInfo", $"{rival.Name} ({rival.Style}) — ${rival.Cash:F0} | {positions}",
				rivalPanel.transform, 12, FontStyle.Normal, TextAnchor.MiddleLeft, 0.01f, 0f, 0.99f, 1f, 8f);
		}
	}

	// ═══════════════════════════════════════════════════════════════════════
	// PORTFOLIO VIEW — Holdings, Trade History, Notifications
	// ═══════════════════════════════════════════════════════════════════════
	private void ShowPortfolioView()
	{
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;

		var root = Layout.FluidContainer(_container.transform, 8f, 5f);
		BuildSharedHeader(root.transform, 2);

		// Stats bar + Help/Push buttons
		var statsRow = Layout.Row(root.transform, 38, 4f);
		FixH(statsRow, 38f);
		Layout.StatCard(statsRow.transform, "DIVIDENDS", $"${StockManager.TotalDividendsEarned:N2}", Theme.Success);
		Layout.StatCard(statsRow.transform, "FEES", $"${StockManager.TotalFeesSpent:N2}", Theme.Warning);
		Layout.StatCard(statsRow.transform, "TAXES", $"${StockManager.TotalTaxesPaid:N2}", Theme.Danger);
		UI.BtnGhost(statsRow.transform, "?", () =>
		{
			StockManager.AddNotification("Fee: 1.5% per trade. 15% capital gains tax. 3% day-trade fee. Dividends weekly.");
			RefreshUI();
		}, 38);

		// Portfolio chart
		if (StockManager.PortfolioValueHistory.Count >= 2)
		{
			var chartCard = Layout.Card(root.transform, 180, "Portfolio Value");
			FixH(chartCard.transform.parent.gameObject, 180f);
			var chartPanel = UI.SizedPanel(chartCard.transform, Color.clear, 130f, "PortChart");
			Color portLine = new Color(0.4f, 0.85f, 0.5f, 1f);
			Color portFill = new Color(0.2f, 0.6f, 0.3f, 0.25f);
			var spark = Sparkline.Create(chartPanel.transform, StockManager.PortfolioValueHistory,
				500f, 130f, portLine, portFill);
			UI.StretchFull(((Component)spark).gameObject);
			float curVal = StockManager.PortfolioValueHistory[StockManager.PortfolioValueHistory.Count - 1];
			Txt("PCur", $"${curVal:F0}", chartPanel.transform, 13, FontStyle.Bold,
				TextAnchor.MiddleRight, 0.82f, 0.4f, 0.99f, 0.6f);
		}

		// Main scroll area
		var scroll = Layout.ScrollContainer(root.transform, 4f);

		// HOLDINGS
		UI.Text(scroll.transform, "HOLDINGS", 18, FontStyle.Bold, TextAnchor.MiddleLeft, Theme.TextPrimary);

		if (StockManager.PlayerPortfolio.Holdings.Count == 0)
		{
			UI.Text(scroll.transform, "No stocks owned yet.", 14, FontStyle.Normal,
				TextAnchor.MiddleCenter, Theme.TextMuted);
		}
		else
		{
			foreach (var holding in StockManager.PlayerPortfolio.Holdings)
			{
				float currentPrice = 0f;
				string stockName = holding.Key;
				bool found = false;
				bool isIPO = false;

				if (StockManager.Stocks.TryGetValue(holding.Key, out var st))
				{
					currentPrice = st.Price;
					stockName = st.CompanyName;
					found = true;
				}
				else if (StockManager.ActiveIPO != null && StockManager.ActiveIPO.Symbol == holding.Key)
				{
					currentPrice = StockManager.ActiveIPO.Price;
					stockName = StockManager.ActiveIPO.CompanyName;
					found = true;
					isIPO = true;
				}
				if (!found) continue;

				var entry = holding.Value;
				float pl = entry.GetProfitLoss(currentPrice);
				string plHex = pl >= 0f ? "00E085" : "FF4D54";
				string plSign = pl >= 0f ? "+" : "";
				float totalVal = (float)entry.Shares * entry.AvgBuyPrice + pl;

				var holdPanel = UI.SizedPanel(scroll.transform, Theme.Bg2, 52f, $"H_{holding.Key}");
				Effects.ApplyRounded(holdPanel, Theme.Bg2, Theme.RadiusSM);

				string prefix = isIPO ? "<color=#A66FFF>IPO</color> " : "";
				Txt("HSym", $"{prefix}{holding.Key}  {stockName}", holdPanel.transform,
					15, FontStyle.Bold, TextAnchor.MiddleLeft, 0.01f, 0.5f, 0.55f, 1f, 8f);
				Txt("HVal", $"${totalVal:N2}  <color=#{plHex}>{plSign}${pl:N2}</color>",
					holdPanel.transform, 15, FontStyle.Bold, TextAnchor.MiddleRight, 0.55f, 0.5f, 0.99f, 1f, 0f, 8f);
				string levInfo = entry.AvgLeverage > 1.01f ? $"  |  {entry.AvgLeverage:F1}x lev" : "";
				Txt("HInfo", $"{entry.Shares} shares @ ${entry.AvgBuyPrice:N2}  |  Now: ${currentPrice:N2}{levInfo}",
					holdPanel.transform, 12, FontStyle.Normal, TextAnchor.MiddleLeft, 0.01f, 0f, 0.99f, 0.5f, 8f);

				var holdBtn = holdPanel.AddComponent<Button>();
				string sym = holding.Key;
				bool capturedIsIPO = isIPO;
				((UnityEvent)holdBtn.onClick).AddListener((UnityAction)(() =>
				{
					_selectedStock = capturedIsIPO ? "__IPO__" : sym;
					RefreshUI();
				}));
			}
		}

		// TRADE HISTORY
		if (StockManager.TradeHistory.Count > 0)
		{
			Layout.Spacer(scroll.transform, 8f);
			UI.Text(scroll.transform, "TRADE HISTORY", 18, FontStyle.Bold,
				TextAnchor.MiddleLeft, Theme.TextPrimary);

			foreach (var trade in StockManager.TradeHistory.Take(20))
			{
				string tradeType = trade.IsBuy ? "<color=#00E085>BUY</color>" : "<color=#FF4D54>SELL</color>";
				float tradeTotal = trade.Price * trade.Shares;
				var tradePanel = UI.SizedPanel(scroll.transform, Theme.Bg2, 30f, "Trade");
				Txt("Tr", $"{tradeType} {trade.Shares}x {trade.Symbol} @ ${trade.Price:N2} = ${tradeTotal:N2}  (fee: ${trade.Fee:N2})  Day {trade.GameDay}",
					tradePanel.transform, 12, FontStyle.Normal, TextAnchor.MiddleLeft, 0.01f, 0f, 0.99f, 1f, 8f);
			}
		}

		// NOTIFICATIONS
		if (StockManager.Notifications.Count > 0)
		{
			Layout.Spacer(scroll.transform, 8f);
			UI.Text(scroll.transform, "NOTIFICATIONS", 18, FontStyle.Bold,
				TextAnchor.MiddleLeft, Theme.TextPrimary);

			foreach (var notif in StockManager.Notifications)
			{
				var notifPanel = UI.SizedPanel(scroll.transform, Theme.Bg2, 28f, "Notif");
				Txt("NT", notif, notifPanel.transform, 13, FontStyle.Normal,
					TextAnchor.MiddleLeft, 0.01f, 0f, 0.99f, 1f, 8f);
			}
		}
	}

	// ═══════════════════════════════════════════════════════════════════════
	// NEWS FEED VIEW
	// ═══════════════════════════════════════════════════════════════════════
	private void ShowNewsFeedView()
	{
		if ((UnityEngine.Object)(object)_container == (UnityEngine.Object)null) return;

		var root = Layout.FluidContainer(_container.transform, 8f, 5f);
		BuildSharedHeader(root.transform, 1);

		// Controls row
		int activeEffects = StockManager.ActiveEffects.Count;
		var ctrlRow = UI.SizedPanel(root.transform, Theme.Bg1, 30f, "NewsCtrl");
		FixH(ctrlRow, 30f);
		Effects.ApplyRounded(ctrlRow, Theme.Bg1, Theme.RadiusSM);
		Txt("FxCount", $"{activeEffects} active effects  |  Delivery: 12:00 & 18:00",
			ctrlRow.transform, 12, FontStyle.Italic, TextAnchor.MiddleLeft, 0.01f, 0f, 0.68f, 1f, 8f);

		// News popup toggle
		bool newsOn = StockManager.NewsPopupsEnabled;
		Color newsCol = newsOn ? Theme.SuccessDark : Theme.DangerDark;
		var newsToggle = UI.Panel(ctrlRow.transform, newsCol, 0.52f, 0.1f, 0.74f, 0.9f);
		Effects.ApplyRounded(newsToggle, newsCol, Theme.RadiusSM);
		Txt("NewsTxt", newsOn ? "News: ON" : "News: OFF", newsToggle.transform, 12, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		newsToggle.AddComponent<Button>().onClick.AddListener((UnityAction)(() =>
		{
			try { Sound.Click(); } catch { }
			StockManager.NewsPopupsEnabled = !StockManager.NewsPopupsEnabled;
			RefreshUI();
		}));

		// Watchlist popup toggle
		bool watchOn = StockManager.WatchlistPopupsEnabled;
		Color watchCol = watchOn ? Theme.SuccessDark : Theme.DangerDark;
		var watchPanel = UI.Panel(ctrlRow.transform, watchCol, 0.76f, 0.1f, 0.99f, 0.9f);
		Effects.ApplyRounded(watchPanel, watchCol, Theme.RadiusSM);
		Txt("WatchTxt", watchOn ? "Watchlist: ON" : "Watchlist: OFF", watchPanel.transform, 12, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		watchPanel.AddComponent<Button>().onClick.AddListener((UnityAction)(() =>
		{
			try { Sound.Click(); } catch { }
			StockManager.WatchlistPopupsEnabled = !StockManager.WatchlistPopupsEnabled;
			RefreshUI();
		}));

		// News feed scroll
		var scroll = Layout.ScrollContainer(root.transform, 4f);

		if (StockManager.NewsFeed.Count == 0)
		{
			UI.Text(scroll.transform, "No news yet. Market events will appear here.",
				16, FontStyle.Normal, TextAnchor.MiddleCenter, Theme.TextMuted);
			return;
		}

		foreach (var news in StockManager.NewsFeed)
		{
			var newsPanel = UI.SizedPanel(scroll.transform, Theme.Bg2, 56f, "News");
			Effects.ApplyRounded(newsPanel, Theme.Bg2, Theme.RadiusSM);

			Txt("NSym", $"[{news.Symbol}]  Day {news.GameDay} @ {news.GameHour}:00",
				newsPanel.transform, 13, FontStyle.Bold, TextAnchor.MiddleLeft, 0.01f, 0.55f, 0.98f, 1f, 8f);
			Txt("NHL", news.Headline, newsPanel.transform, 12, FontStyle.Normal,
				TextAnchor.MiddleLeft, 0.01f, 0f, 0.98f, 0.55f, 8f, 8f);
		}
	}

	// ═══════════════════════════════════════════════════════════════════════
	// SHARED: Amount Controls (−/amount/+/MAX row) — used in both detail views
	// ═══════════════════════════════════════════════════════════════════════
	private void BuildAmountControls(Transform parent, float unitPrice)
	{
		var amtPanel = UI.SizedPanel(parent, Theme.Bg2, 40f, "AmtRow");
		Effects.ApplyRounded(amtPanel, Theme.Bg2, Theme.RadiusMD);

		// Minus
		var minP = UI.Panel(amtPanel.transform, Theme.Bg3, 0.02f, 0.08f, 0.18f, 0.92f);
		Effects.ApplyRounded(minP, Theme.Bg3, Theme.RadiusSM);
		Txt("Min", "−", minP.transform, 24, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		var minBtn = minP.AddComponent<Button>();
		((UnityEvent)minBtn.onClick).AddListener((UnityAction)(() =>
		{
			try { Sound.Click(); } catch { }
			_tradeAmount = Math.Max(1, _tradeAmount - 1);
			RefreshUI();
		}));

		// Amount input field (editable)
		var inputBg = UI.Panel(amtPanel.transform, new Color(0.18f, 0.19f, 0.24f, 1f), 0.2f, 0.08f, 0.5f, 0.92f);
		Effects.ApplyRounded(inputBg, new Color(0.18f, 0.19f, 0.24f, 1f), Theme.RadiusSM);
		var inputGo = new GameObject("AmtInput");
		inputGo.transform.SetParent(inputBg.transform, false);
		var inputRT = inputGo.AddComponent<RectTransform>();
		inputRT.anchorMin = Vector2.zero;
		inputRT.anchorMax = Vector2.one;
		inputRT.offsetMin = new Vector2(4f, 0f);
		inputRT.offsetMax = new Vector2(-4f, 0f);
		var inputText = UIFactory.Text("AmtTxt", _tradeAmount.ToString(), inputGo.transform, 20, TextAnchor.MiddleCenter, FontStyle.Bold);
		var inputTextRT = ((Component)inputText).GetComponent<RectTransform>();
		inputTextRT.anchorMin = Vector2.zero;
		inputTextRT.anchorMax = Vector2.one;
		inputTextRT.offsetMin = Vector2.zero;
		inputTextRT.offsetMax = Vector2.zero;
		var inputField = inputGo.AddComponent<InputField>();
		inputField.textComponent = inputText;
		inputField.contentType = InputField.ContentType.IntegerNumber;
		inputField.characterLimit = 6;
		inputField.text = _tradeAmount.ToString();
		((UnityEvent<string>)(object)inputField.onEndEdit).AddListener((UnityAction<string>)((Action<string>)(s =>
		{
			if (int.TryParse(s, out var val) && val >= 1)
				_tradeAmount = Math.Min(99999, val);
			else
				_tradeAmount = 1;
			RefreshUI();
		})));

		// Plus
		var pluP = UI.Panel(amtPanel.transform, Theme.Bg3, 0.52f, 0.08f, 0.68f, 0.92f);
		Effects.ApplyRounded(pluP, Theme.Bg3, Theme.RadiusSM);
		Txt("Plu", "+", pluP.transform, 24, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		var pluBtn = pluP.AddComponent<Button>();
		((UnityEvent)pluBtn.onClick).AddListener((UnityAction)(() =>
		{
			try { Sound.Click(); } catch { }
			_tradeAmount = Math.Min(99999, _tradeAmount + 1);
			RefreshUI();
		}));

		// MAX
		float feeMultiplier = 1f + StockManager.TRADE_FEE_PERCENT;
		int capMax = Math.Max(1, (int)(Money.GetOnlineBalance() / (unitPrice * feeMultiplier)));
		var maxP = UI.Panel(amtPanel.transform, Theme.SuccessDark, 0.70f, 0.08f, 0.98f, 0.92f);
		Effects.ApplyRounded(maxP, Theme.SuccessDark, Theme.RadiusSM);
		Txt("Max", "MAX", maxP.transform, 16, FontStyle.Bold, TextAnchor.MiddleCenter, 0f, 0f, 1f, 1f);
		var maxBtn = maxP.AddComponent<Button>();
		int capturedMax = capMax;
		((UnityEvent)maxBtn.onClick).AddListener((UnityAction)(() =>
		{
			try { Sound.Click(); } catch { }
			_tradeAmount = capturedMax;
			RefreshUI();
		}));
	}

	// ═══════════════════════════════════════════════════════════════════════
	// HELPERS — Sector, Impact, Text
	// ═══════════════════════════════════════════════════════════════════════

	/// <summary>Builds the detail-view price chart with sparkline + grid lines + price labels at intervals.</summary>
	private void BuildDetailChart(GameObject cardContent, List<float> history, bool isUp, float currentPrice)
	{
		int count = history.Count;
		if (count < 2) return;

		// Chart color: green if price went up over the period, red if down
		bool periodUp = history[history.Count - 1] >= history[0];
		Color chartLine = periodUp ? Theme.Success : Theme.Danger;
		Color chartFill = Theme.Alpha(chartLine, 0.20f);

		// Layout: card has no title now, filter bar is in the VLG above
		//   chartTop=0.92  sparkline top
		//   chartBot=0.16  sparkline bottom
		//   0.08-0.16      time labels
		//   0.00-0.08      price labels
		const float chartTop = 0.92f;
		const float chartBot = 0.16f;
		const float chartLeft = 0.09f;
		const float chartRight = 0.91f;
		float chartH = chartTop - chartBot;

		var chartPanel = UI.SizedPanel(cardContent.transform, Color.clear, 260f, "ChartArea");

		// Sparkline — color matches trend direction (green=up, red=down)
		var sparkArea = UI.Panel(chartPanel.transform, Color.clear, chartLeft, chartBot, chartRight, chartTop);
		var spark = Sparkline.Create(sparkArea.transform, history, 500f, 200f, chartLine, chartFill);
		UI.StretchFull(((Component)spark).gameObject);

		float maxP = history.Max();
		float minP = history.Min();
		float range = maxP - minP;
		if (range < 0.01f) range = 2f;

		// Max/Min labels on left edge
		Txt("MaxP", $"${maxP:N2}", chartPanel.transform, 11, FontStyle.Normal,
			TextAnchor.MiddleRight, 0.0f, chartTop - 0.04f, chartLeft - 0.005f, chartTop + 0.04f);
		Txt("MinP", $"${minP:N2}", chartPanel.transform, 11, FontStyle.Normal,
			TextAnchor.MiddleRight, 0.0f, chartBot - 0.04f, chartLeft - 0.005f, chartBot + 0.04f);

		// Current price label (right edge, at correct Y position)
		float curNorm = (currentPrice - minP) / range;
		float curY = chartBot + curNorm * chartH;
		Txt("CurP", $"${currentPrice:N2}", chartPanel.transform, 13, FontStyle.Bold,
			TextAnchor.MiddleLeft, chartRight + 0.005f, curY - 0.04f, 1f, curY + 0.04f);

		// Grid: ~6 vertical lines with time + price labels
		int numGrid = Math.Min(6, count - 1);
		float chartW = chartRight - chartLeft;
		Color gridColor = new Color(0.3f, 0.32f, 0.4f, 0.35f);

		for (int g = 0; g <= numGrid; g++)
		{
			int dataIdx = (int)((float)g / numGrid * (count - 1));
			float xPos = chartLeft + ((float)g / numGrid) * chartW;
			float price = history[dataIdx];

			// Vertical grid line
			if (g > 0 && g < numGrid)
				UI.Panel(chartPanel.transform, gridColor, xPos - 0.001f, chartBot, xPos + 0.001f, chartTop);

			// Time label row
			float hoursAgo = (count - 1 - dataIdx) / 3f;
			string timeLabel = g == numGrid ? "Now" : $"{hoursAgo:F0}h";
			Txt($"GT{g}", timeLabel, chartPanel.transform, 10, FontStyle.Normal,
				TextAnchor.UpperCenter, xPos - 0.05f, 0.08f, xPos + 0.05f, chartBot);

			// Price label row
			Txt($"GP{g}", $"${price:N2}", chartPanel.transform, 10, FontStyle.Normal,
				TextAnchor.LowerCenter, xPos - 0.06f, 0f, xPos + 0.06f, 0.09f);
		}

		// Horizontal grid lines at 25%, 50%, 75%
		for (int h = 1; h <= 3; h++)
		{
			float yPos = chartBot + (h / 4f) * chartH;
			UI.Panel(chartPanel.transform, gridColor, chartLeft, yPos - 0.001f, chartRight, yPos + 0.001f);
		}
	}

	/// <summary>Lock a GameObject to a fixed height in a LayoutGroup (prevents VLG expansion).</summary>
	private static void FixH(GameObject go, float height)
	{
		var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
		le.preferredHeight = height;
		le.minHeight = height;
		le.flexibleHeight = 0f;
	}

	/// <summary>Anchor-positioned text using S1API UIFactory (for use inside fixed-height panels).</summary>
	private static Text Txt(string name, string content, Transform parent, int fontSize,
		FontStyle style, TextAnchor anchor, float xMin, float yMin, float xMax, float yMax,
		float padLeft = 0f, float padRight = 0f)
	{
		Text text = UIFactory.Text(name, content, parent, fontSize, anchor, style);
		RectTransform rt = ((Component)text).GetComponent<RectTransform>();
		rt.anchorMin = new Vector2(xMin, yMin);
		rt.anchorMax = new Vector2(xMax, yMax);
		rt.offsetMin = new Vector2(padLeft, 0f);
		rt.offsetMax = new Vector2(-padRight, 0f);
		return text;
	}

	private static string GetSectorForUI(string symbol)
	{
		if (StockManager.CompanyDescriptions.TryGetValue(symbol, out string desc))
		{
			if (desc.Contains("Tech sector")) return "Tech";
			if (desc.Contains("Energy sector")) return "Energy";
			if (desc.Contains("Healthcare sector")) return "Healthcare";
			if (desc.Contains("Consumer sector")) return "Consumer";
			if (desc.Contains("Media sector")) return "Media";
			if (desc.Contains("Finance sector")) return "Finance";
			if (desc.Contains("Industrial sector")) return "Industrial";
			if (desc.Contains("Transport sector")) return "Transport";
			if (desc.Contains("Agriculture sector")) return "Agriculture";
			if (desc.Contains("Defense sector")) return "Defense";
			if (desc.Contains("Crypto sector")) return "Crypto";
			if (desc.Contains("Substance")) return "Substance";
			if (desc.Contains("Property")) return "Property";
			if (desc.Contains("Luxury")) return "Luxury";
			if (desc.Contains("Penny") || desc.Contains("PUMP")) return "Penny";
			if (desc.Contains("Independent") || desc.Contains("Defense")) return "Defense";
		}
		return "Other";
	}

	private static (string label, Color color) GetImpactBadge(NewsImpact impact)
	{
		return impact switch
		{
			NewsImpact.VeryBullish => ("VERY\nBULL", new Color(0.0f, 0.7f, 0.3f, 0.9f)),
			NewsImpact.Bullish => ("BULL", new Color(0.1f, 0.5f, 0.25f, 0.9f)),
			NewsImpact.SlightlyBullish => ("MILD+", new Color(0.15f, 0.35f, 0.2f, 0.9f)),
			NewsImpact.Neutral => ("NEUT", new Color(0.3f, 0.3f, 0.35f, 0.9f)),
			NewsImpact.SlightlyBearish => ("MILD-", new Color(0.35f, 0.2f, 0.15f, 0.9f)),
			NewsImpact.Bearish => ("BEAR", new Color(0.5f, 0.15f, 0.15f, 0.9f)),
			NewsImpact.VeryBearish => ("VERY\nBEAR", new Color(0.7f, 0.1f, 0.1f, 0.9f)),
			_ => ("???", new Color(0.3f, 0.3f, 0.3f, 0.9f)),
		};
	}

	private static Color GetSectorColor(string sector)
	{
		return sector switch
		{
			"Substance" => new Color(0.1f, 0.5f, 0.25f, 0.9f),
			"Property" => new Color(0.15f, 0.3f, 0.6f, 0.9f),
			"Luxury" => new Color(0.45f, 0.2f, 0.55f, 0.9f),
			"Penny" => new Color(0.7f, 0.4f, 0.1f, 0.9f),
			"Tech" => new Color(0.2f, 0.5f, 0.7f, 0.9f),
			"Energy" => new Color(0.6f, 0.5f, 0.1f, 0.9f),
			"Healthcare" => new Color(0.1f, 0.4f, 0.5f, 0.9f),
			"Consumer" => new Color(0.5f, 0.3f, 0.15f, 0.9f),
			"Media" => new Color(0.55f, 0.2f, 0.4f, 0.9f),
			"Finance" => new Color(0.2f, 0.35f, 0.5f, 0.9f),
			"Industrial" => new Color(0.4f, 0.4f, 0.3f, 0.9f),
			"Transport" => new Color(0.3f, 0.45f, 0.4f, 0.9f),
			"Agriculture" => new Color(0.3f, 0.5f, 0.2f, 0.9f),
			"Defense" => new Color(0.35f, 0.35f, 0.4f, 0.9f),
			"Crypto" => new Color(0.6f, 0.3f, 0.6f, 0.9f),
			_ => new Color(0.3f, 0.3f, 0.35f, 0.9f),
		};
	}
}
