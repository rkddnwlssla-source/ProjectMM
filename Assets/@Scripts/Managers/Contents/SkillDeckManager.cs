using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static SkillDeck;

public class SkillDeckManager
{
    public SkillDeck AllSkillDeck { get; private set; }         // 전체 Skill Prefab
    public SkillDeck PlayerSkillDeck { get; private set; }      // 전투에 사용하는 플레이어 스킬
    public SkillDeck EnemySkillDeck { get; private set; }       // 전투용 적 스킬

    public void Init()
    {
        if (AllSkillDeck == null)
        {
            // 씬에서 컴포넌트 찾기
            AllSkillDeck = GameObject.FindObjectOfType<SkillDeck>();
            if (AllSkillDeck == null)
            {
                GameObject go = new GameObject("AllSkillDeck");
                AllSkillDeck = go.AddComponent<SkillDeck>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }
        if (PlayerSkillDeck == null)
        {
            // 씬에서 컴포넌트 찾기
            PlayerSkillDeck = GameObject.FindObjectOfType<SkillDeck>();
            if (PlayerSkillDeck == null)
            {
                GameObject go = new GameObject("AllSkillDeck");
                PlayerSkillDeck = go.AddComponent<SkillDeck>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }
        if (EnemySkillDeck == null)
        {
            // 씬에서 컴포넌트 찾기
            EnemySkillDeck = GameObject.FindObjectOfType<SkillDeck>();
            if (EnemySkillDeck == null)
            {
                GameObject go = new GameObject("AllSkillDeck");
                EnemySkillDeck = go.AddComponent<SkillDeck>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }
        AllSkillDeck.Clear();
        PlayerSkillDeck.Clear();
        EnemySkillDeck.Clear();
    }

    public bool AddSkillObject(SkillDeck skillDeck, GameObject skillObj)
    {
        if (skillDeck.AddSkillObject(skillObj))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool RemoveSkill(SkillDeck skillDeck, Skill skillObj)
    {
        if (skillDeck.RemoveSkill(skillObj))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void SetIMaxSlotNum(SkillDeck skillDeck, int maxSlotNum)
    {
        skillDeck.SetIMaxSlotNum(maxSlotNum);
    }
    public int GetIMaxSlotNum(SkillDeck skillDeck)
    {
        return skillDeck.GetIMaxSlotNum();
    }
    public int GetUsedSkillSlotNum(SkillDeck skillDeck)                         // 사용중인 스킬 슬롯개수
    {
        return skillDeck.GetUsedSkillSlotNum();
    }
    public Skill GetSkillAtSkillID(SkillDeck skillDeck, int skillID)            // Skill ID 통해서 SKill 가져오기
    {
        return skillDeck.GetSkillAtSkillID(skillID);
    }
    public GameObject GetSkillPrefabAtSkillID(SkillDeck skillDeck, int skillID) // Skill ID 통해서 SKill Prefab 가져오기
    {
        return skillDeck.GetSkillPrefabAtSkillID(skillID);
    }

    public void SortSkill(SkillDeck skillDeck,SortMode mode)
    {
        skillDeck.SortSkill(mode);
    }

    public void Clear(SkillDeck skillDeck)
    {
        skillDeck.Clear();
    }

    // 덱 Save 랑 Load 필요할듯
    //public void Save()
    //{
    //    List<int> itemIds, quantities;
    //    SkillDeck.GetSaveData(out itemIds, out quantities);
    //    Managers.Data.SaveInventory(itemIds, quantities);
    //    Debug.Log("[InventoryManager] 인벤토리 저장 완료");
    //}

    //public void Load()
    //{
    //    List<int> itemIds, quantities;
    //    Managers.Data.LoadInventory(out itemIds, out quantities);

    //    if (itemIds != null && quantities != null && itemIds.Count == quantities.Count)
    //    {
    //        SkillDeck.SetLoadData(itemIds, quantities);
    //        Debug.Log("[InventoryManager] 인벤토리 불러오기 완료");
    //    }
    //    else
    //    {
    //        Debug.LogWarning("[InventoryManager] 인벤토리 데이터 불일치 또는 없음");
    //    }
    //}
}