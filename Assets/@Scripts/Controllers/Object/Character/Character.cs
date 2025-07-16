using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Character : BaseObject		// 적 플레이어 NPC 과 같은 오브젝트의 기본설정
{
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


    // === 무공 레벨 관련 ===
    [SerializeField]private int externalPower_Level;         //외공레벨
    [SerializeField]private int innerPower_Level;            //내공레벨
    [SerializeField]private int totalPower_Level;            //공력레벨
    [SerializeField] private RealmTypes realm;               //경지


    //성장 스탯
    [SerializeField] private float hp;                       //체력=체력기본값*(체력성장값)^(공력-2)
    [SerializeField] private float stamina;                  //기력=에너지기본값+에너지성장값*(외공레벨-1)
    [SerializeField] private float attackPower;              //공격력=공격력기본값+공격력성장값*(공력-2)
    [SerializeField] private float defensePower;             //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    [SerializeField] private float defenseConstant;          //방어상수    방어율 = 방어력/(방어력+방어상수) 
    [SerializeField] private float staminaRecoveryCount;     //기력회복횟수     내공레벨에따라 기력회복횟수값 다르게 33 44 555 6 77
    [SerializeField] private float critical;                 //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    [SerializeField] private float criticalDamageRate;       //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    [SerializeField] private float hitRate;                  //명중률
    [SerializeField] private float speed;                    //속도
    [SerializeField] private float strength;                 //힘

    [SerializeField] private float hp_growthvalue;
    [SerializeField] private float stamina_growthvalue;
    [SerializeField] private float attackPower_growthvalue;
    [SerializeField] private float defensePower_growthvalue;
    [SerializeField] private float critical_growthvalue;
    [SerializeField] private float criticalDamageRate_growthvalue;
    [SerializeField] private float hitRate_growthvalue;
    [SerializeField] private float speed_growthvalue;
    [SerializeField] private float strength_growthvalue;


    public string ObjectName { get => objectName; set => objectName = value; }


    // === 무공 레벨 관련 ===

    public int ExternalPower_Level   // 외공 레벨
    {
        get => externalPower_Level;
        set => externalPower_Level = (value < 0) ? 0 : value;
    }

    public int InnerPower_Level   // 내공 레벨
    {
        get => innerPower_Level;
        set => innerPower_Level = (value < 0) ? 0 : value;
    }

    public int TotalPower_Level   // 공력 (총합)
    {
        get => totalPower_Level;
        set => totalPower_Level = (value < 0) ? 0 : value;
    }

    public RealmTypes Realm   // 경지
    {
        get => realm;
        set => realm = value;
    }


    //성장 스탯
    // === 기본값 ===

    public float Hp   // 체력 기본값
    {
        get => hp;
        set => hp = (value < 0) ? 0 : value;
    }

    public float Stamina   // 기력 기본값
    {
        get => stamina;
        set => stamina = (value < 0) ? 0 : value;
    }

    public float AttackPower   // 공격력 기본값
    {
        get => attackPower;
        set => attackPower = (value < 0) ? 0 : value;
    }

    public float DefensePower   // 방어력 기본값
    {
        get => defensePower;
        set => defensePower = (value < 0) ? 0 : value;
    }

    public float DefenseConstant   // 방어상수
    {
        get => defenseConstant;
        set => defenseConstant = (value < 0) ? 0 : value;
    }

    public float CritRate   // 치명타율
    {
        get => critical;
        set => critical = (value < 0) ? 0 : value;
    }

    public float CriticalDamageRate   // 치명피해율
    {
        get => criticalDamageRate;
        set => criticalDamageRate = (value < 0) ? 0 : value;
    }

    public float HitRate   // 명중률
    {
        get => hitRate;
        set => hitRate = (value < 0) ? 0 : value;
    }

    public float Speed   // 속도
    {
        get => speed;
        set => speed = (value < 0) ? 0 : value;
    }

    public float Strength   // 힘
    {
        get => strength;
        set => strength = (value < 0) ? 0 : value;
    }




    // === 성장치 ===

    public float Hp_growthvalue   // 체력 성장치
    {
        get => hp_growthvalue;
        set => hp_growthvalue = (value < 0) ? 0 : value;
    }

    public float Stamina_growthvalue   // 기력 성장치
    {
        get => stamina_growthvalue;
        set => stamina_growthvalue = (value < 0) ? 0 : value;
    }

    public float AttackPower_growthvalue   // 공격력 성장치
    {
        get => attackPower_growthvalue;
        set => attackPower_growthvalue = (value < 0) ? 0 : value;
    }

    public float DefensePower_growthvalue   // 방어력 성장치
    {
        get => defensePower_growthvalue;
        set => defensePower_growthvalue = (value < 0) ? 0 : value;
    }

    public float CritRate_growthvalue   // 치명타율 성장치
    {
        get => critical_growthvalue;
        set => critical_growthvalue = (value < 0) ? 0 : value;
    }

    public float CritDamageRate_growthvalue   // 치명피해율 성장치
    {
        get => criticalDamageRate_growthvalue;
        set => criticalDamageRate_growthvalue = (value < 0) ? 0 : value;
    }

    public float HitRate_growthvalue   // 명중률 성장치
    {
        get => hitRate_growthvalue;
        set => hitRate_growthvalue = (value < 0) ? 0 : value;
    }

    public float Speed_growthvalue   // 속도 성장치
    {
        get => speed_growthvalue;
        set => speed_growthvalue = (value < 0) ? 0 : value;
    }

    public float Strength_growthvalue   // 힘 성장치
    {
        get => strength_growthvalue;
        set => strength_growthvalue = (value < 0) ? 0 : value;
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        ObjectType = EObjectType.Character;
        //CreatureState = ECreatureState.Idle;
        return true;
    }
    public virtual void CloneFrom(Character source)
    {
        ObjectName = source.ObjectName;

        ExternalPower_Level = source.ExternalPower_Level;
        InnerPower_Level = source.InnerPower_Level;
        TotalPower_Level = source.TotalPower_Level;
        Realm = source.Realm;

        Hp = source.Hp;
        Stamina = source.Stamina;
        AttackPower = source.AttackPower;
        DefensePower = source.DefensePower;
        DefenseConstant = source.DefenseConstant;
        CritRate = source.CritRate;
        CriticalDamageRate = source.CriticalDamageRate;
        HitRate = source.HitRate;
        Speed = source.Speed;
        Strength = source.Strength;

        Hp_growthvalue = source.Hp_growthvalue;
        Stamina_growthvalue = source.Stamina_growthvalue;
        AttackPower_growthvalue = source.AttackPower_growthvalue;
        DefensePower_growthvalue = source.DefensePower_growthvalue;
        CritRate_growthvalue = source.CritRate_growthvalue;
        CritDamageRate_growthvalue = source.CritDamageRate_growthvalue;
        HitRate_growthvalue = source.HitRate_growthvalue;
        Speed_growthvalue = source.Speed_growthvalue;
        Strength_growthvalue = source.Strength_growthvalue;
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
