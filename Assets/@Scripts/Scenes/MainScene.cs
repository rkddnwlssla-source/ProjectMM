using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Define;

public class MainScene : BaseScene
{
    UI_MainScene UI_MainScene;
    public static int MainStoryNum;                         // 게임실행중 갖고있을 MainStoryNum (0번부터 순차적으로 시작 )  0,1,2,3,4,5~

    public Data.ScenarioData ScenarioData;                  //Data 참조용
    public Data.StoryEffectData StoryEffectData;            //Data 참조용

    private int StoryMainNum;                               //현재 진행할 메인 StoryNum  = StoryID
    private int StoryState;                                 //현재 스토리 진행 상태
    private int StorySelectNum;                             //플레이어가 select 한 번호
    private int MainUIImageState;
    private bool isStoryTyping;                             // 현재 스토리 타이핑되고있는지
    private float StoryDelayTime;                           // 스토리 나오고 다음 클릭 가능 까지 Delay , 약 1sec 예상
    private bool StoryBoxClick;                             // 스토리 나오는데 클릭이나 터치되면 스킵용도
    private bool isAlwaysClickOn;                           // 텍스트 타이핑 없이 항상 나오는지 -> 환경 설정 옵션 처리 예정
    private int oldStoryState;                              // StoryState 상태 저장용(상태 바꼈을때만 진입용)
    private bool isNameWriting;                             // 이름 입력중 인지
    private bool isNameWriteComplete;                       // 이름 입력완료 인지
    private bool isStorySelecting;                          // 스토리 선택중 인지
    private bool isStorySelectComplete;                     // 스토리 선택 완료인지
    private bool isTutorial;                                // 듀토리얼 진행중 인지
    private bool isTutorialEnd;                             // 듀토리얼 진행 완료인지
    private bool isTutorialButtonClick;                     // 듀토리얼 진행 버튼 클릭
    private bool isTutorialCanClick;                        // 듀토리얼 진행 버튼 클릭 가능한지
    private bool FirstTutorialComplete;                     // 처음 필수 듀토리얼 완료 후 본게임 진입
    private bool isTextBoxEffectRunning;                    // 대화창 클릭 대기 중인지, 반복실행 방지용
    private bool firstTutorialSkip;                         // 초기듀토리얼 스킵




    private bool ScenarioLoadCheck;                         // Json 파일 불러왔는지 check
    private bool StoryEffectLoadCheck;                      // Json 파일 불러왔는지 check
    private int CurrentScenarioDataNum;                     // 현재 ScenarioDataNum (0~)
    private int CurrentScenarioNum;                         // 현재 ScenarioNum
    private int CurrentStoryNum;                            // 현재 StoryNum
    private int CurrentYear;                                // 현재 년도
    private int CurrentMonth;                               // 현재 월

    public RectTransform StoryTextBoxRect;                  // Text의 RectTransform

    //Player관련
    Player PlayerObject;                                    // 게임 내내 사용될 PlayerObject 단일 객채

    //Total은 최대 체력 개념

    private float TotalPlayer_Hp;                           //체력=체력기본값*(체력성장값)^(공력-2)
    private float TotalPlayer_Stamina;                      //기력=에너지기본값+에너지성장값*(외공레벨-1)
    private float TotalPlayer_AttackPower;                  //공격력=공격력기본값+공격력성장값*(공력-2)
    private float TotalPlayer_DefensePower;                 //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    private float TotalPlayer_DefenseConstant;              //방어상수    방어율 = 방어력/(방어력+방어상수) 
    private float TotalPlayer_StaminaRecoveryCount;         //기력회복횟수     내공레벨에따라 기력회복횟수값 다르게 33 44 555 6 77
    private float TotalPlayer_Critical;                     //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    private float TotalPlayer_CriticalDamageRate;           //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    private float TotalPlayer_HitRate;                      //명중률
    private float TotalPlayer_Speed;                        //속도
    private float TotalPlayer_Strength;                     //힘


    //Current는 현재 체력 개념

    private float CurrentPlayer_Hp;                         //체력
    private float CurrentPlayer_Stamina;                    //기력
    private float CurrentPlayer_AttackPower;                //공격력
    private float CurrentPlayer_DefensePower;               //방어력
    private float CurrentPlayer_DefenseConstant;            //방어상수
    private float CurrentPlayer_StaminaRecoveryCount;       //기력회복횟수     
    private float CurrentPlayer_Critical;                   //치명타율
    private float CurrentPlayer_CriticalDamageRate;         //치명률
    private float CurrentPlayer_HitRate;                    //명중률
    private float CurrentPlayer_Speed;                      //속도
    private float CurrentPlayer_Strength;                   //힘





    private bool playerInitOK;
    private int oldCurrentScenarioDataNum;         //  DataNum 기억용
    private int oldPortraitIDLeft;                 //  DataNum 기억용
    private int oldPortraitIDRight;                //  DataNum 기억용

    enum MainSceneState         // MainScene 현재 상태
    {
        Idle = 0,               // 초기 Load 전 상태
        Standby = 5,            // 행동 대기 상태
        Lobby = 10,             // 로비 대기 상태
        QuestBoard = 20,        // 의뢰 진입
        Inn = 30,               // 객잔 진입
        MainStory = 40,         // Main 스토리 진입
        EnterSubAction = 50,    // 일반 행동 진입
        StoryStart = 100,       // 대화 진행중
        StoryRunning = 101,     // 대화 진행중
        StoryEffectWait = 102,  // 대화창 클릭후 효과 대기
        NeedStoryClick = 110,   // 대화창 클릭시 다음 효과 선택
        StorySelect = 300,      // 선택지 골라야 되는 상태
        BattleState = 400,      // 전투 Scene 진입
    }

    enum MainNaviPanelName  // 하단 네비바 클릭시 UI 변경 목적으로 설정 
    {
        Store = 0,
        Map,
        Inventory,
        Status,
        Training,
    }

    enum PopUp_Status_HeaderPanelName
    {
        PlayerStatus = 0,
        PlayerSkill,
    }
    enum PopUp_Training_HeaderPanelName  // Story흐름에 따라 Image 변경, UI 변경 목적으로 설정 
    {
        PlayerRealmTraining = 0,    // 경지 수련
        PlayerPowerTraining,        // 공력 수련
        PlayerSkillTraining,        // 스킬 수련
    }

    enum ClickEffectNum     // 대화창 클릭시 발생효과
    {
        NextStoryStart = 1,                 // 다음 대화 시작
        StoryEnd = 2,                       // 대화 종료
        BattleStart = 3,                    // 전투 발생

        ChangeCurrency = 5,                 // 재화 변동
        GainItem = 6,                       // 아이템 획득

        ChangeFavorability = 8,             // 우호도 변동
        ChangeReputation = 9,               // 명성 변동
        RunTutorial = 10,                   // 듀토리얼 진행
        GainTitle = 11,                     // 칭호 획득
        ChangeMood = 13,                    // 기분 변동
        MultiEffect = 20,                   // 다중 변동



        SpecialEvent_ItemRange = 30,        // 특이이벤트 - 범위 내 아이템 획득
        SpecialEvent_ItemRandom = 31,       // 특이이벤트 - 후보 중 랜덤 아이템 획득
        SpecialEvent_SkillBookRange = 32,   // 특이이벤트 - 범위 내 무공서 획득
        SpecialEvent_SetPlayerName = 33,    // 특이이벤트 - 플레이어 이름 설정
        SpecialEvent_SkillBookByGrade = 34  // 특이이벤트 - 특정 등급 무공서 랜덤 획득



        //        EffectNo    이펙트 내용
        //1	    다음 대화 시작
        //2	    대화 종료
        //3	    선택지 발생
        //4	    전투 발생
        //5	    재화 변동
        //6	    무공서 획득
        //7	    음식 획득
        //8	    우호도 변동
        //9	    명성 변동
        //10	듀토리얼 진행
        //11	칭호 획득
        //12	시나리오 진행
        //13	기분 변동
        //14	아이템 획득
        //15	플레이어 이름 설정

    }

    #region ScenarioData // 신버전 2025.05~
    private int ScenarioDataTemplateID { get; set; }   // 소스내부 전역구분 MainScenarioData.DataTemplateID -> 10001번부터 순차적으로 시작, SubSecenarioData.DataTemplateID -> 20001번부터 순차적으로 시작
    private int[] ScenarioSN { get; set; }   // 메인 서브 구분자 (에필로그 = 0, main = 1, sub = 2)
    private int[] RelCharacterID { get; set; }   // 관계 인물ID(Default 0 관계 없음, 숫자 101~199, 101=수상한 노인, 102=, 103=... ) / 우호도
    private int[] RelClanID { get; set; }   // 관계 문파ID(Default 0 관계 없음, 숫자 201~199, 201=, 202=, 203=... ) / 우호도 및 명성
    private int[] StoryYear { get; set; }   // 스토리 발생 년도(1115~1130)
    private int[] StroyMonth { get; set; }   // 스토리 발생 달(01~12)
    private int[] ScenarioID { get; set; }   // 기획자가 Scenario구분하기 위한 ID - 4자리 고정, 숫자(1~9(시나리오 구분)+ 01~99(시나리오 진행도) + 1~9(시나리오 가지))
    private int[] StoryID { get; set; }   // 기획자가 Story구분하기 위한 ID - 1 ~ 999
    private string[] StoryName { get; set; }   // 스토리 명칭(부제)
    private string[] StoryDetail { get; set; }   // 스토리 내용
    private string[] Choices1 { get; set; }   // (Default 0 일시 아무것도 안뜸)1번째 선택지 내용
    private string[] Choices2 { get; set; }   // (Default 0 일시 아무것도 안뜸)2번째 선택지 내용
    private string[] Choices3 { get; set; }   // (Default 0 일시 아무것도 안뜸)3번째 선택지 내용
    private int[] ChoiceEffectID1 { get; set; }   // (Default 0=효과 없음) 1번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
    private int[] ChoiceEffectID2 { get; set; }   // (Default 0=효과 없음) 2번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
    private int[] ChoiceEffectID3 { get; set; }   // (Default 0=효과 없음) 3번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
    private int[] NextStoryID0 { get; set; }   // (Default 0)선택지 없을시 진행될 StoryID
    private int[] NextStoryID1 { get; set; }   // 선택지 1번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
    private int[] NextStoryID2 { get; set; }   // 선택지 2번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
    private int[] NextStoryID3 { get; set; }   // 선택지 3번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
    private int[] SpeackerID { get; set; }   // (Default 0=시스템) 인물 ID 1001~1999, 1001=Player , 1002=, 1003= )		-> 인물ID 와 초상화ID 는 같이 가져가는게 좋을듯(전체ID가 아님, 추후 Speaker =011, PortraitID =021 이런식으로, 수상한노인초상화=055, 011055, 021055 이렇게 가져가는게 맞을듯)
    private int[] PortraitID { get; set; }    // (Default 0=초상화 없음) 초상화 ID 1001~1999, 1001=Player, 1002=, 1003= )
    private int[] BackgroundID { get; set; }    // 대화 중 나오는 배경화면 1=서화루, 2=저잣거리
    private int[] ClickEffectID { get; set; }    // 대화창 클릭시 발생되는 효과, 0 = 다음대화시작, 1 = 대화종료, 2 =선택지 발생, 3 = 전투발생 ,11 = 플레이어이름입력, 필요시 추가

    #endregion

    #region StoryEventData // 신버전 2025.05~

    private int StoryEventDataTemplateID { get; set; }       // 소스내부 전역구분용, EventData.DataTemplateID -> 20001번부터 순차적으로 시작 
    private int EventID { get; set; }              // 기획자가 Story구분하기 위한 ID (최소 3자리 생각중) -> 영문 + 숫자 
    private string EventName { get; set; }         // 이벤트 명칭(부제 -> 흉, 길, 대길)
    private string EventDetail { get; set; }       // 이벤트 내용
    private int EventEffectNo { get; set; }        // 이벤트 발생 효과(1 = 수련 효과 50% 증가, 2 =의뢰 보상 50% 증가, 3 =수련 효과 100% 증가, 4=의뢰 보상 100% 증가, 5 = 수련 효과 50% 감소, 6 = 의뢰 보상 50% 감소, 7 = 금전 획득, 10=수련효과 50%증가&의뢰 보상 50%증가... ~ 999)


    #endregion

    #region StoryEffectData // 신버전 2025.05~
    private int[] StoryEffectDataTemplateID { get; set; }       // 소스내부 전역구분용, EffectData.DataTemplateID -> 30001번부터 순차적으로 시작
    private int[] EffectID { get; set; }             // Effect 구분 위한 ID(1~999)
    private int[] EffectNo1 { get; set; }            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
    private int[] EffectValueNo1 { get; set; }       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
    private int[] EffectNo2 { get; set; }            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
    private int[] EffectValueNo2 { get; set; }       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
    private int[] EffectNo3 { get; set; }            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
    private int[] EffectValueNo3 { get; set; }       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
    private int[] EffectNo4 { get; set; }            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
    private int[] EffectValueNo4 { get; set; }       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
    private int[] EffectNo5 { get; set; }            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
    private int[] EffectValueNo5 { get; set; }       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)


    #endregion
    #region ScenarioSelectData // 신버전 2025.05~
    private int ScenarioSelectDataTemplateID { get; set; }       // 소스내부 전역구분 MainScenarioData.DataTemplateID -> 10001번부터 순차적으로 시작, SubSecenarioData.DataTemplateID -> 20001번부터 순차적으로 시작
    private int CurrentScenarioID1 { get; set; }   // 현재 ScenarioID, ScenarioDataSelect Templete 마다 고유하게 1개의 number만 존재
    private int NextScenarioID1 { get; set; }      // 명성 우호도 동시만족시 진입되는 시나리오ID
    private int NextScenarioID2 { get; set; }      // 명성 우호도 만족 안될시 진입되는 시나리오ID
    private int FriendshipCheck { get; set; }      // (Dafault 0 일시 우호도 상관 없는 스토리) 일정 우호도 도달 체크,
    private int ReputationCheck { get; set; }      // (Default 0 일시 명성 상관 없는 스토리)일정 명성 도달 체크 
    #endregion



    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        Application.targetFrameRate = 60; // 프레임 고정

        SceneType = EScene.MainScene;

        CameraController camera = Camera.main.GetOrAddComponent<CameraController>();

        return true;
    }

    private void Start()
    {
        if (UI_MainScene == null)
        {
            UI_MainScene = GameObject.Find("@UI_MainScene").GetComponent<UI_MainScene>();
        }
        StartCoroutine(ScenarioLoad());
        StartCoroutine(StoryEffectLoad());
        UIInit();
        UIEventBind();
        g.LoadAll();
        LoadStatus();
        ParamSet();
        if (!PlayerInit())
        {
            System.Console.WriteLine("PlayerInit NG");
        }
    }

    private void Update()
    {
        // 초반 loading 1회 완료후 진행
        if (ScenarioLoadCheck)
        {
            StoryMainImageLoad();
            switch ((int)StoryState)
            {
                case (int)MainSceneState.Idle:
                    break;
                case (int)MainSceneState.Standby:
                    StartCoroutine(LobbyStart());
                    break;
                case (int)MainSceneState.Lobby:
                    break;
                case (int)MainSceneState.StoryStart:
                    //스토리 시작
                    StoryState = (int)MainSceneState.StoryRunning;

                    StartCoroutine(StoryPortraitImageLoad());
                    StartCoroutine(ScenarioStart());
                    break;
                case (int)MainSceneState.StoryRunning:
                    if (isStoryTyping)
                    {
                        //StoryTyping 중에는 진입 불가
                    }
                    else
                    {
                        if (!isTextBoxEffectRunning)
                        {
                            isTextBoxEffectRunning = true;
                            StartCoroutine(StoryTextWaitDisplay());
                        }
                        if (StoryBoxClick)
                        {
                            StoryState = (int)MainSceneState.StoryEffectWait;
                            StoryBoxClick = false;
                        }
                    }
                    break;
                case (int)MainSceneState.StorySelect:
                    if (!isStorySelecting)
                    {
                        StorySelect();
                    }
                    if (isStorySelectComplete)
                    {
                        StorySelect();
                    }
                    break;
                case (int)MainSceneState.StoryEffectWait:
                    int clickEffectNum = 0;
                    if (ClickEffectID[CurrentScenarioDataNum].ToString().Length <= 4)
                    {
                        clickEffectNum = int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(0, 1));
                    }
                    else
                    {
                        clickEffectNum = int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(0, 2));
                    }

                    switch (clickEffectNum)
                    {
                        case (int)ClickEffectNum.NextStoryStart:
                            NextStoryMove();
                            break;
                        case (int)ClickEffectNum.StoryEnd:
                            StoryEnd();
                            break;
                        //case (int)ClickEffectNum.StorySelect:
                        //    if (!isStorySelecting)
                        //    {
                        //        StorySelect();
                        //    }
                        //    if (isStorySelectComplete)
                        //    {
                        //        StorySelect();
                        //    }
                        //    break;
                        case (int)ClickEffectNum.RunTutorial:
                            if (!isTutorial)
                            {
                                StartCoroutine(ReadyTutorial());
                            }
                            if (isTutorialEnd)
                            {
                                StartCoroutine(ReadyTutorial());
                            }
                            break;
                        case (int)ClickEffectNum.SpecialEvent_SetPlayerName:
                            if (!isNameWriting)
                            {
                                StartCoroutine(PlayerNameWrite());
                            }
                            if (isNameWriteComplete)
                            {
                                StartCoroutine(PlayerNameWrite());
                            }
                            break;

                    }
                    break;
                case (int)MainSceneState.BattleState:
                    //값들 저장 및 초기화 시키고 배틀 Scene으로 이동시키기
                    Managers.Game.SavedMainStoryNum = StoryMainNum;

                    Managers.Scene.LoadScene(EScene.BattleScene);
                    break;
            }

            StoryBoxClick = false;

            // CurrentScenarioDataNum 바뀔때만 1회 진입
            if (oldCurrentScenarioDataNum != CurrentScenarioDataNum)
            {
                oldCurrentScenarioDataNum = CurrentScenarioDataNum;
                StartCoroutine(AdditionalEvent());
            }
        }

    }
    IEnumerator AdditionalEvent()   // 스토리 진행도에 따라 예외적으로 발생하는 1회성 이벤트
    {
        // 맨처음 주인공 백그라운드로 등장
        if (StoryID[CurrentScenarioDataNum] == 101102)
        {
            GameObject backGroundIPlayerImagePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundIPlayerImagePanel);
            UnityEngine.UI.Image image = backGroundIPlayerImagePanel.GetComponent<UnityEngine.UI.Image>();
            StartCoroutine(image.FadeOutImage(0.1f));
            backGroundIPlayerImagePanel.SetActive(true);
            StartCoroutine(image.FadeInImage(1f));
        }

        //저잣거리 나설때 backgroundplayerImage 종료
        if (StoryID[CurrentScenarioDataNum] == 102101)
        {
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundIPlayerImagePanel).SetActive(false);
        }

        // Portrati 처음 나올때 StoryPanel 위치 조절
        if (StoryID[CurrentScenarioDataNum] == 102102)
        {
            GameObject storyPanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryPanel);
            GameObject storyScrollViewPanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryScrollViewPanel);

            // Image 컴포넌트 가져오기
            UnityEngine.UI.Image image = storyScrollViewPanel.GetComponent<UnityEngine.UI.Image>();
            if (image == null)
            {
                Debug.LogWarning("StoryPanel에 Image 컴포넌트가 없습니다.");
                yield break;
            }

            // Fade Out
            StartCoroutine(image.FadeOutImage(0.5f));

            // 위치 조정
            StartCoroutine(storyPanel.MoveRect(0, 400, 1f));

            yield return new WaitForSeconds(0.5f);

            StartCoroutine(image.FadeInImage(0.5f));

        }
        yield break;

    }
    public void NextStoryMove() //다음 스토리 이동
    {
        CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID0[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
        StoryState = (int)MainSceneState.StoryStart;
    }
    public void StoryEnd() //스토리 종료
    {
        CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID0[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
        StoryState = (int)MainSceneState.Idle;
    }
    public void StorySelect() // 선택지 선택
    {
        if (!isStorySelecting)
        {
            isStorySelecting = true;

            //선택지 존재시 선택지 띄우기
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanelBox).SetActive(true);

            if (Choices1[CurrentScenarioDataNum] != "0")
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel1).SetActive(true);
                UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText1).text = Choices1[CurrentScenarioDataNum];
            }
            if (Choices2[CurrentScenarioDataNum] != "0")
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel2).SetActive(true);
                UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText2).text = Choices2[CurrentScenarioDataNum];
            }
            if (Choices3[CurrentScenarioDataNum] != "0")
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel3).SetActive(true);
                UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText3).text = Choices3[CurrentScenarioDataNum];
            }
        }
        if (isStorySelectComplete)
        {
            isStorySelectComplete = false;
            isStorySelecting = false;
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel1).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel2).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel3).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanelBox).SetActive(false);
            if (StorySelectNum == 1)  //1번 선택지
            {
                CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID1[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
            }
            else if (StorySelectNum == 2)//2번 선택지
            {
                CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID2[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
            }
            else if (StorySelectNum == 3)//3번 선택지
            {
                CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID3[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
            }
            StoryState = (int)MainSceneState.StoryStart;
        }
    }
    // UI에서 스토리 선택 클릭 이벤트
    public void StorySelectClick()
    {
        GameObject clickObject = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.transform.parent.gameObject;
        int effectID = 0;

        if (clickObject == UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel1))  //1번 선택지
        {
            StorySelectNum = 1;
            effectID = ChoiceEffectID1[CurrentScenarioDataNum];
        }
        else if (clickObject == UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel2))//2번 선택지
        {
            StorySelectNum = 2;
            effectID = ChoiceEffectID2[CurrentScenarioDataNum];
        }
        else if (clickObject == UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel3))//3번 선택지
        {
            StorySelectNum = 3;
            effectID = ChoiceEffectID3[CurrentScenarioDataNum];
        }
        else
        {
            StorySelectNum = 10; // error
            return;
        }

        StartCoroutine(ChoiceEffectRun(effectID));

        isStorySelectComplete = true;
    }
    IEnumerator ChoiceEffectRun(int effectNum) // 선택 Effect 발동
    {
        int choiceEffectNum = 0;
        if (effectNum.ToString().Length <= 4)
        {
            choiceEffectNum = int.Parse(effectNum.ToString().Substring(0, 1));
        }
        else
        {
            choiceEffectNum = int.Parse(effectNum.ToString().Substring(0, 2));
        }

        switch (choiceEffectNum)
        {
            case (int)ClickEffectNum.NextStoryStart:
                break;
            case (int)ClickEffectNum.StoryEnd:
                break;
            case (int)ClickEffectNum.BattleStart:
                break;
            case (int)ClickEffectNum.ChangeCurrency:
                break;
            case (int)ClickEffectNum.GainItem:

                //int itemID = EffectValueNo1[0];
                int itemID = int.Parse(effectNum.ToString().Substring(choiceEffectNum.ToString().Length, effectNum.ToString().Length - choiceEffectNum.ToString().Length));
                GameObject item = Managers.Resource.GetItemPrefab(itemID);
                Managers.Inventory.AddItem(item);
                break;
            case (int)ClickEffectNum.ChangeFavorability:
                break;
            case (int)ClickEffectNum.ChangeReputation:
                break;
            case (int)ClickEffectNum.RunTutorial:
                break;
            case (int)ClickEffectNum.GainTitle:
                break;
            case (int)ClickEffectNum.ChangeMood:
                break;
            case (int)ClickEffectNum.MultiEffect:
                break;
            case (int)ClickEffectNum.SpecialEvent_ItemRange:
                break;
        }


        //NextStoryStart = 1,                 // 다음 대화 시작
        //StoryEnd = 2,                       // 대화 종료
        //BattleStart = 3,                    // 전투 발생

        //ChangeCurrency = 5,                 // 재화 변동
        //GainItem = 6,                       // 아이템 획득

        //ChangeFavorability = 8,             // 우호도 변동
        //ChangeReputation = 9,               // 명성 변동
        //RunTutorial = 10,                   // 듀토리얼 진행
        //GainTitle = 11,                     // 칭호 획득
        //ChangeMood = 13,                    // 기분 변동
        //MultiEffect = 20,                   // 다중 변동


        //SpecialEvent_ItemRange = 30,        // 특이이벤트 - 범위 내 아이템 획득
        //SpecialEvent_ItemRandom = 31,       // 특이이벤트 - 후보 중 랜덤 아이템 획득
        //SpecialEvent_SkillBookRange = 32,   // 특이이벤트 - 범위 내 무공서 획득
        //SpecialEvent_SetPlayerName = 33,    // 특이이벤트 - 플레이어 이름 설정
        //SpecialEvent_SkillBookByGrade = 34  // 특이이벤트 - 특정 등급 무공서 랜덤 획득

        yield break;
    }
    IEnumerator PlayerNameWrite() // 플레이어 이름 입력
    {
        if (!isNameWriting)
        {
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);
            isNameWriting = true;
            // 이름 입력 팝업 
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerNameWritePanel).SetActive(true);
        }
        if (isNameWriteComplete)
        {
            isNameWriteComplete = false;
            //이름 입력 완료시
            CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID0[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
            StoryState = (int)MainSceneState.StoryStart;
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerNameWritePanel).SetActive(false);
        }
        yield break;
    }

    IEnumerator ReadyTutorial() // 듀토리얼 준비 혹은 다음 스토리 준비
    {
        if (!isTutorial)
        {
            PopupClear();
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
            UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText).text = "Tutorial " + int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(ClickEffectID[CurrentScenarioDataNum].ToString().Length - 2, 2));
            if (int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(ClickEffectID[CurrentScenarioDataNum].ToString().Length - 2, 2)) == 13)
            {
                FirstTutorialComplete = true;
            }
            isTutorial = true;
            int tutorialNum = int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(ClickEffectID[CurrentScenarioDataNum].ToString().Length - 2, 2));
            StartCoroutine(RunTutorial(tutorialNum));

            yield break;
        }
        if (isTutorialEnd)
        {
            isTutorial = false;
            isTutorialEnd = false;

            int tutorialNum = int.Parse(ClickEffectID[CurrentScenarioDataNum].ToString().Substring(ClickEffectID[CurrentScenarioDataNum].ToString().Length - 2, 2));
            //StartCoroutine(TutorialEffect(tutorialNum));


            //특정 듀토리얼 클리어시 본게임 진입
            if (FirstTutorialComplete)
            {
                //CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID0[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
                StoryState = (int)MainSceneState.Standby;
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(false);
            }
            else
            {
                CurrentScenarioDataNum = (Managers.Data.ScenarioDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(NextStoryID0[CurrentScenarioDataNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;
                StoryState = (int)MainSceneState.StoryStart;
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(false);
            }

        }
        yield break;
    }
    IEnumerator RunTutorial(int tutorialNum) // 듀토리얼 진행
    {
        switch (tutorialNum)
        {
            case 1:
                StartCoroutine(RunTutorial_1());
                break;
            case 2:
                StartCoroutine(RunTutorial_1());
                break;
            case 3:
                StartCoroutine(RunTutorial_2());
                break;
            case 4:
                StartCoroutine(RunTutorial_3());
                break;
            case 5:
                StartCoroutine(RunTutorial_4(5));
                break;
            case 6:
                StartCoroutine(RunTutorial_4(6));
                break;
            case 7:
                StartCoroutine(RunTutorial_5());
                break;
            case 8:
                StartCoroutine(RunTutorial_5());
                break;

        }

        yield break;
    }

    IEnumerator RunTutorial_1() //무공 듀토리얼
    {
        Text tutorialText = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText);

        GameObject highlight1 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1);
        GameObject highlight2 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2);
        GameObject clickButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton);

        RectTransform highlightRect1 = highlight1.GetComponent<RectTransform>();
        RectTransform highlightRect2 = highlight2.GetComponent<RectTransform>();
        RectTransform clickButtonRect = clickButton.GetComponent<RectTransform>();

        RectTransform InventoryMainNaviRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerInventoryButton).GetComponent<RectTransform>();
        RectTransform InventorySlot1Rect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1).GetComponent<RectTransform>();

        string[] infoTexts = new string[]
        {
        "[이제부터 무공을 사용할 수 있습니다.]",
        "[하단에 소지품을 클릭해 보세요.]",
        "[얻은 무공서를 사용해 보세요.]",
        $"[{Managers.Inventory.GetPrefab(0).GetComponent<Item>().itemName}을 습득했습니다.]",
        "[무공서는 크게 내공심법서, 보법서, 무술서로 나뉩니다.]",
        "[같은 계열의 심법, 보법, 무술 사용 시 추가 효과를 얻을 수 있습니다.]",
        "[심법은 한가지만 활성화 시킬 수 있습니다.]",
        "[무림에 첫 발을 들인 걸 축하합니다. 당신의 여정에 행운이 가득하길.]"
        };

        for (int i = 0; i < infoTexts.Length; i++)
        {
            if (i == 1) // 두 번째
            {
                //인벤토리 잠금오픈
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock3Panel).SetActive(false);
                StartCoroutine(InventoryUIUpdate());

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(InventoryMainNaviRect, clickButtonRect);
                CopyRectTransformAccurate(InventoryMainNaviRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(InventoryMainNaviRect.sizeDelta.x, InventoryMainNaviRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(InventoryMainNaviRect.sizeDelta.x, InventoryMainNaviRect.sizeDelta.y);
            }
            else if (i == 2) // 세 번째
            {
                StartCoroutine(MainNaviClick(MainNaviPanelName.Inventory));

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                highlight1.SetActive(false);
                highlight2.SetActive(true);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(InventorySlot1Rect, clickButtonRect);
                CopyRectTransformAccurate(InventorySlot1Rect, highlightRect2);

                clickButtonRect.sizeDelta = new Vector2(InventorySlot1Rect.sizeDelta.x, InventorySlot1Rect.sizeDelta.y);
                highlightRect2.sizeDelta = new Vector2(InventorySlot1Rect.sizeDelta.x, InventorySlot1Rect.sizeDelta.y);
            }
            else if (i == 3) // 세 번째
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryPanel).SetActive(false);
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);

            }
            else
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }

            yield return StartCoroutine(ShowTextWithFadein(tutorialText, infoTexts[i]));

            isTutorialButtonClick = false;
            yield return StartCoroutine(WaitUntilClick());
            yield return StartCoroutine(ShowTextWithFadeOut(tutorialText, infoTexts[i]));
        }

        isTutorialEnd = true;
        yield break;
    }
    IEnumerator RunTutorial_2() //수련 듀토리얼
    {
        Text tutorialText = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText);

        GameObject highlight1 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1);
        GameObject highlight2 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2);
        GameObject clickButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton);
        GameObject powerTrainingInnerPowerNormalTrainEXPIncreasePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingInnerPowerNormalTrainEXPIncreasePanel);
        GameObject powerTrainingExternalPowerNormalTrainEXPIncreasePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingExternalPowerNormalTrainEXPIncreasePanel);


        RectTransform highlightRect1 = highlight1.GetComponent<RectTransform>();
        RectTransform highlightRect2 = highlight2.GetComponent<RectTransform>();
        RectTransform clickButtonRect = clickButton.GetComponent<RectTransform>();

        RectTransform TrainingMainNaviRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerTrainingButton).GetComponent<RectTransform>();
        RectTransform innerPowerTrainingRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingInnerPowerNormalTrainEXPIncreaseButton).GetComponent<RectTransform>();
        RectTransform externalPowerTrainingRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingExternalPowerNormalTrainEXPIncreaseButton).GetComponent<RectTransform>();
        RectTransform playerPowerTrainingExternalPowerTrainHeaderButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerTrainHeaderButton).GetComponent<RectTransform>();
        RectTransform playerRealmTrainingHeaderButtonRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingHeaderButton).GetComponent<RectTransform>();
        RectTransform ActionPointPanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActionPointPanel).GetComponent<RectTransform>();
        RectTransform playerRealmTrainingPowerInfoPanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingPowerInfoPanel).GetComponent<RectTransform>();
        RectTransform realmTrainingNextRealmButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.RealmTrainingNextRealmButton).GetComponent<RectTransform>();


        string[] infoTexts = new string[]
        {
        "[이제부터 수련을 사용할 수 있습니다.]",                                                           //0
        "[하단에 수련하기를 클릭해보세요.]",                                                               //1
        "[수련은 크게 내공수련, 외공수련, 무공수련으로 나뉩니다.]",                                        //2
        "[내공수련을 클릭해보세요.]",  //>	1. 안정적으로 수련하기 아이콘 강조 및 활성화                   //3
        "[축하합니다. 내공레벨이 올랐습니다.]",    //>	1. 레벨업 이펙트                                   //4
        "[수련은 행동력을 소모하여 실행할 수 있습니다..]",                                                 //5
        "[외공 수련으로 이동하세요.]",                                                                     //6
        "[외공수련을 클릭해보세요.]",                                                                      //7
        "[축하합니다. 외공레벨이 올랐습니다.]",                                                            //8
        "[경지 수련으로 이동하세요.]",                                                                     //9
        "[내공레벨과 외공레벨에 따라 경지를 상승시킬 수 있습니다.]",                                       //10
        "[이제 경지상승을 클릭해보세요.]",                                                                 //11
        "[축하합니다. 삼류 경지에 도달하셨습니다.]", //>	1. 경지상승 이펙트                             //12
        "[수련을 통해 더 높은 경지에 도달해보세요.]",                                                      //13
        };

        for (int i = 0; i < infoTexts.Length; i++)
        {
            if (i == 1) // 1, 수련하기 클릭 활성화
            {
                //수련 잠금오픈
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock4Panel).SetActive(false);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(TrainingMainNaviRect, clickButtonRect);
                CopyRectTransformAccurate(TrainingMainNaviRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(TrainingMainNaviRect.sizeDelta.x, TrainingMainNaviRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(TrainingMainNaviRect.sizeDelta.x, TrainingMainNaviRect.sizeDelta.y);
            }
            else if (i == 2) //
                             // 2, 내공 수련창 오픈
            {

                StartCoroutine(MainNaviClick(MainNaviPanelName.Training));
                StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerPowerTraining)); // 공력수련 오픈
                StartCoroutine(PlayerPowerTrainingInnerPowerPanelSet());    // 내공수련창

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else if (i == 3) // 3,  내공수련 클릭 활성화
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(innerPowerTrainingRect, clickButtonRect);
                CopyRectTransformAccurate(innerPowerTrainingRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(innerPowerTrainingRect.sizeDelta.x, innerPowerTrainingRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(innerPowerTrainingRect.sizeDelta.x, innerPowerTrainingRect.sizeDelta.y);

                UpdateShadowPanelsAroundHighlight(highlightRect1);
                //// 1. PanelA 이미지 가져오기
                //Image panelAImage = powerTrainingInnerPowerNormalTrainEXPIncreasePanel.GetComponent<Image>();
                //Sprite bgSprite = panelAImage.sprite;

                //// 3. 새로운 자식 Image 오브젝트 생성
                //GameObject highlightBgGO = new GameObject("HighlightBackground");
                //highlightBgGO.transform.SetParent(highlight1.transform, false);

                //// 4. 컴포넌트 추가
                //Image highlightBgImage = highlightBgGO.AddComponent<Image>();
                //RectTransform highlightBgRect = highlightBgGO.GetComponent<RectTransform>();

                //// 5. 이미지 설정
                //highlightBgImage.sprite = bgSprite;
                //highlightBgImage.preserveAspect = true;
                //highlightBgImage.raycastTarget = false; // 클릭 방해 안 되도록

                //// 6. RectTransform을 부모(hightlight1)에 맞게 꽉 채우기
                //highlightBgRect.anchorMin = Vector2.zero;
                //highlightBgRect.anchorMax = Vector2.one;
                //highlightBgRect.offsetMin = Vector2.zero;
                //highlightBgRect.offsetMax = Vector2.zero;
                //CopyRectTransformAccurate(highlightRect1, highlightBgRect);
                //highlightBgRect.sizeDelta = new Vector2(highlightRect1.sizeDelta.x, highlightRect1.sizeDelta.y);

            }
            else if (i == 4) // 4, 내공 레벨업 
            {
                // 전체 shadow true
                TutorialRoundShadowOn();

                StartCoroutine(PlayerPowerTrainingInnerPowerNormalClick(10));   // 1레벨 업
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else if (i == 5) // 5, 행동력 강조 
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                AcitvePointUISet();
                g.CurrentActivePoint -= 1;     //행동력 1감소

                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(true);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(ActionPointPanel, highlightRect2);

                // 크기 및 위치
                highlightRect2.sizeDelta = new Vector2(ActionPointPanel.sizeDelta.x, ActionPointPanel.sizeDelta.y);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else if (i == 6) // 6, 외공수련 이동
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(playerPowerTrainingExternalPowerTrainHeaderButton, clickButtonRect);
                CopyRectTransformAccurate(playerPowerTrainingExternalPowerTrainHeaderButton, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(playerPowerTrainingExternalPowerTrainHeaderButton.sizeDelta.x, playerPowerTrainingExternalPowerTrainHeaderButton.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(playerPowerTrainingExternalPowerTrainHeaderButton.sizeDelta.x, playerPowerTrainingExternalPowerTrainHeaderButton.sizeDelta.y);

            }
            else if (i == 7) // 7, 외공 수련 활성화
            {

                StartCoroutine(MainNaviClick(MainNaviPanelName.Training));
                StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerPowerTraining)); // 공력수련 오픈
                StartCoroutine(PlayerPowerTrainingExternalPowerPanelSet());    // 외공수련창

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(externalPowerTrainingRect, clickButtonRect);
                CopyRectTransformAccurate(externalPowerTrainingRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(externalPowerTrainingRect.sizeDelta.x, externalPowerTrainingRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(externalPowerTrainingRect.sizeDelta.x, externalPowerTrainingRect.sizeDelta.y);
            }
            else if (i == 8) // 8, 외공 레벨업 
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                AcitvePointUISet();
                g.CurrentActivePoint -= 1;     //행동력 1감소


                StartCoroutine(PlayerPowerTrainingExternalPowerNormalClick(10));   // 1레벨 업

                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else if (i == 9) // 9, 경지 수련이동
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(playerRealmTrainingHeaderButtonRect, clickButtonRect);
                CopyRectTransformAccurate(playerRealmTrainingHeaderButtonRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(playerRealmTrainingHeaderButtonRect.sizeDelta.x, playerRealmTrainingHeaderButtonRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(playerRealmTrainingHeaderButtonRect.sizeDelta.x, playerRealmTrainingHeaderButtonRect.sizeDelta.y);
            }
            else if (i == 10) // 10, 내공 외공 강조
            {

                StartCoroutine(MainNaviClick(MainNaviPanelName.Training));
                StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerRealmTraining)); // 경지수련 오픈

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(false);
                highlight2.SetActive(true);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(playerRealmTrainingPowerInfoPanel, highlightRect2);

                // 크기 및 위치
                highlightRect2.sizeDelta = new Vector2(playerRealmTrainingPowerInfoPanel.sizeDelta.x, playerRealmTrainingPowerInfoPanel.sizeDelta.y);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else if (i == 11) // 11, 경지 상승 활성화
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(realmTrainingNextRealmButton, clickButtonRect);
                CopyRectTransformAccurate(realmTrainingNextRealmButton, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(realmTrainingNextRealmButton.sizeDelta.x, realmTrainingNextRealmButton.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(realmTrainingNextRealmButton.sizeDelta.x, realmTrainingNextRealmButton.sizeDelta.y);
            }
            else
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }

            yield return StartCoroutine(ShowTextWithFadein(tutorialText, infoTexts[i]));

            isTutorialButtonClick = false;
            yield return StartCoroutine(WaitUntilClick());
            yield return StartCoroutine(ShowTextWithFadeOut(tutorialText, infoTexts[i]));
        }

        isTutorialEnd = true;
        yield break;
    }
    IEnumerator RunTutorial_3() //무공서 구매 듀토리얼
    {
        Text tutorialText = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText);

        GameObject highlight1 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1);
        GameObject highlight2 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2);
        GameObject clickButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton);

        RectTransform highlightRect1 = highlight1.GetComponent<RectTransform>();
        RectTransform highlightRect2 = highlight2.GetComponent<RectTransform>();
        RectTransform clickButtonRect = clickButton.GetComponent<RectTransform>();

        RectTransform TrainingMainNaviRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerTrainingButton).GetComponent<RectTransform>();
        RectTransform InventorySlot1Rect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1).GetComponent<RectTransform>();

        string[] infoTexts = new string[]
        {
        "[수상한 노인에게 돈 또는 음식을 주고 무공서를 얻을 수 있습니다.]",
        "[수상한 노인은 객잔에서 항상 만날 수 있습니다.]",     //>	1. 객잔 아이콘 강조 (활성화 x)
        "[무공서 구매는 행동력을 소모하지 않습니다.]",
        };

        for (int i = 0; i < infoTexts.Length; i++)
        {
            if (i == 0) // 첫 번째
            {
                StartCoroutine(PopupClear());
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
            }
            if (i == 1) // 두 번째
            {

            }
            else if (i == 2) // 세 번째
            {

            }
            else
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }

            yield return StartCoroutine(ShowTextWithFadein(tutorialText, infoTexts[i]));

            isTutorialButtonClick = false;
            yield return StartCoroutine(WaitUntilClick());
            yield return StartCoroutine(ShowTextWithFadeOut(tutorialText, infoTexts[i]));
        }

        isTutorialEnd = true;
        yield break;
    }
    IEnumerator RunTutorial_4(int tutorialNum) //명성 듀토리얼
    {
        Text tutorialText = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText);

        GameObject highlight1 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1);
        GameObject highlight2 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2);
        GameObject clickButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton);

        RectTransform highlightRect1 = highlight1.GetComponent<RectTransform>();
        RectTransform highlightRect2 = highlight2.GetComponent<RectTransform>();
        RectTransform clickButtonRect = clickButton.GetComponent<RectTransform>();

        RectTransform TrainingMainNaviRect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerTrainingButton).GetComponent<RectTransform>();
        RectTransform InventorySlot1Rect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1).GetComponent<RectTransform>();

        string alignment = "";

        if (tutorialNum == 5)
        {
            alignment = "정파 성향";
        }
        else if (tutorialNum == 6)
        {
            alignment = "사파 성향";
        }

        string[] infoTexts = new string[]
        {
        "[명성이 개방되었습니다.]",
        $"[{alignment} 명성이 올랐습니다.]",    // 1. 캐릭터 정보 아이콘 강조 및 활성, 2. 캐릭터 정보창 활성화, 3. 명성 스탯 강조
        "[캐릭터 정보를 클릭해보세요.]",
        "[명성은 앞으로의 갈림길에 중요한 영향을 끼칩니다.]",
        };

        for (int i = 0; i < infoTexts.Length; i++)
        {
            if (i == 0) // 첫 번째
            {
                StartCoroutine(PopupClear());
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
            }
            if (i == 1) // 두 번째
            {

            }
            else if (i == 2) // 세 번째
            {

            }
            else
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }

            yield return StartCoroutine(ShowTextWithFadein(tutorialText, infoTexts[i]));

            isTutorialButtonClick = false;
            yield return StartCoroutine(WaitUntilClick());
            yield return StartCoroutine(ShowTextWithFadeOut(tutorialText, infoTexts[i]));
        }

        isTutorialEnd = true;
        yield break;
    }
    IEnumerator RunTutorial_5() //전투 듀토리얼
    {
        Text tutorialText = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText);

        GameObject highlight1 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1);
        GameObject highlight2 = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2);
        GameObject clickButton = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton);

        RectTransform highlightRect1 = highlight1.GetComponent<RectTransform>();
        RectTransform highlightRect2 = highlight2.GetComponent<RectTransform>();
        RectTransform clickButtonRect = clickButton.GetComponent<RectTransform>();

        RectTransform tutorialTextRect = UI_MainScene.GetText((int)UI_MainScene.Texts.TutorialText).GetComponent<RectTransform>();
        RectTransform InventorySlot1Rect = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1).GetComponent<RectTransform>();

        string[] infoTexts = new string[]
        {
        "[전투가 개방되었습니다.]",
        "[전투는 생사가 갈리는 생사결과 비무로 나뉩니다.]",
        "[생사결에서 패배할 시 처음부터 다시 시작해야 합니다.]",
        "[전투 시작]", //>	1. 전투 씬 활성화
        "[전투 종료]",
        };

        for (int i = 0; i < infoTexts.Length; i++)
        {
            if (i == 0) // 첫 번째
            {
                StartCoroutine(PopupClear());
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
            }
            if (i == 3) // 4 번째
            {
                //전투 시작 -> 클릭하면 전투 씬 이동되게

                highlight1.SetActive(true);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                CopyRectTransformAccurate(tutorialTextRect, clickButtonRect);
                CopyRectTransformAccurate(tutorialTextRect, highlightRect1);

                // 크기 및 위치
                clickButtonRect.sizeDelta = new Vector2(tutorialTextRect.sizeDelta.x, tutorialTextRect.sizeDelta.y);
                highlightRect1.sizeDelta = new Vector2(tutorialTextRect.sizeDelta.x, tutorialTextRect.sizeDelta.y);
            }
            else if (i == 4) // 5 번째
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }
            else
            {
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(true);
                // 기본 사이즈 & 위치 초기화
                highlight1.SetActive(false);
                highlight2.SetActive(false);
                clickButton.SetActive(true);

                clickButtonRect.sizeDelta = new Vector2(1000f, 2000f);
                clickButtonRect.anchoredPosition = Vector2.zero;
                clickButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
                clickButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
                clickButtonRect.pivot = new Vector2(0.5f, 0.5f);
            }

            yield return StartCoroutine(ShowTextWithFadein(tutorialText, infoTexts[i]));

            isTutorialButtonClick = false;
            yield return StartCoroutine(WaitUntilClick());
            yield return StartCoroutine(ShowTextWithFadeOut(tutorialText, infoTexts[i]));
            if (i == 3)
            {
                //클릭후 글자 Fade out 기다리면서 전투씬이동
                Managers.Scene.LoadScene(EScene.BattleScene);
            }
        }

        isTutorialEnd = true;
        yield break;
    }
    //위치 복사해서 이동
    void CopyRectTransformAccurate(RectTransform source, RectTransform target)
    {
        //// 사이즈는 같게
        //target.sizeDelta = source.rect.size;

        //// World → Local 변환
        //Vector3 worldPos = source.position;

        //// 대상 부모의 local space 기준 위치로 변환
        //Vector3 localPos = target.transform.parent.InverseTransformPoint(worldPos);
        //target.localPosition = localPos;

        //// 피벗/앵커는 보정할 필요 없음


        // 1. 소스의 4개 코너를 월드 좌표로 가져오기
        Vector3[] sourceWorldCorners = new Vector3[4];
        source.GetWorldCorners(sourceWorldCorners);

        // 2. 대상 부모의 공간 기준으로 좌표 변환
        Vector3[] localCorners = new Vector3[4];
        for (int i = 0; i < 4; i++)
        {
            localCorners[i] = target.transform.parent.InverseTransformPoint(sourceWorldCorners[i]);
        }

        // 3. 중심점과 크기 계산
        Vector3 bottomLeft = localCorners[0];
        Vector3 topRight = localCorners[2];

        Vector2 size = topRight - bottomLeft;
        Vector2 center = (bottomLeft + topRight) / 2f;

        // 4. 대상 RectTransform에 적용 (현재 앵커, 피벗 유지)
        target.sizeDelta = size;
        target.localPosition = center;
    }
    IEnumerator WaitUntilClick()
    {
        while (!isTutorialButtonClick)
        {
            yield return null;
        }
    }
    IEnumerator ShowTextWithFadein(Text uiText, string content)
    {
        uiText.text = content;
        Color color = uiText.color;

        isTutorialCanClick = false; // 클릭 금지   
        // 페이드 인
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(0, 1, t / 0.2f);
            uiText.color = color;
            yield return null;
        }
        color.a = 1f;
        uiText.color = color;

        //  유지 시간 동안은 클릭 불가
        yield return new WaitForSeconds(0.05f);
        isTutorialCanClick = true; // 클릭 허용 시작
    }
    IEnumerator ShowTextWithFadeOut(Text uiText, string content)
    {
        uiText.text = content;
        Color color = uiText.color;

        // 페이드 아웃
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(1, 0, t / 0.1f);
            uiText.color = color;
            yield return null;
        }
        color.a = 0f;
        uiText.color = color;
        yield break;

    }
    // 시나리오 DataLoad 하고 시작 
    IEnumerator ScenarioLoad()
    {
        if (!ScenarioLoadCheck)
        {
            ScenarioData = new Data.ScenarioData();
            try
            {
                for (int templateID = 0; templateID <= (int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID; templateID++) // 스토리번호 1부터 시작
                {
                    if (templateID == 0)
                    {
                        ScenarioSN = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        RelCharacterID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        RelClanID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        StoryYear = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        StroyMonth = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        ScenarioID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        StoryID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        StoryName = new string[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        StoryDetail = new string[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        Choices1 = new string[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        Choices2 = new string[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        Choices3 = new string[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        ChoiceEffectID1 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        ChoiceEffectID2 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        ChoiceEffectID3 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        NextStoryID0 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        NextStoryID1 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        NextStoryID2 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        NextStoryID3 = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        SpeackerID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        PortraitID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        BackgroundID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                        ClickEffectID = new int[(int)Define.SCENARIO_TEMPLATE_ENDID - (int)Define.SCENARIO_TEMPLATE_STARTID + 1];
                    }
                    SetScenarioInfo(templateID);
                }
                ScenarioLoadCheck = true;

                // 현재 진행할 스토리번호 불러오기... 첫번째로 일단 진행, Load 기능 생기면 그때 설정
                if (Managers.Game.BattleComplete)   // BattleScene 완료하고 올시
                {
                    Managers.Game.BattleComplete = false;
                    CurrentScenarioNum = Managers.Game.SavedMainStoryNum;
                }
                else
                {
                    //초기 상태
                    CurrentScenarioDataNum = 0;
                    CurrentScenarioNum = 0;
                    CurrentStoryNum = 0;
                    //StoryMainNum = (Managers.Data.StoryDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(StoryID[StoryMainNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;   //0
                }

                StoryState = (int)MainSceneState.StoryStart;
            }
            catch
            {

            }
        }
        yield return new WaitForSeconds(0.1f);

        yield break;
    }
    // StoryEffect DataLoad 
    IEnumerator StoryEffectLoad()
    {
        if (!StoryEffectLoadCheck)
        {
            StoryEffectData = new Data.StoryEffectData();
            try
            {
                for (int templateID = 0; templateID <= (int)Define.STORYEFFECT_TEMPLATE_STARTID - (int)Define.STORYEFFECT_TEMPLATE_ENDID; templateID++) // 스토리번호 1부터 시작
                {
                    if (templateID == 0)
                    {
                        StoryEffectDataTemplateID = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectID = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectNo1 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectValueNo1 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectNo2 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectValueNo2 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectNo3 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectValueNo3 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectNo4 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectValueNo4 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectNo5 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                        EffectValueNo5 = new int[(int)Define.STORYEFFECT_TEMPLATE_ENDID - (int)Define.STORYEFFECT_TEMPLATE_STARTID + 1];
                    }
                    SetStoryEffectInfo(templateID);
                }
                StoryEffectLoadCheck = true;

                //// 현재 진행할 스토리번호 불러오기... 첫번째로 일단 진행, Load 기능 생기면 그때 설정
                //if (Managers.Game.BattleComplete)   // BattleScene 완료하고 올시
                //{
                //    Managers.Game.BattleComplete = false;
                //    CurrentScenarioNum = Managers.Game.SavedMainStoryNum;
                //}
                //else
                //{
                //    //초기 상태
                //    CurrentScenarioDataNum = 0;
                //    CurrentScenarioNum = 0;
                //    CurrentStoryNum = 0;
                //    //StoryMainNum = (Managers.Data.StoryDic.FirstOrDefault(x => x.Value.StoryID == System.Convert.ToInt32(StoryID[StoryMainNum])).Key) - (int)Define.SCENARIO_TEMPLATE_STARTID;   //0
                //}

                //// 스토리 UI image 상태 불러와야됨... StoryMainNum으로 불러오게 나중에 메소드하나만들듯
                //MainUIImageState = (int)MainUIImageStateEnum.StoryState0;
            }
            catch
            {

            }
        }
        yield return new WaitForSeconds(0.1f);

        yield break;
    }


    //로비 상태 UI on Off  등등                                                                                                                        
    IEnumerator LobbyStart()
    {

        StartCoroutine(LobbyUIClear());

        StartCoroutine(AcitvePointUISet());
        StartCoroutine(LobbySmallStoryTitleSet());

        StoryState = (int)MainSceneState.Lobby;

        yield break;
    }

    IEnumerator LobbyUIClear()
    {
        //Lobby UI 초기상태로
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundImageBasePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPanel).SetActive(true);

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyBackGroundPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus1Panel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus2Panel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPlayerImagePanel).SetActive(true);

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1Panel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2Panel).SetActive(false);

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.QuestBoardPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UpSideMenuPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SmallStoryTitlePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanelBox).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StorySkipButton).SetActive(false);

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLockPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UIBackButton).SetActive(false);


        yield break;
    }

    //객잔 이동 상태 UI on Off  등등                                                                                                                        
    IEnumerator InnStart()
    {

        StartCoroutine(InnUIClear());

        StoryState = (int)MainSceneState.Inn;

        yield break;
    }
    IEnumerator InnUIClear()
    {

        StartCoroutine(LobbyUIClear());
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnBackGroundPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1Panel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2Panel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UIBackButton).SetActive(true);

        yield break;
    }
    //의뢰 이동 상태 UI on Off  등등                                                                                                                        
    IEnumerator QuestBoardStart()
    {
        StartCoroutine(LobbyUIClear());
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.QuestBoardPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UIBackButton).SetActive(true);


        StoryState = (int)MainSceneState.QuestBoard;

        yield break;
    }
    IEnumerator AcitvePointUISet()
    {
        //활동력 UI 초기 Set 효과, 감소나 증가는 따로 
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage2).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage3).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage4).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).GetComponent<Image>().fillAmount = 0;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage2).GetComponent<Image>().fillAmount = 0;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage3).GetComponent<Image>().fillAmount = 0;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage4).GetComponent<Image>().fillAmount = 0;
        float fillTime = 1f;
        switch (g.CurrentActivePoint)
        {
            case 1:
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).GetComponent<Image>(), fillTime));
                break;
            case 2:
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage2).GetComponent<Image>(), fillTime));
                break;
            case 3:
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage2).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage3).GetComponent<Image>(), fillTime));
                break;
            case 4:
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage1).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage2).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage3).GetComponent<Image>(), fillTime));
                StartCoroutine(FillImageOverTime(UI_MainScene.GetObject((int)UI_MainScene.GameObjects.ActivePointOnImage4).GetComponent<Image>(), fillTime));

                break;
        }

        yield break;
    }
    IEnumerator LobbySmallStoryTitleSet()
    {
        //// Lobby 시작시 처음 위치 표시
        var panel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SmallStoryTitlePanel);
        panel.SetActive(true);

        UI_MainScene.GetText((int)UI_MainScene.Texts.SmallStoryTitleText).text = "장안 저잣거리";

        var canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = panel.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(1f); // 1초 정도 노출 유지

        yield return StartCoroutine(canvasGroup.FadeOut(5f)); // 5초간 서서히 사라짐

        yield break;
    }

    IEnumerator FillImageOverTime(Image image, float duration)  //이미지 Fill 증가
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            image.fillAmount = Mathf.Lerp(0f, 1f, time / duration);
            yield return null;
        }
        image.fillAmount = 1f; // 마지막에 정확히 1로 설정
    }
    IEnumerator ReduceImageOverTime(Image image, float duration) //이미지 Fill감소
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            image.fillAmount = Mathf.Lerp(1f, 0f, time / duration);
            yield return null;
        }
        image.fillAmount = 0f; // 마지막에 정확히 0로 설정
    }
    IEnumerator ScenarioStart()
    {
        //if (UI_MainScene == null)
        //{
        //    UI_MainScene = GameObject.Find("@UI_MainScene").GetComponent<UI_MainScene>();
        //}
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPanel).SetActive(false);
        UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text = "";
        UI_MainScene.GetText((int)UI_MainScene.Texts.SmallStoryTitleText).text = "";
        UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText1).text = "";
        UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText2).text = "";
        UI_MainScene.GetText((int)UI_MainScene.Texts.SelectText3).text = "";

        // 소제목 표시
        UI_MainScene.GetText((int)UI_MainScene.Texts.SmallStoryTitleText).text = StoryName[StoryMainNum];

        // 스크롤의 수직 위치를 최상단으로 설정
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryScrollViewPanel).GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;

        // 스토리 표시
        // 클릭이나 터치이벤트 발생시 바로 전체 띄우기
        if (!isAlwaysClickOn)
        {

            StoryDetail[CurrentScenarioDataNum] = StoryDetail[CurrentScenarioDataNum].Replace("##PLAYERNAME", g.Player_Name);

            for (int i = 0; i < StoryDetail[CurrentScenarioDataNum].Length; i++)
            {
                isStoryTyping = true;
                if (StoryBoxClick)  // 타이핑도중 클릭발생하면 즉시 다 입력
                {
                    UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text = StoryDetail[CurrentScenarioDataNum];
                    UpdateTextBoxHeight((RectTransform)UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryContentBox).transform
                        , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText)
                        , (RectTransform)UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).transform
                        , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text);
                    yield return new WaitForSeconds(0.01f);
                    break;
                }
                else
                {
                    UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text = StoryDetail[CurrentScenarioDataNum].Substring(0, 0 + i + 1);
                    UpdateTextBoxHeight((RectTransform)UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryContentBox).transform
                        , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText)
                        , (RectTransform)UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).transform
                        , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text);
                    yield return new WaitForSeconds(0.01f);
                }
            }

        }
        else
        {
            //즉시 다나오게

            UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text = StoryDetail[CurrentScenarioDataNum];
            UpdateTextBoxHeight((RectTransform)UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryContentBox).transform
                , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText)
                , (RectTransform)UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).transform
                , UI_MainScene.GetText((int)UI_MainScene.Texts.StoryText).text);
            yield return new WaitForSeconds(0.01f);

            GameObject scrollBox = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryContentBox);
            RectTransform scrollBoxRect = scrollBox.GetComponent<RectTransform>(); // RectTransform 가져오기

            // ScrollRect의 Content 위치를 최상단으로 이동
            ScrollRect scrollRect = scrollBox.GetComponentInParent<ScrollRect>();
            if (scrollRect != null)
            {
                RectTransform contentRect = scrollRect.content; // ScrollRect의 content 가져오기
                if (contentRect != null)
                {
                    contentRect.anchoredPosition = new Vector2(contentRect.anchoredPosition.x, 0);
                }
            }
        }

        yield return new WaitForSeconds(StoryDelayTime);

        StoryBoxClick = false;
        isStoryTyping = false;

        // 선택지 존재시 선택 상태로 이동
        if (Choices1[CurrentScenarioDataNum] != null && Choices1[CurrentScenarioDataNum] != 0.ToString())
        {
            StoryState = (int)MainSceneState.StorySelect;
        }

        yield break;
    }

    //// 읽어온 story scene 에서 사용 가능하도록 Set
    //public void SetInfo(int templateID)
    //{
    //    //DataTemplateID[templateID] = templateID;
    //    StoryData = Managers.Data.StoryDic[templateID + (int)Define.SCENARIO_TEMPLATE_STARTID];

    //    StoryID[templateID] = StoryData.StoryID;
    //    StoryName[templateID] = StoryData.StoryName;
    //    StoryBundle[templateID] = StoryData.StoryBundle;
    //    NeedSelect[templateID] = StoryData.NeedSelect;
    //    Select1[templateID] = StoryData.Select1;
    //    Select2[templateID] = StoryData.Select2;
    //    Select3[templateID] = StoryData.Select3;
    //    Select1MoveNum[templateID] = StoryData.Select1MoveNum;
    //    Select2MoveNum[templateID] = StoryData.Select2MoveNum;
    //    Select3MoveNum[templateID] = StoryData.Select3MoveNum;
    //}

    // 읽어온 story scene 에서 사용 가능하도록 Set
    public void SetScenarioInfo(int templateID)
    {
        //DataTemplateID[templateID] = templateID;
        if (templateID >= Managers.Data.ScenarioDic.Count)
        {
            return;
        }
        ScenarioData = Managers.Data.ScenarioDic[templateID + (int)Define.SCENARIO_TEMPLATE_STARTID];

        ScenarioSN[templateID] = ScenarioData.ScenarioSN;
        RelCharacterID[templateID] = ScenarioData.RelCharacterID;
        RelClanID[templateID] = ScenarioData.RelClanID;
        StoryYear[templateID] = ScenarioData.StoryYear;
        StroyMonth[templateID] = ScenarioData.StroyMonth;
        ScenarioID[templateID] = ScenarioData.ScenarioID;
        StoryID[templateID] = ScenarioData.StoryID;
        StoryName[templateID] = ScenarioData.StoryName;
        StoryDetail[templateID] = ScenarioData.StoryDetail;
        Choices1[templateID] = ScenarioData.Choices1;
        Choices2[templateID] = ScenarioData.Choices2;
        Choices3[templateID] = ScenarioData.Choices3;
        ChoiceEffectID1[templateID] = ScenarioData.ChoiceEffectID1;
        ChoiceEffectID2[templateID] = ScenarioData.ChoiceEffectID2;
        ChoiceEffectID3[templateID] = ScenarioData.ChoiceEffectID3;
        NextStoryID0[templateID] = ScenarioData.NextStoryID0;
        NextStoryID1[templateID] = ScenarioData.NextStoryID1;
        NextStoryID2[templateID] = ScenarioData.NextStoryID2;
        NextStoryID3[templateID] = ScenarioData.NextStoryID3;
        SpeackerID[templateID] = ScenarioData.SpeackerID;
        PortraitID[templateID] = ScenarioData.PortraitID;
        BackgroundID[templateID] = ScenarioData.BackgroundID;
        ClickEffectID[templateID] = ScenarioData.ClickEffectID;

    }
    // 읽어온 story effect 사용 가능하도록 Set
    public void SetStoryEffectInfo(int templateID)
    {
        //DataTemplateID[templateID] = templateID;
        if (templateID >= Managers.Data.StoryEffectDic.Count)
        {
            return;
        }
        StoryEffectData = Managers.Data.StoryEffectDic[templateID + (int)Define.STORYEFFECT_TEMPLATE_STARTID];

        EffectID[templateID] = StoryEffectData.EffectID;
        EffectNo1[templateID] = StoryEffectData.EffectNo1;
        EffectValueNo1[templateID] = StoryEffectData.EffectValueNo1;
        EffectNo2[templateID] = StoryEffectData.EffectNo2;
        EffectValueNo2[templateID] = StoryEffectData.EffectValueNo2;
        EffectNo3[templateID] = StoryEffectData.EffectNo3;
        EffectValueNo3[templateID] = StoryEffectData.EffectValueNo3;
        EffectNo4[templateID] = StoryEffectData.EffectNo4;
        EffectValueNo4[templateID] = StoryEffectData.EffectValueNo4;
        EffectNo5[templateID] = StoryEffectData.EffectNo5;
        EffectValueNo5[templateID] = StoryEffectData.EffectValueNo5;
    }

    //Story 상태에 따라 메인 Image 로드
    void StoryMainImageLoad()
    {
        // StoryState 바뀔때만 진행...?
        // 대화도중에 바뀔수도 있긴한데
        if (oldStoryState == StoryState)
        {
            return;
        }
        oldStoryState = StoryState;


        GameObject imagePanel;
        GameObject ImageObject;
        Sprite changeImage;

        string backGroundID = BackgroundID[CurrentScenarioDataNum].ToString();
        // 숫자만 추출 (정규식 사용) Background_1 ~ Background_99
        string numberOnly = System.Text.RegularExpressions.Regex.Replace(backGroundID, @"\D", "");
        int.TryParse(numberOnly, out int backGroundNum);

        // 추후 StoryState 에 따라 배경 달라지도록 추가해야됨
        imagePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundImagePanel);
        ImageObject = Managers.Resource.Load<GameObject>($"BackGroundImage_" + $"{BackgroundID[CurrentScenarioDataNum]}");
        changeImage = ImageObject.GetComponent<Image>().sprite;

        StartCoroutine(UIImageLoad(imagePanel, changeImage));


        //// 대화창 ID 에 따라?
        //switch ((int)StoryState)
        //{
        //    case (int)MainSceneState.Idle:
        //        MainUIImageState = (int)MainUIImageStateEnum.StoryState1;
        //        imagePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundImagePanel);
        //        ImageObject = Managers.Resource.Load<GameObject>("BackGroundImage_1");
        //        changeImage = ImageObject.GetComponent<Image>().sprite;

        //        StartCoroutine(UIImageLoad(imagePanel, changeImage));

        //        break;
        //    case (int)MainSceneState.Standby:
        //        MainUIImageState = (int)MainUIImageStateEnum.StoryState1;
        //        imagePanel = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundImagePanel);
        //        ImageObject = Managers.Resource.Load<GameObject>("BackGroundImage_2");
        //        changeImage = ImageObject.GetComponent<Image>().sprite;

        //        StartCoroutine(UIImageLoad(imagePanel, changeImage));
        //        break;
        //}


    }
    IEnumerator StoryPortraitImageLoad()
    {
        // Image 컴포넌트의 sprite 설정
        int portraitID = PortraitID[CurrentScenarioDataNum];
        int speakerID = SpeackerID[CurrentScenarioDataNum];
        GameObject portraitImagePanelLeft = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PortraitImagePanelLeft);
        GameObject portraitImagePanelRight = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PortraitImagePanelRight);

        if (portraitID == 0)
        {
            yield break;
        }

        GameObject portrait = Managers.Resource.Load<GameObject>($"CharacterImage_" + $"{portraitID.ToString()}");
        int startNumPortrait = PortraitID[CurrentScenarioDataNum] / 100;

        if (startNumPortrait == 1001)
        {
            // 주인공 시작 숫자 1001
            portraitImagePanelLeft.GetComponent<Image>().sprite = portrait.GetComponent<Image>().sprite;
        }
        else
        {
            portraitImagePanelRight.GetComponent<Image>().sprite = portrait.GetComponent<Image>().sprite;
        }

        if (speakerID == startNumPortrait)
        {
            Image leftImage = portraitImagePanelLeft.GetComponent<Image>();
            Image rightImage = portraitImagePanelRight.GetComponent<Image>();
            Image sourceImageL = leftImage.GetComponent<Image>();
            Image sourceImageR = rightImage.GetComponent<Image>();
            leftImage.sprite = sourceImageL.sprite;
            rightImage.sprite = sourceImageR.sprite;
            Color colorL = leftImage.color;
            Color colorR = rightImage.color;

            if (startNumPortrait == 1001)
            {
                // 알파값 설정
                colorL.a = 1f;
                colorR.a = 0.5f;
            }
            else
            {
                // 알파값 설정
                colorL.a = 0.5f;
                colorR.a = 1f;
            }
            if (leftImage.sprite == null)
            {
                colorL.a = 0f;
            }
            if (rightImage.sprite == null)
            {
                colorR.a = 0f;
            }

            leftImage.color = colorL;
            rightImage.color = colorR;
        }

        portraitImagePanelLeft.SetActive(true);
        portraitImagePanelRight.SetActive(true);
        yield break;
    }

    IEnumerator UIImageLoad(GameObject UIPanel, Sprite changeImage)
    {
        //UIPanel.GetComponent<Image>().sprite = changeImage;

        //// Texture2D를 Sprite로 변환
        //Sprite sprite = Sprite.Create(
        //    changeImage,
        //    new Rect(0, 0, changeImage.width, changeImage.height),
        //    new Vector2(0.5f, 0.5f) // Pivot 설정
        //);

        // Image 컴포넌트의 sprite 설정
        UIPanel.GetComponent<Image>().sprite = changeImage;

        yield break;
    }

    public void UpdateTextBoxHeight(RectTransform updateStoryContentBoxRect, Text textBox, RectTransform textBoxRect, string newText)
    {
        if (textBox != null && textBoxRect != null)
        {
            // 텍스트 업데이트
            textBox.text = newText;
            float fixedWidth = textBox.rectTransform.rect.width;
            float fixedHeight = textBox.rectTransform.rect.height;
            // 높이 조정을 위해 크기 재계산
            Canvas.ForceUpdateCanvases(); // Canvas 업데이트 강제 실행
            LayoutRebuilder.ForceRebuildLayoutImmediate(textBoxRect);

            // 너비를 고정, 높이는 텍스트에 맞게 자동 조정
            if (textBox.preferredHeight < fixedHeight)
            {
                textBoxRect.sizeDelta = new Vector2(fixedWidth, fixedHeight);
            }
            else
            {
                textBoxRect.sizeDelta = new Vector2(fixedWidth, textBox.preferredHeight);
            }
            updateStoryContentBoxRect.sizeDelta = textBoxRect.sizeDelta;


            //// 위, 아래 여백 추가
            //float topPadding = 50f;
            //float bottomPadding = 50f;

            //textBoxRect.offsetMin = new Vector2(textBoxRect.offsetMin.x, -bottomPadding);
            //textBoxRect.offsetMax = new Vector2(textBoxRect.offsetMax.x, topPadding);
        }
    }
    //초기 Load시 Init
    void UIInit()
    {
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.BackGroundImageBasePanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.QuestBoardPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UpSideMenuPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SmallStoryTitlePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanelBox).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StorySkipButton).SetActive(true);
        if (!FirstTutorialComplete)
        {
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLockPanel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock1Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock2Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock3Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock4Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock5Panel).SetActive(true);
        }

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).AddComponent<PopUpDragClose>();

    }
    void UIEventBind()
    {
        // Story TextBox 클릭시 다음 대화문 나오게
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryScrollViewPanel).BindEvent((evt) =>
        {
            StartCoroutine(TextBoxClick());
        });

        // Select Box Bind
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel1).BindEvent((evt) =>
        {
            StorySelectClick();
        });
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel2).BindEvent((evt) =>
        {
            StorySelectClick();
        });
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.SelectPanel3).BindEvent((evt) =>
        {
            StorySelectClick();
        });

        // Main Navi 창 PlayerInfo
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerStatusButton).BindEvent((evt) =>
        {
            StartCoroutine(MainNaviClick(MainNaviPanelName.Status));
        });

        // Main Navi 창 Training
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerTrainingButton).BindEvent((evt) =>
        {
            StartCoroutine(MainNaviClick(MainNaviPanelName.Training));
        });

        // Popup status 창 PlayerInfo 
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusHeaderSelectButton).BindEvent((evt) =>
        {
            StartCoroutine(PopUp_Status_HeaderClick(PopUp_Status_HeaderPanelName.PlayerStatus));
        });
        // Popup status 창  PlayerSkill
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillHeaderSelectButton).BindEvent((evt) =>
        {
            StartCoroutine(PopUp_Status_HeaderClick(PopUp_Status_HeaderPanelName.PlayerSkill));
        });
        // Popup Training 창  Realm
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingHeaderButton).BindEvent((evt) =>
        {
            StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerRealmTraining));
        });
        // Popup Training 창  Power
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingHeaderButton).BindEvent((evt) =>
        {
            StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerPowerTraining));
        });
        // Popup Training 창  Skill
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingHeaderButton).BindEvent((evt) =>
        {
            StartCoroutine(PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName.PlayerSkillTraining));
        });
        // Popup Training 창  내공외공 수련창 선택
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerTrainHeaderButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingInnerPowerPanelSet());
        });
        // Popup Training 창  내공외공 수련창 선택
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerTrainHeaderButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingExternalPowerPanelSet());
        });
        // Popup Training 창  내공외공 수련 실행
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingInnerPowerNormalTrainEXPIncreaseButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingInnerPowerNormalClick());
        });
        // Popup Training 창  내공외공 수련 실행
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingInnerPowerRiskTrainEXPIncreaseButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingInnerPowerRiskClick());
        });
        // Popup Training 창  내공외공 수련 실행
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingExternalPowerNormalTrainEXPIncreaseButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingExternalPowerNormalClick());
        });
        // Popup Training 창  내공외공 수련 실행
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingExternalPowerRiskTrainEXPIncreaseButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerPowerTrainingExternalPowerRiskClick());
        });
        // Popup inventory 창
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNavi_PlayerInventoryButton).BindEvent((evt) =>
        {
            StartCoroutine(MainNaviClick(MainNaviPanelName.Inventory));
        });
        // Popup inventory 창 back mask 클릭시 아이템정보 꺼지게
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionBackMask).BindEvent((evt) =>
        {
            StartCoroutine(InventoryInformationClear());
        });


        //for (int i = 0; i < Managers.Inventory.GetIMaxSlotNum(); i++)
        //{
        //    // Popup inventory 내부 슬롯 클릭시 설명창 켜지게
        //    UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1 + i).BindEvent((evt) =>
        //    {
        //        StartCoroutine(ShowItemInfoPopup());
        //    });
        //}
        for (int i = 0; i < Managers.Inventory.GetIMaxSlotNum(); i++)
        {
            int capturedIndex = i;
            var slotObj = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1 + i);

            slotObj.BindEvent((evt) =>
            {
                StartCoroutine(ShowItemInfoPopup(slotObj));
            });
        }


        //Name Write Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerNameWriteOKButton).BindEvent((evt) =>
        {
            StartCoroutine(PlayerNameWriteOKButtonClick());
        });

        //TutorialSkip Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialSkipButton).BindEvent((evt) =>
        {
            StartCoroutine(TutorialOKButtonClick());
        });
        //StorySkip Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StorySkipButton).BindEvent((evt) =>
        {
            StartCoroutine(StorySkipButtonClick());
        });
        //StorySkip Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialClickButton).BindEvent((evt) =>
        {
            StartCoroutine(TutorialClickButtonClick());
        });


        //Lobby Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyBackGroundClickButton).BindEvent((evt) =>
        {
            StartCoroutine(LobbyBackGroundClick());
        });
        //Lobby Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyInnClickButton).BindEvent((evt) =>
        {
            StartCoroutine(LobbyInnClick());
        });
        //Lobby Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyQuestBoardClickButton).BindEvent((evt) =>
        {
            StartCoroutine(LobbyQuestBoardClick());
        });
        //Inn Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnBackGroundClickButton).BindEvent((evt) =>
        {
            StartCoroutine(InnBackGroundClick());
        });
        //Inn Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1ClickButton).BindEvent((evt) =>
        {
            StartCoroutine(InnFocus1Click());
        });
        //Inn Focus Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2ClickButton).BindEvent((evt) =>
        {
            StartCoroutine(InnFocus2Click());
        });
        //UI Back Button
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.UIBackButton).BindEvent((evt) =>
        {
            StartCoroutine(UIBackButtonClick());
        });

        InitSkills();
        //Skill창에 Skill 바인드?
        SkillContentLoad(0, UI_MainScene.GameObjects.PlayerSkillContent1_1, UI_MainScene.Texts.PlayerSkillContentText1_1);
        SkillContentLoad(1, UI_MainScene.GameObjects.PlayerSkillContent2_1, UI_MainScene.Texts.PlayerSkillContentText2_1);
        SkillContentLoad(2, UI_MainScene.GameObjects.PlayerSkillContent2_2, UI_MainScene.Texts.PlayerSkillContentText2_2);
        SkillContentLoad(3, UI_MainScene.GameObjects.PlayerSkillContent2_3, UI_MainScene.Texts.PlayerSkillContentText2_3);
        SkillContentLoad(4, UI_MainScene.GameObjects.PlayerSkillContent2_4, UI_MainScene.Texts.PlayerSkillContentText2_4);
        SkillContentLoad(5, UI_MainScene.GameObjects.PlayerSkillContent2_5, UI_MainScene.Texts.PlayerSkillContentText2_5);
        SkillContentLoad(6, UI_MainScene.GameObjects.PlayerSkillContent2_6, UI_MainScene.Texts.PlayerSkillContentText2_6);
        SkillContentLoad(7, UI_MainScene.GameObjects.PlayerSkillContent3_1, UI_MainScene.Texts.PlayerSkillContentText3_1);
        SkillContentLoad(8, UI_MainScene.GameObjects.PlayerSkillContent3_2, UI_MainScene.Texts.PlayerSkillContentText3_2);
        SkillContentLoad(9, UI_MainScene.GameObjects.PlayerSkillContent3_3, UI_MainScene.Texts.PlayerSkillContentText3_3);
        SkillContentLoad(10, UI_MainScene.GameObjects.PlayerSkillContent4_1, UI_MainScene.Texts.PlayerSkillContentText4_1);
        SkillContentLoad(11, UI_MainScene.GameObjects.PlayerSkillContent4_2, UI_MainScene.Texts.PlayerSkillContentText4_2);
        SkillContentLoad(12, UI_MainScene.GameObjects.PlayerSkillContent4_3, UI_MainScene.Texts.PlayerSkillContentText4_3);
        SkillContentLoad(13, UI_MainScene.GameObjects.PlayerSkillContent4_4, UI_MainScene.Texts.PlayerSkillContentText4_4);

    }
    List<Skill> cachedSkillDataList;
    void InitSkills()
    {
        cachedSkillDataList = new List<Skill>();
        for (int i = 0; i <= 13; i++)
        {
            cachedSkillDataList.Add(Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), i));
        }
    }
    void SkillContentLoad(int SkillNum, UI_MainScene.GameObjects SkillContent, UI_MainScene.Texts SkillContentText)
    {
        Skill skill = Managers.Object.SpawnSkill<Skill>(new Vector3Int(0, 0, 0), cachedSkillDataList[SkillNum].Skill_ID);

        // UI 오브젝트 가져오기
        GameObject uiSkillSlot = UI_MainScene.GetObject((int)SkillContent);
        Text uiSkillSlotText = UI_MainScene.GetText((int)SkillContentText);

        // skill 오브젝트를 UI 오브젝트의 자식으로 설정
        skill.transform.SetParent(uiSkillSlot.transform);

        // 첫 번째 자식으로 넣기 위해 위치 조정
        skill.transform.SetSiblingIndex(0);

        // 필요하면 로컬 위치도 초기화
        // RectTransform 가져오기
        RectTransform rect = skill.GetComponent<RectTransform>();

        // 부모로 설정
        rect.SetParent(uiSkillSlot.transform);

        // 첫 번째 자식으로 설정
        rect.SetSiblingIndex(0);

        // 위치, 회전, 크기 초기화
        rect.localPosition = Vector3.zero;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;

        // RectTransform 특성 설정 (UI에서 중요!)
        rect.anchoredPosition = new Vector2(0f, -3f);
        rect.anchorMin = new Vector2(0.5f, 0.5f); // 중앙 기준
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        // Text 표기
        uiSkillSlotText.text = skill.Name;

        // 배경용 GameObject 생성
        GameObject background = new GameObject("SkillBackground");
        RectTransform bgRect = background.AddComponent<RectTransform>();
        Image bgImage = background.AddComponent<Image>();

        // 검은색 설정
        bgImage.color = new Color(0f, 0f, 0f, 1f); // 검정색

        // 배경을 skill의 부모 아래에 먼저 붙이기 (배경이 뒤로 가야 하니까 순서 중요)
        background.transform.SetParent(uiSkillSlot.transform);

        // sibling index 조정: skill 뒤에 배치
        background.transform.SetSiblingIndex(0); // skill이 그 위에 올라오게

        // skill 붙이기 (이미 되어있다면 생략 가능)
        skill.transform.SetParent(uiSkillSlot.transform);
        skill.transform.SetSiblingIndex(1); // 배경 위에 배치

        // 배경 크기를 skill과 동일하게 설정
        bgRect.anchorMin = rect.anchorMin;
        bgRect.anchorMax = rect.anchorMax;
        bgRect.pivot = rect.pivot;
        bgRect.localScale = rect.localScale;
        bgRect.sizeDelta = rect.sizeDelta;
        bgRect.anchoredPosition = rect.anchoredPosition;
        bgRect.localRotation = Quaternion.identity;

    }

    IEnumerator MainNaviClick(MainNaviPanelName mainNaviPanelName)  //하단 메뉴 바 클릭시
    {
        StartCoroutine(PopupClear());
        //PopUp 화면 오픈
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);

        switch (mainNaviPanelName)
        {
            case MainNaviPanelName.Status:

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(true);
                //Status
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusBasePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillBasePanel).SetActive(false);

                StartCoroutine(PlayerStatusPanelSet());
                break;

            case MainNaviPanelName.Training:
                StartCoroutine(PopupClear());

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(true);
                //Training
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingDayLeftPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingBasePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPowerTrainTabPagePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingBasePanel).SetActive(false);

                StartCoroutine(PlayerRealmTrainingPanelSet());
                break;

            case MainNaviPanelName.Inventory:
                StartCoroutine(PopupClear());

                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryPanel).SetActive(true);

                StartCoroutine(InventoryUIUpdate());
                break;


            default:
                break;
        }
        yield break;
    }

    IEnumerator PopUp_Status_HeaderClick(PopUp_Status_HeaderPanelName popUpHeaderPanelName)
    {

        //PopUp 화면 오픈
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);

        switch (popUpHeaderPanelName)
        {
            case PopUp_Status_HeaderPanelName.PlayerStatus:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusBasePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillBasePanel).SetActive(false);
                StartCoroutine(PlayerStatusPanelSet());
                break;
            case PopUp_Status_HeaderPanelName.PlayerSkill:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusBasePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillBasePanel).SetActive(true);
                StartCoroutine(PlayerSkillPanelSet());
                break;
            default:
                break;
        }



        yield break;
    }

    IEnumerator PopUp_Training_HeaderClick(PopUp_Training_HeaderPanelName popUpHeaderPanelName)
    {

        //PopUp 화면 오픈
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);

        switch (popUpHeaderPanelName)
        {
            case PopUp_Training_HeaderPanelName.PlayerRealmTraining:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingDayLeftPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingBasePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPowerTrainTabPagePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingBasePanel).SetActive(false);
                StartCoroutine(PlayerRealmTrainingPanelSet());
                break;
            case PopUp_Training_HeaderPanelName.PlayerPowerTraining:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingDayLeftPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingBasePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPowerTrainTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingBasePanel).SetActive(false);
                StartCoroutine(PlayerPowerTrainingPanelSet());
                break;
            case PopUp_Training_HeaderPanelName.PlayerSkillTraining:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingDayLeftPanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingTabPagePanel).SetActive(true);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingBasePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPowerTrainTabPagePanel).SetActive(false);
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingBasePanel).SetActive(true);
                StartCoroutine(PlayerRealmTrainingPanelSet());
                break;
            default:
                break;
        }



        yield break;
    }
    IEnumerator ShowItemInfoPopup(GameObject clickObject)
    {
        if (clickObject == null)
        {
            Debug.LogWarning("[Inventory] 클릭된 오브젝트가 null입니다.");
            yield break;
        }

        string name = clickObject.name; // Slot1~Slot20
        Match match = Regex.Match(name, @"\d+$");
        if (!match.Success)
        {
            Debug.LogWarning($"[Inventory] 이름에서 인덱스를 추출할 수 없습니다: {name}");
            yield break;
        }

        int index = int.Parse(match.Value);
        if (index <= 0)
        {
            yield break;
        }

        // 인벤토리 있는 수보다 적으면 popup 안띄우게
        int inventoryItemCount = Managers.Inventory.GetSlotUsedNum();
        if (index > inventoryItemCount)
        {
            yield break;
        }


        // InfoPopup UI 활성화
        GameObject popup = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionInnerPanel);
        popup.SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionBackMask).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionInnerPanel).SetActive(true);
        UI_MainScene.GetText((int)UI_MainScene.Texts.InventoryDescriptionText).text = Managers.Inventory.ShowInfo(index - 1);

        // 슬롯 위치를 기준으로 InfoPopup 위치 설정
        RectTransform slotRect = clickObject.GetComponent<RectTransform>();
        RectTransform popupRect = popup.GetComponent<RectTransform>();
        RectTransform canvasRect = popup.GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        // 슬롯의 중심을 localPosition 기준으로 변환
        Vector2 anchoredPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(Camera.main, slotRect.position),
            Camera.main,
            out anchoredPos
        );

        // 클릭한 slot 기준 popu 창 축이동
        if (index % 4 == 1 || index % 4 == 2)
        {
            anchoredPos.x += 400f;
        }
        else
        {
            anchoredPos.x -= 400f;
        }
        anchoredPos.y -= 200f;
        popupRect.anchoredPosition = anchoredPos;

        yield break;
    }

    IEnumerator InventoryInformationClear()
    {
        //인벤토리 정보창 클리어
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionInnerPanel).SetActive(false);

        yield break;
    }
    IEnumerator PopupClear()
    {
        //팝업창 클리어
        StartCoroutine(PlayerStatusUIClear());
        StartCoroutine(PlayerTrainingUIClear());
        StartCoroutine(InventoryUIClear());
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerNameWritePanel).SetActive(false);
        StartCoroutine(TutorialUIClear());
        yield break;
    }
    IEnumerator PlayerStatusUIClear()
    {
        // 플레이어 정보창 처음 상태로 Clear
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusTabPagePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusHeaderPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillHeaderPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerStatusBasePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillBasePanel).SetActive(false);
        yield break;
    }
    IEnumerator PlayerTrainingUIClear()
    {
        // 플레이어 훈련창 처음 상태로 Clear
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingTabPagePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerRealmTrainingBasePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerSkillTrainingBasePanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerTrainingDayLeftPanel).SetActive(false);
        yield break;
    }
    IEnumerator InventoryUIClear()
    {
        // 인벤토리창 처음 상태로 Clear
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventoryDescriptionInnerPanel).SetActive(false);
        yield break;
    }
    IEnumerator TutorialUIClear()
    {
        // 듀토리얼창 처음 상태로 Clear
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialHighlighPanel2).SetActive(false);
        yield break;
    }
    IEnumerator PlayerStatusPanelSet()
    {
        UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusLevelText).text = $"<color=purple>종합 레벨 = [{g.Player_Level}]</color>";

        UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailNameText).text =
            ColorDefine.Red + "공력" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Cyan + "내공 레벨" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Cyan + "외공 레벨" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Green + "체력" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Green + "기력" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + "공격력" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + "방어력" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + "치명타 확률 증가" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + "치명타 피해량" + ColorDefine.Reset + "\r\n\r\n";

        UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailText).text =
            ColorDefine.Red + $"{g.ExternalPower_Level + g.InnerPower_Level}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Cyan + $"{g.ExternalPower_Level}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Cyan + $"{g.InnerPower_Level}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Green + $"{TotalPlayer_Hp}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Green + $"{TotalPlayer_Stamina}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + $"{TotalPlayer_AttackPower}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + $"{TotalPlayer_DefensePower}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + $"{TotalPlayer_Critical}" + ColorDefine.Reset + "\r\n\r\n" +
            ColorDefine.Magenta + $"{TotalPlayer_CriticalDamageRate}" + ColorDefine.Reset + "\r\n\r\n";
        yield break;
    }
    IEnumerator PlayerSkillPanelSet()
    {

        //PopUp 화면 오픈
        //UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PopUpPanel).SetActive(true);
        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusLevelText).text = $"<color=purple>종합 레벨 = [{g.Player_Level}]</color>";

        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailNameText).text =
        //    ColorDefinitions.Red + "전투력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + "내공 레벨" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + "외공 레벨" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + "체력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + "기력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "공격력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "방어력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "치명타 확률 증가" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "치명타 피해량" + ColorDefinitions.Reset + "\r\n\r\n";

        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailText).text =
        //    ColorDefinitions.Red + "9999" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + $"{g.AbilityPoint_ExternalPower_Level}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + $"{g.AbilityPoint_InnerPower_Level}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + $"{TotalPlayer_Hp}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + $"{TotalPlayer_Stamina}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_AttackPower}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_DefensePower}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_Critical}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_CritDamageRate}" + ColorDefinitions.Reset + "\r\n\r\n";
        yield break;
    }
    IEnumerator PlayerRealmTrainingPanelSet()
    {
        //남은 수련기간
        UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerTrainingDayLeftText).text = ColorDefine.DarkGoldenRod + $"남은 수련 기간 : {g.TrainingDayLeft}" + ColorDefine.Reset;

        // 내공 외공 레벨
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingInnerPowerLevelText).text = $"<color=white>LV. [{g.InnerPower_Level}]</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingExternalPowerLevelText).text = $"<color=white>LV. [{g.ExternalPower_Level}]</color>";
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.RealmTrainingInnerPowerLevelSlider).GetComponent<Slider>().value = ((float)g.CurrentInnerPower_LevelEXP / g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1]);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.RealmTrainingExternalPowerLevelSlider).GetComponent<Slider>().value = ((float)g.CurrentExternalPower_LevelEXP / g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1]);

        // 경지
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingCurrentRealmText).text = $"<color=black>[{g.RealmNameDict[g.PlayerRealm]}]</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingNextRealmText).text = $"<color=black>[{g.RealmNameDict[(RealmTypes)((int)g.PlayerRealm) + 1]}]</color>";

        // 경지 상승조건
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTraininRequirementsNextRealmText1).text = $"<color=black>[공력합 </color>"
            + $"<color=red>{g.NextRealmLevel_RequiredPower[(int)g.PlayerRealm]}</color>" + $"<color=black> 이상]</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTraininRequirementsNextRealmText2).text = $"<color=black>[깨달음의 단편 </color>"
            + $"<color=red>{g.NextRealmLevel_RequiredFragmentEnlightenment[(int)g.PlayerRealm]}</color>" + $"<color=black> 이상]</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTraininRequirementsNextRealmText3).text = $"<color=red>[???]</color>";

        // 현재 경지, 다음 경지
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingRealmDisplayText1).text = $"<color=green>{g.RealmNameDict[g.PlayerRealm]}</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingRealmDisplayText2).text = $"<color=red>{g.RealmNameDict[(RealmTypes)((int)g.PlayerRealm) + 1]}</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingRealmDisplayText3).text = $"<color=red>{g.RealmNameDict[(RealmTypes)((int)g.PlayerRealm) + 2]}</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingRealmDisplayText4).text = $"<color=red>{g.RealmNameDict[(RealmTypes)((int)g.PlayerRealm) + 3]}</color>";

        // 경지 상승 & 깨달음 파편 갯수
        UI_MainScene.GetText((int)UI_MainScene.Texts.RealmTrainingRequirementsFragmentofEnlightenmentText).text = $"<color=Black>깨달음의 단편 보유량 : [{g.CurrnetFragmentEnlightenment}]</color>";



        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusLevelText).text = $"<color=purple>종합 레벨 = [{g.Player_Level}]</color>";

        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailNameText).text =
        //    ColorDefinitions.Red + "전투력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + "내공 레벨" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + "외공 레벨" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + "체력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + "기력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "공격력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "방어력" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "치명타 확률 증가" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + "치명타 피해량" + ColorDefinitions.Reset + "\r\n\r\n";

        //UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerStatusDetailText).text =
        //    ColorDefinitions.Red + "9999" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + $"{g.AbilityPoint_ExternalPower_Level}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Cyan + $"{g.AbilityPoint_InnerPower_Level}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + $"{TotalPlayer_Hp}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Green + $"{TotalPlayer_Stamina}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_AttackPower}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_DefensePower}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_Critical}" + ColorDefinitions.Reset + "\r\n\r\n" +
        //    ColorDefinitions.Magenta + $"{CurrentPlayer_CritDamageRate}" + ColorDefinitions.Reset + "\r\n\r\n";
        yield break;
    }

    IEnumerator PlayerPowerTrainingPanelSet()
    {
        //남은 수련기간
        UI_MainScene.GetText((int)UI_MainScene.Texts.PlayerTrainingDayLeftText).text = ColorDefine.DarkGoldenRod + $"남은 수련 기간 : {g.TrainingDayLeft}" + ColorDefine.Reset;

        // 내공 외공 레벨
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerLevelText).text = $"<color=white>LV. [{g.InnerPower_Level}]</color>";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerLevelText).text = $"<color=white>LV. [{g.ExternalPower_Level}]</color>";
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingInnerPowerLevelSlider).GetComponent<Slider>().value = ((float)g.CurrentInnerPower_LevelEXP / g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1]);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PowerTrainingExternalPowerLevelSlider).GetComponent<Slider>().value = ((float)g.CurrentExternalPower_LevelEXP / g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1]);

        // 다음레벨 상승치
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerNextRealmText1).text = $"체력 [{TotalPlayer_Hp} + ("
    + ColorDefine.Green + $"{(PlayerObject.Hp * Mathf.Pow(PlayerObject.Hp_growthvalue, (g.InnerPower_Level + g.ExternalPower_Level - 2)) - PlayerObject.Hp * Mathf.Pow(PlayerObject.Hp_growthvalue, (g.InnerPower_Level + g.ExternalPower_Level - 1))).ToString("F1")}" + ColorDefine.Reset + ")]";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerNextRealmText2).text = $"공격력 [{TotalPlayer_AttackPower} + ("
    + ColorDefine.Green + $"{PlayerObject.AttackPower_growthvalue}" + ColorDefine.Reset + ")]";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerNextRealmText3).text = "";

        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerNextRealmText1).text = $"체력 [{TotalPlayer_Hp} + ("
    + ColorDefine.Green + $"{(PlayerObject.Hp * Mathf.Pow(PlayerObject.Hp_growthvalue, (g.InnerPower_Level + g.ExternalPower_Level - 2)) - PlayerObject.Hp * Mathf.Pow(PlayerObject.Hp_growthvalue, (g.InnerPower_Level + g.ExternalPower_Level - 1))).ToString("F1")}" + ColorDefine.Reset + ")]";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerNextRealmText2).text = $"에너지 [{TotalPlayer_Stamina} + ("
            + ColorDefine.Green + $"({PlayerObject.Stamina_growthvalue}" + ColorDefine.Reset + ")]";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerNextRealmText3).text = $"공격력 [{TotalPlayer_AttackPower} + ("
    + ColorDefine.Green + $"({PlayerObject.AttackPower_growthvalue}" + ColorDefine.Reset + ")]";

        // 무난한 수련 도전적 수련
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerNormalTrainEXPIncreaseText).text = $"경험치 상승량 : ("
        + ColorDefine.AliceBlue + $"{g.InnerPower_NormalTrain_GetEXP[0]} ~ {g.InnerPower_NormalTrain_GetEXP[1]}" + ColorDefine.Reset + ")";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingInnerPowerRiskTrainEXPIncreaseText).text = $"경험치 상승량 : ("
        + ColorDefine.Coral + $"{g.InnerPower_RiskTrain_GetEXP[0]} ~ {g.InnerPower_RiskTrain_GetEXP[1]}" + ColorDefine.Reset + ")";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerNormalTrainEXPIncreaseText).text = $"경험치 상승량 : ("
        + ColorDefine.AliceBlue + $"{g.ExternalPower_NormalTrain_GetEXP[0]} ~ {g.ExternalPower_NormalTrain_GetEXP[1]}" + ColorDefine.Reset + ")";
        UI_MainScene.GetText((int)UI_MainScene.Texts.PowerTrainingExternalPowerRiskTrainEXPIncreaseText).text = $"경험치 상승량 : ("
        + ColorDefine.Coral + $"{g.ExternalPower_RiskTrain_GetEXP[0]} ~ {g.ExternalPower_RiskTrain_GetEXP[1]}" + ColorDefine.Reset + ")";

        yield break;
    }
    IEnumerator PlayerPowerTrainingInnerPowerPanelSet()
    {
        //하단 패널 내공 수련
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(false);
        yield break;
    }
    IEnumerator PlayerPowerTrainingExternalPowerPanelSet()
    {
        //하단 패널 외공 수련
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingInnerPowerBasePanel2).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.PlayerPowerTrainingExternalPowerBasePanel2).SetActive(true);
        yield break;
    }
    IEnumerator PlayerPowerTrainingInnerPowerNormalClick(int exp = 0)
    {
        //내공 일반 수련 클릭

        // 두 값 중 작은 값과 큰 값을 안전하게 구해줌
        int min = Mathf.Min(g.InnerPower_NormalTrain_GetEXP[0], g.InnerPower_NormalTrain_GetEXP[1]);
        int max = Mathf.Max(g.InnerPower_NormalTrain_GetEXP[0], g.InnerPower_NormalTrain_GetEXP[1]);

        // 해당 범위 안의 랜덤 EXP 값 적용
        int randomExp = Random.Range(min, max + 1);// Random.Range 정수형은 max 미포함
        if (exp != 0)    // exp 값 지정시
        {
            randomExp = exp;
        }
        g.CurrentInnerPower_LevelEXP += randomExp;
        g.TotalInnerPower_LevelEXP += randomExp;
        if (g.CurrentInnerPower_LevelEXP >= g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1])
        {
            g.CurrentInnerPower_LevelEXP -= g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1];
            g.InnerPower_Level++;
        }
        // 수련날짜 차감
        g.TrainingDayLeft--;
        StartCoroutine(UIUpdate());
        yield break;
    }
    IEnumerator PlayerPowerTrainingInnerPowerRiskClick()
    {
        //내공 도전 수련 클릭

        // 두 값 중 작은 값과 큰 값을 안전하게 구해줌
        int min = Mathf.Min(g.InnerPower_RiskTrain_GetEXP[0], g.InnerPower_RiskTrain_GetEXP[1]);
        int max = Mathf.Max(g.InnerPower_RiskTrain_GetEXP[0], g.InnerPower_RiskTrain_GetEXP[1]);

        // 해당 범위 안의 랜덤 EXP 값 적용
        int randomExp = Random.Range(min, max + 1);// Random.Range 정수형은 max 미포함
        g.CurrentInnerPower_LevelEXP += randomExp;
        g.TotalInnerPower_LevelEXP += randomExp;
        if (g.CurrentInnerPower_LevelEXP >= g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1])
        {
            g.CurrentInnerPower_LevelEXP -= g.InnerPower_LevelEXP_Required[g.InnerPower_Level - 1];
            g.InnerPower_Level++;
        }
        // 수련날짜 차감
        g.TrainingDayLeft--;
        StartCoroutine(UIUpdate());
        yield break;
    }
    IEnumerator PlayerPowerTrainingExternalPowerNormalClick(int exp = 0)
    {
        //외공 일반 수련 클릭

        // 두 값 중 작은 값과 큰 값을 안전하게 구해줌
        int min = Mathf.Min(g.ExternalPower_NormalTrain_GetEXP[0], g.ExternalPower_NormalTrain_GetEXP[1]);
        int max = Mathf.Max(g.ExternalPower_NormalTrain_GetEXP[0], g.ExternalPower_NormalTrain_GetEXP[1]);

        // 해당 범위 안의 랜덤 EXP 값 적용
        int randomExp = Random.Range(min, max + 1);// Random.Range 정수형은 max 미포함
        if (exp != 0)    // exp 값 지정시
        {
            randomExp = exp;
        }
        g.CurrentExternalPower_LevelEXP += randomExp;
        g.TotalExternalPower_LevelEXP += randomExp;
        if (g.CurrentExternalPower_LevelEXP >= g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1])
        {
            g.CurrentExternalPower_LevelEXP -= g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1];
            g.ExternalPower_Level++;
        }
        // 수련날짜 차감
        g.TrainingDayLeft--;
        StartCoroutine(UIUpdate());
        yield break;
    }
    IEnumerator PlayerPowerTrainingExternalPowerRiskClick()
    {
        //외공 도전 수련 클릭

        // 두 값 중 작은 값과 큰 값을 안전하게 구해줌
        int min = Mathf.Min(g.ExternalPower_RiskTrain_GetEXP[0], g.ExternalPower_RiskTrain_GetEXP[1]);
        int max = Mathf.Max(g.ExternalPower_RiskTrain_GetEXP[0], g.ExternalPower_RiskTrain_GetEXP[1]);

        // 해당 범위 안의 랜덤 EXP 값 적용
        int randomExp = Random.Range(min, max + 1);// Random.Range 정수형은 max 미포함
        g.CurrentExternalPower_LevelEXP += randomExp;
        g.TotalExternalPower_LevelEXP += randomExp;
        if (g.CurrentExternalPower_LevelEXP >= g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1])
        {
            g.CurrentExternalPower_LevelEXP -= g.ExternalPower_LevelEXP_Required[g.ExternalPower_Level - 1];
            g.ExternalPower_Level++;
        }
        // 수련날짜 차감
        g.TrainingDayLeft--;
        StartCoroutine(UIUpdate());
        yield break;
    }

    IEnumerator TutorialEffect(int tutorialNum)
    {
        //튜토리얼 클리어 효과?

        switch (tutorialNum)
        {
            case 1:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock3Panel).SetActive(false);
                GameObject item1 = Managers.Resource.Load<GameObject>($"Item_" + $"Cat");
                Managers.Inventory.AddItem(item1);
                StartCoroutine(InventoryUIUpdate());
                break;
            case 2:
                break;
            case 3:
                UI_MainScene.GetObject((int)UI_MainScene.GameObjects.MainNaviLock3Panel).SetActive(false);
                GameObject item2 = Managers.Resource.Load<GameObject>($"Item_" + $"Cow");
                Managers.Inventory.AddItem(item2);
                StartCoroutine(InventoryUIUpdate());
                break;
            case 4:
                break;
        }


        yield break;
    }
    IEnumerator InventoryUIUpdate()
    {
        // 인벤토리에서 실제 들어있는 prefab UI상에 업데이트
        int usedSlotNum = Managers.Inventory.GetSlotUsedNum();

        for (int i = 0; i < usedSlotNum; i++)
        {
            GameObject slotObj = UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InventorySlot1 + i);
            //Item item = Managers.Inventory.GetItem(i).GetComponent<Item>();
            GameObject prefab = Managers.Inventory.GetPrefab(i);

            if (slotObj != null && prefab != null)
            {
                slotObj.GetComponent<Item>().id = prefab.GetComponent<Item>().id;
                slotObj.GetComponent<Item>().itemName = prefab.GetComponent<Item>().itemName;
                slotObj.GetComponent<Image>().sprite = prefab.GetComponent<Item>().icon;
                slotObj.GetComponent<Item>().description = prefab.GetComponent<Item>().description;
                slotObj.GetComponent<Item>().type = prefab.GetComponent<Item>().type;
                slotObj.GetComponent<Item>().maxStack = prefab.GetComponent<Item>().maxStack;
            }
        }


        yield break;
    }
    IEnumerator PlayerNameWriteOKButtonClick()
    {
        g.Player_Name = UI_MainScene.GetInputField((int)UI_MainScene.InputFields.PlayerNameInputField).text;
        isNameWriteComplete = true;
        yield break;
    }
    IEnumerator TutorialClickButtonClick()
    {
        if (isTutorialCanClick)
            isTutorialButtonClick = true;
        yield break;
    }
    IEnumerator TutorialOKButtonClick()
    {
        isTutorialEnd = true;
        yield break;
    }
    IEnumerator StorySkipButtonClick()
    {
        firstTutorialSkip = true;
        StoryState = (int)MainSceneState.Standby;
        FirstTutorialComplete = true;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StorySkipButton).SetActive(false);
        StartCoroutine(TutorialEffect(1));
        StartCoroutine(TutorialEffect(3));
        yield break;
    }
    IEnumerator LobbyBackGroundClick()
    {
        StartCoroutine(LobbyUIClear());

        yield break;
    }
    IEnumerator LobbyInnClick()
    {
        if (!UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus1Panel).activeSelf)
        {
            StartCoroutine(LobbyUIClear());
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyBackGroundPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus1Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus2Panel).SetActive(false);
        }
        else
        {
            //Inn 이동
            StartCoroutine(InnStart());
        }
        yield break;
    }
    IEnumerator LobbyQuestBoardClick()
    {
        if (!UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus2Panel).activeSelf)
        {
            StartCoroutine(LobbyUIClear());
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyBackGroundPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus1Panel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.LobbyFocus2Panel).SetActive(true);
        }
        else
        {
            //QuestBoard 이동
            StartCoroutine(QuestBoardStart());
        }

        yield break;
    }

    IEnumerator InnBackGroundClick()
    {
        StartCoroutine(InnUIClear());

        yield break;
    }
    IEnumerator InnFocus1Click()
    {
        if (!UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1Panel).activeSelf)
        {
            StartCoroutine(InnUIClear());
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnBackGroundPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1Panel).SetActive(true);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2Panel).SetActive(false);
        }
        else
        {
            //무공서 구입
        }

        yield break;
    }
    IEnumerator InnFocus2Click()
    {
        if (!UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2Panel).activeSelf)
        {
            StartCoroutine(InnUIClear());
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnBackGroundPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus1Panel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.InnFocus2Panel).SetActive(true);
        }
        else
        {
            //요리
        }

        yield break;
    }
    IEnumerator UIBackButtonClick()
    {
        switch ((int)StoryState)
        {
            case (int)MainSceneState.Lobby:
                break;
            case (int)MainSceneState.Inn:
                StartCoroutine(LobbyUIClear());
                StoryState = (int)MainSceneState.Lobby;
                break;
            case (int)MainSceneState.QuestBoard:
                StartCoroutine(LobbyUIClear());
                StoryState = (int)MainSceneState.Lobby;
                break;
        }

        yield break;
    }

    IEnumerator GetItem(int itemID)
    {
        GameObject Item = Extension.LoadItemPrefabObjectFromItemID(itemID);
        Managers.Inventory.AddItem(Item);

        yield break;
    }

    IEnumerator UseItem(int clickIndex)
    {
        // 인벤토리에서 클릭한 item index 번호
        int index = 0;
        Managers.Inventory.UseItem(index);

        yield break;
    }

    IEnumerator UIUpdate()
    {
        // param 변경시 전체 Param Diplay UI 업데이트
        StartCoroutine(PlayerRealmTrainingPanelSet());
        StartCoroutine(PlayerPowerTrainingPanelSet());

        yield break;
    }
    IEnumerator TextBoxClick()
    {
        StoryBoxClick = true;
        yield break;
    }
    IEnumerator StoryTextWaitDisplay()
    {

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplaySetPanel).SetActive(true);

        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(false);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(false);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(false);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(true);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(true);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(true);
        yield return new WaitForSeconds(0.2f);
        if (!ShouldContinue())
            yield break;
        isTextBoxEffectRunning = false;

        yield break;
    }
    bool ShouldContinue()
    {
        if (StoryState != (int)MainSceneState.StoryRunning || isStoryTyping)
        {
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplaySetPanel).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel1).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel2).SetActive(false);
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.StoryTextWaitDisplayPanel3).SetActive(false);
            isTextBoxEffectRunning = false;
            return false;
        }
        return true;
    }
    void LoadStatus()
    {
        // NewGame 일 경우 정보 없으므로 생성
        if (g.NewGame)
        {
            g.SaveInit();
            g.LoadAll();
        }

    }

    void ParamSet()
    {
        // 사용할 Parameter 값 저장
        StoryDelayTime = 0.1f;
        isAlwaysClickOn = false;
        g.CurrentActivePoint = 4;
    }



    bool PlayerInit()
    {
        try
        {

            PlayerObject = Player.PlayerObject;

            TotalPlayer_Hp = PlayerObject.Hp * Mathf.Pow(PlayerObject.Hp_growthvalue, (PlayerObject.InnerPower_Level + PlayerObject.ExternalPower_Level - 2));
            TotalPlayer_Stamina = PlayerObject.Stamina + PlayerObject.Stamina_growthvalue * (PlayerObject.ExternalPower_Level - 1);
            TotalPlayer_AttackPower = PlayerObject.AttackPower + PlayerObject.AttackPower_growthvalue * (PlayerObject.InnerPower_Level + PlayerObject.ExternalPower_Level - 2);
            TotalPlayer_DefensePower = PlayerObject.DefensePower;
            TotalPlayer_DefenseConstant = PlayerObject.DefenseConstant;
            TotalPlayer_Critical = PlayerObject.CritRate;
            TotalPlayer_CriticalDamageRate = PlayerObject.CriticalDamageRate;

            // 나중에 save 된거 보고 수정 필요
            CurrentPlayer_Hp = TotalPlayer_Hp;
            CurrentPlayer_Stamina = TotalPlayer_Stamina;
            CurrentPlayer_AttackPower = TotalPlayer_AttackPower;
            CurrentPlayer_Critical = TotalPlayer_Critical;
            CurrentPlayer_CriticalDamageRate = TotalPlayer_CriticalDamageRate;
            CurrentPlayer_DefensePower = TotalPlayer_DefensePower;

            return true;
        }
        catch
        {
            return false;
        }
    }

    void UpdateShadowPanelsAroundHighlight(RectTransform highlight)
    {
        RectTransform canvasRect = highlight.GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        Vector3[] worldCorners = new Vector3[4];
        highlight.GetWorldCorners(worldCorners);

        Vector3 bottomLeft = worldCorners[0];
        Vector3 topRight = worldCorners[2];

        Vector2 hlMin = RectTransformUtility.WorldToScreenPoint(null, bottomLeft);
        Vector2 hlMax = RectTransformUtility.WorldToScreenPoint(null, topRight);

        float highlightHeight = hlMax.y - hlMin.y;
        float halfHeight = highlightHeight * 0.5f;

        // 전체 shadow false
        TutorialRoundShadowOff();

        // 1. Top 패널: highlight 위 영역 + 여유
        SetPanelRect(
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowTopPanel).GetComponent<RectTransform>(),
            new Vector2(0, hlMax.y + halfHeight),
            new Vector2(Screen.width, Screen.height)
        );

        // 2. Bottom 패널: highlight 아래 영역 + 여유
        SetPanelRect(
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowBottomPanel).GetComponent<RectTransform>(),
            new Vector2(0, 0),
            new Vector2(Screen.width, hlMin.y - halfHeight)
        );

        // 3. Left 패널 (기존 그대로)
        SetPanelRect(
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowLeftPanel).GetComponent<RectTransform>(),
            new Vector2(0, hlMin.y),
            new Vector2(hlMin.x, hlMax.y)
        );

        // 4. Right 패널 (기존 그대로)
        SetPanelRect(
            UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowRightPanel).GetComponent<RectTransform>(),
            new Vector2(hlMax.x, hlMin.y),
            new Vector2(Screen.width, hlMax.y)
        );
    }
    void TutorialRoundShadowOn()
    {
        // 전체 shadow on
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowRoundPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowTopPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowBottomPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowLeftPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowRightPanel).SetActive(false);
    }
    void TutorialRoundShadowOff()
    {
        // 전체 shadow false
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowRoundPanel).SetActive(false);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowTopPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowBottomPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowLeftPanel).SetActive(true);
        UI_MainScene.GetObject((int)UI_MainScene.GameObjects.TutorialShadowRightPanel).SetActive(true);
    }
    void SetPanelRect(RectTransform panel, Vector2 screenMin, Vector2 screenMax)
    {
        RectTransform canvasRect = panel.parent.GetComponent<RectTransform>();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenMin, null, out Vector2 localMin);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenMax, null, out Vector2 localMax);

        Vector2 size = localMax - localMin;

        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.zero;
        panel.pivot = Vector2.zero;
        panel.anchoredPosition = localMin;
        panel.sizeDelta = size;
    }

    public override void Clear()
    {

    }
}
