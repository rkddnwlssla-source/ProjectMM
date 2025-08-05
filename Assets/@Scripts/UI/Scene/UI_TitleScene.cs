using Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Define;

public class UI_TitleScene : UI_Scene
{
    #region Variables
    int LoadCount;
    int LoadTotalCount;
    float targetSliderValue = 0f;
    string tempLoadingText;
    private int totalPoints;        // Simulation point
    private int PointsUsed;
    private int remainingPoints;

    // Simulation Player 설정
    private Dictionary<PlayerStatLevelType, int> PlayerStatusDict = new Dictionary<PlayerStatLevelType, int>();
    Enemy enemyTemp;
    enum GameObjects
    {
        StartImage,
        LoadingSlider,
        LoadingPanel,
        SelectMenuPanel,
        SelectNewGamePanel,
        SelectLoadGamePanel,
        SelectBattleSimulationPanel,
        SelectSettingPanel,
        BattleSimulationPanel,
        BackMainPanel,
        BattleSimulationStartPanel,
        LevelUPButton1,
        LevelUPButton2,
        LevelUPButton3,
        LevelUPButton4,
        LevelDownButton1,
        LevelDownButton2,
        LevelDownButton3,
        LevelDownButton4,
        LevelText1,
    }

    enum TMP_Texts
    {
        TitleText,
        LoadingCompleteText,
    }
    enum Texts
    {
        DisplayCountText,
        DisplayLoadingObjectText,
        LevelNameText1,
        LevelNameText2,
        LevelNameText3,
        LevelNameText4,
        LevelText1,
        LevelText2,
        LevelText3,
        LevelText4,
        RemainNameText,
        RemainPointText,
        EnemyLevelNameText1,
        EnemyLevelNameText2,
        EnemyLevelNameText3,
        EnemyLevelNameText4,
        EnemyLevelText1,
        EnemyLevelText2,
        EnemyLevelText3,
        EnemyLevelText4,
    }
    enum InputFields
    {
        InputFieldEnemyLevelText1,
        InputFieldEnemyLevelText2,
        InputFieldEnemyLevelText3,
        InputFieldEnemyLevelText4,
    }

    #endregion
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Application.targetFrameRate = 60; // 프레임 고정

        BindObject();

        BindEvent();
        GetObject((int)GameObjects.LoadingPanel).gameObject.SetActive(true);
        GetObject((int)GameObjects.SelectMenuPanel).gameObject.SetActive(false);
        GetObject((int)GameObjects.StartImage).gameObject.SetActive(false);
        GetObject((int)GameObjects.BattleSimulationPanel).gameObject.SetActive(false);
        GetTMP_Text((int)TMP_Texts.LoadingCompleteText).text = $"";
        GetText((int)Texts.DisplayCountText).text = $"";
        GetText((int)Texts.DisplayLoadingObjectText).text = $"";

        StartLoadAssets();
        InitSimulationUI();

        tempLoadingText = "";

        return true;
    }


    private void Update()
    {
        GetText((int)Texts.DisplayCountText).text = $"{LoadCount} / {LoadTotalCount}";
        GetText((int)Texts.DisplayLoadingObjectText).text = $"{tempLoadingText}";
        Slider slider = GetObject((int)GameObjects.LoadingSlider).GetComponent<Slider>();
        slider.value = Mathf.Lerp(slider.value, targetSliderValue, Time.deltaTime * 5f); // 부드럽게 이동

    }

    void StartLoadAssets()
    {
        Managers.Resource.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
        {
            //GetObject((int)GameObjects.LoadingSlider).GetComponent<Slider>().value = count / totalCount;
            targetSliderValue = count / totalCount;

            Debug.Log($"{key} {count}/{totalCount}");
            LoadCount = count;
            LoadTotalCount = totalCount;
            tempLoadingText = $"Loading {key}...";
            if (count == totalCount)
            {
                // 전역으로 쓸 싱글톤객채들 초기화
                Managers.Data.Init();
                Managers.Inventory.Init();
                Managers.SkillDeck.Init();
                if (Player.PlayerObject == null)
                {
                    GameObject go = new GameObject("Player");
                    Player.PlayerObject = go.AddComponent<Player>();
                    DontDestroyOnLoad(go);
                }
                Player.PlayerObject.Init();

                GetObject((int)GameObjects.StartImage).gameObject.SetActive(true);
                GetTMP_Text((int)TMP_Texts.LoadingCompleteText).text = "Touch To Start";
                tempLoadingText = "Load Complete";
                StartCoroutine(RotateTextY(GetTMP_Text((int)TMP_Texts.LoadingCompleteText)));

                // Data Prefab에 집어넣기
                ApplyAllItemData();
                ApplyAllSkillDataToPrefab();

                // 전체 Skill 덱에 Skill Prefab 넣기
                AddAllSkill();

            }
        });
    }

    //Item Prefab 1차 Load 된거 쓰고, Dic 에 있는거 덮어 씌우는 용도
    public static void ApplyAllItemData()
    {
        List<GameObject> loadedPrefabs = Managers.Resource.GetLoadedPrefabs();

        if (loadedPrefabs == null || loadedPrefabs.Count == 0)
        {
            Debug.LogWarning("[ApplyAllItemData] 로딩된 프리팹이 없습니다.");
            return;
        }

        foreach (var prefab in loadedPrefabs)
        {
            var item = prefab.GetComponent<Item>();
            if (item == null)
                continue;

            if (Managers.Data.ItemDic.TryGetValue(item.id, out var data))
            {
                item.ApplyData(data); //  ItemData 존재하면 덮어쓰기
                Debug.Log($"[ApplyAllItemData] ItemData 적용 완료: ID {item.id}, 프리팹: {prefab.name}");
            }
            else
            {
                Debug.Log($"[ApplyAllItemData] ItemData 없음: ID {item.id}, 프리팹 그대로 사용: {prefab.name}");
            }
        }
    }

    // SkillData.Json -> Prefab에 저장
    public static void ApplyAllSkillDataToPrefab()
    {
        List<GameObject> loadedPrefabs = Managers.Resource.GetLoadedPrefabs();
        var skillDataList = Managers.Data.SkillDic.Values.ToList();

        if (loadedPrefabs == null || loadedPrefabs.Count == 0)
        {
            Debug.LogWarning("[ApplyAllSkillDataToPrefab] 로딩된 프리팹이 없습니다.");
            return;
        }

        int count = 0;
        foreach (var prefab in loadedPrefabs)
        {
            var skill = prefab.GetComponent<Skill>();
            if (skill == null)
                continue;

            if (count >= skillDataList.Count)
            {
                Debug.LogWarning($"[ApplyAllSkillDataToPrefab] SkillData가 부족합니다. (전체, 스킬포함)프리팹 개수: {loadedPrefabs.Count}, SkillData 개수: {skillDataList.Count}");
                break;
            }

            skill.ApplyData(skillDataList[count]);
            Debug.Log($"[ApplyAllSkillDataToPrefab] SkillData 적용 완료: ID {skill.Skill_ID}, 프리팹: {prefab.name}");
            count++;
        }
    }

    public void AddAllSkill()   // Skill Data & Prefab 로드하면 미리만든 덱에 Skill 넣어줌
    {
        List<GameObject> loadedPrefabs = Managers.Resource.GetLoadedPrefabs();

        if (loadedPrefabs == null || loadedPrefabs.Count == 0)
        {
            Debug.LogWarning("[AddAllSkillTest] 로딩된 프리팹이 없습니다.");
            return;
        }

        foreach (var prefab in loadedPrefabs)
        {
            var skill = prefab.GetComponent<Skill>();
            if (skill == null)
            {
                continue;
            }
            if (skill.Skill_ID == 0)
            {
                //ID = 0 이면 빈깡통 Prefab (예비용)
                continue;
            }
            Managers.SkillDeck.AddSkillObject(Managers.SkillDeck.AllSkillDeck, prefab);

            Debug.Log($"[AddAllSkillTest] SkillData 적용 완료,  AllSkillDeck 스킬 갯수 : {Managers.SkillDeck.GetUsedSkillSlotNum(Managers.SkillDeck.AllSkillDeck)}");
        }
    }

    IEnumerator RotateTextX(TMP_Text titleText)
    {
        float rotationDuration = 1f; // 한 바퀴 도는 시간
        float elapsed = 0f;
        float startAngle = 0f;
        float endAngle = 360f;
        float outlineThickness = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);

            titleText.transform.localEulerAngles = new Vector3(angle, 0, 0);

            if (titleText.fontMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth) < 0.3f)
            {
                outlineThickness += 0.001f;
                titleText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineThickness);
            }

            yield return null;
        }

        // 마지막 각도 정확히 맞추기
        titleText.transform.localEulerAngles = Vector3.zero;
    }
    IEnumerator RotateTextY(TMP_Text titleText)
    {
        float rotationDuration = 1f; // 한 바퀴 도는 시간
        float elapsed = 0f;
        float startAngle = 0f;
        float endAngle = 360f;
        float outlineThickness = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);

            titleText.transform.localEulerAngles = new Vector3(0, angle, 0);

            if (titleText.fontMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth) < 0.3f)
            {
                outlineThickness += 0.001f;
                titleText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineThickness);
            }

            yield return null;
        }

        // 마지막 각도 정확히 맞추기
        titleText.transform.localEulerAngles = Vector3.zero;
    }
    IEnumerator RotateTextXYZ(TMP_Text titleText)
    {
        float rotationDuration = 1f; // 한 바퀴 도는 시간
        float elapsed = 0f;
        float startAngle = 0f;
        float endAngle = 360f;
        float outlineThickness = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / rotationDuration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);

            titleText.transform.localEulerAngles = new Vector3(angle, angle, angle);

            if (titleText.fontMaterial.GetFloat(ShaderUtilities.ID_OutlineWidth) < 0.3f)
            {
                outlineThickness += 0.001f;
                titleText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineThickness);
            }

            yield return null;
        }

        // 마지막 각도 정확히 맞추기
        titleText.transform.localEulerAngles = Vector3.zero;
    }
    IEnumerator LoadComplete()
    {
        GetTMP_Text((int)TMP_Texts.TitleText).gameObject.SetActive(true);
        GetTMP_Text((int)TMP_Texts.TitleText).text = $"MOLMOL\r\nGAME";
        GetObject((int)GameObjects.LoadingPanel).gameObject.SetActive(false);
        GetObject((int)GameObjects.SelectMenuPanel).gameObject.SetActive(true);
        GetObject((int)GameObjects.BattleSimulationPanel).gameObject.SetActive(false);
        StartCoroutine(RotateTextXYZ(GetTMP_Text((int)TMP_Texts.TitleText)));
        yield break;
    }
    IEnumerator SelectBattleSimulationMenu()
    {
        GetTMP_Text((int)TMP_Texts.TitleText).text = $"";
        GetObject((int)GameObjects.SelectMenuPanel).gameObject.SetActive(false);
        GetObject((int)GameObjects.BattleSimulationPanel).gameObject.SetActive(true);
        InitEnemyDefault();
        yield break;
    }
    void BindObject()
    {
        BindObjects(typeof(GameObjects));
        BindTMP_Texts(typeof(TMP_Texts));
        BindTexts(typeof(Texts));
        BindInputField(typeof(InputFields));
    }
    void BindEvent()
    {
        // 초기 Loading 끝나고 Start 누르거나 다시 메뉴 화면 돌아왔을때
        GetObject((int)GameObjects.StartImage).BindEvent((evt) =>
        {
            StartCoroutine(LoadComplete());
        });
        // 새로운 게임 시작 눌렀을때
        GetObject((int)GameObjects.SelectNewGamePanel).BindEvent((evt) =>
        {
            g.NewGame = true;
            Debug.Log("ChangeScene");
            Managers.Scene.LoadScene(EScene.MainScene);
            //Managers.Scene.LoadScene(EScene.BattleScene);
        });
        // Simualtion Battle 눌렀을때
        GetObject((int)GameObjects.SelectBattleSimulationPanel).BindEvent((evt) =>
        {
            StartCoroutine(SelectBattleSimulationMenu());
        });
        // 설정 눌렀을떄
        GetObject((int)GameObjects.SelectSettingPanel).BindEvent((evt) =>
        {

        });
        // Load 게임 눌렀을떄
        GetObject((int)GameObjects.BackMainPanel).BindEvent((evt) =>
        {
            StartCoroutine(LoadComplete());
        });
        // Simulation 시작할때
        GetObject((int)GameObjects.BattleSimulationStartPanel).BindEvent((evt) =>
        {
            StartCoroutine(SimulationBattleStart());
        });


        GetObject((int)GameObjects.LevelUPButton1).BindEvent((evt) =>
        {
            IncreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelUPButton2).BindEvent((evt) =>
        {
            IncreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelUPButton3).BindEvent((evt) =>
        {
            IncreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelUPButton4).BindEvent((evt) =>
        {
            IncreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelDownButton1).BindEvent((evt) =>
        {
            DecreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelDownButton2).BindEvent((evt) =>
        {
            DecreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelDownButton3).BindEvent((evt) =>
        {
            DecreaseStatEnum();
        });
        GetObject((int)GameObjects.LevelDownButton4).BindEvent((evt) =>
        {
            DecreaseStatEnum();
        });

        GetInputField((int)InputFields.InputFieldEnemyLevelText1).onValueChanged.AddListener((value) =>
        {
            GetText((int)Texts.EnemyLevelText1).text = value;
            UpdateSimulationUI();
        });
        GetInputField((int)InputFields.InputFieldEnemyLevelText2).onValueChanged.AddListener((value) =>
        {
            GetText((int)Texts.EnemyLevelText2).text = value;
            UpdateSimulationUI();
        });
        GetInputField((int)InputFields.InputFieldEnemyLevelText3).onValueChanged.AddListener((value) =>
        {
            GetText((int)Texts.EnemyLevelText3).text = value;
            UpdateSimulationUI();
        });
        GetInputField((int)InputFields.InputFieldEnemyLevelText4).onValueChanged.AddListener((value) =>
        {
            GetText((int)Texts.EnemyLevelText4).text = value;
            UpdateSimulationUI();
        });
    }

    public void IncreaseStatEnum()
    {
        GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        var statTypeComp = go.transform.parent.GetComponent<Simulation_PlayerStatusLevel>().PlayerStatLevelType;
        if (remainingPoints <= 0) return;
        if (statTypeComp == PlayerStatLevelType.None)
        {
            return;
        }
        PlayerStatusDict[statTypeComp]++;
        UpdateSimulationUI();
    }

    public void DecreaseStatEnum()
    {
        GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        var statTypeComp = go.transform.parent.GetComponent<Simulation_PlayerStatusLevel>().PlayerStatLevelType;
        if (remainingPoints <= 0) return;
        if (statTypeComp == PlayerStatLevelType.None)
        {
            return;
        }
        if (PlayerStatusDict[statTypeComp] <= 1) return;
        PlayerStatusDict[statTypeComp]--;
        UpdateSimulationUI();
    }
    void InitSimulationUI()
    {
        // Dic 이랑 text랑 순서 맞춰야됨
        PlayerStatusDict = new Dictionary<PlayerStatLevelType, int>();
        PlayerStatusDict.Add(PlayerStatLevelType.Stamina_Level, 1);
        PlayerStatusDict.Add(PlayerStatLevelType.InnerPower_Level, 1);
        PlayerStatusDict.Add(PlayerStatLevelType.AttackConstant_Level, 1);
        PlayerStatusDict.Add(PlayerStatLevelType.AttackMultiplier_Level, 1);

        totalPoints = 100;
        GetText((int)Texts.RemainNameText).text = $"남은포인트";
        GetText((int)Texts.LevelNameText1).text = $"외공레벨";
        GetText((int)Texts.LevelNameText2).text = $"내공레벨";
        GetText((int)Texts.LevelNameText3).text = $"공격상수레벨";
        GetText((int)Texts.LevelNameText4).text = $"공격계수레벨";

        GetText((int)Texts.EnemyLevelNameText1).text = $"Hp";
        GetText((int)Texts.EnemyLevelNameText2).text = $"AttackPower";
        GetText((int)Texts.EnemyLevelNameText3).text = $"Defense";
        GetText((int)Texts.EnemyLevelNameText4).text = $"Defense Constant";

        GetText((int)Texts.EnemyLevelText1).text = 0.ToString();
        GetText((int)Texts.EnemyLevelText2).text = 0.ToString();
        GetText((int)Texts.EnemyLevelText3).text = 0.ToString();
        GetText((int)Texts.EnemyLevelText4).text = 0.ToString();
        //1회만 업데이트
        UpdateSimulationUI();
    }
    void InitEnemyDefault()
    {
        //addressable Load 이후에 해야되서 따로뺌
        enemyTemp = Managers.Object.CreateObject<Enemy>(new Vector3Int(0, 0, 0));

        GetText((int)Texts.EnemyLevelText1).text = enemyTemp.Hp.ToString("F0");
        GetText((int)Texts.EnemyLevelText2).text = enemyTemp.AttackPower.ToString("F0");
        GetText((int)Texts.EnemyLevelText3).text = enemyTemp.DefensePower.ToString("F0");
        GetText((int)Texts.EnemyLevelText4).text = enemyTemp.DefenseConstant.ToString("F0");
        UpdateSimulationUI();
    }
    void UpdateSimulationUI()
    {
        PointsUsed = PlayerStatusDict.Values.Sum() - 4;
        remainingPoints = totalPoints - PointsUsed;
        GetText((int)Texts.LevelText1).text = $"{PlayerStatusDict[PlayerStatLevelType.Stamina_Level]}";
        GetText((int)Texts.LevelText2).text = $"{PlayerStatusDict[PlayerStatLevelType.InnerPower_Level]}";
        GetText((int)Texts.LevelText3).text = $"{PlayerStatusDict[PlayerStatLevelType.AttackConstant_Level]}";
        GetText((int)Texts.LevelText4).text = $"{PlayerStatusDict[PlayerStatLevelType.AttackMultiplier_Level]}";
        GetText((int)Texts.RemainPointText).text = $"{remainingPoints}";

        g.Simulation_Enemy_Hp = int.Parse(GetText((int)Texts.EnemyLevelText1).text);
        g.Simulation_Enemy_AttackPower = int.Parse(GetText((int)Texts.EnemyLevelText2).text);
        g.Simulation_Enemy_Defense = int.Parse(GetText((int)Texts.EnemyLevelText3).text);
        g.Simulation_Enemy_Defense_Constant = int.Parse(GetText((int)Texts.EnemyLevelText4).text);
    }
    IEnumerator SimulationBattleStart()
    {
        g.Simulation_Battle = true;
        g.Simulation_Player_Level = PointsUsed + 1;
        g.Simulation_Player_Stamina_Level = PlayerStatusDict[PlayerStatLevelType.Stamina_Level];
        g.Simulation_Player_InnerPower_Level = PlayerStatusDict[PlayerStatLevelType.InnerPower_Level];
        g.Simulation_Player_AttackConstant_Level = PlayerStatusDict[PlayerStatLevelType.AttackConstant_Level];
        g.Simulation_Player_AttackMultiplier_Level = PlayerStatusDict[PlayerStatLevelType.AttackMultiplier_Level];
        Managers.Scene.LoadScene(EScene.BattleScene);
        yield break;
    }
}
public static partial class g
{
    public static bool Simulation_Battle;                                     // 시뮬레이션으로 배틀 진입시		
    public static int Simulation_Player_Level;                                // 플레이어 레벨		
    public static int Simulation_Player_AttackConstant_Level;                 // 성장포인트 공격계수 사용량
    public static int Simulation_Player_AttackMultiplier_Level;               // 성장포인트 공격상수 사용량
    public static int Simulation_Player_Stamina_Level;                        // 성장포인트 기력 사용량
    public static int Simulation_Player_InnerPower_Level;                     // 성장포인트 내공 사용량

    public static int Simulation_Enemy_Hp;
    public static int Simulation_Enemy_AttackPower;
    public static int Simulation_Enemy_Defense;
    public static int Simulation_Enemy_Attack_Constant;
    public static int Simulation_Enemy_Defense_Constant;


}