using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ColorBetGame : MonoBehaviour
{
    private const int ResultCount = 3;

    [Serializable]
    public class ColorOption
    {
        public string name;
        public Color displayColor;
    }

    [SerializeField] private NpcChat npcChat;
    [SerializeField] private ColorBetVisuals visuals;
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private float spinDuration = 1.6f;
    [SerializeField] private float slotRevealDelay = 0.45f;
    [SerializeField] private List<ColorOption> colors = new List<ColorOption>
    {
        new ColorOption { name = "Red", displayColor = new Color(0.85f, 0.2f, 0.2f) },
        new ColorOption { name = "Green", displayColor = new Color(0.2f, 0.75f, 0.3f) },
        new ColorOption { name = "Blue", displayColor = new Color(0.25f, 0.45f, 0.9f) },
        new ColorOption { name = "Yellow", displayColor = new Color(0.95f, 0.85f, 0.2f) },
        new ColorOption { name = "Purple", displayColor = new Color(0.65f, 0.3f, 0.85f) },
        new ColorOption { name = "Orange", displayColor = new Color(0.95f, 0.5f, 0.15f) }
    };

    private int balance;
    private int selectedColorIndex = -1;
    private int betAmount = 50;
    private readonly int[] displayResults = new int[ResultCount];
    private readonly int[] lockedSlots = new int[ResultCount];
    private readonly bool[] slotLocked = new bool[ResultCount];

    private string statusMessage = "Pick a color and place your bet.";
    private readonly List<string> history = new List<string>();
    private Vector2 historyScroll;
    private Vector2 mainScroll;

    private bool isSpinning;
    private float juiceTimer;
    private float flashTimer;
    private int lastMatchCount;
    private bool lastWasWin;
    private Vector2 shakeOffset;
    private string celebrationText = string.Empty;

    private readonly int[] quickBetAmounts = { 10, 25, 50, 100, 250 };
    private readonly int[] payoutMultipliers = { 0, 2, 5, 15 };

    private int totalSpins;
    private int totalWins;
    private int highBalance;

    public int ColorCount => colors.Count;

    public ColorOption GetColorOption(int index) => colors[index];

    private void Start()
    {
        LoadGame();

        ResetResultSlots();
        history.Add("3 colors roll each spin — duplicates count!");
        history.Add("Payouts: 1 match = 2x | 2 matches = 5x | 3 matches = 15x");

        if (PlayerSaveSystem.HasSave())
            history.Add("Progress loaded from save.");

        if (npcChat == null)
            npcChat = FindFirstObjectByType<NpcChat>();

        if (visuals == null)
            visuals = GetComponent<ColorBetVisuals>();

        if (visuals != null)
        {
            visuals.ResetResults();
            if (selectedColorIndex >= 0)
                visuals.SetSelectedColor(selectedColorIndex);
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private void OnDisable()
    {
        SaveGame();
    }

    private void LoadGame()
    {
        PlayerSaveSystem.SaveData save = PlayerSaveSystem.Load(startingBalance, betAmount);
        balance = save.balance;
        betAmount = save.betAmount;
        selectedColorIndex = save.selectedColorIndex;
        totalSpins = save.totalSpins;
        totalWins = save.totalWins;
        highBalance = save.highBalance;
    }

    private void SaveGame()
    {
        if (balance > highBalance)
            highBalance = balance;

        PlayerSaveSystem.Save(new PlayerSaveSystem.SaveData
        {
            balance = balance,
            betAmount = betAmount,
            selectedColorIndex = selectedColorIndex,
            totalSpins = totalSpins,
            totalWins = totalWins,
            highBalance = highBalance
        });
    }

    private void ResetProgress()
    {
        PlayerSaveSystem.DeleteSave();
        balance = startingBalance;
        betAmount = 50;
        selectedColorIndex = -1;
        totalSpins = 0;
        totalWins = 0;
        highBalance = startingBalance;
        history.Clear();
        history.Add("Save wiped. Fresh start!");
        history.Add("Payouts: 1 match = 2x | 2 matches = 5x | 3 matches = 15x");
        statusMessage = "Progress reset.";

        if (visuals != null)
        {
            visuals.ResetResults();
            visuals.SetSelectedColor(-1);
        }

        SaveGame();
    }

    private void Update()
    {
        if (juiceTimer > 0f)
            juiceTimer -= Time.deltaTime;
        if (flashTimer > 0f)
            flashTimer -= Time.deltaTime;
        if (celebrationText.Length > 0 && flashTimer <= 0f)
            celebrationText = string.Empty;

        if (visuals != null)
            visuals.ApplyShake(shakeOffset * 0.15f);
    }

    private void OnGUI()
    {
        TavernUIStyles.EnsureInitialized();

        const float width = 390f;
        const float height = 520f;
        const float historyBlockHeight = 72f;
        float x = Screen.width - width - 8f;
        float y = 8f;

        TavernUIStyles.BeginPaddedPanel(new Rect(x, y, width, height));

        float mainScrollHeight = height - historyBlockHeight - 36f;
        mainScroll = GUILayout.BeginScrollView(mainScroll, false, true, GUILayout.Height(mainScrollHeight));

        GUILayout.Label(isSpinning ? "COLOR WHEEL SPINNING" : "Color Bet Game", TavernUIStyles.Header);
        GUILayout.Label($"Balance  ${balance}     High  ${highBalance}", TavernUIStyles.Gold);
        GUILayout.Label($"Spins  {totalSpins}     Wins  {totalWins}", TavernUIStyles.Muted);

        if (celebrationText.Length > 0)
            GUILayout.Label(celebrationText, TavernUIStyles.Celebrate);

        GUILayout.Space(2f);
        GUILayout.Label("Payouts: 0 = loss  |  1 match = 2x  |  2 = 5x  |  3 = 15x", TavernUIStyles.Muted);
        GUILayout.Space(4f);

        GUIStyle statusStyle = isSpinning ? TavernUIStyles.Gold : TavernUIStyles.Body;
        if (flashTimer > 0f)
            statusStyle = lastWasWin ? TavernUIStyles.StatusWin : TavernUIStyles.StatusLoss;
        GUILayout.Label(statusMessage, statusStyle);

        GUILayout.Space(4f);
        GUILayout.Label("Pick a color", TavernUIStyles.SubHeader);
        DrawColorButtons();

        GUILayout.Space(4f);
        GUILayout.Label("Bet amount", TavernUIStyles.SubHeader);
        DrawBetControls();

        GUILayout.Space(6f);
        GUI.enabled = CanSpin();
        GUIStyle spinStyle = CanSpin() ? TavernUIStyles.SpinButton : TavernUIStyles.SpinButtonDisabled;
        string spinLabel = isSpinning ? "Spinning..." : "SPIN!";
        if (GUILayout.Button(spinLabel, spinStyle, GUILayout.Height(34f)))
            StartSpin();
        GUI.enabled = true;

        GUILayout.Space(4f);
        if (GUILayout.Button("Reset Save", TavernUIStyles.Button, GUILayout.Height(24f)) && !isSpinning)
            ResetProgress();

        GUILayout.EndScrollView();

        GUILayout.Space(4f);
        GUILayout.Label("History", TavernUIStyles.SubHeader);
        historyScroll = GUILayout.BeginScrollView(historyScroll, false, true, GUILayout.Height(historyBlockHeight - 18f));
        foreach (string line in history)
            GUILayout.Label(line, TavernUIStyles.Muted);
        GUILayout.EndScrollView();

        TavernUIStyles.EndPaddedPanel();
    }

    private void DrawColorButtons()
    {
        const int columns = 2;
        const float buttonHeight = 30f;

        for (int i = 0; i < colors.Count; i++)
        {
            if (i % columns == 0)
                GUILayout.BeginHorizontal();

            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            ColorOption option = colors[i];
            bool isSelected = selectedColorIndex == i;

            if (TavernUIStyles.ColorPickButton(option.displayColor, option.name, isSelected, !isSpinning, buttonHeight) && !isSpinning)
            {
                selectedColorIndex = i;
                if (visuals != null)
                    visuals.SetSelectedColor(i);
            }

            GUILayout.EndVertical();

            if (i % columns == columns - 1 || i == colors.Count - 1)
                GUILayout.EndHorizontal();
        }
    }

    private void DrawBetControls()
    {
        GUILayout.BeginHorizontal();
        foreach (int amount in quickBetAmounts)
        {
            bool isSelected = betAmount == amount;
            GUIStyle style = isSelected ? TavernUIStyles.ButtonSelected : TavernUIStyles.Button;
            string label = isSelected ? $"${amount}  ✓" : $"${amount}";
            if (GUILayout.Button(label, style, GUILayout.Height(28f), GUILayout.ExpandWidth(true)) && !isSpinning)
                betAmount = amount;
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(2f);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Custom", TavernUIStyles.Muted, GUILayout.Width(52f));
        if (isSpinning)
            GUILayout.Label($"${betAmount}", TavernUIStyles.Gold, GUILayout.ExpandWidth(true));
        else
        {
            string betText = GUILayout.TextField(betAmount.ToString(), TavernUIStyles.TextField, GUILayout.Height(26f), GUILayout.ExpandWidth(true));
            if (int.TryParse(betText, out int parsed) && parsed > 0)
                betAmount = parsed;
        }
        GUILayout.EndHorizontal();
    }

    private bool CanSpin()
    {
        return !isSpinning
            && selectedColorIndex >= 0
            && betAmount > 0
            && betAmount <= balance
            && colors.Count > 0;
    }

    private void StartSpin()
    {
        if (!CanSpin())
        {
            if (selectedColorIndex < 0)
                statusMessage = "Select a color first.";
            else if (betAmount > balance)
                statusMessage = "Insufficient balance for that bet.";
            return;
        }

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        celebrationText = string.Empty;
        balance -= betAmount;
        ResetResultSlots();
        statusMessage = "The wheel is spinning...";

        if (visuals != null)
            visuals.BeginSpin(spinDuration);

        int[] finalResults = new int[ResultCount];
        for (int i = 0; i < ResultCount; i++)
            finalResults[i] = UnityEngine.Random.Range(0, colors.Count);

        float tickInterval = 0.07f;
        float elapsed = 0f;
        while (elapsed < spinDuration)
        {
            for (int i = 0; i < ResultCount; i++)
            {
                if (!slotLocked[i])
                {
                    int flickerColor = UnityEngine.Random.Range(0, colors.Count);
                    displayResults[i] = flickerColor;
                    if (visuals != null)
                        visuals.FlickerResultSlot(i, flickerColor);
                }
            }

            shakeOffset = UnityEngine.Random.insideUnitCircle * 4f;
            elapsed += tickInterval;
            yield return new WaitForSeconds(tickInterval);
        }

        shakeOffset = Vector2.zero;

        for (int slot = 0; slot < ResultCount; slot++)
        {
            displayResults[slot] = finalResults[slot];
            lockedSlots[slot] = finalResults[slot];
            slotLocked[slot] = true;

            if (visuals != null)
                visuals.RevealResultSlot(slot, finalResults[slot], finalResults[slot] == selectedColorIndex);

            shakeOffset = new Vector2(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-3f, 3f));
            yield return new WaitForSeconds(slotRevealDelay);
            shakeOffset = Vector2.zero;
        }

        ResolveSpin(finalResults);
        isSpinning = false;
    }

    private void ResolveSpin(int[] finalResults)
    {
        ColorOption picked = colors[selectedColorIndex];
        int matchCount = CountMatches(finalResults, selectedColorIndex);
        lastMatchCount = matchCount;

        string resultsText = BuildResultsText(finalResults);
        int payout = betAmount * payoutMultipliers[matchCount];
        lastWasWin = payout > 0;

        if (payout > 0)
        {
            balance += payout;
            juiceTimer = 2.5f;
            flashTimer = 1.2f;

            if (matchCount == 3)
                celebrationText = "*** TRIPLE MATCH! JACKPOT! ***";
            else if (matchCount == 2)
                celebrationText = "** DOUBLE MATCH! **";
            else
                celebrationText = "* Winner! *";

            statusMessage = $"You won ${payout}! {picked.name} matched {matchCount}x.";
            history.Add($"WIN  ${betAmount} on {picked.name} | {resultsText} | +${payout} ({matchCount} match)");
        }
        else
        {
            flashTimer = 0.8f;
            statusMessage = $"No match. Lost ${betAmount}. Results: {resultsText}.";
            history.Add($"LOSS ${betAmount} on {picked.name} | {resultsText}");
        }

        if (history.Count > 60)
            history.RemoveAt(0);
        historyScroll.y = float.MaxValue;

        if (balance <= 0)
        {
            balance = startingBalance;
            statusMessage += "  Broke! Balance reset.";
        }

        if (visuals != null)
            visuals.PlayResultEffect(matchCount, selectedColorIndex);

        totalSpins++;
        if (payout > 0)
            totalWins++;

        SaveGame();

        string aiSummary = BuildAiSummary(picked.name, betAmount, resultsText, matchCount, payout, balance);
        if (npcChat != null)
            npcChat.CommentOnGameResult(aiSummary);
    }

    private static int CountMatches(int[] results, int colorIndex)
    {
        int count = 0;
        foreach (int result in results)
            if (result == colorIndex)
                count++;
        return count;
    }

    private string BuildResultsText(int[] results)
    {
        var names = new List<string>();
        foreach (int index in results)
            names.Add(colors[index].name);
        return string.Join(", ", names);
    }

    private string BuildAiSummary(string pickedName, int bet, string resultsText, int matchCount, int payout, int newBalance)
    {
        var sb = new StringBuilder();
        sb.Append($"Player bet ${bet} on {pickedName}. ");
        sb.Append($"The three rolls were: {resultsText}. ");
        sb.Append($"{pickedName} appeared {matchCount} time(s). ");

        if (payout > 0)
            sb.Append($"They won ${payout} and now have ${newBalance}.");
        else
            sb.Append($"They lost the bet and now have ${newBalance}.");

        return sb.ToString();
    }

    private void ResetResultSlots()
    {
        for (int i = 0; i < ResultCount; i++)
        {
            displayResults[i] = -1;
            lockedSlots[i] = -1;
            slotLocked[i] = false;
        }
    }
}
