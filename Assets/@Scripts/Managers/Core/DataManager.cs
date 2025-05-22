using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager
{
    public Dictionary<int, Data.TestData> TestDic { get; set; } = new Dictionary<int, Data.TestData>();
    public Dictionary<int, Data.StoryData> StoryDic { get; set; } = new Dictionary<int, Data.StoryData>();
    public Dictionary<int, Data.ScenarioData> ScenarioDic { get; set; } = new Dictionary<int, Data.ScenarioData>();
    public Dictionary<int, Data.StoryEffectData> StoryEffectDic { get; set; } = new Dictionary<int, Data.StoryEffectData>();

    public void Init()
    {
        //TestDic = LoadJson<Data.TestDataLoader, int, Data.TestData>("TestData").MakeDict();
        StoryDic = LoadJson<Data.StoryDataLoader, int, Data.StoryData>("StoryData").MakeDict();
        ScenarioDic = LoadJson<Data.ScenarioDataLoader, int, Data.ScenarioData>("ScenarioData").MakeDict();
        StoryEffectDic = LoadJson<Data.StoryEffectDataLoader, int, Data.StoryEffectData>("StoryEffectData").MakeDict();
    }

    private Loader LoadJson<Loader, Key, Value>(string path) where Loader : ILoader<Key, Value>
    {
        TextAsset textAsset = Managers.Resource.Load<TextAsset>(path);
        return JsonConvert.DeserializeObject<Loader>(textAsset.text);
    }
}
