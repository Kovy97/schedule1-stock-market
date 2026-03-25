using UnityEngine;
using UnityEngine.UI;

namespace StockMarketMod;

public static class NotificationOverlay
{
	private static GameObject _canvas;

	private static GameObject _banner;

	private static Text _bannerText;

	private static float _hideTime;

	private static bool _visible;

	private const float DISPLAY_DURATION = 5f;

	public static bool Enabled { get; set; } = true;

	public static void Initialize()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)_canvas != (UnityEngine.Object)null))
		{
			_canvas = new GameObject("THE_NotifCanvas");
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(object)_canvas);
			Canvas val = _canvas.AddComponent<Canvas>();
			val.renderMode = (RenderMode)0;
			val.sortingOrder = 100;
			CanvasScaler val2 = _canvas.AddComponent<CanvasScaler>();
			val2.uiScaleMode = (CanvasScaler.ScaleMode)1;
			val2.referenceResolution = new Vector2(1920f, 1080f);
			_canvas.AddComponent<GraphicRaycaster>();
			_banner = new GameObject("NotifBanner");
			_banner.transform.SetParent(_canvas.transform, false);
			RectTransform val3 = _banner.AddComponent<RectTransform>();
			val3.anchorMin = new Vector2(0f, 1f);
			val3.anchorMax = new Vector2(0f, 1f);
			val3.pivot = new Vector2(0f, 1f);
			val3.anchoredPosition = new Vector2(20f, -20f);
			val3.sizeDelta = new Vector2(500f, 70f);
			Image val4 = _banner.AddComponent<Image>();
			((Graphic)val4).color = new Color(0.08f, 0.08f, 0.14f, 0.92f);
			GameObject val5 = new GameObject("Accent");
			val5.transform.SetParent(_banner.transform, false);
			RectTransform val6 = val5.AddComponent<RectTransform>();
			val6.anchorMin = Vector2.zero;
			val6.anchorMax = new Vector2(0f, 1f);
			val6.pivot = new Vector2(0f, 0.5f);
			val6.anchoredPosition = Vector2.zero;
			val6.sizeDelta = new Vector2(4f, 0f);
			Image val7 = val5.AddComponent<Image>();
			((Graphic)val7).color = new Color(1f, 0.75f, 0.15f, 1f);
			GameObject val8 = new GameObject("Label");
			val8.transform.SetParent(_banner.transform, false);
			RectTransform val9 = val8.AddComponent<RectTransform>();
			val9.anchorMin = new Vector2(0f, 0.6f);
			val9.anchorMax = new Vector2(1f, 1f);
			val9.offsetMin = new Vector2(14f, 0f);
			val9.offsetMax = new Vector2(-10f, -6f);
			Text val10 = val8.AddComponent<Text>();
			val10.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			val10.fontSize = 16;
			val10.fontStyle = (FontStyle)1;
			((Graphic)val10).color = new Color(1f, 0.75f, 0.15f, 1f);
			val10.text = "T.H.E. - The High Exchange";
			val10.alignment = (TextAnchor)3;
			GameObject val11 = new GameObject("Text");
			val11.transform.SetParent(_banner.transform, false);
			RectTransform val12 = val11.AddComponent<RectTransform>();
			val12.anchorMin = Vector2.zero;
			val12.anchorMax = new Vector2(1f, 0.6f);
			val12.offsetMin = new Vector2(14f, 6f);
			val12.offsetMax = new Vector2(-10f, 0f);
			_bannerText = val11.AddComponent<Text>();
			_bannerText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			_bannerText.fontSize = 18;
			((Graphic)_bannerText).color = Color.white;
			_bannerText.alignment = (TextAnchor)3;
			_bannerText.supportRichText = true;
			_banner.SetActive(false);
			_visible = false;
		}
	}

	public static void Show(string message)
	{
		if (Enabled)
		{
			if ((UnityEngine.Object)(object)_canvas == (UnityEngine.Object)null)
			{
				Initialize();
			}
			if (!((UnityEngine.Object)(object)_bannerText == (UnityEngine.Object)null))
			{
				_bannerText.text = message;
				_banner.SetActive(true);
				_visible = true;
				_hideTime = Time.unscaledTime + 5f;
			}
		}
	}

	public static void Update()
	{
		if (_visible && Time.unscaledTime >= _hideTime)
		{
			_banner.SetActive(false);
			_visible = false;
		}
	}
}
