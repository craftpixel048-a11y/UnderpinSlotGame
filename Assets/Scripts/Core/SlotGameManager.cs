
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotGameManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("UI References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private SlotUIController uiController;
    [SerializeField] private ResultPopupController popupController;

    [Header("Animation References")]
    [SerializeField] private Animator leverAnimator;

    [Header("Spin Settings")]
    [SerializeField] private int symbolCount = 4;
    [SerializeField] private float baseSpinDuration = 2f;
    [SerializeField] private float reelStopDelay = 0.5f;

    [Header("Virtual Credit Settings")]
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int betAmount = 10;
    [SerializeField] private int winReward = 100;

    [Header("Audio References")]
    [SerializeField] private SlotAudioController audioController;

    public bool IsSpinning { get; private set; }

    private int currentCredits;
    private int lastWin;

    private void Start()
    {
        currentCredits = startingCredits;
        lastWin = 0;

        spinButton.onClick.AddListener(Spin);

        RefreshUI();

        spinButton.interactable =
            currentCredits >= betAmount;
    }

    public void Spin()
    {
        if (IsSpinning)
            return;

        if (popupController != null && popupController.IsOpen)
            return;

        if (currentCredits < betAmount)
        {
            Debug.Log("Not enough virtual credits.");
            return;
        }

        StartCoroutine(SpinRoutine());
    }


    private IEnumerator SpinRoutine()
    {
        IsSpinning = true;
        spinButton.interactable = false;

        if (audioController != null)
        {
            audioController.PlayLeverPull();
            audioController.StartReelSpin();
        }

        currentCredits -= betAmount;
        lastWin = 0;

        RefreshUI();

        if (leverAnimator != null)
        {
            leverAnimator.SetTrigger("Pull");
        }

        int[] results = new int[reels.Length];

        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(0, symbolCount);
        }

        for (int i = 0; i < reels.Length; i++)
        {
            float duration =
                baseSpinDuration + i * reelStopDelay;

            reels[i].StartSpin(results[i], duration);
        }

        bool[] reelStopped = new bool[reels.Length];

        while (!AllReelsStopped())
        {
            for (int i = 0; i < reels.Length; i++)
            {
                if (!reels[i].IsSpinning && !reelStopped[i])
                {
                    reelStopped[i] = true;

                    if (audioController != null)
                    {
                        audioController.PlayReelStop();
                    }
                }
            }

            yield return null;
        }

        for (int i = 0; i < reels.Length; i++)
        {
            if (!reelStopped[i])
            {
                reelStopped[i] = true;

                if (audioController != null)
                {
                    audioController.PlayReelStop();
                }
            }
        }

        if (audioController != null)
        {
            audioController.StopReelSpin();
        }

        EvaluateResult();

        RefreshUI();

        if (lastWin > 0 && popupController != null)
        {
            if (audioController != null)
            {
                audioController.PlayWin();
            }

            popupController.ShowWin(lastWin);

            yield return new WaitUntil(
                () => !popupController.IsOpen
            );
        }

        IsSpinning = false;

        spinButton.interactable =
            currentCredits >= betAmount;
    }


    private bool AllReelsStopped()
    {
        foreach (ReelController reel in reels)
        {
            if (reel.IsSpinning)
                return false;
        }

        return true;
    }

    private void EvaluateResult()
    {
        int first = reels[0].FinalSymbolID;
        int second = reels[1].FinalSymbolID;
        int third = reels[2].FinalSymbolID;

        Debug.Log(
            "Final Results: " +
            first + ", " + second + ", " + third
        );

        if (first >= 0 &&
            first == second &&
            second == third)
        {
            lastWin = winReward;
            currentCredits += lastWin;

            Debug.Log("WIN! Virtual credits: " + lastWin);
        }
        else
        {
            lastWin = 0;

            Debug.Log("No matching combination.");
        }
    }

    private void RefreshUI()
    {
        if (uiController != null)
        {
            uiController.UpdateAll(
                currentCredits,
                betAmount,
                lastWin
            );
        }
    }

    private void OnDestroy()
    {
        if (spinButton != null)
        {
            spinButton.onClick.RemoveListener(Spin);
        }
    }
}
