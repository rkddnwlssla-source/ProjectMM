using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Skill : BaseObject
{
    [SerializeField] private EClan clan = EClan.None;                                                   // 문파
    public EClan Clan
    {
        get => clan;
        set => clan = value;
    }

    [SerializeField] private ESkillGrade skillGrade = ESkillGrade.Low;                                  // 등급       (기본값 Low)
    public ESkillGrade SkillGrade
    {
        get => skillGrade;
        set => skillGrade = value;
    }

    [SerializeField] private string manualName;                                                         // 무공서명
    public string ManualName
    {
        get => manualName;
        set => manualName = value;
    }

    [SerializeField] public string SkillName;                                                           // 스킬명

    [SerializeField] private ESkillPowerType powerType = ESkillPowerType.InnerPower;                    // 스킬속성
    public ESkillPowerType PowerType
    {
        get => powerType;
        set => powerType = value;
    }

    [SerializeField] private ESkillAttackDefense attackDefense = ESkillAttackDefense.None;              // 공격,방어, 체력
    public ESkillAttackDefense AttackDefense
    {
        get => attackDefense;
        protected set => attackDefense = value;
    }

    [SerializeField] private ESkillSpeedRange speedRange = ESkillSpeedRange.None;                       // 속도, 사거리
    public ESkillSpeedRange SpeedRange
    {
        get => speedRange;
        protected set => speedRange = value;
    }

    [SerializeField] private ESkillRangeType rangeType = ESkillRangeType.Single;                        // 단일/다중 대상
    public ESkillRangeType RangeType
    {
        get => rangeType;
        set => rangeType = value;
    }

    [SerializeField] public string Description;                                                         // 스킬설명

    [SerializeField] private string script;                                                             // 스크립트
    public string Script
    {
        get => script;
        set => script = value;
    }

    [SerializeField] private EElement element = EElement.None;                                          // 스킬속성
    public EElement Element
    {
        get => element;
        set => element = value;
    }

    [SerializeField] private ELineage lineage = ELineage.None;                                          // 스킬계열
    public ELineage Lineage
    {
        get => lineage;
        set => lineage = value;
    }

    [SerializeField] private ESkillCategory category = ESkillCategory.None;                             // 무공분류
    public ESkillCategory Category
    {
        get => category;
        set => category = value;
    }

    [SerializeField] private ESkillType eSkillType = ESkillType.None;                                   // 기술타입
    public ESkillType ESkillType
    {
        get => eSkillType;
        set => eSkillType = value;
    }

    [SerializeField] private ETurnCostType turnCostType = ETurnCostType.Turn;                           // 턴소모타입 (기본값 Turn)
    public ETurnCostType TurnCostType
    {
        get => turnCostType;
        set => turnCostType = value;
    }

    [SerializeField] private ESkillTarget skillTarget = ESkillTarget.Self;                              // 스킬 대상   (기본값 Self)
    public ESkillTarget SkillTarget
    {
        get => skillTarget;
        set => skillTarget = value;
    }

    [SerializeField] private int energyCost;                                                            // 기력소모
    public int EnergyCost
    {
        get => energyCost;
        set => energyCost = value;
    }

    [SerializeField] private int level;                                                                 // 레벨
    public int Level
    {
        get => level;
        set => level = value;
    }

    [SerializeField] private int hitCount;                                                              // 타격횟수
    public int HitCount
    {
        get => hitCount;
        set => hitCount = value;
    }

    [SerializeField] private float externalPowerWeight;                                                 // 외공가중치
    public float ExternalPowerWeight
    {
        get => externalPowerWeight;
        set => externalPowerWeight = value;
    }

    [SerializeField] private float innerPowerWeight;                                                 // 내공가중치
    public float InnerPowerWeight
    {
        get => innerPowerWeight;
        set => innerPowerWeight = value;
    }

    [SerializeField] private int speed;                                                                 // 속도
    public int Speed
    {
        get => speed;
        set => speed = value;
    }

    [SerializeField] private int range;                                                                 // 사거리
    public int Range
    {
        get => range;
        set => range = value;
    }

    [SerializeField] private EDefenseIgnore ignoreDefense = EDefenseIgnore.IgnoreNo;                   // 방어무시
    public EDefenseIgnore IgnoreDefense
    {
        get => ignoreDefense;
        set => ignoreDefense = value;
    }

    [SerializeField] private int defenseValue;                                                          // 방어값
    public int DefenseValue
    {
        get => defenseValue;
        set => defenseValue = value;
    }

    [SerializeField] private float damageMultiplier1;                                                   // 데미지계수1
    public float DamageMultiplier1
    {
        get => damageMultiplier1;
        set => damageMultiplier1 = value;
    }

    [SerializeField] private int attackConstant1;                                                       // 공격고정값1
    public int AttackConstant1
    {
        get => attackConstant1;
        set => attackConstant1 = value;
    }

    [SerializeField] private float damageMultiplier2;                                                   // 데미지계수2
    public float DamageMultiplier2
    {
        get => damageMultiplier2;
        set => damageMultiplier2 = value;
    }

    [SerializeField] private int attackConstant2;                                                       // 공격고정값2
    public int AttackConstant2
    {
        get => attackConstant2;
        set => attackConstant2 = value;
    }

    [SerializeField] private float damageMultiplier3;                                                   // 데미지계수3
    public float DamageMultiplier3
    {
        get => damageMultiplier3;
        set => damageMultiplier3 = value;
    }

    [SerializeField] private int attackConstant3;                                                       // 공격고정값3
    public int AttackConstant3
    {
        get => attackConstant3;
        set => attackConstant3 = value;
    }

    [SerializeField] private float damageMultiplier4;                                                   // 데미지계수4
    public float DamageMultiplier4
    {
        get => damageMultiplier4;
        set => damageMultiplier4 = value;
    }

    [SerializeField] private int attackConstant4;                                                       // 공격고정값4
    public int AttackConstant4
    {
        get => attackConstant4;
        set => attackConstant4 = value;
    }

    [SerializeField] private float damageMultiplier5;                                                   // 데미지계수5
    public float DamageMultiplier5
    {
        get => damageMultiplier5;
        set => damageMultiplier5 = value;
    }

    [SerializeField] private int attackConstant5;                                                       // 공격고정값5
    public int AttackConstant5
    {
        get => attackConstant5;
        set => attackConstant5 = value;
    }

    [SerializeField] public int Skill_ID;                                                               // 디버깅 전용 TemplateId -> Skill_ID로 받을예정


    //[SerializeField]public EClan Clan { get; set; } = EClan.None;                                                   // 문파
    //[SerializeField]public ESkillGrade SkillGrade { get; set; } = ESkillGrade.Low;                                  // 등급       (기본값 Low)
    //[SerializeField]public string ManualName { get; set; }                                                          // 무공서명
    //[SerializeField]public string SkillName;                                                                        // 스킬명
    //[SerializeField]public ESkillPowerType PowerType { get; set; } = ESkillPowerType.InnerPower;                    // 스킬속성
    //[SerializeField]public ESkillAttackDefense AttackDefense { get; protected set; } = ESkillAttackDefense.None;    // 공격,방어, 체력
    //[SerializeField]public ESkillSpeedRange SpeedRange { get; protected set; } = ESkillSpeedRange.None;             // 속도, 사거리
    //[SerializeField]public ESkillRangeType RangeType { get; set; } = ESkillRangeType.Single;                        // 단일/다중 대상
    //[SerializeField]public string Description;                                                                      // 스킬설명
    //[SerializeField]public string Script { get; set; }                                                              // 스크립트
    //[SerializeField]public EElement Element { get; set; } = EElement.None;                                          // 스킬속성
    //[SerializeField]public ELineage Lineage { get; set; } = ELineage.None;                                          // 스킬계열
    //[SerializeField]public ESkillCategory Category { get; set; } = ESkillCategory.None;                             // 무공분류
    //[SerializeField]public ESkillType ESkillType { get; set; } = ESkillType.None;                                   // 기술타입
    //[SerializeField]public ETurnCostType TurnCostType { get; set; } = ETurnCostType.Turn;                           // 턴소모타입 (기본값 Turn)
    //[SerializeField]public ESkillTarget SkillTarget { get; set; } = ESkillTarget.Self;                              // 스킬 대상   (기본값 Self)
    //[SerializeField]public int EnergyCost { get; set; }                                                             // 기력소모
    //[SerializeField]public int Level { get; set; }                                                                  // 레벨
    //[SerializeField]public int HitCount { get; set; }                                                               // 타격횟수
    //[SerializeField]public float ExternalPowerWeight { get; set; }                                                  // 외공가중치
    //[SerializeField]public float InnerPowerWeight { get; set; }                                                  // 내공가중치
    //[SerializeField]public int Speed { get; set; }                                                                  // 속도
    //[SerializeField]public int Range { get; set; }                                                                  // 사거리
    //[SerializeField]public EDefenseIgnore IgnoreDefense { get; set; } = EDefenseIgnore.IgnoreNo;                    // 방어무시
    //[SerializeField]public int DefenseValue { get; set; }                                                           // 방어값
    //[SerializeField]public float DamageMultiplier1 { get; set; }
    //[SerializeField]public int AttackConstant1 { get; set; }
    //[SerializeField]public float DamageMultiplier2 { get; set; }
    //[SerializeField]public int AttackConstant2 { get; set; }
    //[SerializeField]public float DamageMultiplier3 { get; set; }
    //[SerializeField]public int AttackConstant3 { get; set; }
    //[SerializeField]public float DamageMultiplier4 { get; set; }
    //[SerializeField]public int AttackConstant4 { get; set; }
    //[SerializeField]public float DamageMultiplier5 { get; set; }
    //[SerializeField]public int AttackConstant5 { get; set; }
    //[SerializeField] public int Skill_ID;                                                            // 디버깅 전용 TemplateId -> Skill_ID로 받을예정



    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        ObjectType = EObjectType.Skill;
        return true;
    }
    public void ApplyData(SkillData data)
    {
        Skill_ID = data.DataTemplateID;
        SkillName = data.SkillName;
        ManualName = data.ManualName;
        Description = data.Description;
        Script = data.Script;

        // 정수 → Enum 변환
        Clan = (EClan)data.Clan;
        SkillGrade = (ESkillGrade)data.SkillGrade;
        PowerType = (ESkillPowerType)data.PowerType;
        AttackDefense = (ESkillAttackDefense)data.AttackDefense;
        SpeedRange = (ESkillSpeedRange)data.SpeedRange;
        RangeType = (ESkillRangeType)data.RangeType;
        Element = (EElement)data.Element;
        Lineage = (ELineage)data.Lineage;
        Category = (ESkillCategory)data.Category;
        ESkillType = (ESkillType)data.ESkillType;
        TurnCostType = (ETurnCostType)data.TurnCostType;
        SkillTarget = (ESkillTarget)data.SkillTarget;
        IgnoreDefense = (EDefenseIgnore)data.IgnoreDefense;

        // 숫자/실수 타입
        EnergyCost = data.EnergyCost;
        Level = data.Level;
        HitCount = data.HitCount;
        Speed = data.Speed;
        Range = data.Range;
        DefenseValue = data.DefenseValue;
        ExternalPowerWeight = data.ExternalPowerWeight;
        InnerPowerWeight = data.InnerPowerWeight;

        DamageMultiplier1 = data.DamageMultiplier1;
        DamageMultiplier2 = data.DamageMultiplier2;
        DamageMultiplier3 = data.DamageMultiplier3;
        DamageMultiplier4 = data.DamageMultiplier4;
        DamageMultiplier5 = data.DamageMultiplier5;

        AttackConstant1 = data.AttackConstant1;
        AttackConstant2 = data.AttackConstant2;
        AttackConstant3 = data.AttackConstant3;
        AttackConstant4 = data.AttackConstant4;
        AttackConstant5 = data.AttackConstant5;
    }

    public void CloneSkill(Skill skill)
    {
        Skill_ID = skill.Skill_ID;
        SkillName = skill.SkillName;
        ManualName = skill.ManualName;
        Description = skill.Description;
        Script = skill.Script;

        // 정수 → Enum 변환
        Clan = (EClan)skill.Clan;
        SkillGrade = (ESkillGrade)skill.SkillGrade;
        PowerType = (ESkillPowerType)skill.PowerType;
        AttackDefense = (ESkillAttackDefense)skill.AttackDefense;
        SpeedRange = (ESkillSpeedRange)skill.SpeedRange;
        RangeType = (ESkillRangeType)skill.RangeType;
        Element = (EElement)skill.Element;
        Lineage = (ELineage)skill.Lineage;
        Category = (ESkillCategory)skill.Category;
        ESkillType = (ESkillType)skill.ESkillType;
        TurnCostType = (ETurnCostType)skill.TurnCostType;
        SkillTarget = (ESkillTarget)skill.SkillTarget;
        IgnoreDefense = (EDefenseIgnore)skill.IgnoreDefense;

        // 숫자/실수 타입
        EnergyCost = skill.EnergyCost;
        Level = skill.Level;
        HitCount = skill.HitCount;
        Speed = skill.Speed;
        Range = skill.Range;
        DefenseValue = skill.DefenseValue;
        ExternalPowerWeight = skill.ExternalPowerWeight;
        InnerPowerWeight = skill.InnerPowerWeight;

        DamageMultiplier1 = skill.DamageMultiplier1;
        DamageMultiplier2 = skill.DamageMultiplier2;
        DamageMultiplier3 = skill.DamageMultiplier3;
        DamageMultiplier4 = skill.DamageMultiplier4;
        DamageMultiplier5 = skill.DamageMultiplier5;

        AttackConstant1 = skill.AttackConstant1;
        AttackConstant2 = skill.AttackConstant2;
        AttackConstant3 = skill.AttackConstant3;
        AttackConstant4 = skill.AttackConstant4;
        AttackConstant5 = skill.AttackConstant5;
    }
    protected override void UpdateAnimation()
    {
        //switch (CreatureState)
        //{
        //	case ECreatureState.Idle:
        //		PlayAnimation(0, AnimName.IDLE, true);
        //		break;
        //	case ECreatureState.Skill:
        //		PlayAnimation(0, AnimName.ATTACK_A, true);
        //		break;
        //	case ECreatureState.Move:
        //		PlayAnimation(0, AnimName.MOVE, true);
        //		break;
        //	case ECreatureState.Dead:
        //		PlayAnimation(0, AnimName.DEAD, true);
        //		RigidBody.simulated = false;
        //		break;
        //	default:
        //		break;
        //}
    }
}
