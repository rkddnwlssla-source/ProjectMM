using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public Dictionary<int, Data.SkillHitEffectLinkData> SkillHitEffectLinkDic { get; private set; } = new();
    public Dictionary<int, Data.SkillNormalEffectLinkData> SkillNormalEffectLinkDic { get; private set; } = new();
    public Dictionary<int, Data.SkillEffectData> SkillEffectDic { get; private set; } = new();
    public Dictionary<string, List<Data.SkillHitEffectLinkData>> SkillHitEffectBySkillName { get; private set; } = new();   // 찾기용 List, 스킬 이름으로 스킬효과 찾음, 이름하나당 여러개 매칭
    public Dictionary<string, List<Data.SkillNormalEffectLinkData>> SkillNormalEffectBySkillName { get; private set; } = new();   // 찾기용 List, 스킬 이름으로 스킬효과 찾음, 이름하나당 여러개 매칭
    private string inventorySavePath => Path.Combine(Application.persistentDataPath, "inventory.json");

    public void Init()
    {
        ScenarioDic = LoadJson<Data.ScenarioDataLoader, int, Data.ScenarioData>("ScenarioData").MakeDict();
        StoryEffectDic = LoadJson<Data.StoryEffectDataLoader, int, Data.StoryEffectData>("StoryEffectData").MakeDict();
        SkillDic = LoadJson<Data.SkillDataLoader, int, Data.SkillData>("SkillData").MakeDict();
        SkillHitEffectLinkDic = LoadJson<Data.SkillHitEffectDataLinkLoader, int, Data.SkillHitEffectLinkData>("SkillHitEffectLinkData").MakeDict();
        SkillNormalEffectLinkDic = LoadJson<Data.SkillNormalEffectDataLinkLoader, int, Data.SkillNormalEffectLinkData>("SkillNormalEffectLinkData").MakeDict();
        SkillEffectDic = LoadJson<Data.SkillEffectDataLoader, int, Data.SkillEffectData>("SkillEffectData").MakeDict();
        //ItemDic = LoadJson<Data.ItemDataLoader, int, Data.ItemData>("ItemData").MakeDict();
        
        // LinkDic 읽어서 Name 찾는 Dic 에 List 넣어주기
        InitializeHitEffectLinkData();
        InitializeNormalEffectLinkData();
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
    public void InitializeHitEffectLinkData()
    {
        SkillHitEffectBySkillName = new Dictionary<string, List<Data.SkillHitEffectLinkData>>();

        foreach (var data in SkillHitEffectLinkDic.Values)
        {
            if (!SkillHitEffectBySkillName.TryGetValue(data.SkillName, out var list))
            {
                list = new List<Data.SkillHitEffectLinkData>();
                SkillHitEffectBySkillName[data.SkillName] = list;
            }
            list.Add(data);
        }
    }
    public void InitializeNormalEffectLinkData()
    {
        SkillNormalEffectBySkillName = new Dictionary<string, List<Data.SkillNormalEffectLinkData>>();

        foreach (var data in SkillNormalEffectLinkDic.Values)
        {
            if (!SkillNormalEffectBySkillName.TryGetValue(data.SkillName, out var list))
            {
                list = new List<Data.SkillNormalEffectLinkData>();
                SkillNormalEffectBySkillName[data.SkillName] = list;
            }
            list.Add(data);
        }
    }
    // 외부에서 사용할 용도, Skill 이름으로 매칭되는 효과List 묶음 불러옴
    public List<Data.SkillHitEffectLinkData> GetHitEffectsBySkillName(string skillName)
    {
        if (SkillHitEffectBySkillName.TryGetValue(skillName, out var effects))
        {
            return effects;
        }
        else
        {
            return new List<Data.SkillHitEffectLinkData>(); // or null, as needed
        }
    }
    // 외부에서 사용할 용도, Skill 이름으로 매칭되는 효과List 묶음 불러옴
    public List<Data.SkillNormalEffectLinkData> GetNormalEffectsBySkillName(string skillName)
    {
        if (SkillNormalEffectBySkillName.TryGetValue(skillName, out var effects))
        {
            return effects;
        }
        else
        {
            return new List<Data.SkillNormalEffectLinkData>(); // or null, as needed
        }
    }
}
[System.Serializable]
public class InventoryJsonData
{
    public List<int> itemIds = new List<int>();
    public List<int> quantities = new List<int>();
}
