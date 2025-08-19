using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public static class Define
{
    public enum EScene
    {
        Unknown,
        TitleScene,
        GameScene,
        MainScene,
        BattleScene,
    }

    public enum EUIEvent
    {
        Click,
        PointerDown,
        PointerUp,
        Drag,
    }

    public enum EJoystickState
    {
        PointerDown,
        PointerUp,
        Drag,
    }

    public enum ESound
    {
        Bgm,
        Effect,
        Max,
    }

    // Scene내에 객체로 존재시킬 것들... 플레이어 및 적, 혹은 물체?, 환경?
    public enum EObjectType
    {
        None,         // 기본상태
        Character,    // 캐릭터, 플레이어와 적을 묶은 일반적인 표현
        Skill,        // 스킬자체를 하나의 오브젝트로 사용 - 프리팹화 해서 당겨오기

        // 사용안함
        Environment,  // 환경, 게임 환경이나 배경
        Projectile,   // 프로젝트타일, 발사체, 미사일 등의 오브젝트
        Item,         // 아이템, 장비나 소비품 등의 게임 내 아이템
        Obstacle      // 장애물, 통과할 수 없는 장애물
    }

    public enum ECharacterType
    {
        None,
        Player,    // 플레이어
        Enemy,     // 적
        NPC        // NPC
    }

    public enum ECharacterState
    {
        None,
        Idle,
        Move,
        Skill,
        Dead
    }
    public enum PlayerStatLevelType
    {
        None,
        Stamina_Level,
        InnerPower_Level,
        AttackConstant_Level,
        AttackMultiplier_Level
    }


    #region Skill 관련
    // SKill 관련

    public enum EElement
    {
        [Description("없음")]
        None,

        [Description("일반")]
        Normal,

        [Description("풍")]
        Wind,

        [Description("화")]
        Fire,

        [Description("수")]
        Water,

        [Description("목")]
        Wood,

        [Description("금")]
        Metal,

        [Description("토")]
        Earth,

        [Description("빙")]
        Ice,

        [Description("마")]
        Dark,

        [Description("독")]
        Neutral
    }
    public enum ELineage
    {
        [Description("없음")]
        None,

        [Description("정파류")]
        Justice,

        [Description("사파류")]
        Evil,

        [Description("마교류")]
        Demonic
    }

    public enum ESkillCategory
    {
        [Description("없음")]
        None,

        [Description("검법")]
        Sword,

        [Description("권법")]
        Fist,

        [Description("도법")]
        Saber,

        [Description("경공")]
        Qinggong,

        [Description("암기")]
        Hidden,

        [Description("창법")]
        Spear,

        [Description("장법")]
        Palm,

        [Description("신법")]
        Divine,

        [Description("음공")]
        Dark,

        [Description("체법")]
        Body,

        [Description("진법")]
        Formation,

        [Description("독공")]
        Poison,

        [Description("선법")]
        Sage
    }
    public enum ESkillType
    {
        [Description("없음")]
        None,

        [Description("공격")]
        Attack,

        [Description("방어")]
        Defense,

        [Description("강화")]
        Buff,

        [Description("약화")]
        Debuff,

        [Description("회복")]
        Heal,

        [Description("해제")]
        Cleanse
    }
    public enum ESkillRangeType
    {
        [Description("단일")]
        Single,

        [Description("다중")]
        Multi
    }
    public enum ESkillAttackDefense
    {
        [Description("없음")]
        None,

        [Description("공격")]
        Attack,

        [Description("방어")]
        Defense,

        [Description("체력")]
        Health
    }
    public enum ESkillSpeedRange
    {
        [Description("없음")]
        None,

        [Description("속도")]
        Speed,

        [Description("사거리")]
        Range
    }
    public enum ESkillPowerType
    {
        [Description("내공")]
        InnerPower,

        [Description("외공")]
        ExternalPower
    }
    public enum ETurnCostType
    {
        [Description("비턴소모")]
        NoTurn,

        [Description("턴소모")]
        Turn
    }

    public enum ESkillTarget
    {
        [Description("자신")]
        Self,

        [Description("적")]
        Enemy,

        [Description("모두")]
        Both
    }
    public enum ESkillGrade
    {
        [Description("하급")]
        Low,

        [Description("중급")]
        Mid,

        [Description("상급")]
        High,

        [Description("최상급")]
        Top,

        [Description("상승")]
        Ascend
    }
    public enum EDefenseIgnore
    {
        [Description("방어비무시")]
        IgnoreNo,

        [Description("방어무시")]
        IgnoreYes
    }
    public enum EClan
    {
        [Description("없음")]
        None,

        [Description("남궁세가")]
        Namgoong,

        [Description("화산파")]
        Hwasan,

        [Description("묘용세가")]
        Myoyong,

        [Description("제갈세가")]
        Jegal,

        [Description("하북팽가")]
        HabukPang,

        [Description("사천당가")]
        SacheonDang,

        [Description("개방")]
        Gaebang,

        [Description("소림")]
        Sorim,

        [Description("종남파")]
        Jongnam,

        [Description("곤륜파")]
        Gonyun,

        [Description("공동파")]
        Gongdong,

        [Description("무당파")]
        Moodang,

        [Description("청성파")]
        Cheongseong,

        [Description("점창파")]
        Jomchang,

        [Description("해남파")]
        Hainam,

        [Description("혈도문")]
        Hyuldomun,

        [Description("백골애")]
        Baekgolae,

        [Description("백련교")]
        Baekryeon,

        [Description("흑사문")]
        Heuksa,

        [Description("음기문")]
        Eumgi,

        [Description("패왕문")]
        Paewang,

        [Description("녹림도")]
        Noklim,

        [Description("장강수로채")]
        Janggang,

        [Description("하오문")]
        Hao,

        [Description("살문")]
        Salmoon
    }
    #endregion
    #region SkillEffect
    public enum ESkillEffectName
    {
        [Description("없음")]
        None,

        [Description("방심")]
        Careless,

        [Description("빈틈")]
        Opening,

        [Description("방어_강화")]
        DefUp,

        [Description("공격_강화")]
        AtkUp,

        [Description("집중")]
        Focus,

        [Description("방어_약화")]
        DefDown,

        [Description("추가_피해")]
        ExtraDamage,

        [Description("지속_피해")]
        DoT, // Damage over Time

        [Description("회복")]
        Heal,

        [Description("출혈")]
        Bleed,

        [Description("중독")]
        Poison,

        [Description("외공강화")]
        PhysicalAtkUp,

        [Description("내공강화")]
        MagicalAtkUp,

        [Description("내상")]
        InternalInjury,

        [Description("외상")]
        ExternalInjury,

        [Description("탈진")]
        Exhaustion,

        [Description("간파")]
        Insight,

        [Description("압도")]
        Overwhelm,

        [Description("속공_피해")]
        RapidStrike,

        [Description("충격_피해")]
        ShockDamage,

        [Description("제압")]
        Suppress,

        [Description("무력화")]
        Disable,

        [Description("혼란")]
        Confusion,

        [Description("경직")]
        Stiffness,

        [Description("속박")]
        Bind,

        [Description("공격_약화")]
        AtkDown,

        [Description("둔화")]
        Slow,

        [Description("재생")]
        Regeneration,

        [Description("은신")]
        Stealth,

        [Description("강기")]
        QiBoost,

        [Description("분노")]
        Rage,

        [Description("가속")]
        Haste,

        [Description("속행")]
        SwiftMove,

        [Description("강타")]
        HeavyStrike,

        [Description("구속")]
        Restrain
    }
    public enum EEffectTriggerCondition         //트리거조건
    {
        [Description("on_hit")]
        on_hit,
        [Description("on_critical")]
        on_critical,
        [Description("on_skill_use")]
        skillUse,
    }

    public enum EEffectTriggerTiming            //트리거타이밍
    {
        [Description("after")]
        after,
        [Description("before")]
        before,
    }

    public enum EEffectTarget                   //대상
    {
        [Description("자신")]
        Self,
        [Description("상대")]
        Enemy,
    }
    public enum EEffectType
    {
        [Description("없음")]
        None = 0,
        [Description("stat")]
        Stat = 1,
        [Description("damage")]
        Damage = 2,
        [Description("heal")]
        Heal = 3,  
    }
    public enum EEffectStat
    {
        [Description("없음")]
        None = 0,

        [Description("체력")]
        HP,

        [Description("기력")]
        Stamina,

        [Description("공격력")]
        AttackPower,

        [Description("방어력")]
        DefensePower,

        [Description("치명타율")]
        CriticalRate,

        [Description("치명피해율")]
        CriticalDamage,

        [Description("정확도")]
        HitRate,

        [Description("속도")]
        Speed,

        [Description("외공레벨")]
        ExternalPowerLevel,

        [Description("내공레벨")]
        InnerPowerLevel,

        [Description("리롤_기회")]
        SkillRerollCount,

        [Description("기력_회복_횟수")]
        StaminaRecoveryCount
    }
    public enum EEffectBaseStat
    {
        [Description("없음")]
        None = 0,
        [Description("공격력")]
        AttackPower = 1,                 // 공격력
        [Description("속도")]
        Speed = 2,                       // 속도
        [Description("힘")]
        Strength = 3,                    // 힘
        [Description("내공레벨")]
        InnerPowerLevel = 4,             // 내공레벨
        [Description("외공레벨")]
        ExternalPowerLevel = 5,          // 외공레벨

    }
    public enum EEffectValueType
    {
        [Description("없음")]
        None = 0,
        [Description("fixed")]
        Fixed,                      // 고정 수치
        [Description("percent")]
        Percent,                    // 비율 적용 (ex: MaxHP * 0.1)
    } 
    #endregion



    public enum BattleLevel  // Battle에 사용될 파라미터값들  
    {
        InnerPowerLevel = 0,     // 내공 레벨 (INNER_POWER_LEVEL)
        OuterPowerLevel,         // 외공 레벨 (OUTER_POWER_LEVEL)
        SkillLevel,              // 스킬 레벨 (SKILL_LEVEL)
        Realm                     // 경지 (REALM)
    }
    public enum BattleParamter  // Battle에 사용될 파라미터값들  
    {
        None =0,                 // SKill 사용시, 재화 미필요
        Hp,                      // 체력
        Power,                   // 공력
        Stamina,                 // 기력 (STAMINA)
        InnerPower,              // 내공 (INNER_POWER)
        AttackPower,             // 공격력 (ATTACK_POWER)
        Defense,                 // 방어력 (DEFENSE)
        CritRate,                // 치명타율 (CRIT_RATE)
        CritDamageRate,          // 치명피해율 (CRIT_DAMAGE_RATE)
        StaminaRecovery,         // 기력 회복량 (STAMINA_RECOVERY)
        EvasionRate,             // 회피율 (EVASION_RATE)
        AccuracyRate,            // 명중률 (ACCURACY_RATE)
        Speed,                   // 속도 (SPEED)
        InnateEnergy,            // 선천진기 (INNATE_ENERGY)
        HealthPerTick,           // HPT (HEALTH_PER_TICK)
        BarrierPerTick,          // BPT (BARRIER_PER_TICK)
        DamagePerTick,           // DPT (DAMAGE_PER_TICK)
        StandardHp,              // 표준 체력 (STANDARD_HP)
        CombatPower               // 전투력 (COMBAT_POWER)
    }
    public enum BattleStatus  // Battle중 상태
    {
        AlertCaptured = 0,           // 방심 포착, 치명타율 증가
        GapCaptured,                 // 빈틈 포착, 치명 피해 증가
        Acceleration,                // 가속, 추가 턴 획득 및 기력 풀 충전
        ExtraAttack,                 // 추가 공격, 공격 행동 하나를 추가 사용
        ExtraDefense,                // 추가 방어, 방어 행동 하나를 추가 사용
        ExtraEvasion,                // 추가 회피, 회피 행동 하나를 추가 사용
        AttackOpportunity,           // 공격 기회, 공격 행동을 확정 지을 수 있는 상태
        DefenseOpportunity,          // 방어 기회, 방어 행동을 확정 지을 수 있는 상태
        EvasionOpportunity,          // 회피 기회, 회피 행동을 확정 지을 수 있는 상태
        Stun,                        // 스턴, 행동 불능
        Silence,                     // 침묵, 공격 불능
        Undefendable,                // 방어 불가, 방어 불능
        Unrecoverable,               // 회복 불가, 회복 불능
        ExternalInjury,             // 외상, 최대 기력 감소 + 한 턴 기력 회복 불능
        InternalInjury,             // 내상, 내공 감소 + 기력 회복량 감소
        InnerPowerRampage,          // 내공 폭주, 매 턴 내공 자동 소모 + 기력 최대치 증가 + 기력 회복량 증가
        Rage,                        // 분노, 최대 기력 증가 + 최대 기력 회복
        Awakening,                   // 각성, 내공 회복 + 기력 회복량 증가
        Neutralized,                 // 무력화, 방어력 감소
        Weakened,                    // 약화, 공격력 감소
        RecoveryReduction,           // 회복력 감소
        DefenseIncrease,             // 방어력 증가
        AttackIncrease,              // 공격력 증가
        RecoveryIncrease,            // 회복력 증가
        Blindness,                   // 실명, 명중률 감소
        AccuracyIncrease,            // 명중률 증가
        EvasionDecrease,             // 회피율 감소
        EvasionIncrease,             // 회피율 증가
        Breach,                      // 파훼, 특수 능력 무효화 + 특수 스킬 무효화
        Overwhelm,                   // 압도, 방어 강제
        CriticalWound,              // 치명상, 최대 체력 감소
        Bleed,                       // 출혈, 체력 감소
        Oblivion,                    // 망각, 패시브 스킬 무효화
        Crisis,                      // 위기
        Exhaustion,                  // 탈진
        FirstTurn,                  // 선턴
        LastTurn                    // 후턴
    }
    public enum BattleBehavior  // Battle중 행동 모드
    {
        AttackMode = 0,      // 공격 모드
        DefenseMode,         // 방어 모드
        RecoveryMode,        // 회복 모드
        AttackBuff,          // 공격 버프
        AttackDebuff,        // 공격 디버프
        DefenseBuff,         // 방어 버프
        DefenseDebuff,       // 방어 디버프
        RecoveryBuff,        // 회복 버프
        RecoveryDebuff,      // 회복 디버프
        SpecialBuff,         // 특수 버프
        SpecialDebuff        // 특수 디버프
    }
    public enum BattleCondition  // Battle중 행동 모드
    {
        Advantage = 0,    // 우세
        Disadvantage,     // 열세
        AttackSuccess,    // 공격 성공
        DefenseSuccess,   // 방어 성공
        EvasionSuccess    // 회피 성공
    }
    public enum SkillParamter    // Battle에 사용될 파라미터값들  
    {
        Name =0,
        Level,                   // 스킬이름
        AttackPower,             // 공격력
        PowerIncrease,           // 공격력 증가량
        AttackMultiplier,        // 공격계수
        AttackConstant,          // 공격상수
        RequiredResourcesAmount, // 필요재화량, 종류는 따로설정필요
        AttackCount,             // 공격횟수
    }
    public enum RealmTypes  // 경지 명칭
    {
        None = 0,               // 양민 (경지 없음)
        Third_rateExpert,       // 삼류
        Second_rateExpert,      // 이류
        First_rateExpert,       // 일류
        PeakEntrance,           // 절정 초입
        PeakMastery,            // 절정 완숙
        PeakExtreme,            // 절정 극의
        GrandEntrance,          // 초절정 초입
        GrandMastery,           // 초절정 완숙
        GrandExtreme,           // 초절정 극의
        HwaState,               // 화경
        HyeonState,             // 현경
        SaengSaState            // 생사경
    }
    public enum BattleTypes  // 전투 종류
    {
        Deathmatch,   // 생사결
        Duel,         // 비무
        Tutorial      // 듀토리얼전투
    }
    public const int SCENARIO_TEMPLATE_STARTID = 10001;    // 시나리오 템플릿 data 수 
    public const int SCENARIO_TEMPLATE_ENDID = 19999;  // 시나리오 템플릿 data 수

    public const int STORYEFFECT_TEMPLATE_STARTID = 30001;    // 스토리 이펙트 템플릿 data 수 
    public const int STORYEFFECT_TEMPLATE_ENDID = 39999;  // 스토리 이펙트 템플릿 data 수

    public const int SUB_STORY_ID = 20000;
}

public static class AnimName
{
    public const string IDLE = "idle";
    public const string ATTACK_A = "attack_a";
    public const string ATTACK_B = "attack_b";
    public const string MOVE = "move";
    public const string DEAD = "dead";
}