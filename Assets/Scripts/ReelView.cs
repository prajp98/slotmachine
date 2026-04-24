using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotMachineGame
{
    public sealed class ReelView
    {
        private const int CellCount = 5;
        private const int CenterCellIndex = 2;

        private readonly Image[] symbolImages = new Image[CellCount];
        private readonly RectTransform strip;
        private readonly SlotRng rng;
        private readonly float cellStep;

        public ReelView(RectTransform parent, Vector2 anchoredPosition, Vector2 size, SlotRng rng)
        {
            this.rng = rng;
            cellStep = size.y * 0.42f;

            Root = CreateRect("Reel View", parent, size, anchoredPosition);
            Image reelBackground = Root.gameObject.AddComponent<Image>();
            reelBackground.color = new Color(0.87f, 0.98f, 1f, 0.88f);

            Mask mask = Root.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            Outline outline = Root.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.08f, 0.08f, 0.25f, 0.9f);
            outline.effectDistance = new Vector2(3f, -3f);

            strip = CreateRect("Symbol Strip", Root, size, Vector2.zero);
            strip.anchorMin = new Vector2(0.5f, 0.5f);
            strip.anchorMax = new Vector2(0.5f, 0.5f);

            Vector2 cellSize = new Vector2(size.x * 0.82f, size.y * 0.36f);
            for (int i = 0; i < CellCount; i++)
            {
                RectTransform cell = CreateRect("Symbol " + i, strip, cellSize, new Vector2(0f, (CenterCellIndex - i) * cellStep));
                Image image = cell.gameObject.AddComponent<Image>();
                image.preserveAspect = true;
                image.raycastTarget = false;
                symbolImages[i] = image;
            }
        }

        public RectTransform Root { get; }
        public SlotSymbol CurrentSymbol { get; private set; }

        public void SettleOn(SlotSymbol symbol, IReadOnlyList<SlotSymbol> allSymbols)
        {
            CurrentSymbol = symbol;

            for (int i = 0; i < symbolImages.Length; i++)
            {
                SlotSymbol nextSymbol = i == CenterCellIndex ? symbol : allSymbols[rng.Next(allSymbols.Count)];
                ApplySymbol(symbolImages[i], nextSymbol);
            }

            strip.anchoredPosition = Vector2.zero;
        }

        public IEnumerator SpinTo(SlotSymbol finalSymbol, IReadOnlyList<SlotSymbol> allSymbols, float duration, int minimumCycles)
        {
            int totalSteps = Mathf.Max(18, minimumCycles * allSymbols.Count + rng.Next(6));
            int appliedSteps = 0;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float travel = EaseOutCubic(normalizedTime) * totalSteps;
                int desiredStep = Mathf.FloorToInt(travel);

                while (appliedSteps < desiredStep)
                {
                    AdvanceStrip(allSymbols[rng.Next(allSymbols.Count)]);
                    appliedSteps++;
                }

                float fractionalStep = travel - desiredStep;
                strip.anchoredPosition = new Vector2(0f, -fractionalStep * cellStep);
                yield return null;
            }

            SettleOn(finalSymbol, allSymbols);
            yield return BounceIntoPlace();
        }

        private IEnumerator BounceIntoPlace()
        {
            const float duration = 0.16f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float y = Mathf.Lerp(-18f, 0f, EaseOutBack(t));
                strip.anchoredPosition = new Vector2(0f, y);
                yield return null;
            }

            strip.anchoredPosition = Vector2.zero;
        }

        private void AdvanceStrip(SlotSymbol newTopSymbol)
        {
            for (int i = symbolImages.Length - 1; i > 0; i--)
            {
                symbolImages[i].sprite = symbolImages[i - 1].sprite;
                symbolImages[i].color = symbolImages[i - 1].color;
            }

            ApplySymbol(symbolImages[0], newTopSymbol);
        }

        private static void ApplySymbol(Image image, SlotSymbol symbol)
        {
            image.sprite = symbol.Sprite;
            image.color = Color.white;
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 size, Vector2 anchoredPosition)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(parent, false);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = size;
            rectTransform.anchoredPosition = anchoredPosition;
            return rectTransform;
        }

        private static float EaseOutCubic(float t)
        {
            float inverse = 1f - t;
            return 1f - inverse * inverse * inverse;
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }
}
