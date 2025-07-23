using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static Define;

public class BattleScene : BaseScene
{
    UI_BattleScene UI_BattleScene;

    private int[] DataTemplateID { get; set; }               // TemplateID 외부에서 사용할떄?
    private bool playerInitOK;                               // player 로드 완료
    private bool enemyInitOK;                                // enemy 로드 완료
    private bool AllInitOK;                                  // 전체 Init 완료
    private bool isBattleCoroutineRunning;                   // 루틴돌고있는지, 반복실행방지
    private bool isEnemyTurnRunning;                         // 적행동중, 반복실행방지용
    private int BattleStateMainNum;                          // Battle 상태 MainNum -> BattleSceneState 대응
    private int BattleSelectNum;                             // Battle TurnNum : Player =1 , Enemy =2 
    private int PlayerAttackTimes;                           // 턴마다 플레이어가 공격가능한 횟수
    private int EnemyAttackTimes;                            // 턴마다 적이 공격가능한 횟수
    private string BattleText;                               // Battle 중 표시되는 text 내용
    private bool PlayerSkillRunning;                         // 플레이어 스킬 시전중
    private bool EnemySkillRunning;                          // 적 스킬 시전중


    Player PlayerObject;                                     // 배틀중 사용될 player 객채
    Enemy EnemyObject;                                       // 배틀중 사용될 Enemy 객채
    Skill ClickSkill;                                        // 현재 클릭한 스킬
    string ClickSkillName;                                   // 현재 클릭한 스킬번호(순서)
    GameObject ClickSkillObject;                             // 현재 클릭한 스킬번호(순서)
    Skill SkillAttack;                                       // Skill Attack
    Skill SkillDefense;                                      // Skill 
    Skill Skill_A;                                           // Skill 
    Skill Skill_B;                                           // Skill 
    Skill Skill_C;                                           // Skill 
    Skill Skill_D;                                           // Skill 
    Skill Skill_E;                                           // Skill 
    Skill Skill_Combo;                                       // Skill 

    //Audio 차후 SoundManager로 사용

    #region BattleParameter
    //Battle 중 사용되는 값 및 파라미터

    //Total은 최대 체력 개념
    private float TotalPlayer_Hp;                           //체력=체력기본값*(체력성장값)^(공력-2)
    private float TotalPlayer_Stamina;                      //기력=에너지기본값+에너지성장값*(외공레벨-1)
    private float TotalPlayer_AttackPower;                  //공격력=공격력기본값+공격력성장값*(공력-2)
    private float TotalPlayer_DefensePower;                 //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    private float TotalPlayer_DefenseConstant;              //방어상수 
    private float TotalPlayer_Critical;                     //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    private float TotalPlayer_CriticalDamageRate;           //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    private float TotalPlayer_HitRate;                      //명중률
    private float TotalPlayer_Speed;                        //속도
    private float TotalPlayer_Strength;                     //힘
    private float TotalPlayer_StaminaRecoveryCount;         //기력회복횟수
    private float TotalPlayer_SkillRerollCount;             //스킬리롤횟수
    private float TotalPlayer_DefenseRate;                  //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 


    //Current는 현재 체력 개념
    private float CurrentPlayer_Hp;                         //체력
    private float CurrentPlayer_Stamina;                    //기력
    private float CurrentPlayer_AttackPower;                //공격력
    private float CurrentPlayer_DefensePower;               //방어력
    private float CurrentPlayer_DefenseConstant;            //방어상수
    private float CurrentPlayer_Critical;                   //치명타율
    private float CurrentPlayer_CriticalDamageRate;         //치명률
    private float CurrentPlayer_HitRate;                    //명중률
    private float CurrentPlayer_Speed;                      //속도
    private float CurrentPlayer_Strength;                   //힘
    private float CurrentPlayer_StaminaRecoveryCount;       //기력회복횟수
    private float CurrentPlayer_SkillRerollCount;           //스킬리롤횟수
    private float CurrentPlayer_DefenseRate;                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 

    //Total은 최대 체력 개념
    private float TotalEnemy_Hp;                           //체력=체력기본값*(체력성장값)^(공력-2)
    private float TotalEnemy_Stamina;                      //기력=에너지기본값+에너지성장값*(외공레벨-1)
    private float TotalEnemy_AttackPower;                  //공격력=공격력기본값+공격력성장값*(공력-2)
    private float TotalEnemy_DefensePower;                 //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    private float TotalEnemy_DefenseConstant;              //방어상수
    private float TotalEnemy_Critical;                     //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    private float TotalEnemy_CriticalDamageRate;           //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    private float TotalEnemy_HitRate;                      //명중률
    private float TotalEnemy_Speed;                        //속도
    private float TotalEnemy_Strength;                     //힘
    private float TotalEnemy_StaminaRecoveryCount;         //기력회복횟수
    private float TotalEnemy_SkillRerollCount;             //스킬리롤횟수
    private float TotalEnemy_DefenseRate;                  //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수)


    //Current는 현재 체력 개념
    private float CurrentEnemy_Hp;                         //체력
    private float CurrentEnemy_Stamina;                    //기력
    private float CurrentEnemy_AttackPower;                //공격력
    private float CurrentEnemy_DefensePower;               //방어력
    private float CurrentEnemy_DefenseConstant;            //방어상수
    private float CurrentEnemy_Critical;                   //치명타율
    private float CurrentEnemy_CriticalDamageRate;         //치명률
    private float CurrentEnemy_HitRate;                    //명중률
    private float CurrentEnemy_Speed;                      //속도
    private float CurrentEnemy_Strength;                   //힘
    private float CurrentEnemy_StaminaRecoveryCount;       //기력회복횟수
    private float CurrentEnemy_SkillRerollCount;           //스킬리롤횟수
    private float CurrentEnemy_DefenseRate;                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수)


    // Skill 관련 Param
    private float PlayerSkill_Level;                          // 스킬레벨
    private float PlayerSkill_PowerIncrease;                  // 공격력 증가량
    private float PlayerSkill_AttackMultiplier;               // 공격력 계수
    private float PlayerSkill_AttackConstant;                 // 공격상수
    private float PlayerSkill_Grade;                          // 공격상수
    private float[] PlayerSkill_RequiredResourcesAmount;      // 필요재화량
    private Skill.RequiredResources[] PlayerSkillRequiredParameter;     // 필요재화 종류
    private float PlayerSkill_AttackCount;                    // 스킬 공격 횟수
    private float PlayerSkill_Damage;                         // 스킬 최종 데미지

    // Skill 관련 Param
    private float EnemySkill_Level;                          // 스킬레벨
    private float EnemySkill_PowerIncrease;                  // 공격력 증가량
    private float EnemySkill_AttackMultiplier;               // 공격력 계수
    private float EnemySkill_AttackConstant;                 // 공격상수
    private float EnemySkill_Grade;                          // 공격상수
    private float EnemySkill_AttackCount;                    // 스킬 공격 횟수
    private float EnemySkill_Damage;                         // 스킬 최종 데미지
    #endregion

    private List<string> LogLines = new List<string>();      // Log 담을 라인리스트
    ScrollRect TextScrollRect;                               // TextBox ScrollRect
    public RectTransform TextBoxRect;

    List<Skill> PlayerSkillList = new List<Skill>();
    List<Skill> EnemySkillList = new List<Skill>();
    List<GameObject> EnemySkillObjectList = new List<GameObject>();

    enum BattleSceneState // BattleScene 현재 진행 상태
    {
        Idle = 0,            // 초기 상태
        BattleStart = 1,     // 초기화 다 되면 시작
        SelectTurn = 10,     // 턴 설정단계... 필드 효과? 이런거 설정할수도  BattleStart - Select - Player - Enemy - Select에서 상태보고 Player나 Enemy Turn 설정 반복
        PlayerTurn = 20,     // 플레이어턴
        EnemyTurn = 40,      // 상대턴
        BattleEnd = 100,     // 종료 이후 스토리씬 돌아가게
    }
    enum BattleTurnNum// Battle Turn 정하는 용도
    {
        Idle = 0,              // 초기 상태
        PlayerTurnNum = 1,     // 플레이어턴
        EnemyTurnNum = 2,      // 상대턴
        Select = 3,            // Select 단계, 플레이어 혹은 적의 선턴 고려
    }
    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        Application.targetFrameRate = 60; // 프레임 고정

        SceneType = EScene.BattleScene;

        CameraController camera = Camera.main.GetOrAddComponent<CameraController>();
        //Managers.UI.ShowBaseUI<UI_Joystick>();



        return true;
    }

    private void Start()
    {
        // 로드 하는 순서 달라지면 null 오류 발생
        BattleStateInit();
        PlayerInit();
        EnemyInit();
        UIInit();
        AllInitOK = true;
    }

    private void Update()
    {
        if (AllInitOK)
        {
            if (!isBattleCoroutineRunning)
            {
                isBattleCoroutineRunning = true;
                StartCoroutine(BattleStart());
            }
            UIUpdate();
        }

        if (TotalEnemy_Hp <= 0)
        {
            //승리
            Managers.Game.BattleComplete = true;
            StartCoroutine(EndBattleScene());
        }
        if (TotalPlayer_Hp <= 0)
        {
            //패배
            StartCoroutine(EndBattleScene());
        }
    }

    void UIUpdate()
    {
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerHpText).text = TotalPlayer_Hp.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerStaminaText).text = TotalPlayer_Stamina.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.EnemyHpText).text = TotalEnemy_Hp.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.EnemyStaminaText).text = TotalEnemy_Stamina.ToString("F0");
    }
    void BattleStateInit()  //Battle 상태 초기 Init
    {
        if (UI_BattleScene == null)
        {
            UI_BattleScene = GameObject.Find("@UI_BattleScene").GetComponent<UI_BattleScene>();
        }
        BattleStateMainNum = (int)BattleSceneState.BattleStart;
        BattleSelectNum = (int)BattleTurnNum.Idle;
        BattleText = "";

    }
    void UIInit()  //Battle 상태 초기 Init
    {
        UIPrefabLoad();
        UIEventBind();
        UIUpdateOnce();
    }
    void PlayerInit()
    {
        // 이미 만들어둔 단일 싱글톤 불러옴 -> MainScene 에서는 싱글톤 자체에 값쓰는데... Battle 은 일회성으로 대리객체 만들어서 쓰는게 나을듯
        Player origin = Player.PlayerObject;
        GameObject clone = GameObject.Instantiate(origin.gameObject);
        PlayerObject = clone.GetComponent<Player>();
        clone.SetActive(false); // 씬에서 안 보이게

        // 시뮬레이션으로 시작했으면
        if (g.Simulation_Battle)
        {
            PlayerObject.ExternalPower_Level = g.Simulation_Player_Stamina_Level;
            PlayerObject.InnerPower_Level = g.Simulation_Player_InnerPower_Level;
        }

        // ===== 총합 스탯 (Realm 보너스 포함된 계산 함수 사용) =====
        PlayerObject.SetRealmBonus();   // 경지 보너스 값 Set
        TotalPlayer_Hp = PlayerObject.GetTotalHp();
        TotalPlayer_Stamina = PlayerObject.GetTotalStamina();
        TotalPlayer_AttackPower = PlayerObject.GetTotalAttackPower();
        TotalPlayer_DefensePower = PlayerObject.GetTotalDefensePower();
        TotalPlayer_DefenseConstant = PlayerObject.DefenseConstant;
        TotalPlayer_Critical = PlayerObject.GetTotalCriticalRate();
        TotalPlayer_CriticalDamageRate = PlayerObject.GetTotalCriticalDamageRate();
        TotalPlayer_HitRate = PlayerObject.GetTotalHitRate();
        TotalPlayer_Speed = PlayerObject.GetTotalSpeed();
        TotalPlayer_Strength = PlayerObject.GetTotalStrength();
        TotalPlayer_StaminaRecoveryCount = PlayerObject.GetTotalStaminaRecoveryCount();
        TotalPlayer_SkillRerollCount = PlayerObject.GetTotalSkillRerollCount();
        TotalPlayer_DefenseRate = PlayerObject.GetDefenseRate(); // 실시간 계산값

        // ===== Current 스탯 (초기값은 Total 기준으로 셋팅) =====
        CurrentPlayer_Hp = TotalPlayer_Hp;
        CurrentPlayer_Stamina = TotalPlayer_Stamina;
        CurrentPlayer_AttackPower = TotalPlayer_AttackPower;
        CurrentPlayer_DefensePower = TotalPlayer_DefensePower;
        CurrentPlayer_DefenseConstant = TotalPlayer_DefenseConstant;
        CurrentPlayer_Critical = TotalPlayer_Critical;
        CurrentPlayer_CriticalDamageRate = TotalPlayer_CriticalDamageRate;
        CurrentPlayer_HitRate = TotalPlayer_HitRate;
        CurrentPlayer_Speed = TotalPlayer_Speed;
        CurrentPlayer_Strength = TotalPlayer_Strength;
        CurrentPlayer_StaminaRecoveryCount = TotalPlayer_StaminaRecoveryCount;
        CurrentPlayer_SkillRerollCount = TotalPlayer_SkillRerollCount;
        CurrentPlayer_DefenseRate = TotalPlayer_DefenseRate;

        playerInitOK = true;
    }
    void EnemyInit()
    {
        // 어떤값? 보고 Load 할 Enemy 찾는 과정 필요함

        //EnemyObject = Managers.Object.CreateObject<Enemy>(new Vector3Int(0, 0, 0));

        // 이미 만들어둔 단일 싱글톤 불러옴 -> MainScene 에서는 싱글톤 자체에 값쓰는데... Battle 은 일회성으로 대리객체 만들어서 쓰는게 나을듯
        Enemy origin = Managers.Object.CreateObject<Enemy>(new Vector3Int(0, 0, 0));
        GameObject clone = GameObject.Instantiate(origin.gameObject);
        EnemyObject = clone.GetComponent<Enemy>();
        clone.SetActive(false); // 씬에서 안 보이게


        // Simulation일땐 선택된 적 따라서... 변경필요, 임시로 10고정
        if (g.Simulation_Battle)
        {
            EnemyObject.ExternalPower_Level = 10;
            EnemyObject.InnerPower_Level = 10;
        }

        // ===== 총합 스탯 (Realm 보너스 포함된 계산 함수 사용) =====
        EnemyObject.SetRealmBonus();   // 경지 보너스 값 Set
        TotalEnemy_Hp = EnemyObject.GetTotalHp();
        TotalEnemy_Stamina = EnemyObject.GetTotalStamina();
        TotalEnemy_AttackPower = EnemyObject.GetTotalAttackPower();
        TotalEnemy_DefensePower = EnemyObject.GetTotalDefensePower();
        TotalEnemy_DefenseConstant = EnemyObject.DefenseConstant;
        TotalEnemy_Critical = EnemyObject.GetTotalCriticalRate();
        TotalEnemy_CriticalDamageRate = EnemyObject.GetTotalCriticalDamageRate();
        TotalEnemy_HitRate = EnemyObject.GetTotalHitRate();
        TotalEnemy_Speed = EnemyObject.GetTotalSpeed();
        TotalEnemy_Strength = EnemyObject.GetTotalStrength();
        TotalEnemy_StaminaRecoveryCount = EnemyObject.GetTotalStaminaRecoveryCount();
        TotalEnemy_SkillRerollCount = EnemyObject.GetTotalSkillRerollCount();
        TotalEnemy_DefenseRate = EnemyObject.GetDefenseRate(); // 실시간 계산값


        // ===== Current 스탯 (초기값은 Total 기준으로 셋팅) =====
        CurrentEnemy_Hp = TotalEnemy_Hp;
        CurrentEnemy_Stamina = TotalEnemy_Stamina;
        CurrentEnemy_AttackPower = TotalEnemy_AttackPower;
        CurrentEnemy_DefensePower = TotalEnemy_DefensePower;
        CurrentEnemy_DefenseConstant = TotalEnemy_DefenseConstant;
        CurrentEnemy_Critical = TotalEnemy_Critical;
        CurrentEnemy_CriticalDamageRate = TotalEnemy_CriticalDamageRate;
        CurrentEnemy_HitRate = TotalEnemy_HitRate;
        CurrentEnemy_Speed = TotalEnemy_Speed;
        CurrentEnemy_Strength = TotalEnemy_Strength;
        CurrentEnemy_StaminaRecoveryCount = TotalEnemy_StaminaRecoveryCount;
        CurrentEnemy_SkillRerollCount = TotalEnemy_SkillRerollCount;
        CurrentEnemy_DefenseRate = TotalEnemy_DefenseRate;

        enemyInitOK = true;
    }

    // turn 계속 반복
    IEnumerator BattleStart()
    {
        switch (BattleStateMainNum)
        {
            case (int)BattleSceneState.BattleStart:
                {
                    BattleStateMainNum = (int)BattleSceneState.SelectTurn;
                }
                break;
            case (int)BattleSceneState.SelectTurn:
                {
                    yield return new WaitForSeconds(0.3f);

                    if (TotalPlayer_Hp <= 0)
                    {
                        break;
                    }
                    if (TotalEnemy_Hp <= 0)
                    {
                        break;
                    }

                    // 전투시작시 처음만 진입
                    if (BattleSelectNum == (int)BattleTurnNum.Idle)
                    {
                        //전투 시작시 Player 선턴, player나 enemy가 반드시 선턴잡는 그런거? 생각?
                        BattleSelectNum = (int)BattleTurnNum.PlayerTurnNum;
                        PlayerAttackTimes = 1;
                        EnemyAttackTimes = 1;
                    }

                    //누구 턴이던 끝나고 Select 진입
                    if (BattleSelectNum == (int)BattleTurnNum.Select)
                    {
                        if (PlayerAttackTimes >= 1)
                        {
                            BattleSelectNum = (int)BattleTurnNum.PlayerTurnNum;
                        }
                        else if (EnemyAttackTimes >= 1)
                        {
                            BattleSelectNum = (int)BattleTurnNum.EnemyTurnNum;
                        }
                        else
                        {
                            //양쪽 모두 공격 횟수 없으면, 공격횟수 초기화
                            BattleSelectNum = (int)BattleTurnNum.Select;
                            PlayerAttackTimes = 1;
                            EnemyAttackTimes = 1;
                        }
                    }

                    if (BattleSelectNum == (int)BattleTurnNum.PlayerTurnNum)
                    {
                        BattleStateMainNum = (int)BattleSceneState.PlayerTurn;

                        // 플레이어 기력 회복
                        TotalPlayer_Stamina += 0;
                        if (TotalPlayer_Stamina > PlayerObject.Stamina)
                        {
                            TotalPlayer_Stamina = PlayerObject.Stamina;
                        }
                        string tempString = "[플레이어 턴]";
                        BattleText = $"\r\n<color=pink>{tempString}</color>\r\n";
                        StartCoroutine(BattleTextUpdate());
                    }

                    if (BattleSelectNum == (int)BattleTurnNum.EnemyTurnNum)
                    {
                        BattleStateMainNum = (int)BattleSceneState.EnemyTurn;
                        string tempString = "[적 턴]";
                        BattleText = $"\r\n<color=magenta>{tempString}</color>\r\n";
                        StartCoroutine(BattleTextUpdate());
                    }
                    yield return new WaitForSeconds(0.3f);

                }
                break;
            case (int)BattleSceneState.PlayerTurn:
                {
                    //Player Turn Text 생성


                    // 상태이상? 확인



                    // Player 행동은 수동으로... Skill 클릭대기?



                    // Player 턴 종료 
                    if (PlayerAttackTimes == 0)
                    {
                        BattleStateMainNum = (int)BattleSceneState.SelectTurn;
                    }
                }
                break;
            case (int)BattleSceneState.EnemyTurn:
                {
                    //Enemy Turn Text 생성


                    // 상태이상? 확인



                    // Enemy 행동
                    if (!isEnemyTurnRunning)
                    {
                        isEnemyTurnRunning = true;
                        StartCoroutine(EnemySkillClick());
                    }

                    // Enemy 턴 종료 
                    if (EnemyAttackTimes == 0)
                    {
                        BattleStateMainNum = (int)BattleSceneState.SelectTurn;
                    }
                }
                break;
            case (int)BattleSceneState.BattleEnd:
                break;

            default:
                break;
        }

        isBattleCoroutineRunning = false;
        yield return null;
    }
    // 턴종료 클릭시
    IEnumerator PlayerTurnEndClick()
    {
        // PlayerSkillRunning이 true면 계속 대기
        while (PlayerSkillRunning)
        {
            yield return null; // 다음 프레임까지 기다림
        }

        // PlayerSkillRunning이 false가 되면 실행
        PlayerTurnEnd();
    }
    void PlayerTurnEnd()
    {
        if (PlayerAttackTimes >= 1)
        {
            PlayerAttackTimes = 0;
        }
        BattleSelectNum = (int)BattleTurnNum.Select;
        BattleStateMainNum = (int)BattleSceneState.SelectTurn;
    }
    IEnumerator EnemyTurnEnd()
    {
        while (EnemySkillRunning)
        {
            yield return null; // 다음 프레임까지 기다림
        }
        if (EnemyAttackTimes >= 1)
        {
            EnemyAttackTimes = 0;
        }
        isEnemyTurnRunning = false;
        BattleSelectNum = (int)BattleTurnNum.Select;
        BattleStateMainNum = (int)BattleSceneState.SelectTurn;
        yield break;
    }

    //Skill 클릭시
    IEnumerator PlayerSkillClick()
    {
        // 턴아니면 종료
        if (BattleStateMainNum != (int)BattleSceneState.PlayerTurn)
        {
            yield break;
        }
        if (PlayerSkillRunning)
        {
            yield break;
        }
        PlayerSkillRunning = true;

        // 클릭한 스킬 정보 가져오기
        // 안에 뭐가 있을경우 추가시 제일 마지막 자식으로 들어가짐
        GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        ClickSkill = go.transform.GetChild(go.transform.childCount - 1).GetComponent<Skill>();
        ClickSkillName = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name;
        ClickSkillObject = go.transform.GetChild(go.transform.childCount - 1).gameObject;
        //ClickSkill = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Skill>();
        PlayerSkill_Level = ClickSkill.Level;
        PlayerSkill_PowerIncrease = ClickSkill.PowerIncrease;
        PlayerSkill_AttackMultiplier = ClickSkill.AttackMultiplier;
        PlayerSkill_AttackConstant = ClickSkill.AttackConstant;
        PlayerSkill_AttackCount = ClickSkill.AttackCount;

        PlayerSkill_RequiredResourcesAmount = new float[ClickSkill.RequiredResourcesAmount.Length];
        PlayerSkillRequiredParameter = new Skill.RequiredResources[ClickSkill.RequiredResourcesAmount.Length];


        for (int i = 0; i < ClickSkill.RequiredResourcesAmount.Length; i++)
        {
            PlayerSkill_RequiredResourcesAmount[i] = ClickSkill.RequiredResourcesAmount[i];
            PlayerSkillRequiredParameter[i] = ClickSkill.RequiredParameter[i];

            // 재화 사용 비교해서 스킬 사용 가능한지 Check
            if (PlayerSkillRequiredParameter[i] != Skill.RequiredResources.None)
            {
                if (PlayerSkillRequiredParameter[i] == Skill.RequiredResources.Hp)
                {
                    if (TotalPlayer_Hp < PlayerSkill_RequiredResourcesAmount[i])
                    {
                        yield break;
                    }
                }
                if (PlayerSkillRequiredParameter[i] == Skill.RequiredResources.Stamina)
                {
                    if (TotalPlayer_Stamina < PlayerSkill_RequiredResourcesAmount[i])
                    {
                        yield break;
                    }
                }
            }
        }



        // 턴 감소, 턴있을때만 스킬 사용됨 -> 턴관련 턴 눌러서 진행
        if (BattleStateMainNum == (int)BattleSceneState.PlayerTurn)
        {
            if (PlayerAttackTimes >= 1)
            {
                //PlayerAttackTimes--;
            }
            else
            {
                yield break;
            }
        }


        // 필요 재화량 감소,, 플레이어턴에만,, 적 재화 감소는 차후에

        for (int i = 0; i < PlayerSkill_RequiredResourcesAmount.Length; i++)
        {
            if (PlayerSkillRequiredParameter[i] != Skill.RequiredResources.None)
            {
                if (PlayerSkillRequiredParameter[i] == Skill.RequiredResources.Hp)
                {
                    TotalPlayer_Hp -= PlayerSkill_RequiredResourcesAmount[i];
                }
                if (PlayerSkillRequiredParameter[i] == Skill.RequiredResources.Stamina)
                {
                    TotalPlayer_Stamina -= PlayerSkill_RequiredResourcesAmount[i];
                }
            }
        }

        // 스킬 횟수 보고 연속 사용 
        StartCoroutine(PlayerSkillRun((int)PlayerSkill_AttackCount));

        StartCoroutine(PlayerTurnEndClick());

        yield break;

    }

    // 스킬 효과 발동
    IEnumerator PlayerSkillRun(int replayNum)
    {
        while (replayNum >= 1)  //공격 횟수
        {
            replayNum--;
            // 공격 스킬인경우
            if (ClickSkill.SkillType == ESkillType.Attack)
            {
                if (PlayerSkill_AttackCount >= 1)
                {
                    // Skill Damage 계산
                    PlayerSkill_Damage = NormalSkillDamageCalculation(TotalPlayer_AttackPower, PlayerSkill_AttackMultiplier, g.InnerPower_Level, g.ExternalPower_Level);

                    // Defense 적용
                    PlayerSkill_Damage = ReduceDamageByDefense(PlayerSkill_Damage, CurrentEnemy_DefensePower, CurrentEnemy_DefenseConstant);

                    // Damage 적용
                    TotalEnemy_Hp = TotalEnemy_Hp - PlayerSkill_Damage;

                    // 스킬 네임별로 애니메이션?
                    StartCoroutine(SKillAnimation(ClickSkill.Skill_ID, BattleStateMainNum));

                    // Damage 텍스트 PoP
                    BattleText = $"<color=purple>{ClickSkill.Name}</color> 사용 \r\n" +
                 ((BattleStateMainNum == (int)BattleSceneState.PlayerTurn) ? "플레이어가 적에게" : "적이 플레이어에게").ToString() +
                 $" <color=red>{PlayerSkill_Damage}</color> 만큼의 피해를 입혔습니다.";
                    StartCoroutine(BattleTextUpdate());
                }
            }
            yield return new WaitForSeconds(0.8f);      // 0.5초까지 스킬 프레임
        }
        StartCoroutine(SkillUseMix(ClickSkillName, ClickSkillObject));
        PlayerSkillRunning = false;
        yield break;
    }

    IEnumerator EnemySkillRun(int replayNum)
    {
        while (replayNum >= 1)
        {
            replayNum--;
            // 공격 스킬인경우
            if (ClickSkill.SkillType == ESkillType.Attack)
            {
                if (EnemySkill_AttackCount >= 1)
                {

                    // Skill Damage 계산, 적은 5,5고정(임시)
                    EnemySkill_Damage = NormalSkillDamageCalculation(TotalEnemy_AttackPower, EnemySkill_AttackMultiplier, 5, 5);

                    // Defense 적용
                    EnemySkill_Damage = ReduceDamageByDefense(EnemySkill_Damage, CurrentPlayer_DefensePower, CurrentPlayer_DefenseConstant);

                    // Damage 적용
                    TotalPlayer_Hp = TotalPlayer_Hp - EnemySkill_Damage;

                    // 스킬 네임별로 애니메이션?
                    StartCoroutine(SKillAnimation(ClickSkill.Skill_ID, BattleStateMainNum));

                    // Damage 텍스트 PoP
                    BattleText = $"<color=purple>{ClickSkill.Name}</color> 사용 \r\n" +
                 ((BattleStateMainNum == (int)BattleSceneState.PlayerTurn) ? "플레이어가 적에게" : "적이 플레이어에게").ToString() +
                 $" <color=red>{EnemySkill_Damage.ToString()}</color> 만큼의 피해를 입혔습니다.";
                    StartCoroutine(BattleTextUpdate());

                }
            }
            yield return new WaitForSeconds(0.8f);
        }
        EnemySkillRunning = false;
        yield break;
    }

    IEnumerator EnemySkillClick()
    {
        if (EnemySkillRunning)
        {
            yield break;
        }
        // 적 턴일 경우 스킬
        if (BattleStateMainNum == (int)BattleSceneState.EnemyTurn)
        {
            EnemySkillRunning = true;
            //랜덤 스킬

            //Skill[] skillList = { Skill_A, Skill_B, Skill_C, Skill_D, Skill_E };
            //ClickSkill = skillList[Random.Range(0, skillList.Length)];
            int randomCount = Random.Range(0, EnemySkillList.Count());
            ClickSkill = EnemySkillList[randomCount];
            ClickSkillObject = EnemySkillObjectList[randomCount];
        }
        else
        {
            yield break;
            //// 클릭한 스킬 정보 가져오기
            //// 안에 뭐가 있을경우 추가시 제일 마지막 자식으로 들어가짐
            //GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            //ClickSkill = go.transform.GetChild(go.transform.childCount - 1).GetComponent<Skill>();
        }
        //ClickSkill = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Skill>();
        EnemySkill_Level = ClickSkill.Level;
        EnemySkill_PowerIncrease = ClickSkill.PowerIncrease;
        EnemySkill_AttackMultiplier = ClickSkill.AttackMultiplier;
        EnemySkill_AttackConstant = ClickSkill.AttackConstant;
        EnemySkill_AttackCount = ClickSkill.AttackCount;

        //EnemySkill_RequiredResourcesAmount = new float[ClickSkill.RequiredResourcesAmount.Length];
        //EnemySkillRequiredParameter = new Skill.RequiredResources[ClickSkill.RequiredResourcesAmount.Length];

        StartCoroutine(EnemySkillRun((int)EnemySkill_AttackCount));

        StartCoroutine(EnemyTurnEnd());

        yield break;

    }

    float ReduceDamageByDefense(float totalSkillDamage, float defensePower, float denfenseConstant)
    {
        float reduceDamage = 0;
        reduceDamage = totalSkillDamage - totalSkillDamage * (defensePower / (defensePower + denfenseConstant));

        reduceDamage = Mathf.Floor(reduceDamage); //소수점 제외

        return reduceDamage;
    }

    // 플레이어 공격력, 공력 레벨 적용
    float NormalSkillDamageCalculation(float playerTotalPower, float skillAttackMultiplier, int innerPowerLevel, int externalPowerLevel)
    {
        //플레이어 공격력 * 스킬 계수 ^ (외공레벨 * 0.9 + 내공레벨* 0.1)
        float exponent = externalPowerLevel * 0.9f + innerPowerLevel * 0.1f;
        float TotalDamage = playerTotalPower * Mathf.Pow(skillAttackMultiplier, exponent);

        return TotalDamage;
    }

    //스킬 관련 파라미터만 사용
    float OnlySkillDamageCalculation(float SkillAttackConstant, float SkillAttackMultiplier, float SkillLevel, float SkillGrade)
    {
        float TotalDamage;
        TotalDamage = SkillAttackConstant * Mathf.Pow(SkillAttackMultiplier, (SkillLevel + SkillGrade - 1));

        return TotalDamage;
    }

    //호출시 UI 업데이트 1회
    void UIUpdateOnce()
    {
        // Text 표기 어떻게 할까...
        //UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).text = BattleText;
        //StartCoroutine(TextUpdate());


        // Player, Enemy Image 호출

        UI_BattleScene.GetImage((int)UI_BattleScene.Images.PlayerImage).sprite = PlayerObject.Sprite;
        UI_BattleScene.GetImage((int)UI_BattleScene.Images.EnemyImage).sprite = EnemyObject.Sprite;

        // 스킬 피격이펙트 꺼두기
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillHitPanel).SetActive(false);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel).SetActive(false);

        TextScrollRect = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.BattleTextScrollView).GetComponent<ScrollRect>();


    }
    //시작시 UI에 클릭이벤트 바인드
    void UIEventBind()
    {
        //UI_BattleScene.GetObject((int)UI_BattleScene.Buttons.PlayerSkillButton1).BindEvent((evt) =>
        //{
        //    StartCoroutine(SkillClick());
        //});
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
            //UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).GetComponent<Button>().onClick.AddListener();
        });
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });

        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });

        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });

    }
    //시작시 UI에 Prefab 로드
    void UIPrefabLoad()
    {
        StartCoroutine(SkillLoad());
        //// Skill 프리팹들 모두 불러오기
        ////GameObject[] loadedSkills = Resources.LoadAll<GameObject>("Prefabs/Skill"); // 폴더 경로에 맞게 수정
        ////GameObject[] EnemyLoadedSkills = Resources.LoadAll<GameObject>("Prefabs/EnemySkill"); // 폴더 경로에 맞게 수정
        //List<Skill> skillList = new List<Skill>();
        //List<Skill> enemySkillList = new List<Skill>();
        //int skillCount = 0;
        //int enemySkillCount = 0;

        //Managers.Resource.GetAssetCountByLabel("Skill", (count) =>
        //{
        //    skillCount = count;
        //});
        //Managers.Resource.GetAssetCountByLabel("EnemySkill", (count) =>
        //{
        //    enemySkillCount = count;
        //});

        //for (int i = 0; i < skillCount; i++)
        //{
        //    skillList.Add(Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), i));
        //}
        //for (int i = 0; i < enemySkillCount; i++)
        //{
        //    enemySkillList.Add(Managers.Object.SpawnEnemySkill<Skill>(new Vector3Int(0, 0, 0), i));
        //}

        ////for (int i = 0; i < loadedSkills.Length; i++)
        ////{
        ////    skillList.Add(Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), i));
        ////}

        ////for (int i = 0; i < EnemyLoadedSkills.Length; i++)
        ////{
        ////    enemySkillList.Add(Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), i));
        ////}

        //SkillMix(skillList);
        //PlayerSkillList = skillList;
        //EnemySkillList = enemySkillList;

        //Skill_A = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[0].Skill_ID);
        //Skill_A.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).transform, false);
        //Skill_A.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_A.Name;

        //Skill_B = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[1].Skill_ID);
        //Skill_B.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).transform, false);
        //Skill_B.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_B.Name;

        //Skill_C = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[2].Skill_ID);
        //Skill_C.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).transform, false);
        //Skill_C.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_C.Name;

        //Skill_D = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[3].Skill_ID);
        //Skill_D.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).transform, false);
        //Skill_D.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_D.Name;

        //Skill_E = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[4].Skill_ID);
        //Skill_E.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).transform, false);
        //Skill_E.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_E.Name;

    }
    IEnumerator SkillLoad()
    {
        // 스킬 갯수 로드시 비동기로 로드해야되서...
        List<Skill> skillList = new List<Skill>();
        List<Skill> enemySkillList = new List<Skill>();
        List<GameObject> enemySkillObjectList = new List<GameObject>();
        int skillCount = 14;
        int enemySkillCount = 3;

        //skillCount =  Managers.Resource.AssetCountByKey.TryGetValue("Skill", out var count) ? count : 0;
        //enemySkillCount =  Managers.Resource.AssetCountByKey.TryGetValue("EnemySkill", out var enemyCount) ? enemyCount : 0;

        for (int i = 0; i < skillCount; i++)
        {
            skillList.Add(Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), i));
        }
        for (int i = 0; i < enemySkillCount; i++)
        {
            enemySkillList.Add(Managers.Object.SpawnEnemySkill<Skill>(new Vector3Int(0, 0, 0), i));
            enemySkillObjectList.Add(Managers.Object.SpawnEnemySkillObject(new Vector3Int(0, 0, 0), i));
        }


        SkillMix(skillList);
        PlayerSkillList = skillList;
        EnemySkillList = enemySkillList;
        EnemySkillObjectList = enemySkillObjectList;

        Skill_A = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[0].Skill_ID);
        Skill_A.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).transform, false);
        Skill_A.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_A.Name;

        Skill_B = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[1].Skill_ID);
        Skill_B.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).transform, false);
        Skill_B.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_B.Name;

        Skill_C = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[2].Skill_ID);
        Skill_C.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).transform, false);
        Skill_C.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_C.Name;

        Skill_D = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[3].Skill_ID);
        Skill_D.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).transform, false);
        Skill_D.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_D.Name;

        Skill_E = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), skillList[4].Skill_ID);
        Skill_E.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).transform, false);
        Skill_E.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_E.Name;
        yield break;
    }

    void SkillMix(List<Skill> skillList)
    {
        Shuffle(skillList);
    }
    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1); // UnityEngine.Random 사용
            (list[i], list[j]) = (list[j], list[i]); // Swap
        }
    }

    //스킬 사용후 해당 스킬 제외하고 믹스
    IEnumerator SkillUseMix(string clickSkillPanelName, GameObject ClickSkillObject)
    {
        //int removedIndex = PlayerSkillList.IndexOf(useSkill);
        int removedIndex = 0;
        // useSkill이 PlayerSkillList에 있는지 확인 후 제거
        List<Skill> tempSkillList = new List<Skill>(PlayerSkillList);

        switch (clickSkillPanelName)
        {
            case "PlayerSkillPanel1":
                removedIndex = 0;
                break;
            case "PlayerSkillPanel2":
                removedIndex = 1;
                break;
            case "PlayerSkillPanel3":
                removedIndex = 2;
                break;
            case "PlayerSkillPanel4":
                removedIndex = 3;
                break;
            case "PlayerSkillPanel5":
                removedIndex = 4;
                break;
        }
        tempSkillList.RemoveAt(0);
        tempSkillList.RemoveAt(0);
        tempSkillList.RemoveAt(0);
        tempSkillList.RemoveAt(0);
        tempSkillList.RemoveAt(0);

        Shuffle(tempSkillList);

        // PlayerSkillList에서 해당 스킬 제거
        PlayerSkillList.RemoveAt(removedIndex);
        // 새로운 스킬을 PlayerSkillList의 제거된 위치에 추가
        if (tempSkillList.Count > 0)
        {
            PlayerSkillList.Insert(removedIndex, tempSkillList[0]);
        }
        else
        {
            Debug.Log("SkillUseMix : tempSkillList에 교체할 스킬이 없음");
        }

        Destroy(ClickSkillObject);

        switch (clickSkillPanelName)
        {
            case "PlayerSkillPanel1":
                Skill_A = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[0].Skill_ID);
                Skill_A.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).transform, false);
                Skill_A.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_A.Name;
                break;
            case "PlayerSkillPanel2":
                Skill_B = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[1].Skill_ID);
                Skill_B.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).transform, false);
                Skill_B.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_B.Name;
                break;
            case "PlayerSkillPanel3":
                Skill_C = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[2].Skill_ID);
                Skill_C.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).transform, false);
                Skill_C.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_C.Name;
                break;
            case "PlayerSkillPanel4":
                Skill_D = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[3].Skill_ID);
                Skill_D.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).transform, false);
                Skill_D.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_D.Name;
                break;
            case "PlayerSkillPanel5":
                Skill_E = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[4].Skill_ID);
                Skill_E.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).transform, false);
                Skill_E.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_E.Name;
                break;
        }

        //Skill_A = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[0].Skill_ID);
        //Skill_A.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).transform, false);
        //Skill_A.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_A.Name;
        //yield return new WaitForSeconds(0.1f);

        //Destroy(Skill_B.gameObject);
        //Skill_B = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[1].Skill_ID);
        //Skill_B.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).transform, false);
        //Skill_B.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_B.Name;
        //yield return new WaitForSeconds(0.1f);

        //Destroy(Skill_C.gameObject);
        //Skill_C = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[2].Skill_ID);
        //Skill_C.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).transform, false);
        //Skill_C.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_C.Name;
        //yield return new WaitForSeconds(0.1f);

        //Destroy(Skill_D.gameObject);
        //Skill_D = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[3].Skill_ID);
        //Skill_D.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).transform, false);
        //Skill_D.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_D.Name;
        //yield return new WaitForSeconds(0.1f);

        //Destroy(Skill_E.gameObject);
        //Skill_E = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), PlayerSkillList[4].Skill_ID);
        //Skill_E.transform.SetParent(UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).transform, false);
        //Skill_E.transform.parent.GetChild(0).GetComponent<Text>().text = Skill_E.Name;

        yield break;
    }

    IEnumerator SKillAnimation(int skill_ID, int BattleStateMainNum)
    {
        //if (!Managers.Resource.IsDataExist("Skill" + skill_ID.ToString() + "Animation"))
        //{
        //    yield break;
        //}

        GameObject hitUI;

        if (BattleStateMainNum == (int)BattleSceneState.PlayerTurn)
        {
            hitUI = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel);

        }
        else // EnemyTurn
        {
            hitUI = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillHitPanel);
        }

        hitUI.SetActive(true);

        // Animator가 없으면 추가
        if (hitUI.GetComponent<Animator>() == null)
        {
            hitUI.AddComponent<Animator>();
        }

        // Prefab안에 들어있는 Animation 이용하는 방식

        Animator fallbackAnimator = ClickSkillObject.GetComponent<Animator>();
        if (fallbackAnimator != null)
        {
            hitUI.GetComponent<Animator>().runtimeAnimatorController = fallbackAnimator.runtimeAnimatorController;
        }
        else
        {
            hitUI.SetActive(false);
            Debug.LogWarning("ClickSkillObject에 Animator가 없음");
        }

        yield return new WaitForSeconds(0.8f);
        hitUI.SetActive(false);
        yield break;












        GameObject go = Managers.Resource.Instantiate("Skill" + skill_ID.ToString() + "Animation");
        go.name = "skillName";
        //go.transform.position = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel).transform.position;
        go.GetComponent<AudioSource>().Play();

        // Animator가 없으면 추가
        if (hitUI.GetComponent<Animator>() == null)
        {
            hitUI.AddComponent<Animator>();
        }
        hitUI.GetComponent<Animator>().runtimeAnimatorController = go.GetComponent<Animator>().runtimeAnimatorController;
        yield return new WaitForSeconds(0.8f);  // 스킬 0.5초 프레임 고려... 프레임 수도 넣을까?
        hitUI.SetActive(false);
        yield break;

        // 애니메이션 따로 Load 해서 넣는 방식

        //GameObject go = Managers.Resource.Instantiate("Skill" + skill_ID.ToString() + "Animation");
        //go.name = "skillName";
        ////go.transform.position = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel).transform.position;
        //go.GetComponent<AudioSource>().Play();

        //// Animator가 없으면 추가
        //if (hitUI.GetComponent<Animator>() == null)
        //{
        //    hitUI.AddComponent<Animator>();
        //}
        //hitUI.GetComponent<Animator>().runtimeAnimatorController = go.GetComponent<Animator>().runtimeAnimatorController;
        //yield return new WaitForSeconds(0.8f);  // 스킬 0.5초 프레임 고려... 프레임 수도 넣을까?
        //hitUI.SetActive(false);
        //yield break;
    }

    IEnumerator TextUpdate()
    {
        for (int i = 0; i <= BattleText.Length; i++)
        {
            UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).text = BattleText.Substring(0, i);
            yield return new WaitForSeconds(0.01f);
        }
        yield break;
    }

    IEnumerator BattleTextUpdate()
    {
        if (LogLines.Count <= 0)
        {
            LogLines.Add("\r\n\r\n\r\n\r\n\r\n\r\n");// 위치 offset 조정 = 5
        }

        string newText = BattleText;
        LogLines.Add(newText);


        // UI에 텍스트 적용
        Text battleTextUI = UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText);
        battleTextUI.text = string.Join("\n", LogLines);

        // TextBox 크기 강제 업데이트
        LayoutRebuilder.ForceRebuildLayoutImmediate(battleTextUI.rectTransform);

        // 캔버스 강제 갱신
        Canvas.ForceUpdateCanvases();

        // **텍스트의 실제 줄 수 계산**
        int totalLines = GetTotalLineCount(battleTextUI);

        totalLines -= 6;// 위치 offset 조정 = 5

        // 일정 줄 수 이상이면 가장 오래된 로그 삭제
        if (totalLines > 50 - 5)
        {
            LogLines.RemoveAt(0);
        }

        // **텍스트 높이 계산**
        float fontSize = 75f;          // 폰트 크기 (한 줄 높이)
        float lineHeight = fontSize;   // 한 줄 높이
        float totalTextHeight = totalLines * lineHeight; // 전체 텍스트 높이

        float textBoxHeight = 4000f;   // 텍스트박스 높이
        float scrollViewHeight = 600f; // 스크롤뷰 높이

        //float minOffset = 150f; // 최상단에서 약간 내리기 (3줄)
        //float maxOffset = 150f; // 최하단에서 약간 올리기 (3줄)

        //// **스크롤 가능한 최대 범위 (텍스트박스 - 스크롤뷰)**
        //float maxScroll = Mathf.Max(0, textBoxHeight - scrollViewHeight);

        //// **현재 텍스트 높이가 스크롤뷰보다 작은 경우 (스크롤할 필요 없음)**
        //if (totalTextHeight <= scrollViewHeight)
        //{
        //    TextScrollRect.verticalNormalizedPosition = 1f; // 최상단 유지
        //}
        //else
        //{
        //    // **스크롤 위치 조정 (자연스럽게)**
        //    float targetScroll = Mathf.Clamp(maxScroll - maxOffset, 0, maxScroll); // 최하단에서 3줄 위로
        //    float scrollPosition = Mathf.Clamp01(1f - (targetScroll / maxScroll));

        //    TextScrollRect.verticalNormalizedPosition = scrollPosition;
        //} 

        TextScrollRect.verticalNormalizedPosition = Mathf.Clamp01(1 - totalTextHeight / textBoxHeight);

        //if (TextScrollRect.verticalNormalizedPosition > 0.95f)
        //{
        //    TextScrollRect.verticalNormalizedPosition = 0.95f;
        //}
        //if (TextScrollRect.verticalNormalizedPosition < 0.05f)
        //{
        //    TextScrollRect.verticalNormalizedPosition = 0.05f;
        //}
        yield break;


        //string newText;
        //newText = BattleText;
        //LogLines.Add(newText);

        ////일정 줄수 이상이면 삭제?
        //if (LogLines.Count > 30)
        //{
        //    LogLines.RemoveAt(0);
        //}
        ////int start = Mathf.Max(0, LogLines.Count - 6);   // 6줄까지만 보이게?
        ////UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).text = string.Join("\n", LogLines.GetRange(start, LogLines.Count - start));
        //UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).text = string.Join("\n", LogLines.GetRange(0, LogLines.Count));

        //// TextBox 크기 강제 업데이트
        ////LayoutRebuilder.ForceRebuildLayoutImmediate(UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).rectTransform);

        ////yield return null; // 한 프레임 대기 후 실행 (UI 업데이트 반영)

        ////Canvas.ForceUpdateCanvases(); // UI 강제 갱신

        //// **TextBox의 preferredHeight를 기반으로 스크롤 이동**
        ////float textHeight = UI_BattleScene.GetText((int)UI_BattleScene.Texts.BattleText).preferredHeight;
        ////TextBoxRect.sizeDelta = new Vector2(TextBoxRect.sizeDelta.x, textHeight); // Content 크기 변경
        ////TextBoxRect.anchoredPosition = new Vector2(TextBoxRect.anchoredPosition.x, 0); // 맨 아래로 이동

        ////yield return new WaitForSeconds(0.05f);
        ////LayoutRebuilder.ForceRebuildLayoutImmediate(TextBoxRect);
        ////TextBoxRect.anchoredPosition = new Vector2(TextBoxRect.anchoredPosition.x, 0); // Content를 최상단으로 정렬

        ////Canvas.ForceUpdateCanvases();
        ////TextScrollRect.verticalNormalizedPosition = 0f; //맨아래로 스크롤


        yield break;
    }
    int GetTotalLineCount(Text textComponent)
    {
        TextGenerator textGen = new TextGenerator();
        TextGenerationSettings settings = textComponent.GetGenerationSettings(textComponent.rectTransform.rect.size);

        textGen.Populate(textComponent.text, settings);

        return textGen.lineCount;
    }
    IEnumerator EndBattleScene()
    {
        yield return new WaitForSeconds(1f);

        if (g.Simulation_Battle)
        {
            g.Simulation_Battle = false;
            Managers.Scene.LoadScene(EScene.TitleScene);
            yield break;
        }

        if (Managers.Game.BattleComplete)
        {
            //승리
            Managers.Game.BattleComplete = true;
            Managers.Scene.LoadScene(EScene.MainScene);
        }
        else
        {
            //패배
            Managers.Scene.LoadScene(EScene.TitleScene);
        }
        yield break;
    }

    public override void Clear()
    {

    }
}
