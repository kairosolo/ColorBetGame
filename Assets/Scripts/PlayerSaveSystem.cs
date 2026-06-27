using UnityEngine;

public static class PlayerSaveSystem
{
    private const string Prefix = "ColorBet_";
    private const string HasSaveKey = Prefix + "HasSave";
    private const string BalanceKey = Prefix + "Balance";
    private const string BetAmountKey = Prefix + "BetAmount";
    private const string SelectedColorKey = Prefix + "SelectedColor";
    private const string TotalSpinsKey = Prefix + "TotalSpins";
    private const string TotalWinsKey = Prefix + "TotalWins";
    private const string HighBalanceKey = Prefix + "HighBalance";

    public struct SaveData
    {
        public int balance;
        public int betAmount;
        public int selectedColorIndex;
        public int totalSpins;
        public int totalWins;
        public int highBalance;
    }

    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(HasSaveKey, 0) == 1;
    }

    public static SaveData Load(int defaultBalance, int defaultBetAmount)
    {
        if (!HasSave())
            return CreateDefault(defaultBalance, defaultBetAmount);

        return new SaveData
        {
            balance = PlayerPrefs.GetInt(BalanceKey, defaultBalance),
            betAmount = Mathf.Max(1, PlayerPrefs.GetInt(BetAmountKey, defaultBetAmount)),
            selectedColorIndex = PlayerPrefs.GetInt(SelectedColorKey, -1),
            totalSpins = PlayerPrefs.GetInt(TotalSpinsKey, 0),
            totalWins = PlayerPrefs.GetInt(TotalWinsKey, 0),
            highBalance = PlayerPrefs.GetInt(HighBalanceKey, defaultBalance)
        };
    }

    public static void Save(SaveData data)
    {
        PlayerPrefs.SetInt(HasSaveKey, 1);
        PlayerPrefs.SetInt(BalanceKey, data.balance);
        PlayerPrefs.SetInt(BetAmountKey, data.betAmount);
        PlayerPrefs.SetInt(SelectedColorKey, data.selectedColorIndex);
        PlayerPrefs.SetInt(TotalSpinsKey, data.totalSpins);
        PlayerPrefs.SetInt(TotalWinsKey, data.totalWins);
        PlayerPrefs.SetInt(HighBalanceKey, data.highBalance);
        PlayerPrefs.Save();
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(HasSaveKey);
        PlayerPrefs.DeleteKey(BalanceKey);
        PlayerPrefs.DeleteKey(BetAmountKey);
        PlayerPrefs.DeleteKey(SelectedColorKey);
        PlayerPrefs.DeleteKey(TotalSpinsKey);
        PlayerPrefs.DeleteKey(TotalWinsKey);
        PlayerPrefs.DeleteKey(HighBalanceKey);
        PlayerPrefs.Save();
    }

    private static SaveData CreateDefault(int defaultBalance, int defaultBetAmount)
    {
        return new SaveData
        {
            balance = defaultBalance,
            betAmount = defaultBetAmount,
            selectedColorIndex = -1,
            totalSpins = 0,
            totalWins = 0,
            highBalance = defaultBalance
        };
    }
}
