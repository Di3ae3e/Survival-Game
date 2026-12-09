using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    [SerializeField] private ItemsRegistry itemRegistry;
    [SerializeField] private GameObjectsRegistry objectsRegistry;
    [SerializeField] private EnemiesRegistry enemiesRegistry;
    private string path => Path.Combine(Application.persistentDataPath, "save.json");

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public bool HasSave()
    {
        return File.Exists(path);
    }
    public bool DeleteSave()
    {
        try
        {
            if (HasSave())
                File.Delete(path);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }
    public bool Save()
    {
        try
        {
            SaveData saveData = new SaveData();
            ChunkManager chunkManager = FindAnyObjectByType<ChunkManager>();

            GameObject player = GameObject.FindWithTag("Player");
            SavePlayerStats(saveData, player);
            SaveInventory(saveData, player);
            SaveWorldState(saveData, chunkManager);
            SaveBuildings(saveData);
            SaveEnemies(saveData);
            
            saveData.settingsData = SettingsManager.Instance.GetSaveData();

            File.WriteAllText(path, JsonUtility.ToJson(saveData, true));

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"ошибка сохранения: {e.Message}");
            return false;
        }
    }
    public bool Load()
    {
        ChunkManager chunkManager = FindAnyObjectByType<ChunkManager>();

        if (!HasSave())
        {
            FindAnyObjectByType<DayNightCycle>().InitDefault();
            chunkManager.StartGenerate();
            return false;
        }

        SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));

        GameObject player = GameObject.FindWithTag("Player");
        
        LoadPlayerStats(saveData, player);
        LoadInventory(saveData, player);
        LoadWorldState(saveData, chunkManager);
        LoadBuildings(saveData);
        LoadEnemies(saveData);

        SettingsManager.Instance.ApplySaveData(saveData.settingsData);

        return true;
    }

    //Save
    private void SavePlayerStats(SaveData save, GameObject player)
    {
        save.playerSaveData = new PlayerSaveData();
        save.playerSaveData.playerHealth = player.GetComponent<PlayerHealth>().CurrentHealth;
        save.playerSaveData.playerHunger = player.GetComponent<PlayerHunger>().CurrentHunger;
        save.playerSaveData.playerPosition = player.transform.position;
    }
    private void SaveInventory(SaveData save, GameObject player)
    {
        save.playerSaveData.slots = new List<InventorySlotSaveData>();
        List<InventorySlot> inventory = player.GetComponent<Inventory>().GetItemsInInventory();
        foreach (var slot in inventory)
        {
            if (slot.ItemInSlot == null) continue;
            InventorySlotSaveData slotSaveData = new InventorySlotSaveData();
            slotSaveData.itemId = slot.ItemInSlot.ID;
            slotSaveData.count = slot.ItemsCount;
            slotSaveData.slotIndex = slot.SlotIndex;
            save.playerSaveData.slots.Add(slotSaveData);
        }
    }
    private void SaveWorldState(SaveData save, ChunkManager chunkManager)
    {
        save.worldData = new WorldData();
        save.worldData.seed = FindAnyObjectByType<ChunkManager>().Seed;
        DayNightCycle cycle = FindAnyObjectByType<DayNightCycle>();
        save.worldData.days = cycle.Days;
        save.worldData.hours = cycle.Hours;
        save.worldData.minutes = cycle.Minutes;

        save.harvestedData = new HarvestedData[chunkManager.HarvestedPositions.Count];

        for (int i = 0; i < save.harvestedData.Length; i++)
        {
            save.harvestedData[i] = new HarvestedData();
            save.harvestedData[i].position = chunkManager.HarvestedPositions[i];
        }

        save.rareItemSpawnData = new RareItemSpawnData();
        save.rareItemSpawnData.rareItemPositions = chunkManager.RareItemPositions;
        save.rareItemSpawnData.pickedRareItems = chunkManager.PickedRareItems;
    }
    private void SaveBuildings(SaveData save)
    {
        GameObject[] buildings = GameObject.FindGameObjectsWithTag("Building");
        save.buildingData = new BuildingData[buildings.Length];
        for (int i = 0; i < buildings.Length; i++)
        {
            save.buildingData[i] = new BuildingData();
            save.buildingData[i].type = buildings[i].GetComponent<Building>().ID;
            save.buildingData[i].position = buildings[i].transform.position;
            save.buildingData[i].rotation = buildings[i].transform.rotation;
        }
    }
    private void SaveEnemies(SaveData save)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        save.enemyData = new EnemyData[enemies.Length];
        for (int i = 0; i < enemies.Length; i++)
        {
            save.enemyData[i] = new EnemyData();
            save.enemyData[i].position = enemies[i].transform.position;
            save.enemyData[i].type = enemies[i].GetComponent<Enemy>().ID;
            save.enemyData[i].health = enemies[i].GetComponent<HealthSystem>().Health;
        }
    }

    //Load
    private void LoadPlayerStats(SaveData save, GameObject player)
    {
        player.GetComponent<PlayerHunger>().SetHunger(save.playerSaveData.playerHunger);
        player.GetComponent<PlayerHealth>().SetHealth(save.playerSaveData.playerHealth);
        player.transform.position = save.playerSaveData.playerPosition;
    }
    private void LoadInventory(SaveData save, GameObject player)
    {
        List<InventorySlot> playerInventory = player.GetComponent<Inventory>().GetItemsInInventory();
        foreach (var slot in save.playerSaveData.slots)
        {
            playerInventory[slot.slotIndex].AddItems(itemRegistry.GetByID(slot.itemId), slot.count);
        }
    }
    private void LoadWorldState(SaveData save, ChunkManager chunkManager)
    {
        FindAnyObjectByType<DayNightCycle>().SetTime(
            save.worldData.minutes,
            save.worldData.hours,
            save.worldData.days
            );

        List<Vector3> positions = new List<Vector3>();
        foreach (var harvestData in save.harvestedData)
        {
            positions.Add(harvestData.position);
        }
        
        chunkManager.SetHarvestedPositions(positions);
        chunkManager.SetRareItemPositions(save.rareItemSpawnData.rareItemPositions);
        chunkManager.SetSeed(save.worldData.seed);
        chunkManager.SetPickedRareItems(save.rareItemSpawnData.pickedRareItems);
        chunkManager.StartGenerate();

    }
    private void LoadBuildings(SaveData save)
    {
        foreach (var building in save.buildingData)
        {
            GameObject spawnedBuilding = Instantiate(objectsRegistry.GetByType(building.type), building.position, building.rotation);
            if (spawnedBuilding.TryGetComponent(out IPlaceable placeable))
            {
                placeable.Activate();
            }
        }
    }
    private void LoadEnemies(SaveData save)
    {
        foreach (var enemy in save.enemyData)
        {
            GameObject spawnedEnemy = Instantiate(enemiesRegistry.GetByID(enemy.type), enemy.position, Quaternion.identity);
            spawnedEnemy.GetComponent<HealthSystem>().SetHealth(enemy.health);
        }
    }
}
