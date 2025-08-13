using Data;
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
    private bool isEnemyTurnStateRunning;                    // 적행동중, 반복실행방지용
    private int BattleStateMainNum;                          // Battle 상태 MainNum -> BattleState 대응
    private int BattleSelectNum;                             // Battle TurnNum : Player =1 , Enemy =2 
    private int PlayerAttackTimes;                           // 플레이어 턴소모 횟수
    private int EnemyAttackTimes;                            // 적 턴소모 횟수
    private string BattleText;                               // Battle 중 표시되는 text 내용
    private bool PlayerSkillRunning;                         // 플레이어 스킬 시전중
    private bool EnemySkillRunning;                          // 적 스킬 시전중
    private bool PlayerTurnSkillUse;                         // 플레이어 턴소모 스킬 사용
    private bool EnemyTurnSkillUse;                          // 적 턴소모 스킬 사용
    private bool PlayerTurnEnd;                              // 플레이어 턴종료
    private bool EnemyTurnEnd;                               // 적 턴종료
    private bool NeedSkillMix;                               // 스킬 Mix 필요한지
    private int BattleStateMainNum_Temp;                     // 저장용 BattleStateMainNum
    private bool BattleStateMainNum_Once;                    // BattleStateMainNum 당 1회 진입 Seq



    Player PlayerObject;                                            // 배틀중 사용될 player 객채
    Enemy EnemyObject;                                              // 배틀중 사용될 Enemy 객채
    Skill PlayerClickSkill;                                         // 현재 클릭한 스킬
    Skill EnemyClickSkill;                                          // 현재 클릭한 스킬
    Skill PlayerClickSkill_Temp;                                    // 현재 클릭한 스킬저장용
    Skill EnemyClickSkill_Temp;                                     // 현재 클릭한 스킬저장용
    string PlayerClickSkillName;                                    // 현재 클릭한 스킬번호(순서)
    string EnemyClickSkillName;                                     // 현재 클릭한 스킬번호(순서)
    GameObject PlayerClickSkillObject;                              // 현재 클릭한 스킬번호(순서)
    GameObject EnemyClickSkillObject;                               // 현재 클릭한 스킬번호(순서)
    GameObject PlayerClickSkillObject_Temp;                         // 현재 클릭한 스킬번호(순서)
    GameObject EnemyClickSkillObject_Temp;                          // 현재 클릭한 스킬번호(순서)
    List<SkillHitEffectLinkData> PlayerClickHitSkillEffectList;         // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음
    List<SkillHitEffectLinkData> EnemyClickHitSkillEffectList;          // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음
    List<SkillNormalEffectLinkData> PlayerClickNormalSkillEffectList;   // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음
    List<SkillNormalEffectLinkData> EnemyClickNormalSkillEffectList;    // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음



    GameObject Skill_GameObject1;                            // Skill 실제 클릭할 UI 스킬 1~7 1:공격 2:방어 3~7 덱에서 가져옴
    GameObject Skill_GameObject2;                            // Skill 
    GameObject Skill_GameObject3;                            // Skill 
    GameObject Skill_GameObject4;                            // Skill 
    GameObject Skill_GameObject5;                            // Skill 
    GameObject Skill_GameObject6;                            // Skill 
    GameObject Skill_GameObject7;                            // Skill 

    Skill Skill_1;                                           // Skill 실제 클릭할 UI 스킬 1~7 1:공격 2:방어 3~7 덱에서 가져옴
    Skill Skill_2;                                           // Skill 
    Skill Skill_3;                                           // Skill 
    Skill Skill_4;                                           // Skill 
    Skill Skill_5;                                           // Skill 
    Skill Skill_6;                                           // Skill 
    Skill Skill_7;                                           // Skill 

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
    private float TotalPlayer_AntiCritical;                 //피치명타율-적이 나를 치명타로 맞출확률 감소, -20일경우 20%증가
    private float TotalPlayer_AntiCriticalDamageRate;       //피치명피해율-적의 치명타 피해 감소, -20일경우 20%증가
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
    private float CurrentPlayer_AntiCritical;               //피치명타율-적이 나를 치명타로 맞출확률 감소, -20일경우 20%증가
    private float CurrentPlayer_AntiCriticalDamageRate;     //피치명피해율-적의 치명타 피해 감소, -20일경우 20%증가
    private float CurrentPlayer_HitRate;                    //명중률
    private float CurrentPlayer_Speed;                      //속도
    private float CurrentPlayer_Strength;                   //힘
    private float CurrentPlayer_StaminaRecoveryCount;       //기력회복횟수
    private float CurrentPlayer_SkillRerollCount;           //스킬리롤횟수
    private float CurrentPlayer_DefenseRate;                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
    private float CurrentPlayer_SkillDefenseMultiplier;     //방어 스킬 사용시 방어 스킬 방어력 배율 

    //Total은 최대 체력 개념
    private float TotalEnemy_Hp;                           //체력=체력기본값*(체력성장값)^(공력-2)
    private float TotalEnemy_Stamina;                      //기력=에너지기본값+에너지성장값*(외공레벨-1)
    private float TotalEnemy_AttackPower;                  //공격력=공격력기본값+공격력성장값*(공력-2)
    private float TotalEnemy_DefensePower;                 //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    private float TotalEnemy_DefenseConstant;              //방어상수
    private float TotalEnemy_Critical;                     //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    private float TotalEnemy_CriticalDamageRate;           //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    private float TotalEnemy_AntiCritical;                 //피치명타율-적이 나를 치명타로 맞출확률 감소, -20일경우 20%증가
    private float TotalEnemy_AntiCriticalDamageRate;       //피치명피해율-적의 치명타 피해 감소, -20일경우 20%증가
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
    private float CurrentEnemy_AntiCritical;               //피치명타율-적이 나를 치명타로 맞출확률 감소, -20일경우 20%증가
    private float CurrentEnemy_AntiCriticalDamageRate;     //피치명피해율-적의 치명타 피해 감소, -20일경우 20%증가
    private float CurrentEnemy_HitRate;                    //명중률
    private float CurrentEnemy_Speed;                      //속도
    private float CurrentEnemy_Strength;                   //힘
    private float CurrentEnemy_StaminaRecoveryCount;       //기력회복횟수
    private float CurrentEnemy_SkillRerollCount;           //스킬리롤횟수
    private float CurrentEnemy_DefenseRate;                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수)
    private float CurrentEnemy_SkillDefenseMultiplier;     //방어 스킬 사용시 방어 스킬 방어력 배율 


    // Skill 관련 Param
    private float PlayerSkill_Level;                          // 스킬레벨
    private float PlayerSkill_PowerIncrease;                  // 공격력 증가량
    private float PlayerSkill_AttackMultiplier;               // 공격력 계수
    private float PlayerSkill_AttackConstant;                 // 공격상수
    private float PlayerSkill_Grade;                          // 공격상수
    private float[] PlayerSkill_RequiredResourcesAmount;      // 필요재화량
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

    List<GameObject> PlayerSkillObjectList = new List<GameObject>();
    List<GameObject> EnemySkillObjectList = new List<GameObject>();
    List<Skill> PlayerSkillList = new List<Skill>();        // BattleScene에서 사용할 Skill List, 실제 사용되는 덱
    List<Skill> EnemySkillList = new List<Skill>();         // BattleScene에서 사용할 Skill List, 실제 사용되는 덱

    private Queue<SkillEffectQueue> PlayerSkillHitEffectQueue = new Queue<SkillEffectQueue>();  // 스킬 효과 저장할 Queue, 플레이어에게 적용
    private Queue<SkillEffectQueue> EnemySkillHitEffectQueue = new Queue<SkillEffectQueue>();
    private Queue<SkillEffectQueue> PlayerSkillNormalEffectQueue = new Queue<SkillEffectQueue>();
    private Queue<SkillEffectQueue> EnemySkillNormalEffectQueue = new Queue<SkillEffectQueue>();

    enum BattleState // BattleScene 현재 진행 상태
    {
        Idle = 0,                               // 초기 상태
        BattleStartState = 1,                   // 초기화 다 되면 시작
        TurnStartState = 10,                    // 턴 시작, 초기화 단계
        SkillSelectState = 20,                  // 스킬 대기 단계 (비소모 스킬 사용)
        AttackSpeedCompareTurnState = 30,       // 스킬 사용단계 (소모 스킬 사용후 진입)
        PlayerAttackTurnState = 40,             // 플레이어 행동단계
        EnemyAttackTurnState = 50,              // 적 행동 단계
        TurnEndState = 60,                      // 턴 종료 단계
        BattleEndState = 100,                   // 종료 이후 스토리씬 돌아가게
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
                if (BattleStateMainNum_Temp != BattleStateMainNum)
                {
                    BattleStateMainNum_Temp = BattleStateMainNum;
                    BattleStateMainNum_Once = true;
                }
                else
                {
                    BattleStateMainNum_Once = false;
                }
                StartCoroutine(BattleStartState());
            }
            UIUpdate();
        }
        if (CurrentPlayer_Hp <= 0 || CurrentEnemy_Hp <= 0)
        {
            BattleStateMainNum = (int)BattleState.BattleEndState;
        }

        if (CurrentEnemy_Hp <= 0)
        {
            //승리
            Managers.Game.BattleComplete = true;
            StartCoroutine(EndBattleScene());
        }
        if (CurrentPlayer_Hp <= 0)
        {
            //패배
            StartCoroutine(EndBattleScene());
        }
    }

    void UIUpdate()
    {
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerHpText).text = CurrentPlayer_Hp.ToString("F0") + " / " + TotalPlayer_Hp.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerStaminaText).text = CurrentPlayer_Stamina.ToString("F0") + " / " + TotalPlayer_Stamina.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.EnemyHpText).text = CurrentEnemy_Hp.ToString("F0") + " / " + TotalEnemy_Hp.ToString("F0");
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.EnemyStaminaText).text = CurrentEnemy_Stamina.ToString("F0") + " / " + TotalEnemy_Stamina.ToString("F0");
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerHpSlider).GetComponent<Slider>().value = CurrentPlayer_Hp / TotalPlayer_Hp;
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerStaminaSlider).GetComponent<Slider>().value = CurrentPlayer_Stamina / TotalPlayer_Stamina;
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemyHpSlider).GetComponent<Slider>().value = CurrentEnemy_Hp / TotalEnemy_Hp;
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemyStaminaSlider).GetComponent<Slider>().value = CurrentEnemy_Stamina / TotalEnemy_Stamina;
    }
    void BattleStateInit()  //Battle 상태 초기 Init
    {
        if (UI_BattleScene == null)
        {
            UI_BattleScene = GameObject.Find("@UI_BattleScene").GetComponent<UI_BattleScene>();
        }
        BattleStateMainNum = (int)BattleState.BattleStartState;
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
        PlayerObject.SetRealmByTotalPower();   // 경지 보너스 값 Set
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
        CurrentPlayer_SkillDefenseMultiplier = 0;

        PlayerClickHitSkillEffectList = new List<SkillHitEffectLinkData>();         // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음
        PlayerClickNormalSkillEffectList = new List<SkillNormalEffectLinkData>();   // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음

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


        // Simulation일땐 선택된 적 따라서... 변경필요, 임시로 5고정
        if (g.Simulation_Battle)
        {
            EnemyObject.ExternalPower_Level = 5;
            EnemyObject.InnerPower_Level = 5;
            EnemyObject.GetTotalPower();
        }

        // ===== 총합 스탯 (Realm 보너스 포함된 계산 함수 사용) =====
        EnemyObject.SetRealmBonus();   // 경지 보너스 값 Set
        EnemyObject.SetRealmByTotalPower();   // 경지 보너스 값 Set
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
        CurrentEnemy_SkillDefenseMultiplier = 0;

        EnemyClickHitSkillEffectList = new List<SkillHitEffectLinkData>();          // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음
        EnemyClickNormalSkillEffectList = new List<SkillNormalEffectLinkData>();    // 현재 클릭한 스킬 효과 List, 실제효과는 안에 멤버로 있음

        enemyInitOK = true;
    }

    // turn 계속 반복
    IEnumerator BattleStartState()
    {
        switch (BattleStateMainNum)
        {
            case (int)BattleState.BattleStartState:
                {
                    BattleStateMainNum = (int)BattleState.TurnStartState;
                }
                break;
            case (int)BattleState.TurnStartState:
                {
                    if (BattleStateMainNum_Once)
                    {
                        //종료된 효과 복원
                        RestorePlayerEffect();
                        RestoreEnemyEffect();

                        //초기화 단계
                        PlayerTurnSkillUse = false;
                        EnemyTurnSkillUse = false;
                        PlayerTurnEnd = false;
                        EnemyTurnEnd = false;
                        PlayerAttackTimes = 1;
                        EnemyAttackTimes = 1;
                        CurrentPlayer_SkillDefenseMultiplier = 0;
                        CurrentEnemy_SkillDefenseMultiplier = 0;
                        // 턴시작시 Skill Mix
                        StartCoroutine(PlayerSkillUseMix());
                    }

                    // 적 미리 행동예약
                    if (!EnemySkillRunning)
                    {
                        StartCoroutine(EnemySkillClick());  // -> 플레이어 스킬쓰기전에 이미 적행동 입력되어지게끔
                    }
                    if (EnemyTurnSkillUse) // 적 스킬 예약 완료 되면
                    {
                        // 적 공격준비 Text Update
                        BattleText = ColorDefine.FireBrick + $"\r\n{EnemyClickSkill_Temp.Script}" + ColorDefine.Reset;
                        if (EnemyClickSkill_Temp.Script == "0")
                        {
                            BattleText = "";
                        }
                        StartCoroutine(BattleTextUpdate());
                        BattleStateMainNum = (int)BattleState.SkillSelectState;
                    }
                }
                break;
            case (int)BattleState.SkillSelectState:
                {
                    // 플레이어 스킬 사용 단계

                    // 턴소모 스킬 입력 대기
                    if (PlayerTurnSkillUse && EnemyTurnSkillUse)
                    {
                        BattleStateMainNum = (int)BattleState.AttackSpeedCompareTurnState;
                    }
                }
                break;
            case (int)BattleState.AttackSpeedCompareTurnState:  //경합단계
                {
                    ApplyPlayerNormalEffect();
                    ApplyEnemyNormalEffect();

                    // 속도 or 상태 비교후 Player Turn or EnemyTurn
                    if (PlayerClickSkill_Temp.Speed >= EnemyClickSkill_Temp.Speed)
                    {
                        BattleStateMainNum = (int)BattleState.PlayerAttackTurnState;
                    }
                    else
                    {
                        BattleStateMainNum = (int)BattleState.EnemyAttackTurnState;
                    }
                }
                break;
            // 턴소모 스킬이후 단계 넘어옴
            case (int)BattleState.PlayerAttackTurnState:
                {
                    //Player 공격 단계

                    // Player 행동
                    if (PlayerAttackTimes >= 1)
                    {
                        if (!PlayerSkillRunning)
                        {
                            StartCoroutine(PlayerSkillRun());
                            PlayerAttackTimes--;
                        }
                    }
                    else
                    {
                        if (PlayerTurnEnd)
                        {
                            if (EnemyAttackTimes >= 1)
                            {
                                BattleStateMainNum = (int)BattleState.EnemyAttackTurnState;
                            }
                            else
                            {
                                BattleStateMainNum = (int)BattleState.TurnEndState;
                            }
                        }
                    }
                }
                break;
            case (int)BattleState.EnemyAttackTurnState:
                {
                    //Enemy 공격 단계

                    // Enemy 행동
                    if (EnemyAttackTimes >= 1)
                    {
                        if (!EnemySkillRunning)
                        {
                            StartCoroutine(EnemySkillRun());
                            EnemyAttackTimes--;
                        }
                    }
                    else
                    {
                        if (EnemyTurnEnd)
                        {
                            if (PlayerAttackTimes >= 1)
                            {
                                BattleStateMainNum = (int)BattleState.PlayerAttackTurnState;
                            }
                            else
                            {
                                BattleStateMainNum = (int)BattleState.TurnEndState;
                            }
                        }
                    }
                }
                break;
            case (int)BattleState.TurnEndState:
                {
                    ApplyPlayerHitEffect();
                    ApplyEnemyHitEffect();

                    BattleStateMainNum = (int)BattleState.TurnStartState;
                }
                break;
            case (int)BattleState.BattleEndState:
                break;

            default:
                break;
        }

        isBattleCoroutineRunning = false;
        yield return null;
    }


    //Skill 클릭시
    IEnumerator PlayerSkillClick()
    {
        // 턴아니면 종료
        if (PlayerSkillRunning)     //중복 실행 방지
        {
            yield break;
        }
        PlayerSkillRunning = true;

        // 클릭한 스킬 정보 가져오기 - Panel 안에 Skill Component로 들어가있음
        GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        PlayerClickSkill = go.GetComponent<Skill>();
        PlayerClickSkillName = go.GetComponent<Skill>().SkillName;
        PlayerClickSkillObject = go.transform.GetChild(go.transform.childCount - 1).gameObject;
        PlayerSkill_Level = PlayerClickSkill.Level;

        // 사용 재화량 확인후 스킬 사용 가능 한지, 소모 타이밍은 이후에 소모
        int clickSkillRequiredStamina = PlayerClickSkill.EnergyCost;

        if (CurrentPlayer_Stamina < clickSkillRequiredStamina)
        {
            PlayerSkillRunning = false;
            yield break;
        }

        // 스킬사용후 UI 변경 방식: Panel 반투명 처리, 상호작용 안되게 처리
        go.GetComponent<Image>().SetImageAlpha(0.3f);
        go.SetInteractable(false);

        // 턴 소모 스킬일경우, 경합단계에서 사용 위해 임시저장, 별도 메소드 태울듯
        if (PlayerClickSkill.TurnCostType == ETurnCostType.Turn)
        {
            PlayerTurnSkillUse = true;
            PlayerClickSkill_Temp = PlayerClickSkill;
            PlayerClickSkillObject_Temp = PlayerClickSkillObject;
            PlayerSkillRunning = false;

            // 클릭한 스킬의 효과 불러오기 - name으로 매칭
            if (!Managers.Data.SkillHitEffectBySkillName.TryGetValue(PlayerClickSkillName, out PlayerClickHitSkillEffectList))
            {
                PlayerClickHitSkillEffectList = new List<SkillHitEffectLinkData>();
            }
            // 에너지 소모
            CurrentPlayer_Stamina -= clickSkillRequiredStamina;
            yield return new WaitForSeconds(0.5f);
            yield break;
        }

        // 클릭한 스킬의 효과 불러오기 - name으로 매칭, 
        if (!Managers.Data.SkillNormalEffectBySkillName.TryGetValue(PlayerClickSkillName, out PlayerClickNormalSkillEffectList))
        {
            PlayerClickNormalSkillEffectList = new List<SkillNormalEffectLinkData>();
        }

        // 에너지 소모
        CurrentPlayer_Stamina -= clickSkillRequiredStamina;

        // 스킬 횟수 보고 연속 사용 
        StartCoroutine(PlayerSkillRun());

        //// 스킬 사용후 덱 Mix
        //StartCoroutine(PlayerSkillUseMix());

        yield break;

    }

    IEnumerator EnemySkillClick()
    {
        // 턴아니면 종료
        if (EnemySkillRunning)     //중복 실행 방지
        {
            yield break;
        }
        EnemySkillRunning = true;

        // Enemy는 스킬 랜덤으로, 클릭한 스킬 정보 가져오기 - Panel 안에 Skill Component로 들어가있음
        //GameObject go = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        //EnemyClickSkill = go.GetComponent<Skill>();
        //EnemyClickSkillName = go.GetComponent<Skill>().SkillName;
        EnemyClickSkill = EnemySkillList[Random.Range(0, EnemySkillList.Count)];
        EnemyClickSkillName = EnemyClickSkill.SkillName;
        EnemySkill_Level = EnemyClickSkill.Level;

        // 사용 재화량 확인후 스킬 사용 가능 한지, 소모 타이밍은 이후에 소모
        int clickSkillRequiredStamina = EnemyClickSkill.EnergyCost;

        if (CurrentEnemy_Stamina < clickSkillRequiredStamina)
        {
            EnemySkillRunning = false;
            yield break;
        }

        // 턴 소모 스킬일경우, 경합단계에서 사용 위해 임시저장, 별도 메소드 태울듯
        if (EnemyClickSkill.TurnCostType == ETurnCostType.Turn)
        {
            EnemyTurnSkillUse = true;
            EnemyClickSkill_Temp = EnemyClickSkill;
            EnemyClickSkillObject_Temp = EnemyClickSkillObject;
            EnemySkillRunning = false;

            // 클릭한 스킬의 효과 불러오기 - name으로 매칭
            if (!Managers.Data.SkillHitEffectBySkillName.TryGetValue(EnemyClickSkillName, out EnemyClickHitSkillEffectList))
            {
                EnemyClickHitSkillEffectList = new List<SkillHitEffectLinkData>();
            }

            // 에너지 소모
            CurrentEnemy_Stamina -= clickSkillRequiredStamina;
            yield return new WaitForSeconds(0.5f);
            yield break;
        }

        // 에너지 소모
        CurrentEnemy_Stamina -= clickSkillRequiredStamina;

        StartCoroutine(EnemySkillRun());

        yield break;

    }

    // 스킬 효과 발동
    IEnumerator PlayerSkillRun()
    {
        ESkillType skillType = PlayerClickSkill.ESkillType;
        switch (skillType)
        {
            case ESkillType.None:
                break;
            case ESkillType.Attack:

                int hitCount = 0;

                List<float> attackConstants = new List<float>();
                List<float> damageMultipliers = new List<float>();

                attackConstants.Add(PlayerClickSkill.AttackConstant1);
                attackConstants.Add(PlayerClickSkill.AttackConstant2);
                attackConstants.Add(PlayerClickSkill.AttackConstant3);
                attackConstants.Add(PlayerClickSkill.AttackConstant4);
                attackConstants.Add(PlayerClickSkill.AttackConstant5);
                damageMultipliers.Add(PlayerClickSkill.DamageMultiplier1);
                damageMultipliers.Add(PlayerClickSkill.DamageMultiplier2);
                damageMultipliers.Add(PlayerClickSkill.DamageMultiplier3);
                damageMultipliers.Add(PlayerClickSkill.DamageMultiplier4);
                damageMultipliers.Add(PlayerClickSkill.DamageMultiplier5);

                while (hitCount < PlayerClickSkill.HitCount)  //공격 횟수
                {
                    hitCount++;

                    // 상대 방어율 = 타격 대상 방어력 / (타격 대상 방어력 + 방어상수)
                    float defRate = CalculateDefenseRate(CurrentEnemy_DefensePower, CurrentEnemy_DefenseConstant);
                    // 상대 방어량 = 상대 방어 스킬 사용시 방어 스킬 방어력 배율(방어스킬 안쓰면 0) *캐릭터 방어력 
                    float defValue = CurrentEnemy_SkillDefenseMultiplier * CurrentEnemy_DefensePower;
                    // 스킬공격상수
                    float attackConstant = attackConstants[hitCount - 1];
                    // 스킬공격배율
                    float damageMultiplier = damageMultipliers[hitCount - 1];
                    // 이번공격 크리티컬인지
                    bool isCritical = Random.value < ((CurrentPlayer_Critical - CurrentEnemy_AntiCritical) / 100);

                    // 1. 기본 피해 (타격 당 기본 피해량)
                    float baseDamage = CalculateBaseDamage(CurrentPlayer_AttackPower, attackConstant, defValue, PlayerClickSkill.HitCount, damageMultiplier,
                        PlayerClickSkill.ExternalPowerWeight, PlayerObject.ExternalPower_Level, PlayerClickSkill.InnerPowerWeight, PlayerObject.InnerPower_Level, PlayerClickSkill.Level);

                    // 2. 유효 피해 (타격 당 유효 피해량)
                    float effectiveDamage = CalculateEffectiveDamage(baseDamage, defValue, (CurrentPlayer_CriticalDamageRate - CurrentEnemy_AntiCriticalDamageRate), isCritical);

                    // 3. 최종 피해 (타격 당 최종 피해량)
                    float finalDamage = CalculateFinalDamage(effectiveDamage, defRate);
                    finalDamage = Mathf.FloorToInt(finalDamage);

                    // Damage 적용
                    CurrentEnemy_Hp = CurrentEnemy_Hp - finalDamage;

                    //// 스킬 애니메이션
                    StartCoroutine(SKillAnimation((int)BattleState.PlayerAttackTurnState));

                    // Damage 텍스트 PoP
                    bool showHitIndex = PlayerClickSkill.HitCount > 1;
                    string hitText = showHitIndex
                        ? $"{PlayerClickSkill.SkillName} {hitCount}타"
                        : $"{PlayerClickSkill.SkillName}";

                    if (!isCritical)
                    {
                        BattleText = ColorDefine.Purple + hitText + "\r\n" + ColorDefine.Reset +
                                     "플레이어가 적에게" +
                                     ColorDefine.Red + $"{finalDamage:F1}" + ColorDefine.Reset + "만큼의 피해를 입혔습니다.";
                    }
                    else
                    {
                        BattleText = ColorDefine.Yellow + hitText + "\r\n" + ColorDefine.Reset +
                                     "플레이어가 적에게" +
                                     ColorDefine.Orange + $"{finalDamage:F1}" + ColorDefine.Reset + "만큼의 피해를 입혔습니다.";
                    }
                    AddPlayerHitEffect(PlayerClickHitSkillEffectList, hitCount - 1, isCritical);
                    StartCoroutine(BattleTextUpdate());


                    yield return new WaitForSeconds(0.5f);      // 0.5초까지 스킬 프레임
                }
                break;
            case ESkillType.Defense:
                CurrentPlayer_SkillDefenseMultiplier = PlayerClickSkill.DefenseValue;
                break;
            case ESkillType.Buff:
                AddPlayerNormalEffect(PlayerClickNormalSkillEffectList);
                break;
            case ESkillType.Debuff:
                AddPlayerNormalEffect(PlayerClickNormalSkillEffectList);
                break;
            case ESkillType.Heal:
                break;
            case ESkillType.Cleanse:
                break;

        }
        if (PlayerTurnSkillUse)
        {
            PlayerTurnEnd = true;
        }
        PlayerSkillRunning = false;
        yield break;
    }

    IEnumerator EnemySkillRun()
    {
        ESkillType skillType = EnemyClickSkill.ESkillType;
        switch (skillType)
        {
            case ESkillType.None:
                break;
            case ESkillType.Attack:

                int hitCount = 0;

                List<float> attackConstants = new List<float>();
                List<float> damageMultipliers = new List<float>();

                attackConstants.Add(EnemyClickSkill.AttackConstant1);
                attackConstants.Add(EnemyClickSkill.AttackConstant2);
                attackConstants.Add(EnemyClickSkill.AttackConstant3);
                attackConstants.Add(EnemyClickSkill.AttackConstant4);
                attackConstants.Add(EnemyClickSkill.AttackConstant5);
                damageMultipliers.Add(EnemyClickSkill.DamageMultiplier1);
                damageMultipliers.Add(EnemyClickSkill.DamageMultiplier2);
                damageMultipliers.Add(EnemyClickSkill.DamageMultiplier3);
                damageMultipliers.Add(EnemyClickSkill.DamageMultiplier4);
                damageMultipliers.Add(EnemyClickSkill.DamageMultiplier5);

                while (hitCount < EnemyClickSkill.HitCount)  //공격 횟수
                {
                    hitCount++;

                    // 상대 방어율 = 타격 대상 방어력 / (타격 대상 방어력 + 방어상수)
                    float defRate = CalculateDefenseRate(CurrentPlayer_DefensePower, CurrentPlayer_DefenseConstant);
                    // 상대 방어량 = 상대 방어 스킬 사용시 방어 스킬 방어력 배율(방어스킬 안쓰면 0) *캐릭터 방어력
                    float defValue = CurrentPlayer_SkillDefenseMultiplier * CurrentPlayer_DefensePower;
                    // 스킬공격상수
                    float attackConstant = attackConstants[hitCount - 1];
                    // 스킬공격배율
                    float damageMultiplier = damageMultipliers[hitCount - 1];
                    // 이번공격 크리티컬인지
                    bool isCritical = Random.value < ((CurrentEnemy_Critical - CurrentPlayer_AntiCritical) / 100);

                    // 1. 기본 피해 (타격 당 기본 피해량)
                    float baseDamage = CalculateBaseDamage(CurrentEnemy_AttackPower, attackConstant, defValue, EnemyClickSkill.HitCount, damageMultiplier,
                        EnemyClickSkill.ExternalPowerWeight, EnemyObject.ExternalPower_Level, EnemyClickSkill.InnerPowerWeight, EnemyObject.InnerPower_Level, EnemyClickSkill.Level);

                    // 2. 유효 피해 (타격 당 유효 피해량)
                    float effectiveDamage = CalculateEffectiveDamage(baseDamage, defValue, (CurrentEnemy_CriticalDamageRate - CurrentPlayer_AntiCriticalDamageRate), isCritical);

                    // 3. 최종 피해 (타격 당 최종 피해량)
                    float finalDamage = CalculateFinalDamage(effectiveDamage, defRate);
                    finalDamage = Mathf.FloorToInt(finalDamage);

                    // Damage 적용
                    CurrentPlayer_Hp = CurrentPlayer_Hp - finalDamage;

                    //// 스킬 애니메이션
                    StartCoroutine(SKillAnimation((int)BattleState.EnemyAttackTurnState));

                    // Damage 텍스트 PoP
                    bool showHitIndex = EnemyClickSkill.HitCount > 1;
                    string hitText = showHitIndex
                        ? $"{EnemyClickSkill.SkillName} {hitCount}타"
                        : $"{EnemyClickSkill.SkillName}";

                    if (!isCritical)
                    {
                        BattleText = ColorDefine.Purple + hitText + "\r\n" + ColorDefine.Reset +
                                     "적이 플레이어에게" +
                                     ColorDefine.Red + $"{finalDamage:F1}" + ColorDefine.Reset + "만큼의 피해를 입혔습니다.";
                    }
                    else
                    {
                        BattleText = ColorDefine.Yellow + hitText + "\r\n" + ColorDefine.Reset +
                                     "적이 플레이어에게" +
                                     ColorDefine.Orange + $"{finalDamage:F1}" + ColorDefine.Reset + "만큼의 피해를 입혔습니다.";
                    }
                    AddEnemyHitEffect(EnemyClickHitSkillEffectList, hitCount - 1, isCritical);
                    StartCoroutine(BattleTextUpdate());

                    yield return new WaitForSeconds(0.5f);      // 0.5초까지 스킬 프레임
                }
                break;
            case ESkillType.Defense:
                CurrentEnemy_SkillDefenseMultiplier = EnemyClickSkill.DefenseValue;
                break;
            case ESkillType.Buff:
                AddEnemyNormalEffect(EnemyClickNormalSkillEffectList);
                break;
            case ESkillType.Debuff:
                AddEnemyNormalEffect(EnemyClickNormalSkillEffectList);
                break;
            case ESkillType.Heal:
                break;
            case ESkillType.Cleanse:
                break;

        }
        if (EnemyTurnSkillUse)
        {
            EnemyTurnEnd = true;
        }
        EnemySkillRunning = false;
        yield break;
    }

    //방어율 = 타격 대상 방어력 / (타격 대상 방어력 + 방어상수)
    float CalculateDefenseRate(float targetDefense, float defenseConstant)
    {
        return targetDefense / (targetDefense + defenseConstant);
    }

    //타격 당 기본 피해량 = ((캐릭터 공격력 + 공격 상수 - 방어량) / 타격 횟수)* 타격 당 스킬 계수 ^ ((외공 가중치 * 외공 레벨 + 내공 가중치 * 내공 레벨 + 스킬레벨)/2)
    float CalculateBaseDamage(float atk, float skillConst, float targetDefValue, int hitCount, float skillCoeff, float physicalWeight, int physicalLevel, float internalWeight, int internalLevel, int skillLevel)
    {
        float perHitDamage = (atk + skillConst - targetDefValue) / hitCount;
        float power = (physicalWeight * physicalLevel + internalWeight * internalLevel + skillLevel) / 2f;
        float baseDamage = perHitDamage * Mathf.Pow(skillCoeff, power);
        return baseDamage;
    }
    //타격 당 유효 피해량 = (타격 당 기본 피해량 - 방어량) * 치명피해율
    float CalculateEffectiveDamage(float baseDamage, float defValue, float critRate, bool isCrit)
    {
        float damageAfterDefense = baseDamage - defValue;
        float critMultiplier = isCrit ? (critRate / 100) : 1f;
        return damageAfterDefense * critMultiplier;
    }
    //타격 당 최종 피해량 = 타격 당 유효 피해량 * (1 - 방어율)
    float CalculateFinalDamage(float effectiveDamage, float defenseRate)
    {
        return effectiveDamage * (1f - defenseRate);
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
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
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
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel6).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel7).BindEvent((evt) =>
        {
            StartCoroutine(PlayerSkillClick());
        });

    }
    //시작시 UI에 Prefab 로드
    void UIPrefabLoad()
    {
        StartCoroutine(SkillLoad());
    }
    IEnumerator SkillLoad()
    {
        // 스킬 리스트로 바꿔서 BattleScene 에서 쓰기 쉽게... 안해도 되긴할텐데
        Managers.SkillDeck.PlayerSkillDeck.SetIMaxSlotNum(15);
        Managers.SkillDeck.EnemySkillDeck.SetIMaxSlotNum(15);

        int maxPlayerDeckCount = Managers.SkillDeck.PlayerSkillDeck.GetIMaxSlotNum();
        int maxEnemyDeckCount = Managers.SkillDeck.EnemySkillDeck.GetIMaxSlotNum();

        // 전체 스킬 덱에서 무작위 셔플
        List<GameObject> allSkillList = Managers.SkillDeck.AllSkillDeck.skillObjectList;
        List<GameObject> shuffledAllSkillListPlayer = ShuffleSkillList(allSkillList);
        List<GameObject> shuffledAllSkillListEnemy = ShuffleSkillList(allSkillList);

        for (int i = 0; i < maxPlayerDeckCount; i++)
        {
            PlayerSkillObjectList.Add(shuffledAllSkillListPlayer[i]); // AddSkill은 예시
        }

        // 적 덱 채우기
        for (int i = 0; i < maxEnemyDeckCount; i++)
        {
            EnemySkillObjectList.Add(shuffledAllSkillListEnemy[i]); // 다음 파트
        }

        PlayerSkillList = SkillObjectToList(PlayerSkillObjectList);
        EnemySkillList = SkillObjectToList(EnemySkillObjectList);

        //PlayerSkillList.Clear();
        //EnemySkillList.Clear();
        //foreach (GameObject go in PlayerSkillObjectList)
        //{
        //    Skill skill = go.GetComponent<Skill>();
        //    if (skill != null)
        //    {
        //        PlayerSkillList.Add(skill);
        //    }
        //}
        //foreach (GameObject go in EnemySkillObjectList)
        //{
        //    Skill skill = go.GetComponent<Skill>();
        //    if (skill != null)
        //    {
        //        EnemySkillList.Add(skill);
        //    }
        //}

        // UI 에 Skill Bind 
        SkillUIBind();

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
    public List<GameObject> ShuffleSkillList(List<GameObject> originalList)
    {
        return originalList.OrderBy(_ => Random.value).ToList();
    }
    public List<Skill> SkillObjectToList(List<GameObject> originalList)
    {
        List<Skill> newList = new List<Skill>();
        foreach (GameObject go in originalList)
        {
            Skill skill = go.GetComponent<Skill>();
            if (skill != null)
            {
                newList.Add(skill);
            }
        }

        return newList;
    }

    void SkillUIBind()
    {
        // UI 에 Skill Bind 

        // 스킬사용후 UI 변경 방식: Panel 반투명 -> 원래대로, 상호작용 원래대로
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel6).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel7).GetComponent<Image>().SetImageAlpha(1);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel6).SetInteractable(true);
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel7).SetInteractable(true);

        // Skill 1
        Skill_1 = PlayerSkillList[0];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel1).GetComponent<Skill>().CloneSkill(Skill_1);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText1).text = Skill_1.SkillName;

        // Skill 2
        Skill_2 = PlayerSkillList[1];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel2).GetComponent<Skill>().CloneSkill(Skill_2);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText2).text = Skill_2.SkillName;

        // Skill 3
        Skill_3 = PlayerSkillList[2];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel3).GetComponent<Skill>().CloneSkill(Skill_3);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText3).text = Skill_3.SkillName;

        // Skill 4
        Skill_4 = PlayerSkillList[3];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel4).GetComponent<Skill>().CloneSkill(Skill_4);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText4).text = Skill_4.SkillName;

        // Skill 5
        Skill_5 = PlayerSkillList[4];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel5).GetComponent<Skill>().CloneSkill(Skill_5);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText5).text = Skill_5.SkillName;

        // Skill 6
        Skill_6 = PlayerSkillList[5];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel6).GetComponent<Skill>().CloneSkill(Skill_6);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText6).text = Skill_6.SkillName;

        // Skill 7
        Skill_7 = PlayerSkillList[6];
        UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillPanel7).GetComponent<Skill>().CloneSkill(Skill_7);
        UI_BattleScene.GetText((int)UI_BattleScene.Texts.PlayerSkillText7).text = Skill_7.SkillName;
    }

    //스킬 사용후 해당 스킬 제외하고 믹스
    IEnumerator PlayerSkillUseMix()
    {
        PlayerSkillObjectList = ShuffleSkillList(PlayerSkillObjectList);
        EnemySkillObjectList = ShuffleSkillList(EnemySkillObjectList);
        PlayerSkillList = SkillObjectToList(PlayerSkillObjectList);
        EnemySkillList = SkillObjectToList(EnemySkillObjectList);
        SkillUIBind();

        yield break;
    }

    IEnumerator SKillAnimation(int BattleStateMainNum)
    {
        //if (!Managers.Resource.IsDataExist("Skill" + skill_ID.ToString() + "Animation"))
        //{
        //    yield break;
        //}

        GameObject hitUI;

        if (BattleStateMainNum == (int)BattleState.PlayerAttackTurnState)
        {
            hitUI = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel);

        }
        else // EnemyTurnState
        {
            hitUI = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.PlayerSkillHitPanel);
        }

        hitUI.SetActive(true);

        // Animator가 없으면 추가
        if (hitUI.GetComponent<Animator>() == null)
        {
            hitUI.AddComponent<Animator>();
        }

        //// Prefab안에 들어있는 Animation 이용하는 방식

        //Animator fallbackAnimator = ClickSkillObject.GetComponent<Animator>();
        //if (fallbackAnimator != null)
        //{
        //    hitUI.GetComponent<Animator>().runtimeAnimatorController = fallbackAnimator.runtimeAnimatorController;
        //}
        //else
        //{
        //    hitUI.SetActive(false);
        //    Debug.LogWarning("ClickSkillObject에 Animator가 없음");
        //}

        //yield return new WaitForSeconds(0.8f);
        //hitUI.SetActive(false);
        //yield break;



        //GameObject go = Managers.Resource.Instantiate("Skill" + skill_ID.ToString() + "Animation");

        GameObject go = Managers.Resource.Instantiate("Skill" + "2" + "Animation");

        //go.transform.position = UI_BattleScene.GetObject((int)UI_BattleScene.GameObjects.EnemySkillHitPanel).transform.position;
        go.GetComponent<AudioSource>().Play();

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
    void AddPlayerHitEffect(List<SkillHitEffectLinkData> ClickHitSkillEffectList, int hitCount, bool isCritical)
    {
        if (ClickHitSkillEffectList == null || hitCount < 0 ||
            hitCount >= ClickHitSkillEffectList.Count || ClickHitSkillEffectList[hitCount] == null)
        {
            return; // 방어 처리
        }

        if (ClickHitSkillEffectList[hitCount].TriggerCondition == EEffectTriggerCondition.on_hit)
        {
            if (ClickHitSkillEffectList[hitCount].TargetType == EEffectTarget.Self)
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                skillEffectQueue.AppliedOnce = true;
                PlayerSkillHitEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
            else
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                skillEffectQueue.AppliedOnce = true;
                EnemySkillHitEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
        }
        else if (ClickHitSkillEffectList[hitCount].TriggerCondition == EEffectTriggerCondition.on_critical)
        {
            if (isCritical)
            {
                if (ClickHitSkillEffectList[hitCount].TargetType == EEffectTarget.Self)
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                    skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                    skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                    skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    PlayerSkillHitEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
                else
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                    skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                    skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                    skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    EnemySkillHitEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
            }
        }
    }
    void AddEnemyHitEffect(List<SkillHitEffectLinkData> ClickHitSkillEffectList, int hitCount, bool isCritical)
    {
        if (ClickHitSkillEffectList == null || hitCount < 0 ||
            hitCount >= ClickHitSkillEffectList.Count || ClickHitSkillEffectList[hitCount] == null)
        {
            return; // 방어 처리
        }

        if (ClickHitSkillEffectList[hitCount].TriggerCondition == EEffectTriggerCondition.on_hit)
        {
            if (ClickHitSkillEffectList[hitCount].TargetType == EEffectTarget.Self)
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                skillEffectQueue.AppliedOnce = true;
                EnemySkillHitEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
            else
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                skillEffectQueue.AppliedOnce = true;
                PlayerSkillHitEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
        }
        else if (ClickHitSkillEffectList[hitCount].TriggerCondition == EEffectTriggerCondition.on_critical)
        {
            if (isCritical)
            {
                if (ClickHitSkillEffectList[hitCount].TargetType == EEffectTarget.Self)
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                    skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                    skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                    skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    EnemySkillHitEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
                else
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickHitSkillEffectList[hitCount].EffectName;
                    skillEffectQueue.Duration = ClickHitSkillEffectList[hitCount].Duration;
                    skillEffectQueue.MaxStack = ClickHitSkillEffectList[hitCount].MaxStack;
                    skillEffectQueue.Probability = ClickHitSkillEffectList[hitCount].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    PlayerSkillHitEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
            }
        }
    }
    void AddPlayerNormalEffect(List<SkillNormalEffectLinkData> ClickNormalSkillEffectList, int count = 0, bool isCritical = false)  // Normal은 1회성이긴한데, 추후 count 1이상 대비
    {
        if (ClickNormalSkillEffectList == null || count < 0 ||
            count >= ClickNormalSkillEffectList.Count || ClickNormalSkillEffectList[count] == null)
        {
            return; // 방어 처리
        }

        if (ClickNormalSkillEffectList[count].TriggerCondition == EEffectTriggerCondition.on_hit)
        {
            if (ClickNormalSkillEffectList[count].TargetType == EEffectTarget.Self)
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                skillEffectQueue.AppliedOnce = true;
                PlayerSkillNormalEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
            else
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                skillEffectQueue.AppliedOnce = true;
                EnemySkillNormalEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //        ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
        }
        else if (ClickNormalSkillEffectList[count].TriggerCondition == EEffectTriggerCondition.on_critical)
        {
            if (isCritical)
            {
                if (ClickNormalSkillEffectList[count].TargetType == EEffectTarget.Self)
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                    skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                    skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                    skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    PlayerSkillNormalEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
                else
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                    skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                    skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                    skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    EnemySkillNormalEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
            }
        }
    }
    void AddEnemyNormalEffect(List<SkillNormalEffectLinkData> ClickNormalSkillEffectList, int count = 0, bool isCritical = false)  // Normal은 1회성이긴한데, 추후 count 1이상 대비
    {
        if (ClickNormalSkillEffectList == null || count < 0 ||
            count >= ClickNormalSkillEffectList.Count || ClickNormalSkillEffectList[count] == null)
        {
            return; // 방어 처리
        }

        if (ClickNormalSkillEffectList[count].TriggerCondition == EEffectTriggerCondition.on_hit)
        {
            if (ClickNormalSkillEffectList[count].TargetType == EEffectTarget.Self)
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                skillEffectQueue.AppliedOnce = true;
                EnemySkillNormalEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //        ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
            else
            {
                // 효과적용
                SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                skillEffectQueue.AppliedOnce = true;
                PlayerSkillNormalEffectQueue.Enqueue(skillEffectQueue);
                //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
            }
        }
        else if (ClickNormalSkillEffectList[count].TriggerCondition == EEffectTriggerCondition.on_critical)
        {
            if (isCritical)
            {
                if (ClickNormalSkillEffectList[count].TargetType == EEffectTarget.Self)
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                    skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                    skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                    skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    EnemySkillNormalEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
                else
                {
                    // 효과적용
                    SkillEffectQueue skillEffectQueue = new SkillEffectQueue();
                    skillEffectQueue.EffectName = ClickNormalSkillEffectList[count].EffectName;
                    skillEffectQueue.Duration = ClickNormalSkillEffectList[count].Duration;
                    skillEffectQueue.MaxStack = ClickNormalSkillEffectList[count].MaxStack;
                    skillEffectQueue.Probability = ClickNormalSkillEffectList[count].Probability;
                    skillEffectQueue.AppliedOnce = true;
                    PlayerSkillNormalEffectQueue.Enqueue(skillEffectQueue);
                    //BattleText = ColorDefine.DarkCyan + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                    //    ColorDefine.AliceBlue + $"{skillEffectQueue.EffectName}" + ColorDefine.Reset;
                }
            }
        }
    }
    void ApplyPlayerHitEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = PlayerSkillHitEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();


            // 효과 적용
            StartCoroutine(ApplyPlayerSkillEffect(effect.EffectName, effect));


            // 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }

        }
        PlayerSkillHitEffectQueue = skillHitEffectQueue;
    }
    void ApplyEnemyHitEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = EnemySkillHitEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();

            // 효과 적용
            StartCoroutine(ApplyEnemySkillEffect(effect.EffectName, effect));

            // 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }
        }
        EnemySkillHitEffectQueue = skillHitEffectQueue;
    }
    void ApplyPlayerNormalEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = PlayerSkillNormalEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();

            // 효과 적용
            StartCoroutine(ApplyPlayerSkillEffect(effect.EffectName, effect));

            // 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }
        }

        PlayerSkillNormalEffectQueue = skillHitEffectQueue;
    }
    void ApplyEnemyNormalEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = EnemySkillNormalEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();

            // 효과 적용
            StartCoroutine(ApplyEnemySkillEffect(effect.EffectName, effect));

            // 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }
        }

        EnemySkillNormalEffectQueue = skillHitEffectQueue;

    }

    void RestorePlayerEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = PlayerSkillHitEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();

            // 지속시간 감소
            effect.Duration--;

            // 지속시간이 남아있으면 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }
            // Duration == 0 이면 효과 버리기
            if (effect.Duration <= 0)
            {
                // status 적용 일 경우 반대값으로 복원
                StartCoroutine(RestorePlayerSkillEffect(effect.EffectName));
            }
        }
        PlayerSkillHitEffectQueue = skillHitEffectQueue;
    }
    void RestoreEnemyEffect()
    {
        Queue<SkillEffectQueue> skillHitEffectQueue = new Queue<SkillEffectQueue>();

        skillHitEffectQueue = EnemySkillHitEffectQueue;

        // Queue에 들어있는 효과 턴마다 실제 적용, duration 차감
        int count = skillHitEffectQueue.Count;

        for (int i = 0; i < count; i++)
        {
            SkillEffectQueue effect = skillHitEffectQueue.Dequeue();

            // 지속시간 감소
            effect.Duration--;

            // 지속시간이 남아있으면 다시 큐에 넣기
            if (effect.Duration > 0)
            {
                skillHitEffectQueue.Enqueue(effect);
            }
            // Duration == 0 이면 효과 버리기
            if (effect.Duration <= 0)
            {
                // status 적용 일 경우 반대값으로 복원
                StartCoroutine(RestoreEnemySkillEffect(effect.EffectName));
            }
        }
        EnemySkillHitEffectQueue = skillHitEffectQueue;
    }

    IEnumerator ApplyPlayerSkillEffect(ESkillEffectName skillEffectName, SkillEffectQueue effect)  // 실제 효과 적용
    {
        // SkillName 으로 Data 찾아서 쓸거 찾아오고
        var data = Managers.Data.SkillEffectDic.Values.FirstOrDefault(d => d.EffectName == skillEffectName);
        EEffectTarget effectTarget;
        effectTarget = data.TargetType;

        float apply_Hp = 0;
        float apply_Stamina = 0;
        float apply_AttackPower = 0;
        float apply_DefensePower = 0;
        float apply_DefenseConstant = 0;
        float apply_Critical = 0;
        float apply_CriticalDamageRate = 0;
        float apply_HitRate = 0;
        float apply_Speed = 0;
        float apply_Strength = 0;
        float apply_StaminaRecoveryCount = 0;
        float apply_SkillRerollCount = 0;
        float apply_DefenseRate = 0;
        float apply_SkillDefenseMultiplier = 0;

        // 퍼센트 대응용
        float saved_Hp = 0;
        float saved_Stamina = 0;
        float saved_AttackPower = 0;
        float saved_DefensePower = 0;
        float saved_DefenseConstant = 0;
        float saved_Critical = 0;
        float saved_CriticalDamageRate = 0;
        float saved_HitRate = 0;
        float saved_Speed = 0;
        float saved_Strength = 0;
        float saved_StaminaRecoveryCount = 0;
        float saved_SkillRerollCount = 0;
        float saved_DefenseRate = 0;
        float saved_SkillDefenseMultiplier = 0;

        if (effectTarget == EEffectTarget.Self)
        {
            apply_Hp = CurrentPlayer_Hp;                                                  //체력
            apply_Stamina = CurrentPlayer_Stamina;                                        //기력
            apply_AttackPower = CurrentPlayer_AttackPower;                                //공격력
            apply_DefensePower = CurrentPlayer_DefensePower;                              //방어력
            apply_DefenseConstant = CurrentPlayer_DefenseConstant;                        //방어상수
            apply_Critical = CurrentPlayer_Critical;                                      //치명타율
            apply_CriticalDamageRate = CurrentPlayer_CriticalDamageRate;                  //치명률
            apply_HitRate = CurrentPlayer_HitRate;                                        //명중률
            apply_Speed = CurrentPlayer_Speed;                                            //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentPlayer_StaminaRecoveryCount;              //기력회복횟수
            apply_SkillRerollCount = CurrentPlayer_SkillRerollCount;                      //스킬리롤횟수
            apply_DefenseRate = CurrentPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;          //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalPlayer_Hp;                                                  //체력
            saved_Stamina = TotalPlayer_Stamina;                                        //기력
            saved_AttackPower = TotalPlayer_AttackPower;                                //공격력
            saved_DefensePower = TotalPlayer_DefensePower;                              //방어력
            saved_DefenseConstant = TotalPlayer_DefenseConstant;                        //방어상수
            saved_Critical = TotalPlayer_Critical;                                      //치명타율
            saved_CriticalDamageRate = TotalPlayer_CriticalDamageRate;                  //치명률
            saved_HitRate = TotalPlayer_HitRate;                                        //명중률
            saved_Speed = TotalPlayer_Speed;                                            //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalPlayer_StaminaRecoveryCount;              //기력회복횟수
            saved_SkillRerollCount = TotalPlayer_SkillRerollCount;                      //스킬리롤횟수
            saved_DefenseRate = TotalPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;        //방어 스킬 사용시 방어 스킬 방어력 배율 
        }
        else
        {
            apply_Hp = CurrentEnemy_Hp;                                                   //체력
            apply_Stamina = CurrentEnemy_Stamina;                                         //기력
            apply_AttackPower = CurrentEnemy_AttackPower;                                 //공격력
            apply_DefensePower = CurrentEnemy_DefensePower;                               //방어력
            apply_DefenseConstant = CurrentEnemy_DefenseConstant;                         //방어상수
            apply_Critical = CurrentEnemy_Critical;                                       //치명타율
            apply_CriticalDamageRate = CurrentEnemy_CriticalDamageRate;                   //치명률
            apply_HitRate = CurrentEnemy_HitRate;                                         //명중률
            apply_Speed = CurrentEnemy_Speed;                                             //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentEnemy_StaminaRecoveryCount;               //기력회복횟수
            apply_SkillRerollCount = CurrentEnemy_SkillRerollCount;                       //스킬리롤횟수
            apply_DefenseRate = CurrentEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;           //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalEnemy_Hp;                                                   //체력
            saved_Stamina = TotalEnemy_Stamina;                                         //기력
            saved_AttackPower = TotalEnemy_AttackPower;                                 //공격력
            saved_DefensePower = TotalEnemy_DefensePower;                               //방어력
            saved_DefenseConstant = TotalEnemy_DefenseConstant;                         //방어상수
            saved_Critical = TotalEnemy_Critical;                                       //치명타율
            saved_CriticalDamageRate = TotalEnemy_CriticalDamageRate;                   //치명률
            saved_HitRate = TotalEnemy_HitRate;                                         //명중률
            saved_Speed = TotalEnemy_Speed;                                             //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalEnemy_StaminaRecoveryCount;               //기력회복횟수
            saved_SkillRerollCount = TotalEnemy_SkillRerollCount;                       //스킬리롤횟수
            saved_DefenseRate = TotalEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;         //방어 스킬 사용시 방어 스킬 방어력 배율 
        }

        EEffectStat effectStat = data.StatType;
        float applyEffectStatValue = 0;
        float savedEffectStatValue = 0;
        switch (effectStat)
        {
            case EEffectStat.None:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.HP:
                applyEffectStatValue = apply_Hp;
                savedEffectStatValue = saved_Hp;
                break;

            case EEffectStat.Stamina:
                applyEffectStatValue = apply_Stamina;
                savedEffectStatValue = saved_Stamina;
                break;

            case EEffectStat.AttackPower:
                applyEffectStatValue = apply_AttackPower;
                savedEffectStatValue = saved_AttackPower;
                break;

            case EEffectStat.DefensePower:
                applyEffectStatValue = apply_DefensePower;
                savedEffectStatValue = saved_DefensePower;
                break;

            case EEffectStat.CriticalRate:
                applyEffectStatValue = apply_Critical;
                savedEffectStatValue = saved_Critical;
                break;

            case EEffectStat.CriticalDamage:
                applyEffectStatValue = apply_CriticalDamageRate;
                savedEffectStatValue = saved_CriticalDamageRate;
                break;

            case EEffectStat.HitRate:
                applyEffectStatValue = apply_HitRate;
                savedEffectStatValue = saved_HitRate;
                break;

            case EEffectStat.Speed:
                applyEffectStatValue = apply_Speed;
                savedEffectStatValue = saved_Speed;
                break;

            case EEffectStat.ExternalPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.InnerPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.SkillRerollCount:
                applyEffectStatValue = apply_SkillRerollCount;
                savedEffectStatValue = saved_SkillRerollCount;
                break;

            case EEffectStat.StaminaRecoveryCount:
                applyEffectStatValue = apply_StaminaRecoveryCount;
                savedEffectStatValue = saved_StaminaRecoveryCount;
                break;
        }

        EEffectBaseStat effectBaseStat = data.BaseStatType;
        float applyEffectBaseStatValue = 0;

        switch (effectBaseStat)
        {
            case EEffectBaseStat.None:
                applyEffectBaseStatValue = 0;
                break;

            case EEffectBaseStat.AttackPower:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_AttackPower;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_AttackPower;
                }
                break;

            case EEffectBaseStat.Speed:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_Speed;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_Speed;
                }
                break;

            case EEffectBaseStat.Strength:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_Strength;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_Strength;
                }
                break;

            case EEffectBaseStat.InnerPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;
            case EEffectBaseStat.ExternalPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;

        }

        // 타입별 효과 적용

        if (data.EffectType == EEffectType.Stat)
        {
            //스텟 타입은 1회만
            if (effect.AppliedOnce)
            {
                effect.AppliedOnce = false;

                if (data.ValueType == EEffectValueType.Fixed)
                {
                    applyEffectStatValue += data.Value;
                }
                else if (data.ValueType == EEffectValueType.Percent)
                {
                    applyEffectStatValue += (savedEffectStatValue * data.Value);
                }
                else
                {
                    applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
                }
            }
        }
        else if (data.EffectType == EEffectType.Damage)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue -= data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue -= (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            }
        }
        else if (data.EffectType == EEffectType.Heal)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue += data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue += (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
            }
        }

        //switch (skillEffectName)
        //{
        //    case ESkillEffectName.None:
        //        {
        //            // 아무 효과 없음
        //            break;
        //        }
        //    case ESkillEffectName.Careless:
        //        {
        //            // 방심 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Opening:
        //        {
        //            // 빈틈 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefUp:
        //        {
        //            // 방어 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.AtkUp:
        //        {
        //            // 공격 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Focus:
        //        {
        //            // 집중
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefDown:
        //        {
        //            // 방어 약화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.ExtraDamage:
        //        {
        //            // 추가 피해
        //            break;
        //        }
        //    case ESkillEffectName.DoT:
        //        {
        //            // 지속 피해
        //            break;
        //        }
        //    case ESkillEffectName.Heal:
        //        {
        //            // 회복
        //            break;
        //        }
        //    case ESkillEffectName.Bleed:
        //        {
        //            // 출혈
        //            break;
        //        }
        //    case ESkillEffectName.Poison:
        //        {
        //            // 중독
        //            break;
        //        }
        //    case ESkillEffectName.PhysicalAtkUp:
        //        {
        //            // 외공강화
        //            break;
        //        }
        //    case ESkillEffectName.MagicalAtkUp:
        //        {
        //            // 내공강화
        //            break;
        //        }
        //    case ESkillEffectName.InternalInjury:
        //        {
        //            // 내상
        //            break;
        //        }
        //    case ESkillEffectName.ExternalInjury:
        //        {
        //            // 외상
        //            break;
        //        }
        //    case ESkillEffectName.Exhaustion:
        //        {
        //            // 탈진
        //            break;
        //        }
        //    case ESkillEffectName.Insight:
        //        {
        //            // 간파
        //            break;
        //        }
        //    case ESkillEffectName.Overwhelm:
        //        {
        //            // 압도
        //            break;
        //        }
        //    case ESkillEffectName.RapidStrike:
        //        {
        //            // 속공 피해
        //            break;
        //        }
        //    case ESkillEffectName.ShockDamage:
        //        {
        //            // 충격 피해
        //            break;
        //        }
        //    case ESkillEffectName.Suppress:
        //        {
        //            // 제압
        //            break;
        //        }
        //    case ESkillEffectName.Disable:
        //        {
        //            // 무력화
        //            break;
        //        }
        //    case ESkillEffectName.Confusion:
        //        {
        //            // 혼란
        //            break;
        //        }
        //    case ESkillEffectName.Stiffness:
        //        {
        //            // 경직
        //            break;
        //        }
        //    case ESkillEffectName.Bind:
        //        {
        //            // 속박
        //            break;
        //        }
        //    case ESkillEffectName.AtkDown:
        //        {
        //            // 공격 약화
        //            break;
        //        }
        //    case ESkillEffectName.Slow:
        //        {
        //            // 둔화
        //            break;
        //        }
        //    case ESkillEffectName.Regeneration:
        //        {
        //            // 재생
        //            break;
        //        }
        //    case ESkillEffectName.Stealth:
        //        {
        //            // 은신
        //            break;
        //        }
        //    case ESkillEffectName.QiBoost:
        //        {
        //            // 강기
        //            break;
        //        }
        //    case ESkillEffectName.Rage:
        //        {
        //            // 분노
        //            break;
        //        }
        //    case ESkillEffectName.Haste:
        //        {
        //            // 가속
        //            break;
        //        }
        //    case ESkillEffectName.SwiftMove:
        //        {
        //            // 속행
        //            break;
        //        }
        //    case ESkillEffectName.HeavyStrike:
        //        {
        //            // 강타
        //            break;
        //        }
        //    case ESkillEffectName.Restrain:
        //        {
        //            // 구속
        //            break;
        //        }
        //    default:
        //        {
        //            Debug.Log($"알 수 없는 스킬 효과: {skillEffectName}");
        //            break;
        //        }
        //}


        if (effectTarget == EEffectTarget.Self)
        {
            BattleText = ColorDefine.DarkKhaki + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }
        else
        {
            BattleText = ColorDefine.DarkKhaki + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }

        if (effectTarget == EEffectTarget.Self)
        {
            CurrentPlayer_Hp = apply_Hp;                                                   //체력
            CurrentPlayer_Stamina = apply_Stamina;                                         //기력
            CurrentPlayer_AttackPower = apply_AttackPower;                                 //공격력
            CurrentPlayer_DefensePower = apply_DefensePower;                               //방어력
            CurrentPlayer_DefenseConstant = apply_DefenseConstant;                         //방어상수
            CurrentPlayer_Critical = apply_Critical;                                       //치명타율
            CurrentPlayer_CriticalDamageRate = apply_CriticalDamageRate;                   //치명률
            CurrentPlayer_HitRate = apply_HitRate;                                         //명중률
            CurrentPlayer_Speed = apply_Speed;                                             //속도
            CurrentPlayer_Strength = apply_Strength;                                       //힘
            CurrentPlayer_StaminaRecoveryCount = apply_StaminaRecoveryCount;               //기력회복횟수
            CurrentPlayer_SkillRerollCount = apply_SkillRerollCount;                       //스킬리롤횟수
            CurrentPlayer_DefenseRate = apply_DefenseRate;                                 //방어율
            CurrentPlayer_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;           //방어 스킬 방어력 배율
        }
        else
        {
            CurrentEnemy_Hp = apply_Hp;                                                    //체력
            CurrentEnemy_Stamina = apply_Stamina;                                          //기력
            CurrentEnemy_AttackPower = apply_AttackPower;                                  //공격력
            CurrentEnemy_DefensePower = apply_DefensePower;                                //방어력
            CurrentEnemy_DefenseConstant = apply_DefenseConstant;                          //방어상수
            CurrentEnemy_Critical = apply_Critical;                                        //치명타율
            CurrentEnemy_CriticalDamageRate = apply_CriticalDamageRate;                    //치명률
            CurrentEnemy_HitRate = apply_HitRate;                                          //명중률
            CurrentEnemy_Speed = apply_Speed;                                              //속도
            CurrentEnemy_Strength = apply_Strength;                                        //힘
            CurrentEnemy_StaminaRecoveryCount = apply_StaminaRecoveryCount;                //기력회복횟수
            CurrentEnemy_SkillRerollCount = apply_SkillRerollCount;                        //스킬리롤횟수
            CurrentEnemy_DefenseRate = apply_DefenseRate;                                  //방어율
            CurrentEnemy_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;            //방어 스킬 방어력 배율
        }

        yield break;
    }
    IEnumerator ApplyEnemySkillEffect(ESkillEffectName skillEffectName, SkillEffectQueue effect)  // 실제 효과 적용
    {
        // SkillName 으로 Data 찾아서 쓸거 찾아오고
        var data = Managers.Data.SkillEffectDic.Values.FirstOrDefault(d => d.EffectName == skillEffectName);
        EEffectTarget effectTarget;
        effectTarget = data.TargetType;

        float apply_Hp = 0;
        float apply_Stamina = 0;
        float apply_AttackPower = 0;
        float apply_DefensePower = 0;
        float apply_DefenseConstant = 0;
        float apply_Critical = 0;
        float apply_CriticalDamageRate = 0;
        float apply_HitRate = 0;
        float apply_Speed = 0;
        float apply_Strength = 0;
        float apply_StaminaRecoveryCount = 0;
        float apply_SkillRerollCount = 0;
        float apply_DefenseRate = 0;
        float apply_SkillDefenseMultiplier = 0;

        // 퍼센트 대응용
        float saved_Hp = 0;
        float saved_Stamina = 0;
        float saved_AttackPower = 0;
        float saved_DefensePower = 0;
        float saved_DefenseConstant = 0;
        float saved_Critical = 0;
        float saved_CriticalDamageRate = 0;
        float saved_HitRate = 0;
        float saved_Speed = 0;
        float saved_Strength = 0;
        float saved_StaminaRecoveryCount = 0;
        float saved_SkillRerollCount = 0;
        float saved_DefenseRate = 0;
        float saved_SkillDefenseMultiplier = 0;

        if (effectTarget == EEffectTarget.Self)
        {
            apply_Hp = CurrentEnemy_Hp;                                                   //체력
            apply_Stamina = CurrentEnemy_Stamina;                                         //기력
            apply_AttackPower = CurrentEnemy_AttackPower;                                 //공격력
            apply_DefensePower = CurrentEnemy_DefensePower;                               //방어력
            apply_DefenseConstant = CurrentEnemy_DefenseConstant;                         //방어상수
            apply_Critical = CurrentEnemy_Critical;                                       //치명타율
            apply_CriticalDamageRate = CurrentEnemy_CriticalDamageRate;                   //치명률
            apply_HitRate = CurrentEnemy_HitRate;                                         //명중률
            apply_Speed = CurrentEnemy_Speed;                                             //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentEnemy_StaminaRecoveryCount;               //기력회복횟수
            apply_SkillRerollCount = CurrentEnemy_SkillRerollCount;                       //스킬리롤횟수
            apply_DefenseRate = CurrentEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;           //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalEnemy_Hp;                                                   //체력
            saved_Stamina = TotalEnemy_Stamina;                                         //기력
            saved_AttackPower = TotalEnemy_AttackPower;                                 //공격력
            saved_DefensePower = TotalEnemy_DefensePower;                               //방어력
            saved_DefenseConstant = TotalEnemy_DefenseConstant;                         //방어상수
            saved_Critical = TotalEnemy_Critical;                                       //치명타율
            saved_CriticalDamageRate = TotalEnemy_CriticalDamageRate;                   //치명률
            saved_HitRate = TotalEnemy_HitRate;                                         //명중률
            saved_Speed = TotalEnemy_Speed;                                             //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalEnemy_StaminaRecoveryCount;               //기력회복횟수
            saved_SkillRerollCount = TotalEnemy_SkillRerollCount;                       //스킬리롤횟수
            saved_DefenseRate = TotalEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;         //방어 스킬 사용시 방어 스킬 방어력 배율 
        }
        else
        {
            apply_Hp = CurrentPlayer_Hp;                                                  //체력
            apply_Stamina = CurrentPlayer_Stamina;                                        //기력
            apply_AttackPower = CurrentPlayer_AttackPower;                                //공격력
            apply_DefensePower = CurrentPlayer_DefensePower;                              //방어력
            apply_DefenseConstant = CurrentPlayer_DefenseConstant;                        //방어상수
            apply_Critical = CurrentPlayer_Critical;                                      //치명타율
            apply_CriticalDamageRate = CurrentPlayer_CriticalDamageRate;                  //치명률
            apply_HitRate = CurrentPlayer_HitRate;                                        //명중률
            apply_Speed = CurrentPlayer_Speed;                                            //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentPlayer_StaminaRecoveryCount;              //기력회복횟수
            apply_SkillRerollCount = CurrentPlayer_SkillRerollCount;                      //스킬리롤횟수
            apply_DefenseRate = CurrentPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;          //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalPlayer_Hp;                                                  //체력
            saved_Stamina = TotalPlayer_Stamina;                                        //기력
            saved_AttackPower = TotalPlayer_AttackPower;                                //공격력
            saved_DefensePower = TotalPlayer_DefensePower;                              //방어력
            saved_DefenseConstant = TotalPlayer_DefenseConstant;                        //방어상수
            saved_Critical = TotalPlayer_Critical;                                      //치명타율
            saved_CriticalDamageRate = TotalPlayer_CriticalDamageRate;                  //치명률
            saved_HitRate = TotalPlayer_HitRate;                                        //명중률
            saved_Speed = TotalPlayer_Speed;                                            //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalPlayer_StaminaRecoveryCount;              //기력회복횟수
            saved_SkillRerollCount = TotalPlayer_SkillRerollCount;                      //스킬리롤횟수
            saved_DefenseRate = TotalPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;        //방어 스킬 사용시 방어 스킬 방어력 배율 
        }

        EEffectStat effectStat = data.StatType;
        float applyEffectStatValue = 0;
        float savedEffectStatValue = 0;
        switch (effectStat)
        {
            case EEffectStat.None:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.HP:
                applyEffectStatValue = apply_Hp;
                savedEffectStatValue = saved_Hp;
                break;

            case EEffectStat.Stamina:
                applyEffectStatValue = apply_Stamina;
                savedEffectStatValue = saved_Stamina;
                break;

            case EEffectStat.AttackPower:
                applyEffectStatValue = apply_AttackPower;
                savedEffectStatValue = saved_AttackPower;
                break;

            case EEffectStat.DefensePower:
                applyEffectStatValue = apply_DefensePower;
                savedEffectStatValue = saved_DefensePower;
                break;

            case EEffectStat.CriticalRate:
                applyEffectStatValue = apply_Critical;
                savedEffectStatValue = saved_Critical;
                break;

            case EEffectStat.CriticalDamage:
                applyEffectStatValue = apply_CriticalDamageRate;
                savedEffectStatValue = saved_CriticalDamageRate;
                break;

            case EEffectStat.HitRate:
                applyEffectStatValue = apply_HitRate;
                savedEffectStatValue = saved_HitRate;
                break;

            case EEffectStat.Speed:
                applyEffectStatValue = apply_Speed;
                savedEffectStatValue = saved_Speed;
                break;

            case EEffectStat.ExternalPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.InnerPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.SkillRerollCount:
                applyEffectStatValue = apply_SkillRerollCount;
                savedEffectStatValue = saved_SkillRerollCount;
                break;

            case EEffectStat.StaminaRecoveryCount:
                applyEffectStatValue = apply_StaminaRecoveryCount;
                savedEffectStatValue = saved_StaminaRecoveryCount;
                break;
        }

        EEffectBaseStat effectBaseStat = data.BaseStatType;
        float applyEffectBaseStatValue = 0;

        switch (effectBaseStat)
        {
            case EEffectBaseStat.None:
                applyEffectBaseStatValue = 0;
                break;

            case EEffectBaseStat.AttackPower:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_AttackPower;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_AttackPower;
                }
                break;

            case EEffectBaseStat.Speed:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_Speed;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_Speed;
                }
                break;

            case EEffectBaseStat.Strength:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_Strength;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_Strength;
                }
                break;

            case EEffectBaseStat.InnerPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;
            case EEffectBaseStat.ExternalPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;

        }

        // 타입별 효과 적용

        if (data.EffectType == EEffectType.Stat)
        {
            //스텟 타입은 1회만
            if (effect.AppliedOnce)
            {
                effect.AppliedOnce = false;

                if (data.ValueType == EEffectValueType.Fixed)
                {
                    applyEffectStatValue += data.Value;
                }
                else if (data.ValueType == EEffectValueType.Percent)
                {
                    applyEffectStatValue += (savedEffectStatValue * data.Value);
                }
                else
                {
                    applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
                }
            }
        }
        else if (data.EffectType == EEffectType.Damage)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue -= data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue -= (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            }
        }
        else if (data.EffectType == EEffectType.Heal)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue += data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue += (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
            }
        }

        //switch (skillEffectName)
        //{
        //    case ESkillEffectName.None:
        //        {
        //            // 아무 효과 없음
        //            break;
        //        }
        //    case ESkillEffectName.Careless:
        //        {
        //            // 방심 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Opening:
        //        {
        //            // 빈틈 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefUp:
        //        {
        //            // 방어 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.AtkUp:
        //        {
        //            // 공격 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Focus:
        //        {
        //            // 집중
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefDown:
        //        {
        //            // 방어 약화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.ExtraDamage:
        //        {
        //            // 추가 피해
        //            break;
        //        }
        //    case ESkillEffectName.DoT:
        //        {
        //            // 지속 피해
        //            break;
        //        }
        //    case ESkillEffectName.Heal:
        //        {
        //            // 회복
        //            break;
        //        }
        //    case ESkillEffectName.Bleed:
        //        {
        //            // 출혈
        //            break;
        //        }
        //    case ESkillEffectName.Poison:
        //        {
        //            // 중독
        //            break;
        //        }
        //    case ESkillEffectName.PhysicalAtkUp:
        //        {
        //            // 외공강화
        //            break;
        //        }
        //    case ESkillEffectName.MagicalAtkUp:
        //        {
        //            // 내공강화
        //            break;
        //        }
        //    case ESkillEffectName.InternalInjury:
        //        {
        //            // 내상
        //            break;
        //        }
        //    case ESkillEffectName.ExternalInjury:
        //        {
        //            // 외상
        //            break;
        //        }
        //    case ESkillEffectName.Exhaustion:
        //        {
        //            // 탈진
        //            break;
        //        }
        //    case ESkillEffectName.Insight:
        //        {
        //            // 간파
        //            break;
        //        }
        //    case ESkillEffectName.Overwhelm:
        //        {
        //            // 압도
        //            break;
        //        }
        //    case ESkillEffectName.RapidStrike:
        //        {
        //            // 속공 피해
        //            break;
        //        }
        //    case ESkillEffectName.ShockDamage:
        //        {
        //            // 충격 피해
        //            break;
        //        }
        //    case ESkillEffectName.Suppress:
        //        {
        //            // 제압
        //            break;
        //        }
        //    case ESkillEffectName.Disable:
        //        {
        //            // 무력화
        //            break;
        //        }
        //    case ESkillEffectName.Confusion:
        //        {
        //            // 혼란
        //            break;
        //        }
        //    case ESkillEffectName.Stiffness:
        //        {
        //            // 경직
        //            break;
        //        }
        //    case ESkillEffectName.Bind:
        //        {
        //            // 속박
        //            break;
        //        }
        //    case ESkillEffectName.AtkDown:
        //        {
        //            // 공격 약화
        //            break;
        //        }
        //    case ESkillEffectName.Slow:
        //        {
        //            // 둔화
        //            break;
        //        }
        //    case ESkillEffectName.Regeneration:
        //        {
        //            // 재생
        //            break;
        //        }
        //    case ESkillEffectName.Stealth:
        //        {
        //            // 은신
        //            break;
        //        }
        //    case ESkillEffectName.QiBoost:
        //        {
        //            // 강기
        //            break;
        //        }
        //    case ESkillEffectName.Rage:
        //        {
        //            // 분노
        //            break;
        //        }
        //    case ESkillEffectName.Haste:
        //        {
        //            // 가속
        //            break;
        //        }
        //    case ESkillEffectName.SwiftMove:
        //        {
        //            // 속행
        //            break;
        //        }
        //    case ESkillEffectName.HeavyStrike:
        //        {
        //            // 강타
        //            break;
        //        }
        //    case ESkillEffectName.Restrain:
        //        {
        //            // 구속
        //            break;
        //        }
        //    default:
        //        {
        //            Debug.Log($"알 수 없는 스킬 효과: {skillEffectName}");
        //            break;
        //        }
        //}


        if (effectTarget == EEffectTarget.Self)
        {
            BattleText = ColorDefine.DarkKhaki + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }
        else
        {
            BattleText = ColorDefine.DarkKhaki + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
    ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }

        if (effectTarget == EEffectTarget.Self)
        {
            CurrentEnemy_Hp = apply_Hp;                                                    //체력
            CurrentEnemy_Stamina = apply_Stamina;                                          //기력
            CurrentEnemy_AttackPower = apply_AttackPower;                                  //공격력
            CurrentEnemy_DefensePower = apply_DefensePower;                                //방어력
            CurrentEnemy_DefenseConstant = apply_DefenseConstant;                          //방어상수
            CurrentEnemy_Critical = apply_Critical;                                        //치명타율
            CurrentEnemy_CriticalDamageRate = apply_CriticalDamageRate;                    //치명률
            CurrentEnemy_HitRate = apply_HitRate;                                          //명중률
            CurrentEnemy_Speed = apply_Speed;                                              //속도
            CurrentEnemy_Strength = apply_Strength;                                        //힘
            CurrentEnemy_StaminaRecoveryCount = apply_StaminaRecoveryCount;                //기력회복횟수
            CurrentEnemy_SkillRerollCount = apply_SkillRerollCount;                        //스킬리롤횟수
            CurrentEnemy_DefenseRate = apply_DefenseRate;                                  //방어율
            CurrentEnemy_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;            //방어 스킬 방어력 배율
        }
        else
        {
            CurrentPlayer_Hp = apply_Hp;                                                   //체력
            CurrentPlayer_Stamina = apply_Stamina;                                         //기력
            CurrentPlayer_AttackPower = apply_AttackPower;                                 //공격력
            CurrentPlayer_DefensePower = apply_DefensePower;                               //방어력
            CurrentPlayer_DefenseConstant = apply_DefenseConstant;                         //방어상수
            CurrentPlayer_Critical = apply_Critical;                                       //치명타율
            CurrentPlayer_CriticalDamageRate = apply_CriticalDamageRate;                   //치명률
            CurrentPlayer_HitRate = apply_HitRate;                                         //명중률
            CurrentPlayer_Speed = apply_Speed;                                             //속도
            CurrentPlayer_Strength = apply_Strength;                                       //힘
            CurrentPlayer_StaminaRecoveryCount = apply_StaminaRecoveryCount;               //기력회복횟수
            CurrentPlayer_SkillRerollCount = apply_SkillRerollCount;                       //스킬리롤횟수
            CurrentPlayer_DefenseRate = apply_DefenseRate;                                 //방어율
            CurrentPlayer_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;           //방어 스킬 방어력 배율
        }

        yield break;
    }

    IEnumerator RestorePlayerSkillEffect(ESkillEffectName skillEffectName)  // 효과 복원
    {
        // SkillName 으로 Data 찾아서 쓸거 찾아오고
        var data = Managers.Data.SkillEffectDic.Values.FirstOrDefault(d => d.EffectName == skillEffectName);
        EEffectTarget effectTarget;
        effectTarget = data.TargetType;

        float apply_Hp = 0;
        float apply_Stamina = 0;
        float apply_AttackPower = 0;
        float apply_DefensePower = 0;
        float apply_DefenseConstant = 0;
        float apply_Critical = 0;
        float apply_CriticalDamageRate = 0;
        float apply_HitRate = 0;
        float apply_Speed = 0;
        float apply_Strength = 0;
        float apply_StaminaRecoveryCount = 0;
        float apply_SkillRerollCount = 0;
        float apply_DefenseRate = 0;
        float apply_SkillDefenseMultiplier = 0;

        // 퍼센트 대응용
        float saved_Hp = 0;
        float saved_Stamina = 0;
        float saved_AttackPower = 0;
        float saved_DefensePower = 0;
        float saved_DefenseConstant = 0;
        float saved_Critical = 0;
        float saved_CriticalDamageRate = 0;
        float saved_HitRate = 0;
        float saved_Speed = 0;
        float saved_Strength = 0;
        float saved_StaminaRecoveryCount = 0;
        float saved_SkillRerollCount = 0;
        float saved_DefenseRate = 0;
        float saved_SkillDefenseMultiplier = 0;

        if (effectTarget == EEffectTarget.Self)
        {
            apply_Hp = CurrentPlayer_Hp;                                                  //체력
            apply_Stamina = CurrentPlayer_Stamina;                                        //기력
            apply_AttackPower = CurrentPlayer_AttackPower;                                //공격력
            apply_DefensePower = CurrentPlayer_DefensePower;                              //방어력
            apply_DefenseConstant = CurrentPlayer_DefenseConstant;                        //방어상수
            apply_Critical = CurrentPlayer_Critical;                                      //치명타율
            apply_CriticalDamageRate = CurrentPlayer_CriticalDamageRate;                  //치명률
            apply_HitRate = CurrentPlayer_HitRate;                                        //명중률
            apply_Speed = CurrentPlayer_Speed;                                            //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentPlayer_StaminaRecoveryCount;              //기력회복횟수
            apply_SkillRerollCount = CurrentPlayer_SkillRerollCount;                      //스킬리롤횟수
            apply_DefenseRate = CurrentPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;          //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalPlayer_Hp;                                                  //체력
            saved_Stamina = TotalPlayer_Stamina;                                        //기력
            saved_AttackPower = TotalPlayer_AttackPower;                                //공격력
            saved_DefensePower = TotalPlayer_DefensePower;                              //방어력
            saved_DefenseConstant = TotalPlayer_DefenseConstant;                        //방어상수
            saved_Critical = TotalPlayer_Critical;                                      //치명타율
            saved_CriticalDamageRate = TotalPlayer_CriticalDamageRate;                  //치명률
            saved_HitRate = TotalPlayer_HitRate;                                        //명중률
            saved_Speed = TotalPlayer_Speed;                                            //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalPlayer_StaminaRecoveryCount;              //기력회복횟수
            saved_SkillRerollCount = TotalPlayer_SkillRerollCount;                      //스킬리롤횟수
            saved_DefenseRate = TotalPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;        //방어 스킬 사용시 방어 스킬 방어력 배율 
        }
        else
        {
            apply_Hp = CurrentEnemy_Hp;                                                   //체력
            apply_Stamina = CurrentEnemy_Stamina;                                         //기력
            apply_AttackPower = CurrentEnemy_AttackPower;                                 //공격력
            apply_DefensePower = CurrentEnemy_DefensePower;                               //방어력
            apply_DefenseConstant = CurrentEnemy_DefenseConstant;                         //방어상수
            apply_Critical = CurrentEnemy_Critical;                                       //치명타율
            apply_CriticalDamageRate = CurrentEnemy_CriticalDamageRate;                   //치명률
            apply_HitRate = CurrentEnemy_HitRate;                                         //명중률
            apply_Speed = CurrentEnemy_Speed;                                             //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentEnemy_StaminaRecoveryCount;               //기력회복횟수
            apply_SkillRerollCount = CurrentEnemy_SkillRerollCount;                       //스킬리롤횟수
            apply_DefenseRate = CurrentEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;           //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalEnemy_Hp;                                                   //체력
            saved_Stamina = TotalEnemy_Stamina;                                         //기력
            saved_AttackPower = TotalEnemy_AttackPower;                                 //공격력
            saved_DefensePower = TotalEnemy_DefensePower;                               //방어력
            saved_DefenseConstant = TotalEnemy_DefenseConstant;                         //방어상수
            saved_Critical = TotalEnemy_Critical;                                       //치명타율
            saved_CriticalDamageRate = TotalEnemy_CriticalDamageRate;                   //치명률
            saved_HitRate = TotalEnemy_HitRate;                                         //명중률
            saved_Speed = TotalEnemy_Speed;                                             //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalEnemy_StaminaRecoveryCount;               //기력회복횟수
            saved_SkillRerollCount = TotalEnemy_SkillRerollCount;                       //스킬리롤횟수
            saved_DefenseRate = TotalEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;         //방어 스킬 사용시 방어 스킬 방어력 배율 
        }

        EEffectStat effectStat = data.StatType;
        float applyEffectStatValue = 0;
        float savedEffectStatValue = 0;
        switch (effectStat)
        {
            case EEffectStat.None:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.HP:
                applyEffectStatValue = apply_Hp;
                savedEffectStatValue = saved_Hp;
                break;

            case EEffectStat.Stamina:
                applyEffectStatValue = apply_Stamina;
                savedEffectStatValue = saved_Stamina;
                break;

            case EEffectStat.AttackPower:
                applyEffectStatValue = apply_AttackPower;
                savedEffectStatValue = saved_AttackPower;
                break;

            case EEffectStat.DefensePower:
                applyEffectStatValue = apply_DefensePower;
                savedEffectStatValue = saved_DefensePower;
                break;

            case EEffectStat.CriticalRate:
                applyEffectStatValue = apply_Critical;
                savedEffectStatValue = saved_Critical;
                break;

            case EEffectStat.CriticalDamage:
                applyEffectStatValue = apply_CriticalDamageRate;
                savedEffectStatValue = saved_CriticalDamageRate;
                break;

            case EEffectStat.HitRate:
                applyEffectStatValue = apply_HitRate;
                savedEffectStatValue = saved_HitRate;
                break;

            case EEffectStat.Speed:
                applyEffectStatValue = apply_Speed;
                savedEffectStatValue = saved_Speed;
                break;

            case EEffectStat.ExternalPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.InnerPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.SkillRerollCount:
                applyEffectStatValue = apply_SkillRerollCount;
                savedEffectStatValue = saved_SkillRerollCount;
                break;

            case EEffectStat.StaminaRecoveryCount:
                applyEffectStatValue = apply_StaminaRecoveryCount;
                savedEffectStatValue = saved_StaminaRecoveryCount;
                break;
        }

        EEffectBaseStat effectBaseStat = data.BaseStatType;
        float applyEffectBaseStatValue = 0;

        switch (effectBaseStat)
        {
            case EEffectBaseStat.None:
                applyEffectBaseStatValue = 0;
                break;

            case EEffectBaseStat.AttackPower:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_AttackPower;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_AttackPower;
                }
                break;

            case EEffectBaseStat.Speed:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_Speed;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_Speed;
                }
                break;

            case EEffectBaseStat.Strength:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalPlayer_Strength;
                }
                else
                {
                    applyEffectBaseStatValue = TotalEnemy_Strength;
                }
                break;

            case EEffectBaseStat.InnerPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;
            case EEffectBaseStat.ExternalPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;

        }

        // 타입별 효과 적용

        if (data.EffectType == EEffectType.Stat)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue -= data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue -= (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            }
        }
        else if (data.EffectType == EEffectType.Damage)
        {
            //if (data.ValueType == EEffectValueType.Fixed)
            //{
            //    applyEffectStatValue -= data.Value;
            //}
            //else if (data.ValueType == EEffectValueType.Percent)
            //{
            //    applyEffectStatValue -= (savedEffectStatValue * data.Value);
            //}
            //else
            //{
            //    applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            //}
        }
        else if (data.EffectType == EEffectType.Heal)
        {
            //if (data.ValueType == EEffectValueType.Fixed)
            //{
            //    applyEffectStatValue += data.Value;
            //}
            //else if (data.ValueType == EEffectValueType.Percent)
            //{
            //    applyEffectStatValue += (savedEffectStatValue * data.Value);
            //}
            //else
            //{
            //    applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
            //}
        }

        //switch (skillEffectName)
        //{
        //    case ESkillEffectName.None:
        //        {
        //            // 아무 효과 없음
        //            break;
        //        }
        //    case ESkillEffectName.Careless:
        //        {
        //            // 방심 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Opening:
        //        {
        //            // 빈틈 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefUp:
        //        {
        //            // 방어 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.AtkUp:
        //        {
        //            // 공격 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Focus:
        //        {
        //            // 집중
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefDown:
        //        {
        //            // 방어 약화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.ExtraDamage:
        //        {
        //            // 추가 피해
        //            break;
        //        }
        //    case ESkillEffectName.DoT:
        //        {
        //            // 지속 피해
        //            break;
        //        }
        //    case ESkillEffectName.Heal:
        //        {
        //            // 회복
        //            break;
        //        }
        //    case ESkillEffectName.Bleed:
        //        {
        //            // 출혈
        //            break;
        //        }
        //    case ESkillEffectName.Poison:
        //        {
        //            // 중독
        //            break;
        //        }
        //    case ESkillEffectName.PhysicalAtkUp:
        //        {
        //            // 외공강화
        //            break;
        //        }
        //    case ESkillEffectName.MagicalAtkUp:
        //        {
        //            // 내공강화
        //            break;
        //        }
        //    case ESkillEffectName.InternalInjury:
        //        {
        //            // 내상
        //            break;
        //        }
        //    case ESkillEffectName.ExternalInjury:
        //        {
        //            // 외상
        //            break;
        //        }
        //    case ESkillEffectName.Exhaustion:
        //        {
        //            // 탈진
        //            break;
        //        }
        //    case ESkillEffectName.Insight:
        //        {
        //            // 간파
        //            break;
        //        }
        //    case ESkillEffectName.Overwhelm:
        //        {
        //            // 압도
        //            break;
        //        }
        //    case ESkillEffectName.RapidStrike:
        //        {
        //            // 속공 피해
        //            break;
        //        }
        //    case ESkillEffectName.ShockDamage:
        //        {
        //            // 충격 피해
        //            break;
        //        }
        //    case ESkillEffectName.Suppress:
        //        {
        //            // 제압
        //            break;
        //        }
        //    case ESkillEffectName.Disable:
        //        {
        //            // 무력화
        //            break;
        //        }
        //    case ESkillEffectName.Confusion:
        //        {
        //            // 혼란
        //            break;
        //        }
        //    case ESkillEffectName.Stiffness:
        //        {
        //            // 경직
        //            break;
        //        }
        //    case ESkillEffectName.Bind:
        //        {
        //            // 속박
        //            break;
        //        }
        //    case ESkillEffectName.AtkDown:
        //        {
        //            // 공격 약화
        //            break;
        //        }
        //    case ESkillEffectName.Slow:
        //        {
        //            // 둔화
        //            break;
        //        }
        //    case ESkillEffectName.Regeneration:
        //        {
        //            // 재생
        //            break;
        //        }
        //    case ESkillEffectName.Stealth:
        //        {
        //            // 은신
        //            break;
        //        }
        //    case ESkillEffectName.QiBoost:
        //        {
        //            // 강기
        //            break;
        //        }
        //    case ESkillEffectName.Rage:
        //        {
        //            // 분노
        //            break;
        //        }
        //    case ESkillEffectName.Haste:
        //        {
        //            // 가속
        //            break;
        //        }
        //    case ESkillEffectName.SwiftMove:
        //        {
        //            // 속행
        //            break;
        //        }
        //    case ESkillEffectName.HeavyStrike:
        //        {
        //            // 강타
        //            break;
        //        }
        //    case ESkillEffectName.Restrain:
        //        {
        //            // 구속
        //            break;
        //        }
        //    default:
        //        {
        //            Debug.Log($"알 수 없는 스킬 효과: {skillEffectName}");
        //            break;
        //        }
        //}


        if (effectTarget == EEffectTarget.Self)
        {
            BattleText = ColorDefine.DarkKhaki + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }
        else
        {
            BattleText = ColorDefine.DarkKhaki + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }

        if (effectTarget == EEffectTarget.Self)
        {
            CurrentPlayer_Hp = apply_Hp;                                                   //체력
            CurrentPlayer_Stamina = apply_Stamina;                                         //기력
            CurrentPlayer_AttackPower = apply_AttackPower;                                 //공격력
            CurrentPlayer_DefensePower = apply_DefensePower;                               //방어력
            CurrentPlayer_DefenseConstant = apply_DefenseConstant;                         //방어상수
            CurrentPlayer_Critical = apply_Critical;                                       //치명타율
            CurrentPlayer_CriticalDamageRate = apply_CriticalDamageRate;                   //치명률
            CurrentPlayer_HitRate = apply_HitRate;                                         //명중률
            CurrentPlayer_Speed = apply_Speed;                                             //속도
            CurrentPlayer_Strength = apply_Strength;                                       //힘
            CurrentPlayer_StaminaRecoveryCount = apply_StaminaRecoveryCount;               //기력회복횟수
            CurrentPlayer_SkillRerollCount = apply_SkillRerollCount;                       //스킬리롤횟수
            CurrentPlayer_DefenseRate = apply_DefenseRate;                                 //방어율
            CurrentPlayer_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;           //방어 스킬 방어력 배율
        }
        else
        {
            CurrentEnemy_Hp = apply_Hp;                                                    //체력
            CurrentEnemy_Stamina = apply_Stamina;                                          //기력
            CurrentEnemy_AttackPower = apply_AttackPower;                                  //공격력
            CurrentEnemy_DefensePower = apply_DefensePower;                                //방어력
            CurrentEnemy_DefenseConstant = apply_DefenseConstant;                          //방어상수
            CurrentEnemy_Critical = apply_Critical;                                        //치명타율
            CurrentEnemy_CriticalDamageRate = apply_CriticalDamageRate;                    //치명률
            CurrentEnemy_HitRate = apply_HitRate;                                          //명중률
            CurrentEnemy_Speed = apply_Speed;                                              //속도
            CurrentEnemy_Strength = apply_Strength;                                        //힘
            CurrentEnemy_StaminaRecoveryCount = apply_StaminaRecoveryCount;                //기력회복횟수
            CurrentEnemy_SkillRerollCount = apply_SkillRerollCount;                        //스킬리롤횟수
            CurrentEnemy_DefenseRate = apply_DefenseRate;                                  //방어율
            CurrentEnemy_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;            //방어 스킬 방어력 배율
        }

        yield break;
    }
    IEnumerator RestoreEnemySkillEffect(ESkillEffectName skillEffectName)  // 효과 복원
    {
        // SkillName 으로 Data 찾아서 쓸거 찾아오고
        var data = Managers.Data.SkillEffectDic.Values.FirstOrDefault(d => d.EffectName == skillEffectName);
        EEffectTarget effectTarget;
        effectTarget = data.TargetType;

        float apply_Hp = 0;
        float apply_Stamina = 0;
        float apply_AttackPower = 0;
        float apply_DefensePower = 0;
        float apply_DefenseConstant = 0;
        float apply_Critical = 0;
        float apply_CriticalDamageRate = 0;
        float apply_HitRate = 0;
        float apply_Speed = 0;
        float apply_Strength = 0;
        float apply_StaminaRecoveryCount = 0;
        float apply_SkillRerollCount = 0;
        float apply_DefenseRate = 0;
        float apply_SkillDefenseMultiplier = 0;

        // 퍼센트 대응용
        float saved_Hp = 0;
        float saved_Stamina = 0;
        float saved_AttackPower = 0;
        float saved_DefensePower = 0;
        float saved_DefenseConstant = 0;
        float saved_Critical = 0;
        float saved_CriticalDamageRate = 0;
        float saved_HitRate = 0;
        float saved_Speed = 0;
        float saved_Strength = 0;
        float saved_StaminaRecoveryCount = 0;
        float saved_SkillRerollCount = 0;
        float saved_DefenseRate = 0;
        float saved_SkillDefenseMultiplier = 0;

        if (effectTarget == EEffectTarget.Self)
        {
            apply_Hp = CurrentEnemy_Hp;                                                   //체력
            apply_Stamina = CurrentEnemy_Stamina;                                         //기력
            apply_AttackPower = CurrentEnemy_AttackPower;                                 //공격력
            apply_DefensePower = CurrentEnemy_DefensePower;                               //방어력
            apply_DefenseConstant = CurrentEnemy_DefenseConstant;                         //방어상수
            apply_Critical = CurrentEnemy_Critical;                                       //치명타율
            apply_CriticalDamageRate = CurrentEnemy_CriticalDamageRate;                   //치명률
            apply_HitRate = CurrentEnemy_HitRate;                                         //명중률
            apply_Speed = CurrentEnemy_Speed;                                             //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentEnemy_StaminaRecoveryCount;               //기력회복횟수
            apply_SkillRerollCount = CurrentEnemy_SkillRerollCount;                       //스킬리롤횟수
            apply_DefenseRate = CurrentEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;           //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalEnemy_Hp;                                                   //체력
            saved_Stamina = TotalEnemy_Stamina;                                         //기력
            saved_AttackPower = TotalEnemy_AttackPower;                                 //공격력
            saved_DefensePower = TotalEnemy_DefensePower;                               //방어력
            saved_DefenseConstant = TotalEnemy_DefenseConstant;                         //방어상수
            saved_Critical = TotalEnemy_Critical;                                       //치명타율
            saved_CriticalDamageRate = TotalEnemy_CriticalDamageRate;                   //치명률
            saved_HitRate = TotalEnemy_HitRate;                                         //명중률
            saved_Speed = TotalEnemy_Speed;                                             //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalEnemy_StaminaRecoveryCount;               //기력회복횟수
            saved_SkillRerollCount = TotalEnemy_SkillRerollCount;                       //스킬리롤횟수
            saved_DefenseRate = TotalEnemy_DefenseRate;                                 //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentEnemy_SkillDefenseMultiplier;         //방어 스킬 사용시 방어 스킬 방어력 배율 
        }
        else
        {
            apply_Hp = CurrentPlayer_Hp;                                                  //체력
            apply_Stamina = CurrentPlayer_Stamina;                                        //기력
            apply_AttackPower = CurrentPlayer_AttackPower;                                //공격력
            apply_DefensePower = CurrentPlayer_DefensePower;                              //방어력
            apply_DefenseConstant = CurrentPlayer_DefenseConstant;                        //방어상수
            apply_Critical = CurrentPlayer_Critical;                                      //치명타율
            apply_CriticalDamageRate = CurrentPlayer_CriticalDamageRate;                  //치명률
            apply_HitRate = CurrentPlayer_HitRate;                                        //명중률
            apply_Speed = CurrentPlayer_Speed;                                            //속도
            apply_Strength = CurrentPlayer_Strength;                                      //힘
            apply_StaminaRecoveryCount = CurrentPlayer_StaminaRecoveryCount;              //기력회복횟수
            apply_SkillRerollCount = CurrentPlayer_SkillRerollCount;                      //스킬리롤횟수
            apply_DefenseRate = CurrentPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            apply_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;          //방어 스킬 사용시 방어 스킬 방어력 배율 

            //퍼센트 대응용
            saved_Hp = TotalPlayer_Hp;                                                  //체력
            saved_Stamina = TotalPlayer_Stamina;                                        //기력
            saved_AttackPower = TotalPlayer_AttackPower;                                //공격력
            saved_DefensePower = TotalPlayer_DefensePower;                              //방어력
            saved_DefenseConstant = TotalPlayer_DefenseConstant;                        //방어상수
            saved_Critical = TotalPlayer_Critical;                                      //치명타율
            saved_CriticalDamageRate = TotalPlayer_CriticalDamageRate;                  //치명률
            saved_HitRate = TotalPlayer_HitRate;                                        //명중률
            saved_Speed = TotalPlayer_Speed;                                            //속도
            saved_Strength = TotalPlayer_Strength;                                      //힘
            saved_StaminaRecoveryCount = TotalPlayer_StaminaRecoveryCount;              //기력회복횟수
            saved_SkillRerollCount = TotalPlayer_SkillRerollCount;                      //스킬리롤횟수
            saved_DefenseRate = TotalPlayer_DefenseRate;                                //방어율(Only계산값) 방어율 = 방어력/(방어력+방어상수) 
            saved_SkillDefenseMultiplier = CurrentPlayer_SkillDefenseMultiplier;        //방어 스킬 사용시 방어 스킬 방어력 배율 
        }

        EEffectStat effectStat = data.StatType;
        float applyEffectStatValue = 0;
        float savedEffectStatValue = 0;
        switch (effectStat)
        {
            case EEffectStat.None:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.HP:
                applyEffectStatValue = apply_Hp;
                savedEffectStatValue = saved_Hp;
                break;

            case EEffectStat.Stamina:
                applyEffectStatValue = apply_Stamina;
                savedEffectStatValue = saved_Stamina;
                break;

            case EEffectStat.AttackPower:
                applyEffectStatValue = apply_AttackPower;
                savedEffectStatValue = saved_AttackPower;
                break;

            case EEffectStat.DefensePower:
                applyEffectStatValue = apply_DefensePower;
                savedEffectStatValue = saved_DefensePower;
                break;

            case EEffectStat.CriticalRate:
                applyEffectStatValue = apply_Critical;
                savedEffectStatValue = saved_Critical;
                break;

            case EEffectStat.CriticalDamage:
                applyEffectStatValue = apply_CriticalDamageRate;
                savedEffectStatValue = saved_CriticalDamageRate;
                break;

            case EEffectStat.HitRate:
                applyEffectStatValue = apply_HitRate;
                savedEffectStatValue = saved_HitRate;
                break;

            case EEffectStat.Speed:
                applyEffectStatValue = apply_Speed;
                savedEffectStatValue = saved_Speed;
                break;

            case EEffectStat.ExternalPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.InnerPowerLevel:
                applyEffectStatValue = 0;
                savedEffectStatValue = 0;
                break;

            case EEffectStat.SkillRerollCount:
                applyEffectStatValue = apply_SkillRerollCount;
                savedEffectStatValue = saved_SkillRerollCount;
                break;

            case EEffectStat.StaminaRecoveryCount:
                applyEffectStatValue = apply_StaminaRecoveryCount;
                savedEffectStatValue = saved_StaminaRecoveryCount;
                break;
        }

        EEffectBaseStat effectBaseStat = data.BaseStatType;
        float applyEffectBaseStatValue = 0;

        switch (effectBaseStat)
        {
            case EEffectBaseStat.None:
                applyEffectBaseStatValue = 0;
                break;

            case EEffectBaseStat.AttackPower:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_AttackPower;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_AttackPower;
                }
                break;

            case EEffectBaseStat.Speed:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_Speed;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_Speed;
                }
                break;

            case EEffectBaseStat.Strength:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = TotalEnemy_Strength;
                }
                else
                {
                    applyEffectBaseStatValue = TotalPlayer_Strength;
                }
                break;

            case EEffectBaseStat.InnerPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;
            case EEffectBaseStat.ExternalPowerLevel:
                if (effectTarget == EEffectTarget.Self)
                {
                    applyEffectBaseStatValue = 0;
                }
                else
                {
                    applyEffectBaseStatValue = 0;
                }
                break;

        }

        // 타입별 효과 적용

        if (data.EffectType == EEffectType.Stat)
        {
            if (data.ValueType == EEffectValueType.Fixed)
            {
                applyEffectStatValue -= data.Value;
            }
            else if (data.ValueType == EEffectValueType.Percent)
            {
                applyEffectStatValue -= (savedEffectStatValue * data.Value);
            }
            else
            {
                applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            }
        }
        else if (data.EffectType == EEffectType.Damage)
        {
            //if (data.ValueType == EEffectValueType.Fixed)
            //{
            //    applyEffectStatValue -= data.Value;
            //}
            //else if (data.ValueType == EEffectValueType.Percent)
            //{
            //    applyEffectStatValue -= (savedEffectStatValue * data.Value);
            //}
            //else
            //{
            //    applyEffectStatValue -= applyEffectBaseStatValue * data.BaseRatio;
            //}
        }
        else if (data.EffectType == EEffectType.Heal)
        {
            //    if (data.ValueType == EEffectValueType.Fixed)
            //    {
            //        applyEffectStatValue += data.Value;
            //    }
            //    else if (data.ValueType == EEffectValueType.Percent)
            //    {
            //        applyEffectStatValue += (savedEffectStatValue * data.Value);
            //    }
            //    else
            //    {
            //        applyEffectStatValue += applyEffectBaseStatValue * data.BaseRatio;
            //    }
        }

        //switch (skillEffectName)
        //{
        //    case ESkillEffectName.None:
        //        {
        //            // 아무 효과 없음
        //            break;
        //        }
        //    case ESkillEffectName.Careless:
        //        {
        //            // 방심 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Opening:
        //        {
        //            // 빈틈 효과
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefUp:
        //        {
        //            // 방어 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.AtkUp:
        //        {
        //            // 공격 강화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.Focus:
        //        {
        //            // 집중
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue += data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue += (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.DefDown:
        //        {
        //            // 방어 약화
        //            if (data.ValueType == EEffectValueType.Fixed)
        //            {
        //                applyEffectStatValue -= data.Value;
        //            }
        //            else if (data.ValueType == EEffectValueType.Percent)
        //            {
        //                applyEffectStatValue -= (savedEffectStatValue * data.Value);
        //            }
        //            break;
        //        }
        //    case ESkillEffectName.ExtraDamage:
        //        {
        //            // 추가 피해
        //            break;
        //        }
        //    case ESkillEffectName.DoT:
        //        {
        //            // 지속 피해
        //            break;
        //        }
        //    case ESkillEffectName.Heal:
        //        {
        //            // 회복
        //            break;
        //        }
        //    case ESkillEffectName.Bleed:
        //        {
        //            // 출혈
        //            break;
        //        }
        //    case ESkillEffectName.Poison:
        //        {
        //            // 중독
        //            break;
        //        }
        //    case ESkillEffectName.PhysicalAtkUp:
        //        {
        //            // 외공강화
        //            break;
        //        }
        //    case ESkillEffectName.MagicalAtkUp:
        //        {
        //            // 내공강화
        //            break;
        //        }
        //    case ESkillEffectName.InternalInjury:
        //        {
        //            // 내상
        //            break;
        //        }
        //    case ESkillEffectName.ExternalInjury:
        //        {
        //            // 외상
        //            break;
        //        }
        //    case ESkillEffectName.Exhaustion:
        //        {
        //            // 탈진
        //            break;
        //        }
        //    case ESkillEffectName.Insight:
        //        {
        //            // 간파
        //            break;
        //        }
        //    case ESkillEffectName.Overwhelm:
        //        {
        //            // 압도
        //            break;
        //        }
        //    case ESkillEffectName.RapidStrike:
        //        {
        //            // 속공 피해
        //            break;
        //        }
        //    case ESkillEffectName.ShockDamage:
        //        {
        //            // 충격 피해
        //            break;
        //        }
        //    case ESkillEffectName.Suppress:
        //        {
        //            // 제압
        //            break;
        //        }
        //    case ESkillEffectName.Disable:
        //        {
        //            // 무력화
        //            break;
        //        }
        //    case ESkillEffectName.Confusion:
        //        {
        //            // 혼란
        //            break;
        //        }
        //    case ESkillEffectName.Stiffness:
        //        {
        //            // 경직
        //            break;
        //        }
        //    case ESkillEffectName.Bind:
        //        {
        //            // 속박
        //            break;
        //        }
        //    case ESkillEffectName.AtkDown:
        //        {
        //            // 공격 약화
        //            break;
        //        }
        //    case ESkillEffectName.Slow:
        //        {
        //            // 둔화
        //            break;
        //        }
        //    case ESkillEffectName.Regeneration:
        //        {
        //            // 재생
        //            break;
        //        }
        //    case ESkillEffectName.Stealth:
        //        {
        //            // 은신
        //            break;
        //        }
        //    case ESkillEffectName.QiBoost:
        //        {
        //            // 강기
        //            break;
        //        }
        //    case ESkillEffectName.Rage:
        //        {
        //            // 분노
        //            break;
        //        }
        //    case ESkillEffectName.Haste:
        //        {
        //            // 가속
        //            break;
        //        }
        //    case ESkillEffectName.SwiftMove:
        //        {
        //            // 속행
        //            break;
        //        }
        //    case ESkillEffectName.HeavyStrike:
        //        {
        //            // 강타
        //            break;
        //        }
        //    case ESkillEffectName.Restrain:
        //        {
        //            // 구속
        //            break;
        //        }
        //    default:
        //        {
        //            Debug.Log($"알 수 없는 스킬 효과: {skillEffectName}");
        //            break;
        //        }
        //}


        if (effectTarget == EEffectTarget.Self)
        {
            BattleText = ColorDefine.DarkKhaki + "적에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
                ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }
        else
        {
            BattleText = ColorDefine.DarkKhaki + "플레이어에게 효과발생 : " + "\r\n" + ColorDefine.Reset +
    ColorDefine.DarkSlateBlue + $"{skillEffectName.GetDescription()}" + ColorDefine.Reset;
        }

        if (effectTarget == EEffectTarget.Self)
        {
            CurrentEnemy_Hp = apply_Hp;                                                    //체력
            CurrentEnemy_Stamina = apply_Stamina;                                          //기력
            CurrentEnemy_AttackPower = apply_AttackPower;                                  //공격력
            CurrentEnemy_DefensePower = apply_DefensePower;                                //방어력
            CurrentEnemy_DefenseConstant = apply_DefenseConstant;                          //방어상수
            CurrentEnemy_Critical = apply_Critical;                                        //치명타율
            CurrentEnemy_CriticalDamageRate = apply_CriticalDamageRate;                    //치명률
            CurrentEnemy_HitRate = apply_HitRate;                                          //명중률
            CurrentEnemy_Speed = apply_Speed;                                              //속도
            CurrentEnemy_Strength = apply_Strength;                                        //힘
            CurrentEnemy_StaminaRecoveryCount = apply_StaminaRecoveryCount;                //기력회복횟수
            CurrentEnemy_SkillRerollCount = apply_SkillRerollCount;                        //스킬리롤횟수
            CurrentEnemy_DefenseRate = apply_DefenseRate;                                  //방어율
            CurrentEnemy_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;            //방어 스킬 방어력 배율
        }
        else
        {
            CurrentPlayer_Hp = apply_Hp;                                                   //체력
            CurrentPlayer_Stamina = apply_Stamina;                                         //기력
            CurrentPlayer_AttackPower = apply_AttackPower;                                 //공격력
            CurrentPlayer_DefensePower = apply_DefensePower;                               //방어력
            CurrentPlayer_DefenseConstant = apply_DefenseConstant;                         //방어상수
            CurrentPlayer_Critical = apply_Critical;                                       //치명타율
            CurrentPlayer_CriticalDamageRate = apply_CriticalDamageRate;                   //치명률
            CurrentPlayer_HitRate = apply_HitRate;                                         //명중률
            CurrentPlayer_Speed = apply_Speed;                                             //속도
            CurrentPlayer_Strength = apply_Strength;                                       //힘
            CurrentPlayer_StaminaRecoveryCount = apply_StaminaRecoveryCount;               //기력회복횟수
            CurrentPlayer_SkillRerollCount = apply_SkillRerollCount;                       //스킬리롤횟수
            CurrentPlayer_DefenseRate = apply_DefenseRate;                                 //방어율
            CurrentPlayer_SkillDefenseMultiplier = apply_SkillDefenseMultiplier;           //방어 스킬 방어력 배율
        }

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
