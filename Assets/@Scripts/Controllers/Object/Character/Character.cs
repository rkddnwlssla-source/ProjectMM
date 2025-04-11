using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Character : BaseObject		// 적 플레이어 NPC 과 같은 오브젝트의 기본설정
{
    //public float Speed { get; protected set; } = 1.0f;

    public ECharacterType CharacterType { get; protected set; } = ECharacterType.None;

    protected ECharacterState _characterState = ECharacterState.None;

    public virtual ECharacterState CharacterState
    {
        get { return _characterState; }
        set
        {
            if (_characterState != value)
            {
                _characterState = value;
            }
        }
    }


    [SerializeField] private string objectName;              //게임내에서 표시될 이름
    [SerializeField] private float hp;                       //체력=체력기본값*(체력성장값)^(공력-2)
    [SerializeField] private float stamina;                  //기력=에너지기본값+에너지성장값*(외공레벨-1)
    [SerializeField] private float attackPower;              //공격력=공격력기본값+공격력성장값*(공력-2)
    [SerializeField] private float defensePower;             //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    [SerializeField] private float defenseConstant;          //방어상수    방어율 = 방어력/(방어력+방어상수) 
    [SerializeField] private float staminaRecoveryCount;     //기력회복횟수     내공레벨에따라 기력회복횟수값 다르게 33 44 555 6 77
    [SerializeField] private float critical;                 //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    [SerializeField] private float criticalDamageRate;           //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)

    [SerializeField] private float hp_growthvalue;
    [SerializeField] private float stamina_growthvalue;
    [SerializeField] private float attackPower_growthvalue;
    [SerializeField] private float defensePower_growthvalue;
    [SerializeField] private float critical_growthvalue;
    [SerializeField] private float criticalDamageRate_growthvalue;

    //[SerializeField] private float innerPower;        // 내공 안쓰고 Stamina => 에너지만 사용
    //[SerializeField] private float innerPower_growthvalue;

    public string ObjectName { get => objectName; set => objectName = value; }
    public float Hp { get => hp; set => hp = value; }
    public float Stamina { get => stamina; set => stamina = value; }
    public float AttackPower { get => attackPower; set => attackPower = value; }
    public float DefensePower { get => defensePower; set => defensePower = value; }
    public float DefenseConstant { get => defenseConstant; set => defenseConstant = value; }
    public float CritRate { get => critical; set => critical = value; }
    public float CriticalDamageRate { get => criticalDamageRate; set => criticalDamageRate = value; }
    public float Hp_growthvalue { get => hp_growthvalue; set => hp_growthvalue = value; }
    public float Stamina_growthvalue { get => stamina_growthvalue; set => stamina_growthvalue = value; }
    public float AttackPower_growthvalue { get => attackPower_growthvalue; set => attackPower_growthvalue = value; }
    public float DefensePower_growthvalue { get => defensePower_growthvalue; set => defensePower_growthvalue = value; }
    public float CritRate_growthvalue { get => critical_growthvalue; set => critical_growthvalue = value; }
    public float CritDamageRate_growthvalue { get => criticalDamageRate_growthvalue; set => criticalDamageRate_growthvalue = value; }

    //public float InnerPower { get => innerPower; set => innerPower = value; }
    //public float InnerPower_growthvalue { get => innerPower_growthvalue; set => innerPower_growthvalue = value; }


    //public float Hp { get; set; }                   // 체력
    //public float Power { get; set; }                // 공력
    //public float Stamina { get; set; }              // 기력 (STAMINA)
    //public float InnerPower { get; set; }           // 내공 (INNER_POWER)
    //public float AttackPower { get; set; }          // 공격력 (ATTACK_POWER)
    //public float Defense { get; set; }              // 방어력 (DEFENSE)
    //public float CritRate { get; set; }             // 치명타율 (CRIT_RATE) 100% -> 1.0으로 표현
    //public float CritDamageRate { get; set; }       // 치명피해율 (CRIT_DAMAGE_RATE) 100% -> 1.0 표현
    //public float StaminaRecovery { get; set; }      // 기력 회복량 (STAMINA_RECOVERY)
    //public float EvasionRate { get; set; }          // 회피율 (EVASION_RATE)
    //public float AccuracyRate { get; set; }         // 명중률 (ACCURACY_RATE)
    //public float Speed { get; set; }                // 속도 (SPEED)
    //public float InnateEnergy { get; set; }         // 선천진기 (INNATE_ENERGY)
    //public float HealthPerTick { get; set; }        // HPT (HEALTH_PER_TICK)
    //public float BarrierPerTick { get; set; }       // BPT (BARRIER_PER_TICK)
    //public float DamagePerTick { get; set; }        // DPT (DAMAGE_PER_TICK)
    //public float StandardHp { get; set; }           // 표준 체력 (STANDARD_HP)
    //public float CombatPower { get; set; }           // 전투력 (COMBAT_POWER)




    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        ObjectType = EObjectType.Character;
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

    #region AI
    public float UpdateAITick { get; protected set; } = 0.0f;

    //protected IEnumerator CoUpdateAI()
    //{
    //	while (true)
    //	{
    //		switch (CreatureState)
    //		{
    //			case ECreatureState.Idle:
    //				UpdateIdle();
    //				break;
    //			case ECreatureState.Move:
    //				UpdateMove();
    //				break;
    //			case ECreatureState.Skill:
    //				UpdateSkill();
    //				break;
    //			case ECreatureState.Dead:
    //				UpdateDead();
    //				break;
    //		}

    //		if (UpdateAITick > 0)
    //			yield return new WaitForSeconds(UpdateAITick);
    //		else
    //			yield return null;
    //	}
    //}

    protected virtual void UpdateIdle() { }
    protected virtual void UpdateMove() { }
    protected virtual void UpdateSkill() { }
    protected virtual void UpdateDead() { }
    #endregion

    #region Wait
    protected Coroutine _coWait;

    protected void StartWait(float seconds)
    {
        CancelWait();
        _coWait = StartCoroutine(CoWait(seconds));
    }

    IEnumerator CoWait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _coWait = null;
    }

    protected void CancelWait()
    {
        if (_coWait != null)
            StopCoroutine(_coWait);
        _coWait = null;
    }
    #endregion
}
