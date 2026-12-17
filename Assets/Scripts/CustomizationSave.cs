using System;
using UnityEngine;

/// <summary>
/// Moon bank, owned items and equipped items, saved in PlayerPrefs.
/// The first item of every category is always owned (the free default).
/// </summary>
public static class CustomizationSave
{
    private const string BankKey = "MoonBank";

    public static event Action OnChanged;

    public static int Moons => PlayerPrefs.GetInt(BankKey, 0);

    public static void AddMoons(int amount)
    {
        PlayerPrefs.SetInt(BankKey, Mathf.Max(0, Moons + amount));
    }

    public static bool IsOwned(CustomizationCatalog.Category category, int index) =>
        index == 0 || PlayerPrefs.GetInt($"Owned_{category}_{index}", 0) == 1;

    public static int Equipped(CustomizationCatalog.Category category) =>
        PlayerPrefs.GetInt($"Equipped_{category}", 0);

    public static bool TryBuy(CustomizationCatalog.Category category, int index, int cost)
    {
        if (IsOwned(category, index)) return true;
        if (Moons < cost) return false;
        PlayerPrefs.SetInt(BankKey, Moons - cost);
        PlayerPrefs.SetInt($"Owned_{category}_{index}", 1);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        return true;
    }

    public static void Equip(CustomizationCatalog.Category category, int index)
    {
        PlayerPrefs.SetInt($"Equipped_{category}", index);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    public static void Save() => PlayerPrefs.Save();
}
