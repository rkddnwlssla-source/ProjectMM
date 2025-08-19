using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Define;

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
    public static IEnumerator SmoothSlider(this Slider slider, float targetValue, float duration = 0.5f)
    {
        float startValue = slider.value;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            slider.value = Mathf.Lerp(startValue, targetValue, t);
            yield return null;
        }

        slider.value = targetValue; // 보정
    }
    public static string GetDescription(this Enum value)
    {
        FieldInfo fi = value.GetType().GetField(value.ToString());
        if (fi != null)
        {
            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;
        }
        return value.ToString();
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

    public static IEnumerator FadeInImage(this Image image, float duration)
    {
        float time = 0f;
        Color originalColor = image.color;
        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, time / duration);
            image.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        image.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
    }
    public static IEnumerator FadeOutImage(this Image image, float duration)
    {
        float time = 0f;
        Color originalColor = image.color;

        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, time / duration);
            image.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        image.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
    }

    public static IEnumerator FadeOut(this CanvasGroup canvasGroup, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, time / duration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(false);
    }
    public static void SetImageAlpha(this Image image, float alpha)
    {
        if (image == null) return;

        Color color = image.color;
        color.a = Mathf.Clamp01(alpha); // 0 ~ 1 사이로 안전하게 제한
        image.color = color;
    }

    public static void SetInteractable(this GameObject go, bool isInteractable)
    {
        if (go == null) return;

        CanvasGroup group = go.GetComponent<CanvasGroup>();
        if (group == null)
            group = go.AddComponent<CanvasGroup>();

        group.interactable = isInteractable;
        group.blocksRaycasts = isInteractable;
    }

    public static IEnumerator MoveRect(this GameObject panel, float movePosX, float movePosY, float moveDuration)
    {
        RectTransform rt = panel.GetComponent<RectTransform>();
        if (rt != null)
        {
            Vector2 startPos = rt.anchoredPosition;
            Vector2 targetPos = startPos + new Vector2(movePosX, movePosY); // 목표 위치
            float elapsed = 0f;

            while (elapsed < moveDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / moveDuration);
                rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }

            rt.anchoredPosition = targetPos; // 정확하게 도달시킴
        }
    }

    // Item 컴포넌트를 가져오는 확장 함수
    public static Item LoadItemPrefabFromItemID(this int itemId)
    {
        GameObject prefab = Managers.Resource.Load<GameObject>($"Item_{itemId}");
        if (prefab == null)
        {
            Debug.LogError($"[ItemExtensions] 프리팹 로드 실패: Item_{itemId}");
            return null;
        }

        GameObject instance = GameObject.Instantiate(prefab);
        return instance.GetComponent<Item>();
    }

    // 프리팹 GameObject만 리턴하는 버전 (원한다면)
    public static GameObject LoadItemPrefabObjectFromItemID(this int itemId)
    {
        GameObject prefab = Managers.Resource.Load<GameObject>($"Item_{itemId}");
        if (prefab == null)
        {
            Debug.LogError($"[ItemExtensions] 프리팹 로드 실패: Item_{itemId}");
            return null;
        }

        return GameObject.Instantiate(prefab);
    }

}

// Extension 용도의 g , 주로 게임내내 들고 있는 파라미터 저장 용도로 사용할듯 -> 세이브 용으로 쓸듯?
public static partial class g
{
    public static int Player_Level;                                     // 플레이어 레벨									
    public static string Player_Name;                                   // 플레이어 이름									
    public static int AbilityPoint_Total;                               // 성장포인트 전체량(모든 보너스 포함)
    public static int AbilityPoint_Use;                                 // 성장포인트 전체소모량
    public static int AbilityPoint_Remain;                              // 성장포인트 남은량
    public static int AbilityPoint_AttackConstant_Level;                // 성장포인트 공격계수 사용량
    public static int AbilityPoint_AttackMultiplier_Level;              // 성장포인트 공격상수 사용량
    public static int AbilityPoint_InnerPower_Level;                    // 성장포인트 내공 사용량
    public static int AbilityPoint_ExternalPower_Level;                 // 성장포인트 외공 사용량

    public static int InnerPower_Level;                                 // 내공레벨
    public static int ExternalPower_Level;                              // 외공레벨
    public static int AttackConstant_Level;                             // 공격상수레벨
    public static int AttackMultiplier_Level;                           // 공격계수레벨
    public static RealmTypes PlayerRealm;                               // 플레이어 경지
    public static Dictionary<RealmTypes, string> RealmNameDict;         // 플레이어 경지 명칭 Dic
    public static int[] NextRealmLevel_RequiredPower;                   // 다음경지까지 필요한 공력합
    public static int[] NextRealmLevel_RequiredFragmentEnlightenment;   // 다음경지까지 필요한 깨달음의 단편
    public static int CurrnetFragmentEnlightenment;                     // 깨달음의 단편 보유량



    public static int TrainingDayLeft;                                  // 남은 수련기간
    public static int[] InnerPower_LevelEXP_Required;                   // 내공 경험치 레벨별 필요량
    public static int[] ExternalPower_LevelEXP_Required;                // 내공 경험치 레벨별 필요량
    public static int CurrentInnerPower_LevelEXP;                       // 현재 내공 경험치 
    public static int CurrentExternalPower_LevelEXP;                    // 현재 외공 경험치
    public static int TotalInnerPower_LevelEXP;                         // 총 얻은 외공 경험치
    public static int TotalExternalPower_LevelEXP;                      // 총 얻은 외공 경험치

    public static int[] InnerPower_NormalTrain_GetEXP;                  // 내공 수련 일반 수련 얻는 경험치 [최소,최대]
    public static int[] InnerPower_RiskTrain_GetEXP;                    // 내공 수련 도전 수련 얻는 경험치 [최소,최대]
    public static int[] ExternalPower_NormalTrain_GetEXP;               // 외공 수련 일반 수련 얻는 경험치 [최소,최대]
    public static int[] ExternalPower_RiskTrain_GetEXP;                 // 외공 수련 도전 수련 얻는 경험치 [최소,최대]

    public static bool NewGame;                                         // 새로운 게임 시작시
    public static BattleTypes BattleType;                               // BattleScene 진입시 어떤 종류의 전투인지
    public static int BattleNum;                                        // BattleScene 진입시 Num 으로 Battle 상세 로드되게

    public static int CurrentActivePoint;                               // 현재 ActivePoint, 4 최대



    // 경지 보너스 Dic
    public static readonly Dictionary<int, float> HpRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 5f },
        { 2, 10f },
        { 3, 20f },
        { 4, 30f },
        { 5, 45f },
        { 6, 60f },
        { 7, 80f },
        { 8, 100f }
    };

    public static readonly Dictionary<int, float> StaminaRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 3f },
        { 2, 6f },
        { 3, 10f },
        { 4, 15f },
        { 5, 20f },
        { 6, 30f },
        { 7, 45f },
        { 8, 60f }
    };

    public static readonly Dictionary<int, float> AttackPowerRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 2f },
        { 2, 5f },
        { 3, 10f },
        { 4, 15f },
        { 5, 20f },
        { 6, 30f },
        { 7, 40f },
        { 8, 55f }
    };

    public static readonly Dictionary<int, float> DefensePowerRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 2f },
        { 2, 5f },
        { 3, 10f },
        { 4, 15f },
        { 5, 20f },
        { 6, 30f },
        { 7, 40f },
        { 8, 55f }
    };

    public static readonly Dictionary<int, float> CriticalRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 1f },
        { 2, 2f },
        { 3, 3f },
        { 4, 4f },
        { 5, 5f },
        { 6, 6f },
        { 7, 7f },
        { 8, 8f }
    };

    public static readonly Dictionary<int, float> CriticalDamageRateRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 5f },
        { 2, 10f },
        { 3, 15f },
        { 4, 20f },
        { 5, 25f },
        { 6, 30f },
        { 7, 35f },
        { 8, 40f }
    };

    public static readonly Dictionary<int, float> HitRateRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 2f },
        { 2, 4f },
        { 3, 6f },
        { 4, 8f },
        { 5, 10f },
        { 6, 12f },
        { 7, 14f },
        { 8, 16f }
    };

    public static readonly Dictionary<int, float> SpeedRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 1f },
        { 2, 2f },
        { 3, 3f },
        { 4, 4f },
        { 5, 5f },
        { 6, 6f },
        { 7, 7f },
        { 8, 8f }
    };

    public static readonly Dictionary<int, float> StrengthRealmBonusDic = new()
    {
        { 0, 0f },
        { 1, 2f },
        { 2, 4f },
        { 3, 6f },
        { 4, 8f },
        { 5, 10f },
        { 6, 12f },
        { 7, 14f },
        { 8, 16f }
    };

    public static readonly Dictionary<int, int> StaminaRecoveryCountRealmBonusDic = new()
    {
        { 0, 0 },
        { 1, 0 },
        { 2, 1 },
        { 3, 1 },
        { 4, 2 },
        { 5, 2 },
        { 6, 3 },
        { 7, 3 },
        { 8, 4 }
    };

    public static readonly Dictionary<int, int> SkillRerollCountRealmBonusDic = new()
    {
        { 0, 0 },
        { 1, 0 },
        { 2, 1 },
        { 3, 1 },
        { 4, 2 },
        { 5, 2 },
        { 6, 3 },
        { 7, 3 },
        { 8, 4 }
    };

    // 총 공력에 따른 경지 결정용 Dic
    public static readonly Dictionary<int, RealmTypes> RealmByPowerDic = new()
    {
        { 0, RealmTypes.None },                 // 양민
        { 2, RealmTypes.Third_rateExpert },     // 삼류
        { 5, RealmTypes.Second_rateExpert },    // 이류
        { 10, RealmTypes.First_rateExpert },    // 일류
        { 15, RealmTypes.PeakEntrance },        // 절정 초입
        { 20, RealmTypes.PeakMastery },         // 절정 완숙
        { 25, RealmTypes.PeakExtreme },         // 절정 극의
        { 30, RealmTypes.GrandEntrance },       // 초절정 초입
        { 35, RealmTypes.GrandMastery },        // 초절정 완숙
        { 40, RealmTypes.GrandExtreme },        // 초절정 극의
        { 45, RealmTypes.HwaState },            // 화경
        { 50, RealmTypes.HyeonState },          // 현경
        { 55, RealmTypes.SaengSaState }         // 생사경
    };

    // 초기 저장?
    public static void SaveInit()
    {

        PlayerPrefs.SetInt("Save_Player_Level", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_Total", 0);   // 초기 1렙 제외
        PlayerPrefs.SetInt("Save_AbilityPoint_Use", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_Remain", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackConstant_Level", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_AttackMultiplier_Level", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_ExternalPower_Level", 0);
        PlayerPrefs.SetInt("Save_AbilityPoint_InnerPower_Level", 0);
        PlayerPrefs.SetInt("Save_AttackConstant_Level", 0);
        PlayerPrefs.SetInt("Save_AttackMultiplier_Level", 0);
        PlayerPrefs.SetInt("Save_ExternalPower_Level", 0);
        PlayerPrefs.SetInt("Save_InnerPower_Level", 0);
        //PlayerPrefs.SetInt("Save_ClearTutorial", Convert.ToInt32(0));

        //임시로 처리
        g.InnerPower_LevelEXP_Required = new int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
        g.ExternalPower_LevelEXP_Required = new int[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
        g.NextRealmLevel_RequiredPower = new int[] { 2, 5, 10, 15, 20, 25, 30, 35, 40, 45 };
        g.NextRealmLevel_RequiredFragmentEnlightenment = new int[] { 15, 120, 500, 4000 };

        g.InnerPower_Level = 0;
        g.ExternalPower_Level = 0;
        g.AttackConstant_Level = 0;
        g.AttackMultiplier_Level = 0;
        g.CurrentInnerPower_LevelEXP = 0;
        g.CurrentExternalPower_LevelEXP = 0;
        g.PlayerRealm = RealmTypes.Third_rateExpert;
        g.CurrnetFragmentEnlightenment = 3;
        g.RealmNameDict = new()
        {
            { RealmTypes.None, "양민" },
            { RealmTypes.Third_rateExpert, "삼류" },
            { RealmTypes.Second_rateExpert, "이류" },
            { RealmTypes.First_rateExpert, "일류" },
            { RealmTypes.PeakEntrance, "절정 초입" },
            { RealmTypes.PeakMastery, "절정 완숙" },
            { RealmTypes.PeakExtreme, "절정 극의" },
            { RealmTypes.GrandEntrance, "초절정 초입" },
            { RealmTypes.GrandMastery, "초절정 완숙" },
            { RealmTypes.GrandExtreme, "초절정 극의" },
            { RealmTypes.HwaState, "화경" },
            { RealmTypes.HyeonState, "현경" },
            { RealmTypes.SaengSaState, "생사경" },
        };
        g.TrainingDayLeft = 30;
        g.InnerPower_NormalTrain_GetEXP = new int[] { 10, 10 };
        g.InnerPower_RiskTrain_GetEXP = new int[] { 0, 20 };
        g.ExternalPower_NormalTrain_GetEXP = new int[] { 10, 10 };
        g.ExternalPower_RiskTrain_GetEXP = new int[] { 0, 20 };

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
        PlayerPrefs.SetInt("Save_AbilityPoint_ExternalPower_Level", AbilityPoint_ExternalPower_Level);
        PlayerPrefs.SetInt("Save_AbilityPoint_InnerPower_Level", AbilityPoint_InnerPower_Level);
        PlayerPrefs.SetInt("Save_AttackConstant_Level", AttackConstant_Level);
        PlayerPrefs.SetInt("Save_AttackMultiplier_Level", AttackMultiplier_Level);
        PlayerPrefs.SetInt("Save_ExternalPower_Level", ExternalPower_Level);
        PlayerPrefs.SetInt("Save_InnerPower_Level", InnerPower_Level);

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
        AbilityPoint_ExternalPower_Level = PlayerPrefs.GetInt("Save_AbilityPoint_ExternalPower_Level");
        AbilityPoint_InnerPower_Level = PlayerPrefs.GetInt("Save_AbilityPoint_InnerPower_Level");
        AttackConstant_Level = PlayerPrefs.GetInt("Save_AttackConstant_Level");
        AttackMultiplier_Level = PlayerPrefs.GetInt("Save_AttackMultiplier_Level");
        ExternalPower_Level = PlayerPrefs.GetInt("Save_ExternalPower_Level");
        InnerPower_Level = PlayerPrefs.GetInt("Save_InnerPower_Level");
    }

}

public static class ColorDefine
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
    public static readonly string AliceBlue = "<color=#F0F8FF>";
    public static readonly string AntiqueWhite = "<color=#FAEBD7>";
    public static readonly string Aqua = "<color=#00FFFF>";
    public static readonly string Aquamarine = "<color=#7FFFD4>";
    public static readonly string Azure = "<color=#F0FFFF>";
    public static readonly string Beige = "<color=#F5F5DC>";
    public static readonly string Bisque = "<color=#FFE4C4>";
    public static readonly string BlanchedAlmond = "<color=#FFEBCD>";
    public static readonly string BlueViolet = "<color=#8A2BE2>";
    public static readonly string Brown = "<color=#A52A2A>";
    public static readonly string BurlyWood = "<color=#DEB887>";
    public static readonly string CadetBlue = "<color=#5F9EA0>";
    public static readonly string Chartreuse = "<color=#7FFF00>";
    public static readonly string Chocolate = "<color=#D2691E>";
    public static readonly string Coral = "<color=#FF7F50>";
    public static readonly string CornflowerBlue = "<color=#6495ED>";
    public static readonly string Cornsilk = "<color=#FFF8DC>";
    public static readonly string Crimson = "<color=#DC143C>";
    public static readonly string DarkBlue = "<color=#00008B>";
    public static readonly string DarkCyan = "<color=#008B8B>";
    public static readonly string DarkGoldenRod = "<color=#B8860B>";
    public static readonly string DarkGray = "<color=#A9A9A9>";
    public static readonly string DarkGreen = "<color=#006400>";
    public static readonly string DarkKhaki = "<color=#BDB76B>";
    public static readonly string DarkMagenta = "<color=#8B008B>";
    public static readonly string DarkOliveGreen = "<color=#556B2F>";
    public static readonly string DarkOrange = "<color=#FF8C00>";
    public static readonly string DarkOrchid = "<color=#9932CC>";
    public static readonly string DarkRed = "<color=#8B0000>";
    public static readonly string DarkSalmon = "<color=#E9967A>";
    public static readonly string DarkSeaGreen = "<color=#8FBC8F>";
    public static readonly string DarkSlateBlue = "<color=#483D8B>";
    public static readonly string DarkSlateGray = "<color=#2F4F4F>";
    public static readonly string DarkTurquoise = "<color=#00CED1>";
    public static readonly string DarkViolet = "<color=#9400D3>";
    public static readonly string DeepPink = "<color=#FF1493>";
    public static readonly string DeepSkyBlue = "<color=#00BFFF>";
    public static readonly string DimGray = "<color=#696969>";
    public static readonly string DodgerBlue = "<color=#1E90FF>";
    public static readonly string FireBrick = "<color=#B22222>";
    public static readonly string FloralWhite = "<color=#FFFAF0>";
    public static readonly string ForestGreen = "<color=#228B22>";
    public static readonly string Gainsboro = "<color=#DCDCDC>";
    public static readonly string GhostWhite = "<color=#F8F8FF>";
    public static readonly string GoldenRod = "<color=#DAA520>";
    public static readonly string GreenYellow = "<color=#ADFF2F>";
    public static readonly string HoneyDew = "<color=#F0FFF0>";
    public static readonly string HotPink = "<color=#FF69B4>";
    public static readonly string IndianRed = "<color=#CD5C5C>";
    public static readonly string Reset = "</color>";
}
