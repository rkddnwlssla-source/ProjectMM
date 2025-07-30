using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Skill : BaseObject
{
    public int Skill_ID;                                                            // 삭제예정

    public string SkillName;                                                        // 스킬명
    public string Description;                                                      // 스킬설명
    public EElement Element { get; set; } = EElement.None;                          // 스킬속성
    public ELineage Lineage { get; set; } = ELineage.None;                          // 스킬계열
    public ECategory Category { get; set; } = ECategory.None;                       // 무공분류
    public ESkillType SkillType { get; protected set; } = ESkillType.None;

    public ESkillType ESkillType { get; set; } = ESkillType.None;                   // 기술타입
    public ETurnCostType TurnCostType { get; set; } = ETurnCostType.Turn;           // 턴소모타입 (기본값 Turn)
    public ESkillTarget SkillTarget { get; set; } = ESkillTarget.Self;              // 스킬 대상   (기본값 Self)
    public ESkillGrade SkillGrade { get; set; } = ESkillGrade.Low;                  // 등급       (기본값 Low)
    public EDefenseIgnore IgnoreDefense { get; set; } = EDefenseIgnore.IgnoreNo;    // 방어무시
    public EClan Clan { get; set; } = EClan.None;                                   // 문파

    public int EnergyCost { get; set; }
    public int Level { get; set; }
    public int HitCount { get; set; }

    public float ExternalPowerWeight { get; set; }
    public float InternalPowerWeight { get; set; }
    public float Speed { get; set; }
    public float Range { get; set; }

    public int DefenseValue { get; set; }

    public string ManualName { get; set; }                                          // 무공서명
    public string Script { get; set; }                                              // 스크립트

    public float DamageMultiplier1 { get; set; }
    public float DamageMultiplier2 { get; set; }
    public float DamageMultiplier3 { get; set; }
    public float DamageMultiplier4 { get; set; }
    public float DamageMultiplier5 { get; set; }

    public int AttackConstant1 { get; set; }
    public int AttackConstant2 { get; set; }
    public int AttackConstant3 { get; set; }
    public int AttackConstant4 { get; set; }
    public int AttackConstant5 { get; set; }




    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        ObjectType = EObjectType.Skill;
        return true;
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
