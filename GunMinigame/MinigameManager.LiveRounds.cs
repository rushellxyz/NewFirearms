using System.Globalization;
using TMPro;
using UnityEngine;

namespace GunMinigame
{
    public partial class MinigameManager
    {
        private TextMeshProUGUI liveRoundCounter;
        private int displayedLiveRoundCount = -1;

        private void PrepareLiveRoundCounter()
        {
            liveRoundCounter = new GameObject("MinigameLiveRoundCounter").AddComponent<TextMeshProUGUI>();
            liveRoundCounter.enabled = false;
            liveRoundCounter.raycastTarget = false;

            // The trader reputation label shares Retro GamingPix with the escape surgery guide.
            // This label is available in both the full release and the demo.
            var reputationLabel = PlayerCamera.main.traderRepText;
            if (reputationLabel != null && reputationLabel.font != null)
                liveRoundCounter.font = reputationLabel.font;

            RectTransform rect = liveRoundCounter.rectTransform;
            rect.SetParent(hideShowButton.rectTransform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(1f, 0.5f);
            float height = hideShowButton.rectTransform.sizeDelta.y;
            rect.sizeDelta = new Vector2(size.x * 0.25f, height);
            rect.anchoredPosition = new Vector2(size.x * 0.5f, 0f);
            liveRoundCounter.alignment = TextAlignmentOptions.MidlineRight;
            liveRoundCounter.fontSize = height * 0.8f;
            liveRoundCounter.color = Color.red;
        }

        private void UpdateLiveRoundCounter()
        {
            int? count = Plugin.IsMarksman(body) ? gun.LiveRoundCount : null;
            if (count.HasValue && displayedLiveRoundCount != count.Value)
            {
                displayedLiveRoundCount = count.Value;
                liveRoundCounter.text = count.Value.ToString(CultureInfo.InvariantCulture);
            }
            liveRoundCounter.enabled = count.HasValue;
        }
    }
}
