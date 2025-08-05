using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager
{
    public Dictionary<int, Data.ScenarioData> ScenarioDic { get; set; } = new Dictionary<int, Data.ScenarioData>();
    public Dictionary<int, Data.StoryEffectData> StoryEffectDic { get; set; } = new Dictionary<int, Data.StoryEffectData>();
    public Dictionary<int, Data.ItemData> ItemDic { get; private set; } = new();
    public Dictionary<int, Data.SkillData> SkillDic { get; private set; } = new();

    private string inventorySavePath => Path.Combine(Application.persistentDataPath, "inventory.json");

    public void Init()
    {
        ScenarioDic = LoadJson<Data.ScenarioDataLoader, int, Data.ScenarioData>("ScenarioData").MakeDict();
        StoryEffectDic = LoadJson<Data.StoryEffectDataLoader, int, Data.StoryEffectData>("StoryEffectData").MakeDict();
        SkillDic = LoadJson<Data.SkillDataLoader, int, Data.SkillData>("SkillData").MakeDict();
        //ItemDic = LoadJson<Data.ItemDataLoader, int, Data.ItemData>("ItemData").MakeDict();

    }

    private Loader LoadJson<Loader, Key, Value>(string path) where Loader : ILoader<Key, Value>
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>(path);
        return JsonConvert.DeserializeObject<Loader>(textAsset.text);
    }

    // 인벤토리 저장
    public void SaveInventory(List<int> itemIds, List<int> quantities)
    {
        InventoryJsonData data = new InventoryJsonData
        {
            itemIds = itemIds,
            quantities = quantities
        };

        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(inventorySavePath, json);
        Debug.Log($"[DataManager] 인벤토리 저장 완료: {inventorySavePath}");
    }

    // 인벤토리 로드
    public void LoadInventory(out List<int> itemIds, out List<int> quantities)
    {
        itemIds = new List<int>();
        quantities = new List<int>();

        if (!File.Exists(inventorySavePath))
        {
            Debug.LogWarning("[DataManager] 인벤토리 저장 파일 없음");
            return;
        }

        string json = File.ReadAllText(inventorySavePath);
        InventoryJsonData data = JsonConvert.DeserializeObject<InventoryJsonData>(json);

        itemIds = data.itemIds;
        quantities = data.quantities;

        Debug.Log($"[DataManager] 인벤토리 로드 완료: {inventorySavePath}");
    }
}
[System.Serializable]
public class InventoryJsonData
{
    public List<int> itemIds = new List<int>();
    public List<int> quantities = new List<int>();
}
