using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public int id;
    public string itemName; // name은 MonoBehaviour의 기본 멤버라 이름 변경
    public Sprite icon;
    public string description;
    public ItemType type;
    public int maxStack = 1;

    public enum ItemType
    {
        Consumable,         //  소비품
        Equipment,          //  장비
        Material,           //  재료
        Quest,              //  퀘스트용
        SkillBook,          //  무공서
        Misc,               //  분류 안되는 기타 잡템        
    }
    public void ApplyData(Data.ItemData data)
    {
        id = data.id;
        itemName = data.name;
        description = data.description;
        type = data.type;
        maxStack = data.maxStack;

        // 아이콘 로드
        icon = Resources.Load<Sprite>(data.iconPath);
        if (icon == null)
            Debug.LogWarning($"[Item] 아이콘 로드 실패: {data.iconPath}");
    }
}
