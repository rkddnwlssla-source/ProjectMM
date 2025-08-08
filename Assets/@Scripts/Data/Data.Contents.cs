using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;
using static Item;

namespace Data
{
    #region StoryData // 신버전, 2025.05~
    /// <summary>
    /// Excel 형식으로 제작
    /// .csv -> UTF-8 형식으로 저장
    /// StoryData.csv(UTF-8) 로 전달 -> Unity -> StoryData.Json 으로 변환
    /// 
    /// ScenarioData & EventData 두개로 구분
    /// 
    /// 정확한 구분 기준은 미정
    /// 
    /// 동일한 templete 사용예정 => 별도로 관리해야될듯
    /// 
    /// * 모든 선택지 및 번호 매김은 1부터 진행, 0은 공백과 동일하게 인식
    /// </summary>

    [Serializable]
    public class ScenarioData
    {
        public int DataTemplateID;       // 소스내부 전역구분 MainScenarioData.DataTemplateID -> 10001번부터 순차적으로 시작
        public int ScenarioSN;           // 메인 서브 구분자 (에필로그 = 0, main = 1, sub = 2)
        public int RelCharacterID;       // 관계 인물ID(Default 0 관계 없음, 숫자 101~199, 101=수상한 노인, 102=, 103=... ) / 우호도
        public int RelClanID;            // 관계 문파ID(Default 0 관계 없음, 숫자 201~199, 201=, 202=, 203=... ) / 우호도 및 명성
        public int StoryYear;            // 스토리 발생 년도(1115~1130)
        public int StroyMonth;           // 스토리 발생 달(01~12)
        public int ScenarioID;           // 기획자가 Scenario구분하기 위한 ID - 4자리 고정, 숫자(1~9(시나리오 구분)+ 01~99(시나리오 진행도) + 1~9(시나리오 가지))
        public int StoryID;              // 기획자가 Story구분하기 위한 ID - 1 ~ 999
        public string StoryName;         // 스토리 명칭(부제)
        public string StoryDetail;       // 스토리 내용
        public string Choices1;          // (Default 0 일시 아무것도 안뜸)1번째 선택지 내용
        public string Choices2;          // (Default 0 일시 아무것도 안뜸)2번째 선택지 내용
        public string Choices3;          // (Default 0 일시 아무것도 안뜸)3번째 선택지 내용
        public int ChoiceEffectID1;      // (Default 0=효과 없음) 1번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
        public int ChoiceEffectID2;      // (Default 0=효과 없음) 2번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
        public int ChoiceEffectID3;      // (Default 0=효과 없음) 3번째 선택지 고를시 발생 Effect, Effect Templete의 EffectID에 매칭하여 미리 만들어둔 Effect 발생
        public int NextStoryID0;         // (Default 0)선택지 없을시 진행될 StoryID
        public int NextStoryID1;         // (Default 0)선택지 1번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
        public int NextStoryID2;         // (Default 0)선택지 2번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
        public int NextStoryID3;         // (Default 0)선택지 3번 선택 이후 다음 스토리 진행될시, 진행될 StoryID
        public int SpeackerID;           // (Default 0=시스템) 인물 ID 1001~1999, 1001=Player , 1002=, 1003= )		-> 인물ID 와 초상화ID 는 같이 가져가는게 좋을듯(전체ID가 아님, 추후 Speaker =011, PortraitID =021 이런식으로, 수상한노인초상화=055, 011055, 021055 이렇게 가져가는게 맞을듯)
        public int PortraitID;           // (Default 0=초상화 없음) 초상화 ID 1001~1999, 1001=Player, 1002=, 1003= )
        public int BackgroundID;         // 대화 중 나오는 배경화면 1=서화루, 2=저잣거리
        public int ClickEffectID;        // 대화창 클릭시 발생되는 효과, 0 = 다음대화시작, 1 = 대화종료, 2 =선택지 발생, 3 = 전투발생 ,11 = 플레이어이름입력
    }
    [Serializable]
    public class ScenarioDataLoader : ILoader<int, ScenarioData>
    {
        public List<ScenarioData> ScenarioData = new List<ScenarioData>();

        public Dictionary<int, ScenarioData> MakeDict()
        {
            Dictionary<int, ScenarioData> dict = new Dictionary<int, ScenarioData>();
            foreach (ScenarioData scenarioData in ScenarioData)
                dict.Add(scenarioData.DataTemplateID, scenarioData);

            return dict;
        }
    }


    [Serializable]
    public class StoryEventData
    {
        public int DataTemplateID;       // 소스내부 전역구분용, EventData.DataTemplateID -> 20001번부터 순차적으로 시작 
        public int EventID;              // 기획자가 Story구분하기 위한 ID (최소 3자리 생각중) -> 영문 + 숫자 
        public string EventName;         // 이벤트 명칭(부제 -> 흉, 길, 대길)
        public string EventDetail;       // 이벤트 내용
        public int EventEffectNo;        // 이벤트 발생 효과(1 = 수련 효과 50% 증가, 2 =의뢰 보상 50% 증가, 3 =수련 효과 100% 증가, 4=의뢰 보상 100% 증가, 5 = 수련 효과 50% 감소, 6 = 의뢰 보상 50% 감소, 7 = 금전 획득, 10=수련효과 50%증가&의뢰 보상 50%증가... ~ 999)

    }
    [Serializable]
    public class StoryEventDataLoader : ILoader<int, StoryEventData>
    {
        public List<StoryEventData> StoryEventData = new List<StoryEventData>();

        public Dictionary<int, StoryEventData> MakeDict()
        {
            Dictionary<int, StoryEventData> dict = new Dictionary<int, StoryEventData>();
            foreach (StoryEventData storyEventData in StoryEventData)
                dict.Add(storyEventData.DataTemplateID, storyEventData);

            return dict;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    //    EffectNo 이펙트 내용                          이펙트 value 룰
    //          1	다음 대화 시작	                    default=0 다음 대화 시작
    //          2	대화 종료                           default=0 대화 종료
    //          3	선택지 발생                         default=0 선택지 발생
    //          4	전투 발생                           1 = 포목점 유씨, 2 = 풍한위, 3=의문의 무사 등등 value 별 전투 대상 등장
    //          5	재화 변동                           default=0, value 값이 재화(금전)에 직접 영향, 단위를 초과할 시 단위에 맞춰서 자동으로 지급
    //          6	무공서 획득                         default=0 랜덤 무공서 획득, 1=칠매검, 2=창궁검법, 3=천성검 등등
    //          7	음식 획득                           default=0 랜덤 음식 획득, 1=~등등
    //          8	우호도 변동                         default=0, value 값이 우호도에 직접 영향
    //          9	명성 변동                           default=0, value 값이 명성에 직접 영향
    //          10	듀토리얼 진행                       default=0 
    //          11	칭호 획득                           default=0 , 1=소협, 2= 등등
    //          12	시나리오 진행                       default=0 
    //          13	기분 변동                           default=0 , 1= 증가, -1= 감소
    //          14	아이템 획득                         default=0 , 1=소환단, 2=사용가능한 소환단 등등
    //          15	플레이어 이름 설정


    [Serializable]
    public class StoryEffectData
    {
        public int DataTemplateID;       // 소스내부 전역구분용, EffectData.DataTemplateID -> 30001번부터 순차적으로 시작
        public int EffectID;             // Effect 구분 위한 ID(1~999)
        public int EffectNo1;            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
        public int EffectValueNo1;       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
        public int EffectNo2;            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
        public int EffectValueNo2;       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
        public int EffectNo3;            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
        public int EffectValueNo3;       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
        public int EffectNo4;            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
        public int EffectValueNo4;       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
        public int EffectNo5;            // (Default 0=효과 없음)첫번째 발생 effect(미정, 규칙 설정 필요, 1~99특정 효과 및 이벤트 발생, 1= 우호도 변동, 2=명성변동, 10= 전투발생, 50 = 다음 스토리 시작, 51= 우호도 변동하며 다음스토리 시작)
        public int EffectValueNo5;       // (Default 0=효과 없음)첫번째 발생 effect 효과 값,(-가능, 소수점은 추후 고려)
    }
    [Serializable]
    public class StoryEffectDataLoader : ILoader<int, StoryEffectData>
    {
        public List<StoryEffectData> StoryEffectData = new List<StoryEffectData>();

        public Dictionary<int, StoryEffectData> MakeDict()
        {
            Dictionary<int, StoryEffectData> dict = new Dictionary<int, StoryEffectData>();
            foreach (StoryEffectData storyEffectData in StoryEffectData)
                dict.Add(storyEffectData.DataTemplateID, storyEffectData);

            return dict;
        }
    }


    [Serializable]
    public class ScenarioSelectData
    {
        public int DataTemplateID;       // 소스내부 전역구분 MainScenarioData.DataTemplateID -> 40001번부터 순차적으로 시작, SubSecenarioData.DataTemplateID -> 20001번부터 순차적으로 시작
        public int CurrentScenarioID1;   // 현재 ScenarioID, ScenarioDataSelect Templete 마다 고유하게 1개의 number만 존재
        public int NextScenarioID1;      // 명성 우호도 동시만족시 진입되는 시나리오ID
        public int NextScenarioID2;      // 명성 우호도 만족 안될시 진입되는 시나리오ID
        public int FriendshipCheck;      // (Dafault 0 일시 우호도 상관 없는 스토리) 일정 우호도 도달 체크,
        public int ReputationCheck;      // (Default 0 일시 명성 상관 없는 스토리)일정 명성 도달 체크
    }
    [Serializable]
    public class ScenarioSelectDataLoader : ILoader<int, ScenarioSelectData>
    {
        public List<ScenarioSelectData> ScenarioSelectData = new List<ScenarioSelectData>();

        public Dictionary<int, ScenarioSelectData> MakeDict()
        {
            Dictionary<int, ScenarioSelectData> dict = new Dictionary<int, ScenarioSelectData>();
            foreach (ScenarioSelectData scenarioSelectData in ScenarioSelectData)
                dict.Add(scenarioSelectData.DataTemplateID, scenarioSelectData);

            return dict;
        }
    }





    #endregion


    [System.Serializable]
    public class ItemData
    {
        public int id;
        public string name;
        public string description;
        public string iconPath;
        public ItemType type;
        public int maxStack;
    }

    [System.Serializable]
    public class ItemDataLoader : ILoader<int, ItemData>
    {
        public List<ItemData> items = new List<ItemData>();

        public Dictionary<int, ItemData> MakeDict()
        {
            var dict = new Dictionary<int, ItemData>();
            foreach (var item in items)
                dict.Add(item.id, item);
            return dict;
        }
    }

    [Serializable]
    public class SkillData
    {
        public int DataTemplateID;                   // 소스내부 전역구분 Skill Data -> 임시로 50001 번부터 시작
        public EClan Clan;                           // 문파
        public ESkillGrade SkillGrade;               // 등급       (기본값 Low)
        public string ManualName;                    // 무공서명
        public string SkillName;                     // 스킬명
        public ESkillPowerType PowerType;            // 스킬속성
        public ESkillAttackDefense AttackDefense;    // 공격,방어, 체력
        public ESkillSpeedRange SpeedRange;          // 속도, 사거리
        public ESkillRangeType RangeType;            // 단일/다중 대상

        public string Description;                   // 스킬설명
        public string Script;                        // 스크립트
        public EElement Element;                     // 스킬속성
        public ELineage Lineage;                     // 스킬계열
        public ESkillCategory Category;              // 무공분류

        public ESkillType ESkillType;                // 기술타입
        public ETurnCostType TurnCostType;           // 턴소모타입 (기본값 Turn)
        public ESkillTarget SkillTarget;             // 스킬 대상   (기본값 Self)
        public int EnergyCost;                       // 기력소모

        public int Level;                            // 레벨
        public int HitCount;                         // 타격횟수

        public float ExternalPowerWeight;            // 외공가중치
        public float InnerPowerWeight;               // 내공가중치

        public int Speed;                            // 속도
        public int Range;                            // 사거리
        public EDefenseIgnore IgnoreDefense;         // 방어무시
        public int DefenseValue;


        public float DamageMultiplier1;              // 공격계수
        public int AttackConstant1;                  // 공격상수
        public float DamageMultiplier2;
        public int AttackConstant2;
        public float DamageMultiplier3;
        public int AttackConstant3;
        public float DamageMultiplier4;
        public int AttackConstant4;
        public float DamageMultiplier5;
        public int AttackConstant5;
    }
    [Serializable]
    public class SkillDataLoader : ILoader<int, SkillData>
    {
        public List<SkillData> SkillData = new List<SkillData>();

        public Dictionary<int, SkillData> MakeDict()
        {
            Dictionary<int, SkillData> dict = new Dictionary<int, SkillData>();
            foreach (SkillData skillData in SkillData)
                dict.Add(skillData.DataTemplateID, skillData);

            return dict;
        }
    }

    [Serializable]
    public class SkillHitEffectLinkData                         // 실제 효과가 아닌, 스킬이랑 효과 연결
    {
        public int DataTemplateID;                              // 소스내부 전역구분 SkillHitEffectLinkData -> 임시로 60001 번부터 시작
        public string SkillName;                                // 연결된 스킬 ID

        public int HitOrder;                                    // 타격 순서 (1타, 2타 등)
        public int EffectOrder;                                 // 효과 순서 (여러 효과 순차 적용)

        public ESkillEffectName EffectName;                     // 효과 이름
        public int Duration;                                    // 지속 시간 (턴 단위)
        public int MaxStack;                                    // 최대 중첩 수

        public EEffectTriggerCondition TriggerCondition;        // 트리거 조건 (예: 적 체력 50% 이하 등)
        public EEffectTriggerTiming TriggerTiming;              // 트리거 타이밍 (예: 타격 직후, 상태 이상 후 등)

        public float Probability;                               // 발동 확률 % 기준
        public EEffectTarget TargetType;                        // 발동 대상 
    }
    [Serializable]
    public class SkillHitEffectDataLinkLoader : ILoader<int, SkillHitEffectLinkData>
    {
        public List<SkillHitEffectLinkData> SkillHitEffectList = new List<SkillHitEffectLinkData>();

        public Dictionary<int, SkillHitEffectLinkData> MakeDict()
        {
            Dictionary<int, SkillHitEffectLinkData> dict = new Dictionary<int, SkillHitEffectLinkData>();
            foreach (SkillHitEffectLinkData data in SkillHitEffectList)
                dict.Add(data.DataTemplateID, data);
            return dict;
        }
    }
    [Serializable]
    public class SkillNormalEffectLinkData                      // 실제 효과가 아닌, 스킬이랑 효과 연결
    {
        public int DataTemplateID;                              // 소스내부 전역구분 SkillNormalEffectLinkData -> 임시로 70001 번부터 시작
        public string SkillName;                                // 연결된 스킬 ID

        public int EffectOrder;                                 // 효과 순서 (1, 2, 3... 순차 적용)

        public ESkillEffectName EffectName;                     // 효과 이름
        public int Duration;                                    // 지속 시간 (턴 단위)
        public int MaxStack;                                    // 최대 중첩 수

        public EEffectTriggerCondition TriggerCondition;        // 트리거 조건
        public EEffectTriggerTiming TriggerTiming;              // 트리거 타이밍

        public float Probability;                               // 발동 확률 % 기준
        public EEffectTarget TargetType;                        // 발동 대상 
    }
    [Serializable]
    public class SkillNormalEffectDataLinkLoader : ILoader<int, SkillNormalEffectLinkData>
    {
        public List<SkillNormalEffectLinkData> SkillNormalEffectList = new List<SkillNormalEffectLinkData>();

        public Dictionary<int, SkillNormalEffectLinkData> MakeDict()
        {
            Dictionary<int, SkillNormalEffectLinkData> dict = new Dictionary<int, SkillNormalEffectLinkData>();
            foreach (SkillNormalEffectLinkData data in SkillNormalEffectList)
                dict.Add(data.DataTemplateID, data);
            return dict;
        }
    }

    [Serializable]
    public class SkillEffectData
    {
        public int DataTemplateID;                              // 소스내부 전역구분 SkillEffectData -> 임시로 80001 번부터 시작
        public ESkillEffectName EffectName;                     // 효과명
        public EEffectType EffectType;                          // 타입 stat/damage/heal
        public EEffectTarget TargetType;                        // 대상 (자신,상대)
        public EEffectStat StatType;                            // 능력치 공격력,방어력,hp etc
        public EEffectBaseStat BaseStatType;                    // 기본능력치 효과 기준되는 능력치
        public float BaseRatio;                                 // 기본 계수
        public EEffectValueType ValueType;                      // 값타입 고정값, 퍼센트값
        public float Value;                                     // 값
        public string SKillEffectName;                          // 상태명 적용되는 상태 이름
        public string Description;                              // 설명
    }
    [Serializable]
    public class SkillEffectDataLoader : ILoader<int, SkillEffectData>
    {
        public List<SkillEffectData> EffectList = new List<SkillEffectData>();

        public Dictionary<int, SkillEffectData> MakeDict()
        {
            Dictionary<int, SkillEffectData> dict = new Dictionary<int, SkillEffectData>();
            foreach (SkillEffectData data in EffectList)
                dict.Add(data.DataTemplateID, data);
            return dict;
        }
    }
}