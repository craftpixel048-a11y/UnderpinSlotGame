
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private Image[] symbols;
    [SerializeField] private Sprite[] symbolSprites;

    [Header("Reel Settings")]
    [SerializeField] private float symbolSpacing = 96f;
    [SerializeField] private float spinSpeed = 800f;
    [SerializeField] private float acceleration = 1600f;
    [SerializeField] private float decelerationTime = 0.5f;

    [Header("Debug")]
    [SerializeField] private float testDuration = 2f;

    public bool IsSpinning { get; private set; }
    public int FinalSymbolID { get; private set; } = -1;

    private int[] symbolIDs;
    private float scrollOffset;
    private int centerIndex;

    private void Awake()
    {
        InitializeReel();
    }

    private void InitializeReel()
    {
        symbolIDs = new int[symbols.Length];
        centerIndex = symbols.Length / 2;
        scrollOffset = 0f;

        for (int i = 0; i < symbols.Length; i++)
        {
            symbolIDs[i] = i % symbolSprites.Length;
            symbols[i].sprite = symbolSprites[symbolIDs[i]];
        }

        UpdateSymbolPositions();
    }

    public void StartSpin(int resultID, float duration)
    {
        if (IsSpinning)
            return;

        if (resultID < 0 || resultID >= symbolSprites.Length)
            return;

        IsSpinning = true;
        FinalSymbolID = -1;

        StartCoroutine(SpinRoutine(resultID, duration));
    }

    private IEnumerator SpinRoutine(int resultID, float duration)
    {
        float speed = 0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            speed = Mathf.MoveTowards(
                speed,
                spinSpeed,
                acceleration * Time.deltaTime
            );

            Scroll(speed * Time.deltaTime, -1);

            elapsed += Time.deltaTime;
            yield return null;
        }

        int remainingSteps = centerIndex + 2;

        float minimumDistance =
            remainingSteps * symbolSpacing - scrollOffset;

        float stopDistance = minimumDistance;

        float preferredDistance =
            speed * decelerationTime * 0.5f;

        while (stopDistance < preferredDistance)
        {
            stopDistance += symbolSpacing;
            remainingSteps++;
        }

        float stopTime = speed > 0f
            ? 2f * stopDistance / speed
            : decelerationTime;

        stopTime = Mathf.Max(stopTime, 0.01f);

        elapsed = 0f;
        float previousDistance = 0f;

        while (elapsed < stopTime)
        {
            elapsed = Mathf.Min(
                elapsed + Time.deltaTime,
                stopTime
            );

            float t = elapsed / stopTime;
            float easedT = 1f - (1f - t) * (1f - t);

            float distance = stopDistance * easedT;
            float movement = distance - previousDistance;

            ScrollStopping(
                movement,
                resultID,
                ref remainingSteps
            );

            previousDistance = distance;

            yield return null;
        }

        if (remainingSteps > 0)
        {
            ScrollStopping(
                remainingSteps * symbolSpacing - scrollOffset,
                resultID,
                ref remainingSteps
            );
        }

        scrollOffset = 0f;
        UpdateSymbolPositions();

        FinalSymbolID = symbolIDs[centerIndex];
        IsSpinning = false;

        Debug.Log(
            gameObject.name +
            " Result ID: " + FinalSymbolID
        );
    }

    private void Scroll(float distance, int forcedID)
    {
        scrollOffset += distance;

        while (scrollOffset >= symbolSpacing)
        {
            scrollOffset -= symbolSpacing;
            RecycleSymbol(forcedID);
        }

        UpdateSymbolPositions();
    }


    private void ScrollStopping(
        float distance,
        int resultID,
        ref int remainingSteps)
    {
        scrollOffset += distance;

        while (scrollOffset >= symbolSpacing - 0.001f
               && remainingSteps > 0)
        {
            scrollOffset = Mathf.Max(
                0f,
                scrollOffset - symbolSpacing
            );

            remainingSteps--;

            int newID;

            if (remainingSteps == centerIndex)
            {
                newID = resultID;
            }
            else if (remainingSteps == centerIndex + 1)
            {
                newID = GetRandomSymbol(
                    symbolIDs[0],
                    resultID
                );
            }
            else
            {
                newID = GetRandomSymbol(
                    symbolIDs[0],
                    -1
                );
            }

            RecycleSymbol(newID);
        }

        UpdateSymbolPositions();
    }

private void RecycleSymbol(int forcedID)
    {
        int newID = forcedID >= 0
            ? forcedID
            : GetRandomSymbol(symbolIDs[0], -1);

        Image recycledImage = symbols[symbols.Length - 1];

        for (int i = symbols.Length - 1; i > 0; i--)
        {
            symbols[i] = symbols[i - 1];
            symbolIDs[i] = symbolIDs[i - 1];
        }

        symbols[0] = recycledImage;
        symbolIDs[0] = newID;

        recycledImage.sprite = symbolSprites[newID];
    }

    private int GetRandomSymbol(int excludedA, int excludedB)
    {
        int id;

        do
        {
            id = Random.Range(0, symbolSprites.Length);
        }
        while (id == excludedA || id == excludedB);

        return id;
    }

    private void UpdateSymbolPositions()
    {
        for (int i = 0; i < symbols.Length; i++)
        {
            float y =
                (centerIndex - i) * symbolSpacing
                - scrollOffset;

            symbols[i].rectTransform.anchoredPosition =
                new Vector2(0f, y);
        }
    }

    [ContextMenu("Test Random Spin")]
    private void TestRandomSpin()
    {
        if (!Application.isPlaying)
            return;

        int randomID = Random.Range(
            0, symbolSprites.Length
        );

        StartSpin(randomID, testDuration);
    }
}
