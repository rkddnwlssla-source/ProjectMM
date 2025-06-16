using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Item;

public class Inventory : MonoBehaviour
{
    public int maxSlotCount = 20;

    public List<GameObject> itemObjects = new List<GameObject>();
    public List<int> quantities = new List<int>();

    public enum SortMode
    {
        Name,
        Type,
        Quantity
    }

    public bool Add(GameObject itemObj, int quantity = 1)
    {
        Item item = itemObj.GetComponent<Item>();
        if (item == null)
        {
            Debug.LogError("[Inventory] Add 실패: Item 컴포넌트 없음");
            return false;
        }

        for (int i = 0; i < itemObjects.Count; i++)
        {
            var existing = itemObjects[i].GetComponent<Item>();
            if (existing.id == item.id && item.maxStack > 1 && quantities[i] < item.maxStack)
            {
                quantities[i] += quantity;
                GameObject.Destroy(itemObj); // 새 인스턴스는 필요 없음
                return true;
            }
        }

        if (itemObjects.Count >= maxSlotCount)
        {
            GameObject.Destroy(itemObj);
            return false;
        }

        itemObjects.Add(itemObj);
        quantities.Add(quantity);
        return true;
    }

    public bool Remove(Item item, int quantity = 1)
    {
        for (int i = 0; i < itemObjects.Count; i++)
        {
            var current = itemObjects[i].GetComponent<Item>();
            if (current.id == item.id)
            {
                if (quantities[i] >= quantity)
                {
                    quantities[i] -= quantity;
                    if (quantities[i] <= 0)
                    {
                        GameObject.Destroy(itemObjects[i]);
                        itemObjects.RemoveAt(i);
                        quantities.RemoveAt(i);
                    }
                    return true;
                }
            }
        }

        return false;
    }

    public int GetIMaxSlotNum()
    {
        return maxSlotCount;
    }
    public int GetSlotUsedNum()
    {
        return itemObjects.Count;
    }
    public Item GetItemAt(int index)
    {
        if (index < 0 || index >= itemObjects.Count)
            return null;

        return itemObjects[index].GetComponent<Item>();
    }
    public GameObject GetPrefabAt(int index)
    {
        if (index < 0 || index >= itemObjects.Count)
            return null;

        return itemObjects[index];
    }
    public int GetQuantityAt(int index) => (index >= 0 && index < quantities.Count) ? quantities[index] : 0;
    public int GetItemCount() => itemObjects.Count;

    public void UseItem(int index)
    {
        if (index < 0 || index >= itemObjects.Count)
            return;

        var item = GetItemAt(index);
        if (item == null)
            return;

        switch (item.type)
        {
            case Item.ItemType.Consumable:
                Debug.Log($"[사용] {item.itemName} 소비됨");
                Remove(item, 1);
                break;

            case Item.ItemType.SkillBook:
                Debug.Log($"[습득] 무공서 '{item.itemName}' 사용 → 무공 배움");
                Remove(item, 1);
                break;

            case Item.ItemType.Quest:
                Debug.Log("[알림] 퀘스트 아이템은 사용할 수 없습니다.");
                break;

            default:
                Debug.Log($"[알림] {item.type} 타입 아이템은 사용할 로직이 없습니다.");
                break;
        }
    }

    public string ShowItemInfo(int index)
    {
        var item = GetItemAt(index);
        if (item == null)
        {
            return null;
        }

        int qty = quantities[index];
        string itemTypeString = "";
        switch ((int)item.type)
        {
            case (int)ItemType.Consumable:
                itemTypeString = ColorDefine.Magenta + "소비품" + ColorDefine.Reset;
                break;
            case (int)ItemType.Equipment:
                itemTypeString = ColorDefine.Orange + "장비" + ColorDefine.Reset;
                break;
            case (int)ItemType.Material:
                itemTypeString = ColorDefine.Cyan + "재료" + ColorDefine.Reset;
                break;
            case (int)ItemType.Quest:
                itemTypeString = ColorDefine.Green + "귀중품" + ColorDefine.Reset;
                break;
            case (int)ItemType.SkillBook:
                itemTypeString = ColorDefine.Aqua + "무공서" + ColorDefine.Reset;
                break;

        }

        string info =
        $"<size=60><b>{item.itemName}</b></size>" +
        $"\n<size=40>보유 수량: {qty}</size>" +
        $"\n\n<size=40>{item.description}</size>" +
        $"\n\n<size=40>{itemTypeString}</size>";


        return info;
    }

    public void SortInventory(SortMode mode)
    {
        for (int i = 0; i < itemObjects.Count - 1; i++)
        {
            for (int j = i + 1; j < itemObjects.Count; j++)
            {
                var a = itemObjects[i].GetComponent<Item>();
                var b = itemObjects[j].GetComponent<Item>();
                bool shouldSwap = false;

                switch (mode)
                {
                    case SortMode.Name:
                        shouldSwap = string.Compare(a.itemName, b.itemName) > 0;
                        break;
                    case SortMode.Type:
                        shouldSwap = a.type > b.type;
                        break;
                    case SortMode.Quantity:
                        shouldSwap = quantities[i] < quantities[j];
                        break;
                }

                if (shouldSwap)
                {
                    (itemObjects[i], itemObjects[j]) = (itemObjects[j], itemObjects[i]);
                    (quantities[i], quantities[j]) = (quantities[j], quantities[i]);
                }
            }
        }

        Debug.Log($"[정렬 완료] 모드: {mode}");
    }

    public void GetSaveData(out List<int> itemIds, out List<int> quantitiesOut)
    {
        itemIds = new List<int>();
        quantitiesOut = new List<int>();

        for (int i = 0; i < itemObjects.Count; i++)
        {
            var item = itemObjects[i].GetComponent<Item>();
            if (item != null)
            {
                itemIds.Add(item.id);
                quantitiesOut.Add(quantities[i]);
            }
        }
    }

    public void SetLoadData(List<int> itemIds, List<int> quantitiesIn)
    {
        Clear();

        for (int i = 0; i < itemIds.Count; i++)
        {
            var item = itemIds[i].LoadItemPrefabFromItemID(); // 확장 함수 사용
            if (item != null)
                Add(item.gameObject, quantitiesIn[i]);
            else
                Debug.LogWarning($"[Inventory] 로드 실패: Item_{itemIds[i]} 없음");
        }
    }

    public void Clear()
    {
        foreach (var obj in itemObjects)
            GameObject.Destroy(obj);

        itemObjects.Clear();
        quantities.Clear();
    }

    public void PrintInventory()
    {
        for (int i = 0; i < itemObjects.Count; i++)
        {
            var item = GetItemAt(i);
            Debug.Log($"{item.itemName} x {quantities[i]}");
        }
    }
}