using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillDeck : MonoBehaviour
{
    public int maxSlotCount = 100;              //덱 스킬 최대 갯수 초기 100개 , 덱마다 별도로 지정해서 쓸듯 (플레이어 15개)

    public List<GameObject> skillObjectList = new List<GameObject>();  // 프리팹 실제로 들고 있음

    public enum SortMode    // 정렬모드 나중에 목록 더 추가
    {
        Name,
        Grade,
    }

    public bool AddSkillObject(GameObject skillObj)
    {
        Skill skill = skillObj.GetComponent<Skill>();
        if (skill == null)
        {
            Debug.LogError("[SkillDeck] Add 실패: Skill 컴포넌트 없음");
            return false;
        }

        if (skillObjectList.Count >= maxSlotCount)
        {
            Debug.LogError("[SkillDeck] Add 실패: maxSlotCount 초과");
            return false;
        }
        Debug.Log($"[SkillDeck] Add 성공: Skill ID :{skill.Skill_ID}");
        skillObjectList.Add(skillObj);
        return true;
    }

    public bool RemoveSkill(Skill skill)
    {
        for (int i = 0; i < skillObjectList.Count; i++)
        {
            var current = skillObjectList[i].GetComponent<Skill>();
            if (current.Skill_ID == skill.Skill_ID)
            {
                GameObject.Destroy(skillObjectList[i]);
                skillObjectList.RemoveAt(i);
                Debug.LogError($"[SkillDeck] Remove 성공: Skill ID :{skill.Skill_ID}");
                return true;
            }
        }
        Debug.LogError("[SkillDeck] Remove 실패: Skill 컴포넌트 없음");
        return false;
    }
    public void SetIMaxSlotNum(int maxSlotNum)
    {
        if (maxSlotNum > 0)
        {
            maxSlotCount = maxSlotNum;
        }
    }
    public int GetIMaxSlotNum()
    {
        return maxSlotCount;
    }
    public int GetUsedSkillSlotNum()                // 사용중인 스킬 슬롯개수
    {
        return skillObjectList.Count;
    }
    public Skill GetSkillAtSkillID(int skillID)       // Skill ID 통해서 SKill 가져오기
    {
        for (int i = 0; i < skillObjectList.Count; i++)
        {
            var current = skillObjectList[i].GetComponent<Skill>();
            if (current.Skill_ID == skillID)
            {
                GameObject.Destroy(skillObjectList[i]);
                return skillObjectList[i].GetComponent<Skill>();
            }
        }
        Debug.LogError("[SkillDeck] Skill Get 실패: Skill 컴포넌트 없음");
        return null;
    }
    public GameObject GetSkillPrefabAtSkillID(int skillID) // Skill ID 통해서 SKill Prefab 가져오기
    {
        for (int i = 0; i < skillObjectList.Count; i++)
        {
            var current = skillObjectList[i].GetComponent<Skill>();
            if (current.Skill_ID == skillID)
            {
                GameObject.Destroy(skillObjectList[i]);
                return skillObjectList[i];
            }
        }
        Debug.LogError("[SkillDeck] Skill Get 실패: Skill 컴포넌트 없음");
        return null;
    }





    public void SortSkill(SortMode mode)
    {
        skillObjectList.Sort((x, y) =>
        {
            var a = x.GetComponent<Skill>();
            var b = y.GetComponent<Skill>();

            switch (mode)
            {
                case SortMode.Name:
                    return string.Compare(a.SkillName, b.SkillName);
                case SortMode.Grade:
                    return a.SkillGrade.CompareTo(b.SkillGrade);
                default:
                    return 0;
            }
        });

        Debug.Log($"[정렬 완료] 모드: {mode}");
    }


    public void Clear()
    {
        foreach (var obj in skillObjectList)
            GameObject.Destroy(obj);

        skillObjectList.Clear();
    }


}
