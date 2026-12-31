using UnityEngine;
using System.IO;
using UnityEngine.XR;

public class SaveSystem
{
    // TODO: toggle to true when releasing build
    private static bool _release = false;
    private static string _debugFilePath = Application.dataPath + "/Scripts/Resources/SaveData";
    private static string _releaseFilePath = Application.persistentDataPath;
    
    private static SaveData _saveData = new SaveData();

    public delegate void SaveComplete();
    public static event SaveComplete OnSaveComplete;
    public delegate void LoadComplete();
    public static event LoadComplete OnLoadComplete;
    
    [System.Serializable]
    public struct SaveData
    {
        public SessionData sessionData;
        public PlayerSaveData playerData;
        public InventorySaveData inventoryData;
        public GameSaveData gameSaveData;
    }

    public static string SaveFileName()
    {
        return _release ? _releaseFilePath + "/save.save" : _debugFilePath + "/save.save";
    }

    public static bool SaveDataExists()
    {
        return File.Exists(SaveFileName());
    }

    public static void Save()
    {
        HandleSaveData();
        
        File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
        
        OnSaveComplete?.Invoke();
    }

    private static void HandleSaveData()
    {
        if (GameManager.Instance)
        {
            GameManager.Instance.Save(ref _saveData.sessionData, ref _saveData.gameSaveData); 
            if (GameManager.Instance.Player) GameManager.Instance.Player.Save(ref _saveData.playerData, ref _saveData.sessionData);
            if (GameManager.Instance.EndDoor) GameManager.Instance.EndDoor.Save(ref _saveData.gameSaveData);
        }
        if (InventoryManager.Instance) InventoryManager.Instance.Save(ref _saveData.inventoryData);
    }

    public static void Load()
    {
        string saveContext = File.ReadAllText(SaveFileName());
        
        _saveData = JsonUtility.FromJson<SaveData>(saveContext);
        HandleLoadData();
        
        OnLoadComplete?.Invoke();
    }

    private static void HandleLoadData()
    {
        GameManager.Instance.Load(ref _saveData);
        if (GameManager.Instance.Player) GameManager.Instance.Player.Load(ref _saveData.playerData, ref _saveData.sessionData);
        if (InventoryManager.Instance) InventoryManager.Instance.Load(ref _saveData.inventoryData);
        if (GameManager.Instance.PostRunStatsMenuUI) GameManager.Instance.PostRunStatsMenuUI.Load(ref _saveData);
        if (GameManager.Instance.StatsMenu) GameManager.Instance.StatsMenu.Load(ref _saveData);
    }

    public static void Delete()
    {
        if (!SaveDataExists()) return;
        File.Delete(SaveFileName());
    }

    public static void ResetToStartingSaveState(int seed = 0)
    {
        // Clear items and stats
        _saveData.inventoryData.spells = null;
        _saveData.inventoryData.equippedSpell1.name = "";
        _saveData.inventoryData.equippedSpell2.name = "";
        _saveData.inventoryData.consumables = null;
        _saveData.inventoryData.equippedConsumable1.name = "";
        _saveData.inventoryData.equippedConsumable2.name = "";
        
        // Reset counters
        if (GameManager.Instance.Player)
        {
            GameManager.Instance.Player.Embers = 0;
            GameManager.Instance.Player.HealthWishCount = -1;
            GameManager.Instance.Player.ManaWishCount = -1;
        }
        
        File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
        
        // Once items and stats cleared, add the starting stats and items for the chosen character
        if (GameManager.Instance) GameManager.Instance.ResetStatsAndItems(seed);
        
        _saveData.sessionData.savedToProfile = false;
        
        // Save this fresh character
        Save();
    }

    public static void ClearGameSaveData()
    {
        _saveData.gameSaveData.attemptedRuns = 0;
        _saveData.gameSaveData.wardenSuccesses = 0;
        _saveData.gameSaveData.pyromancerSuccesses = 0;
        _saveData.gameSaveData.houndSuccesses = 0;
        _saveData.gameSaveData.totalEmbersDeposited = 0;
        _saveData.gameSaveData.totalPlayTime = 0;
        _saveData.gameSaveData.totalEnemiesSlain = 0;
        _saveData.gameSaveData.totalDamageTaken = 0;
        _saveData.gameSaveData.totalMoneyCollected = 0;
        _saveData.gameSaveData.totalMoneySpent = 0;
        _saveData.gameSaveData.totalWishesMade = 0;

        Save();
    }

    public static void SaveSeedToSaveState(int seed)
    {
        _saveData.sessionData.runSeed = seed;
        
        Save();
    }
}
