using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class StyleRankUI : MonoBehaviour
{
    [SerializeField] private StyleRank styleRank;           // The logic script to display
    [SerializeField] private TMP_Text rankText;             // The big rank letter
    [SerializeField] private Image meterFill;               // An Image set to Type: Filled
    [SerializeField] private CanvasGroup group;             // Used to hide everything when there's no rank

    [SerializeField] private float punchScale = 1.4f;       // How big the letter pops when the rank changes
    [SerializeField] private float punchRecoverSpeed = 8f;  // How quickly it shrinks back to normal

    private void OnEnable()
    {
        styleRank.OnRankChanged += HandleRankChanged;
    }

    private void OnDisable()
    {
        // Always unsubscribe so we don't get calls on a disabled or destroyed object
        styleRank.OnRankChanged -= HandleRankChanged;
    }

    private void Update()
    {
        // Keep the meter in sync with the score
        meterFill.fillAmount = styleRank.RankProgress;

        // Hide the whole display while the player has no rank
        group.alpha = styleRank.RankIndex >= 0 ? 1f : 0f;

        // Ease the letter's scale back to normal after a punch
        rankText.transform.localScale = Vector3.Lerp(
            rankText.transform.localScale, Vector3.one, punchRecoverSpeed * Time.deltaTime);
    }

    // Runs whenever the rank goes up or down
    private void HandleRankChanged(int newIndex)
    {
        rankText.text = styleRank.RankName;

        // Pop the letter bigger
        if (newIndex >= 0)
            rankText.transform.localScale = Vector3.one * punchScale;
    }
}