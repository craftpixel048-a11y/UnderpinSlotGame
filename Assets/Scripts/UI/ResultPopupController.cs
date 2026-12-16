
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultPopupController : MonoBehaviour
{
    [Header("Popup References")]
    [SerializeField] private GameObject popupRoot;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private Button continueButton;

    public bool IsOpen => popupRoot.activeSelf;

    private void Awake()
    {
        continueButton.onClick.AddListener(HidePopup);
        HidePopup();
    }

    public void ShowWin(int reward)
    {
        titleText.text = "YOU WIN!";
        messageText.text = "Three matching symbols!";
        rewardText.text = "+" + reward + " CREDITS";

        popupRoot.SetActive(true);
    }

    public void HidePopup()
    {
        popupRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(HidePopup);
        }
    }

    [ContextMenu("Test Win Popup")]
    private void TestWinPopup()
    {
        if (Application.isPlaying)
        {
            ShowWin(100);
        }
    }
}
