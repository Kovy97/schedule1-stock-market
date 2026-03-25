using System;
using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppScheduleOne.Persistence;
using MelonLoader;
using S1API.GameTime;

using UnityEngine;
using UnityEngine.Events;
using KowyxUI;

namespace StockMarketMod;

public class StockMarketMelon : MelonMod
{
	public static MelonLogger.Instance Log;

	public static Sprite AppIconSprite;

	private int _lastCheckedHour = -1;
	private int _lastCheckedTick = -1;
	private int _lastCheckedFiveMin = -1;

	private bool _newsDelivered12 = false;
	private bool _newsDelivered18 = false;

	private float _timeCheckTimer;
	private bool _timeManagerReady;

	// Periodic save removed — only save on native game events (bed/door)

	// UI auto-refresh every 10 seconds when app is open
	private float _uiRefreshTimer;
	private const float UI_REFRESH_INTERVAL = 10f;

	private bool _eventsSubscribed;
	private bool _saveHooked;

	public override void OnInitializeMelon()
	{
		Log = ((MelonBase)this).LoggerInstance;
		Log.Msg("The High Exchange v3.0 initialized! (20-min price ticks)");
		AppIconSprite = LoadEmbeddedPNG("StockMarketMod.assets.appicon.png");
		StockManager.Initialize();
		// Legacy overlay disabled — replaced by KowyxUI Toast system
		// NotificationOverlay.Initialize();
		// KowyxUI systems
		try { Sound.Initialize(); } catch { }
		try { Toast.Initialize(); } catch { }
		try { Tooltip.Initialize(); } catch { }
		try { WindowApp.InitializeHarmony(HarmonyInstance); } catch (Exception ex) { Log.Warning($"WindowApp harmony init failed: {ex.Message}"); }
	}

	private void SubscribeTimeEvents()
	{
		if (_eventsSubscribed) return;
		TimeManager.OnSleepStart = (Action)Delegate.Combine(TimeManager.OnSleepStart, new Action(OnGameSaving));
		TimeManager.OnDayPass = (Action)Delegate.Combine(TimeManager.OnDayPass, new Action(OnDayPass));
		_eventsSubscribed = true;

		if (!_saveHooked)
		{
			try
			{
				var saveManager = SaveManager.Instance;
				if (saveManager != null && saveManager.onSaveStart != null)
				{
					saveManager.onSaveStart.AddListener((UnityAction)OnGameSaving);
					_saveHooked = true;
				}
			}
			catch { }
		}
	}

	private void OnGameSaving()
	{
		StockManager.OnGameSave();
	}

	private void OnDayPass()
	{
		_newsDelivered12 = false;
		_newsDelivered18 = false;
	}

	/// <summary>
	/// Calculates the current 20-minute tick index from game time.
	/// Each hour has 3 ticks (at :00, :20, :40).
	/// Returns a value 0-71 per day (24 hours × 3 ticks).
	/// </summary>
	private static int GetCurrentTick(int currentTime)
	{
		int hours = currentTime / 100;
		int minutes = currentTime % 100;
		return hours * 3 + minutes / 20;
	}

	public override void OnUpdate()
	{
		// Throttle time checks to once per second
		_timeCheckTimer -= UnityEngine.Time.deltaTime;
		if (_timeCheckTimer > 0f)
		{
			// UI auto-refresh timer (runs independently of time check throttle)
			_uiRefreshTimer += UnityEngine.Time.deltaTime;
			if (_uiRefreshTimer >= UI_REFRESH_INTERVAL)
			{
				_uiRefreshTimer = 0f;
				try
				{
					if (StockMarketApp.Instance != null && StockMarketApp.Instance.IsWindowOpen)
					{
						StockMarketApp.Instance.RefreshUI();
					}
				}
				catch { }
			}
			// NotificationOverlay.Update(); // replaced by KowyxUI Toast
			return;
		}
		_timeCheckTimer = 1f;

		if (!_timeManagerReady)
		{
			try { _ = TimeManager.CurrentTime; _timeManagerReady = true; SubscribeTimeEvents(); }
			catch
			{
				// NotificationOverlay.Update(); // replaced by KowyxUI Toast
				return;
			}
		}

		int currentTime = TimeManager.CurrentTime;
		int currentHour = currentTime / 100;
		int currentTick = GetCurrentTick(currentTime);
		StockManager.CheckMarketHours();
		StockManager.CheckIPO();

		bool shouldUpdatePrices = false;

		// Debug fast mode: update every 5 game-minutes
		if (StockManager.DebugFastMode)
		{
			int num2 = currentTime / 5;
			if (num2 != _lastCheckedFiveMin)
			{
				_lastCheckedFiveMin = num2;
				shouldUpdatePrices = true;
			}
		}

		// 20-minute tick detection (3 ticks per hour)
		if (currentTick != _lastCheckedTick)
		{
			int lastTick = _lastCheckedTick;
			_lastCheckedTick = currentTick;

			if (!StockManager.DebugFastMode)
			{
				shouldUpdatePrices = true;
			}

			// Catch up skipped ticks (e.g., after sleeping)
			if (lastTick >= 0 && currentTick > lastTick + 1)
			{
				int skippedTicks = currentTick - lastTick - 1;
				StockManager.CatchUpSkippedTicks(skippedTicks);
			}
		}

		// Hourly events: dividends, news delivery (only on hour change)
		if (currentHour != _lastCheckedHour)
		{
			int lastHour = _lastCheckedHour;
			_lastCheckedHour = currentHour;

			// Dividends at noon
			if (currentHour == 12 || (lastHour >= 0 && lastHour < 12 && currentHour > 12))
			{
				StockManager.CheckDividends();
			}

			// Scheduled news at 12:00
			if ((currentHour == 12 || (lastHour >= 0 && lastHour < 12 && currentHour > 12)) && !_newsDelivered12)
			{
				_newsDelivered12 = true;
				StockManager.DeliverScheduledNews(12);
			}

			// Scheduled news at 18:00
			if ((currentHour == 18 || (lastHour >= 0 && lastHour < 18 && currentHour > 18)) && !_newsDelivered18)
			{
				_newsDelivered18 = true;
				StockManager.DeliverScheduledNews(18);
			}
		}

		// Execute price update if tick changed
		if (shouldUpdatePrices)
		{
			StockManager.UpdatePrices();
			if (StockMarketApp.Instance != null && StockMarketApp.Instance.IsWindowOpen)
			{
				StockMarketApp.Instance.RefreshUI();
			}
		}

		// Periodic save removed — save only on native game save events
		// (SaveManager.onSaveStart + TimeManager.OnSleepStart)

		// UI auto-refresh (accumulated from deltaTime above too)
		_uiRefreshTimer += UnityEngine.Time.deltaTime;
		if (_uiRefreshTimer >= UI_REFRESH_INTERVAL)
		{
			_uiRefreshTimer = 0f;
			try
			{
				if (StockMarketApp.Instance != null && StockMarketApp.Instance.IsWindowOpen)
				{
					StockMarketApp.Instance.RefreshUI();
				}
			}
			catch (Exception ex)
			{
				Log?.Warning($"UI refresh error: {ex.Message}");
			}
		}

		// KowyxUI Window ESC key handling
		Window.Update();
	}

	public override void OnSceneWasLoaded(int buildIndex, string sceneName)
	{
		_lastCheckedHour = -1;
		_lastCheckedTick = -1;
		_lastCheckedFiveMin = -1;
		_newsDelivered12 = false;
		_newsDelivered18 = false;
		_timeManagerReady = false;
		_eventsSubscribed = false;

		// Log every scene load for debugging
		Log.Msg($"[THE] OnSceneWasLoaded: buildIndex={buildIndex}, sceneName='{sceneName}'");

		// Only load save data when the actual game scene loads — NOT for menus/transitions
		if (sceneName == "Main")
		{
			Log.Msg("[THE] Main scene detected — calling ReloadState()");
			StockManager.ReloadState();
		}
	}

	public static Sprite LoadEmbeddedPNG(string resourceName)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		using Stream stream = executingAssembly.GetManifestResourceStream(resourceName);
		if (stream == null)
		{
			return null;
		}
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		Texture2D val = new Texture2D(2, 2);
		if (ImageConversion.LoadImage(val, (Il2CppStructArray<byte>)array))
		{
			Sprite val2 = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0.5f, 0.5f));
			((UnityEngine.Object)val2).name = resourceName;
			return val2;
		}
		return null;
	}
}
