using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotMachineGame
{
    public sealed class SlotMachineController : MonoBehaviour
    {
        private const int StartingBalance = 1000;
        private const int MinimumBet = 10;
        private const int MaximumBet = 100;
        private const int BetStep = 10;
        private const int ReelCount = 3;

        private readonly List<ReelView> reels = new List<ReelView>();
        private readonly Dictionary<string, Texture2D> loadedTextures = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Sprite> loadedSprites = new Dictionary<string, Sprite>();

        private SlotRng rng;
        private SlotPaytable paytable;
        private Font defaultFont;
        private Button spinButton;
        private Button betDownButton;
        private Button betUpButton;
        private Text balanceText;
        private Text betText;
        private Text freeSpinText;
        private Text statusText;
        private Text winText;
        private RectTransform winBanner;
        private int balance = StartingBalance;
        private int bet = 20;
        private int freeSpins;
        private bool isSpinning;

        private void Awake()
        {
            rng = new SlotRng();
            paytable = new SlotPaytable();

            EnsureEventSystem();
            LoadSymbols();
            BuildInterface();
            PrimeReels();
            UpdateHud("Good luck.");
        }

        private void OnDestroy()
        {
            if (rng != null)
            {
                rng.Dispose();
            }
        }

        private void LoadSymbols()
        {
            foreach (SlotSymbol symbol in paytable.Symbols)
            {
                symbol.Sprite = LoadSprite(symbol.ResourceName);
            }
        }

        private void BuildInterface()
        {
            Canvas canvas = CreateCanvas();
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", canvasRect, LoadSprite("bg_gradient"), Vector2.zero, new Vector2(1920f, 1080f));
            StretchToFill(background.rectTransform);

            Image machine = CreateImage("Machine Frame", canvasRect, LoadSprite("slot-machine1"), new Vector2(-170f, 95f), new Vector2(1010f, 772f));
            machine.preserveAspect = true;

            Vector2 reelSize = new Vector2(136f, 244f);
            float reelY = 48f;
            reels.Add(new ReelView(canvasRect, new Vector2(-325f, reelY), reelSize, rng));
            reels.Add(new ReelView(canvasRect, new Vector2(-168f, reelY), reelSize, rng));
            reels.Add(new ReelView(canvasRect, new Vector2(-8f, reelY), reelSize, rng));

            BuildHud(canvasRect);
            BuildPaytable(canvasRect);
            BuildControls(canvasRect);
            BuildWinBanner(canvasRect);
        }

        private void BuildHud(RectTransform parent)
        {
            RectTransform hud = CreatePanel("HUD", parent, new Vector2(560f, 132f), new Vector2(-165f, 448f), new Color(0.03f, 0.02f, 0.08f, 0.52f));

            balanceText = CreateText("Balance", hud, "BALANCE 1000", new Vector2(-178f, 25f), new Vector2(190f, 46f), 26, TextAnchor.MiddleLeft);
            betText = CreateText("Bet", hud, "BET 20", new Vector2(16f, 25f), new Vector2(150f, 46f), 26, TextAnchor.MiddleLeft);
            freeSpinText = CreateText("Free Spins", hud, "FREE 0", new Vector2(190f, 25f), new Vector2(150f, 46f), 26, TextAnchor.MiddleLeft);
            statusText = CreateText("Status", hud, string.Empty, new Vector2(0f, -32f), new Vector2(500f, 48f), 22, TextAnchor.MiddleCenter);
        }

        private void BuildPaytable(RectTransform parent)
        {
            RectTransform panel = CreatePanel("Paytable", parent, new Vector2(360f, 430f), new Vector2(585f, 130f), new Color(0.035f, 0.025f, 0.085f, 0.7f));
            CreateText("Paytable Title", panel, "PAYOUTS", new Vector2(0f, 172f), new Vector2(300f, 50f), 32, TextAnchor.MiddleCenter);

            for (int i = 0; i < paytable.Symbols.Count; i++)
            {
                SlotSymbol symbol = paytable.Symbols[i];
                float y = 104f - i * 76f;
                Image icon = CreateImage(symbol.DisplayName + " Icon", panel, symbol.Sprite, new Vector2(-120f, y), new Vector2(54f, 54f));
                icon.preserveAspect = true;

                string row = "3x " + symbol.DisplayName + " = " + symbol.PayoutMultiplier + "x";
                if (symbol.GrantsBonusSpin)
                {
                    row += " + FREE";
                }

                CreateText(symbol.DisplayName + " Payout", panel, row, new Vector2(48f, y), new Vector2(230f, 56f), 23, TextAnchor.MiddleLeft);
            }
        }

        private void BuildControls(RectTransform parent)
        {
            spinButton = CreateImageButton(
                "Spin Button",
                parent,
                LoadButtonSprite("slot_machine_buttons-03", 0),
                LoadButtonSprite("slot_machine_buttons-03", 1),
                LoadButtonSprite("slot_machine_buttons-03", 2),
                LoadButtonSprite("slot_machine_buttons-03", 3),
                new Vector2(390f, -275f),
                new Vector2(132f, 132f));
            spinButton.onClick.AddListener(OnSpinPressed);

            CreateText("Spin Label", parent, "SPIN", new Vector2(390f, -365f), new Vector2(160f, 42f), 30, TextAnchor.MiddleCenter);

            betDownButton = CreateTextButton("Bet Down", parent, "-", new Vector2(560f, -330f), new Vector2(74f, 62f));
            betDownButton.onClick.AddListener(DecreaseBet);

            betUpButton = CreateTextButton("Bet Up", parent, "+", new Vector2(652f, -330f), new Vector2(74f, 62f));
            betUpButton.onClick.AddListener(IncreaseBet);
        }

        private void BuildWinBanner(RectTransform parent)
        {
            winBanner = CreatePanel("Win Banner", parent, new Vector2(590f, 180f), new Vector2(-165f, -322f), new Color(0.17f, 0.02f, 0.03f, 0.88f));
            Image bannerArt = winBanner.GetComponent<Image>();
            bannerArt.sprite = LoadSprite("slot_machine_Middle_box");
            bannerArt.type = Image.Type.Sliced;
            winText = CreateText("Win Text", winBanner, string.Empty, Vector2.zero, new Vector2(530f, 100f), 36, TextAnchor.MiddleCenter);
            winBanner.gameObject.SetActive(false);
        }

        private void PrimeReels()
        {
            foreach (ReelView reel in reels)
            {
                reel.SettleOn(paytable.Symbols[rng.Next(paytable.Symbols.Count)], paytable.Symbols);
            }
        }

        private void OnSpinPressed()
        {
            if (isSpinning)
            {
                return;
            }

            if (freeSpins <= 0 && balance < bet)
            {
                UpdateHud("Not enough credits for this bet.");
                return;
            }

            StartCoroutine(SpinRoutine());
        }

        private IEnumerator SpinRoutine()
        {
            isSpinning = true;
            SetControlsInteractable(false);
            winBanner.gameObject.SetActive(false);

            bool usingFreeSpin = freeSpins > 0;
            if (usingFreeSpin)
            {
                freeSpins--;
            }
            else
            {
                balance -= bet;
            }

            UpdateHud(usingFreeSpin ? "Free spin rolling..." : "Reels spinning...");

            SlotSymbol[] result = GenerateResult();
            int remainingReels = reels.Count;

            for (int i = 0; i < reels.Count; i++)
            {
                ReelView reel = reels[i];
                SlotSymbol target = result[i];
                float delay = i * 0.18f;
                float duration = 1.15f + i * 0.33f;
                int cycles = 5 + i;
                StartCoroutine(SpinSingleReel(reel, target, delay, duration, cycles, () => remainingReels--));
            }

            while (remainingReels > 0)
            {
                yield return null;
            }

            SpinOutcome outcome = paytable.Evaluate(result, bet);
            if (outcome.IsWin)
            {
                balance += outcome.Payout;
                freeSpins += outcome.BonusSpinsAwarded;
                ShowWin(outcome);
            }
            else
            {
                UpdateHud(outcome.Message);
            }

            isSpinning = false;
            SetControlsInteractable(true);
        }

        private IEnumerator SpinSingleReel(ReelView reel, SlotSymbol target, float delay, float duration, int cycles, Action onComplete)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            yield return reel.SpinTo(target, paytable.Symbols, duration, cycles);
            onComplete?.Invoke();
        }

        private SlotSymbol[] GenerateResult()
        {
            SlotSymbol[] result = new SlotSymbol[ReelCount];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = paytable.Symbols[rng.Next(paytable.Symbols.Count)];
            }

            return result;
        }

        private void ShowWin(SpinOutcome outcome)
        {
            winBanner.gameObject.SetActive(true);
            winText.text = "WIN +" + outcome.Payout + "\n" + outcome.Message;
            UpdateHud(outcome.Message);
            StartCoroutine(PulseWinBanner());
        }

        private IEnumerator PulseWinBanner()
        {
            const float duration = 0.45f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = Mathf.Lerp(0.88f, 1f, Mathf.Sin(t * Mathf.PI * 0.5f));
                winBanner.localScale = Vector3.one * scale;
                yield return null;
            }

            winBanner.localScale = Vector3.one;
        }

        private void IncreaseBet()
        {
            bet = Mathf.Min(MaximumBet, bet + BetStep);
            UpdateHud("Bet raised.");
        }

        private void DecreaseBet()
        {
            bet = Mathf.Max(MinimumBet, bet - BetStep);
            UpdateHud("Bet lowered.");
        }

        private void UpdateHud(string message)
        {
            balanceText.text = "BALANCE " + balance;
            betText.text = "BET " + bet;
            freeSpinText.text = "FREE " + freeSpins;
            statusText.text = message;
        }

        private void SetControlsInteractable(bool interactable)
        {
            spinButton.interactable = interactable;
            betDownButton.interactable = interactable && bet > MinimumBet;
            betUpButton.interactable = interactable && bet < MaximumBet;
        }

        private Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("Slot Machine Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private RectTransform CreatePanel(string name, Transform parent, Vector2 size, Vector2 anchoredPosition, Color color)
        {
            Image image = CreateImage(name, parent, null, anchoredPosition, size);
            image.color = color;
            return image.rectTransform;
        }

        private Image CreateImage(string name, Transform parent, Sprite sprite, Vector2 anchoredPosition, Vector2 size)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(parent, false);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;

            Image image = gameObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = Color.white;
            image.raycastTarget = false;
            return image;
        }

        private Text CreateText(string name, Transform parent, string text, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(parent, false);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;

            Text label = gameObject.GetComponent<Text>();
            label.font = GetDefaultFont();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = new Color(1f, 0.91f, 0.58f, 1f);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.raycastTarget = false;
            return label;
        }

        private Button CreateTextButton(string name, Transform parent, string label, Vector2 anchoredPosition, Vector2 size)
        {
            Image image = CreateImage(name, parent, null, anchoredPosition, size);
            image.color = new Color(0.13f, 0.08f, 0.27f, 0.95f);
            image.raycastTarget = true;

            Button button = image.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = image.color;
            colors.highlightedColor = new Color(0.28f, 0.17f, 0.55f, 1f);
            colors.pressedColor = new Color(0.06f, 0.035f, 0.12f, 1f);
            colors.disabledColor = new Color(0.12f, 0.12f, 0.12f, 0.55f);
            button.colors = colors;

            Text text = CreateText(name + " Label", image.rectTransform, label, Vector2.zero, size, 34, TextAnchor.MiddleCenter);
            text.color = Color.white;
            return button;
        }

        private Button CreateImageButton(string name, Transform parent, Sprite normal, Sprite highlighted, Sprite pressed, Sprite disabled, Vector2 anchoredPosition, Vector2 size)
        {
            Image image = CreateImage(name, parent, normal, anchoredPosition, size);
            image.raycastTarget = true;

            Button button = image.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.SpriteSwap;
            button.targetGraphic = image;
            button.spriteState = new SpriteState
            {
                highlightedSprite = highlighted,
                pressedSprite = pressed,
                disabledSprite = disabled
            };
            return button;
        }

        private void StretchToFill(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = Vector2.zero;
        }

        private Sprite LoadSprite(string resourceName)
        {
            if (loadedSprites.TryGetValue(resourceName, out Sprite sprite))
            {
                return sprite;
            }

            Texture2D texture = LoadTexture(resourceName);
            sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = resourceName;
            loadedSprites.Add(resourceName, sprite);
            return sprite;
        }

        private Sprite LoadButtonSprite(string resourceName, int frame)
        {
            string key = resourceName + "_frame_" + frame;
            if (loadedSprites.TryGetValue(key, out Sprite sprite))
            {
                return sprite;
            }

            Texture2D texture = LoadTexture(resourceName);
            int frameHeight = texture.height / 4;
            Rect rect = new Rect(0f, texture.height - frameHeight * (frame + 1), texture.width, frameHeight);
            sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
            sprite.name = key;
            loadedSprites.Add(key, sprite);
            return sprite;
        }

        private Texture2D LoadTexture(string resourceName)
        {
            if (loadedTextures.TryGetValue(resourceName, out Texture2D texture))
            {
                return texture;
            }

            texture = Resources.Load<Texture2D>("SlotMachine/" + resourceName);
            if (texture == null)
            {
                texture = CreateFallbackTexture();
                Debug.LogWarning("Missing SlotMachine texture: " + resourceName);
            }

            loadedTextures.Add(resourceName, texture);
            return texture;
        }

        private Texture2D CreateFallbackTexture()
        {
            Texture2D texture = new Texture2D(2, 2);
            Color color = new Color(1f, 0f, 0.8f, 1f);
            texture.SetPixels(new[] { color, color, color, color });
            texture.Apply();
            return texture;
        }

        private Font GetDefaultFont()
        {
            if (defaultFont == null)
            {
                defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return defaultFont;
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(eventSystemObject);
        }
    }
}
