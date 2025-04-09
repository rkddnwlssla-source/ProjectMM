using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class Extension
{
    public static T GetOrAddComponent<T>(this GameObject go) where T : UnityEngine.Component
    {
        return Util.GetOrAddComponent<T>(go);
    }

    public static void BindEvent(this GameObject go, Action<PointerEventData> action = null, Define.EUIEvent type = Define.EUIEvent.Click)
    {
        UI_Base.BindEvent(go, action, type);
    }

    // GetObject 아니여도 사용가능하도록...
    public static void BindEventWithNoGameObject(this GameObject go, Action action = null, Define.EUIEvent type = Define.EUIEvent.Click)
    {
        UI_Base.BindEvent(go, (PointerEventData evt) =>
        {
            action?.Invoke();
        }, type);
    }

    public static bool IsValid(this GameObject go)
    {
        return go != null && go.activeSelf;
    }

    public static void DestroyChilds(this GameObject go)
    {
        foreach (Transform child in go.transform)
            Managers.Resource.Destroy(child.gameObject);
    }

    public static void TranslateEx(this Transform transform, Vector3 dir)
    {
        //BaseObject bo = transform.gameObject.GetComponent<BaseObject>();
        //if (bo != null)
        //	bo.TranslateEx(dir);
    }

    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;

        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            (list[k], list[n]) = (list[n], list[k]); //swap
        }
    }

}

// Extension 용도의 g , 주로 게임내내 들고 있는 파라미터 저장 용도로 사용할듯
public static partial class g
{
    public static int Player_Level;                                 // 플레이어 레벨									
    public static int AbilityPoint_Total;                           // 성장포인트 전체량(모든 보너스 포함)
    public static int AbilityPoint_Use;                             // 성장포인트 전체소모량
    public static int AbilityPoint_Remain;                          // 성장포인트 남은량
    public static int AbilityPoint_AttackConstant_Level;            // 성장포인트 공격계수 사용량
    public static int AbilityPoint_AttackMultiplier_Level;          // 성장포인트 공격상수 사용량
    public static int AbilityPoint_Stamina_Level;                   // 성장포인트 기력 사용량
    public static int AbilityPoint_InnerPower_Level;                // 성장포인트 내공 사용량


    // 초기 저장?
    public static void SaveInit()
    {

        PlayerPrefs.SetInt("Save_Player_Level", 1);
        PlayerPrefs.SetInt("Save_AbilityPoint_Total", 0);   // 초기 1렙 제외
        PlayerPrefs.SetInt("Save_AbilityPoint_Use", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_Remain", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackConstant_Level", 1);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackMultiplier_Level", 1);
        PlayerPrefs.SetInt("Save_AbilityPoint_Stamina_Level", 1);
        PlayerPrefs.SetInt("Save_AbilityPoint_InnerPower_Level", 1);
        //PlayerPrefs.SetInt("Save_ClearTutorial", Convert.ToInt32(0));

        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }
    //모든 파라미터값 저장
    public static void SaveAll()
    {
        PlayerPrefs.SetInt("Save_Player_Level", Player_Level);
        PlayerPrefs.SetInt("Save_AbilityPoint_Total", AbilityPoint_Total);
        PlayerPrefs.SetInt("Save_AbilityPoint_Use", AbilityPoint_Use);
        PlayerPrefs.SetInt("Save_AbilityPoint_Remain", AbilityPoint_Remain);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackConstant_Level", AbilityPoint_AttackConstant_Level);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackMultiplier_Level", AbilityPoint_AttackMultiplier_Level);
        PlayerPrefs.SetInt("Save_AbilityPoint_Stamina_Level", AbilityPoint_Stamina_Level);
        PlayerPrefs.SetInt("Save_AbilityPoint_InnerPower_Level", AbilityPoint_InnerPower_Level);

        PlayerPrefs.Save();     // 윈도우나 기기에 직접저장
    }

    //모든 파라미터값 로드
    public static void LoadAll()
    {
        Player_Level = PlayerPrefs.GetInt("Save_Player_Level");
        AbilityPoint_Total = PlayerPrefs.GetInt("Save_AbilityPoint_Total");
        AbilityPoint_Use = PlayerPrefs.GetInt("Save_AbilityPoint_Use");
        AbilityPoint_Remain = PlayerPrefs.GetInt("Save_AbilityPoint_Remain");
        AbilityPoint_AttackConstant_Level = PlayerPrefs.GetInt("Save_AbilityPoint_AttackConstant_Level");
        AbilityPoint_AttackMultiplier_Level = PlayerPrefs.GetInt("Save_AbilityPoint_AttackMultiplier_Level");
        AbilityPoint_Stamina_Level = PlayerPrefs.GetInt("Save_AbilityPoint_Stamina_Level");
        AbilityPoint_InnerPower_Level = PlayerPrefs.GetInt("Save_AbilityPoint_InnerPower_Level");
    }

}

public static class ColorDefinitions
{
    public static readonly string Red = "<color=#FF0000>";
    public static readonly string Green = "<color=#00FF00>";
    public static readonly string Blue = "<color=#0000FF>";
    public static readonly string Yellow = "<color=#FFFF00>";
    public static readonly string Magenta = "<color=#FF00FF>";
    public static readonly string Cyan = "<color=#00FFFF>";
    public static readonly string Purple = "<color=#A020F0>";
    public static readonly string Orange = "<color=#FFA500>";
    public static readonly string Gray = "<color=#808080>";
    public static readonly string Gold = "<color=#FFD700>";
    public static readonly string Reset = "</color>"; // 색상 초기화
}
