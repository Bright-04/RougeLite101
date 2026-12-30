using System.IO;
using UnityEngine;

/// <summary>
/// Holds the current save in memory, so the player and the shops can each update their own part.
/// </summary>
public static class SaveSystem
{
    private const string SaveFolder = "GameSaves";

    private static SaveFileStore store;
    private static GameSaveData current;

    private static SaveFileStore Store =>
        store ??= new SaveFileStore(Path.Combine(Application.persistentDataPath, SaveFolder));

    /// <summary>The loaded save. For a new game this is empty and <c>hasPlayer</c> is false.</summary>
    public static GameSaveData Current => current ??= Store.Load() ?? new GameSaveData();

    /// <summary>Writes the current save to disk.</summary>
    public static bool Write()
    {
        return Store.Save(Current);
    }

    /// <summary>Updates a shop in the current save. Call <see cref="Write"/> to put it on disk.</summary>
    public static void StoreShop(ShopSaveData shop)
    {
        Current.shops.RemoveAll(saved => saved.shopId == shop.shopId);
        Current.shops.Add(shop);
    }

    /// <summary>Every shop gets new goods the next time the player comes to the hub.</summary>
    public static void ForgetShops()
    {
        Current.shops.Clear();
    }

    public static ShopSaveData FindShop(string shopId)
    {
        return Current.shops.Find(saved => saved.shopId == shopId);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        store = null;
        current = null;
    }
}
