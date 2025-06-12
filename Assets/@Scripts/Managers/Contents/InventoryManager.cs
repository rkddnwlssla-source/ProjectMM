using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Inventory;

public class InventoryManager
{
    public Inventory Inventory { get; private set; }

    public void Init()
    {
        if (Inventory == null)
        {
            // 씬에서 Inventory 컴포넌트 찾기
            Inventory = GameObject.FindObjectOfType<Inventory>();
            if (Inventory == null)
            {
                GameObject go = new GameObject("Inventory");
                Inventory = go.AddComponent<Inventory>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }

        Inventory.Clear();
    }

    public void Save()
    {
        List<int> itemIds, quantities;
        Inventory.GetSaveData(out itemIds, out quantities);
        Managers.Data.SaveInventory(itemIds, quantities);
        Debug.Log("[InventoryManager] 인벤토리 저장 완료");
    }

    public void Load()
    {
        List<int> itemIds, quantities;
        Managers.Data.LoadInventory(out itemIds, out quantities);

        if (itemIds != null && quantities != null && itemIds.Count == quantities.Count)
        {
            Inventory.SetLoadData(itemIds, quantities);
            Debug.Log("[InventoryManager] 인벤토리 불러오기 완료");
        }
        else
        {
            Debug.LogWarning("[InventoryManager] 인벤토리 데이터 불일치 또는 없음");
        }
    }

    // GameObject 기반 아이템 추가
    public void AddItem(GameObject itemObj, int qty = 1)
    {
        Inventory.Add(itemObj, qty);
    }

    public void UseItem(int index)
    {
        Inventory.UseItem(index);
    }

    public string ShowInfo(int index)
    {
        return Inventory.ShowItemInfo(index);
    }
    public Item GetItem(int index)
    {
        return Inventory.GetItemAt(index);
    }
    public GameObject GetPrefab(int index)
    {
        return Inventory.GetPrefabAt(index);
    }
    public void Sort(Inventory.SortMode mode)
    {
        Inventory.SortInventory(mode);
    }
    public int GetSlotUsedNum()
    {
        return Inventory.GetSlotUsedNum();
    }
    public int GetIMaxSlotNum()
    {
        return Inventory.GetIMaxSlotNum();
    }
}