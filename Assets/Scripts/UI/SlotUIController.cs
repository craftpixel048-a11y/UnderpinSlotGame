
using UnityEngine;
using TMPro;

public class SlotUIController : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text winText;

    public void UpdateCredits(int credits)
    {
        creditsText.text = credits.ToString();
    }

    public void UpdateBet(int bet)
    {
        betText.text = bet.ToString();
    }

    public void UpdateWin(int win)
    {
        winText.text = win.ToString();
    }

    public void UpdateAll(int credits, int bet, int win)
    {
        UpdateCredits(credits);
        UpdateBet(bet);
        UpdateWin(win);
    }
}
