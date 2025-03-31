using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Skill : BaseObject
{
    //public float Speed { get; protected set; } = 1.0f;
    public ESkillType SkillType { get; protected set; } = ESkillType.None;

    //protected ECharacterState _characterState = ECharacterState.None;

    //public virtual ECharacterState CharacterState
    //{
    //    get { return _characterState; }
    //    set
    //    {
    //        if (_characterState != value)
    //        {
    //            _characterState = value;
    //        }
    //    }
    //}

    //스킬 사용시 필요 재화 Type 설정, 여러개 사용할수도 있게
    public enum RequiredResources
    {
        None = 0,
        Hp,
        Stamina,
        //InnerPower,   내공 안씀
    }
    public string Name;                                 // 스킬이름
    public float Level;                                 // 스킬레벨
    //public float AttackPower;                         // 공격력
    public float PowerIncrease;                         // 공격력 증가량
    public float AttackMultiplier;                      // 공격계수
    public float AttackConstant;                        // 공격상수
    public float[] RequiredResourcesAmount;             // 필요재화량, 종류는 따로설정필요
    public RequiredResources[] RequiredParameter;       // 필요한 재화 파라미터 종류
    public float AttackCount;                           // 스킬 공격 횟수
    public int Skill_ID;                                // 스킬 ID, 분류용
    public int SkillGrade;                              // 스킬 등급




    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        ObjectType = EObjectType.Skill;
        //CreatureState = ECreatureState.Idle;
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
