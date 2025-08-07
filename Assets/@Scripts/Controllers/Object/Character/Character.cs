using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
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
    [SerializeField] private Sprite sprite;                  //캐릭터 초상화


    // === 무공 레벨 관련 ===
    [SerializeField] private int externalPower_Level;         //외공레벨
    [SerializeField] private int innerPower_Level;            //내공레벨
    [SerializeField] private int totalPower_Level;            //공력레벨
    [SerializeField] private RealmTypes realm;                //경지


    //성장 스탯
    [SerializeField] private float hp;                       //체력=체력기본값*(체력성장값)^(공력-2)
    [SerializeField] private float stamina;                  //기력=에너지기본값+에너지성장값*(외공레벨-1)
    [SerializeField] private float attackPower;              //공격력=공격력기본값+공격력성장값*(공력-2)
    [SerializeField] private float defensePower;             //방어력=방어력기본값+방어력성장값*(내공레벨-1)
    [SerializeField] private float critical;                 //치명타율 = 치명타율기본값+치명타율성장값*(내공레벨-1), 80이하
    [SerializeField] private float criticalDamageRate;       //치명률 = 치명피해율기본값+치명피해율성장값*(외공레벨-1)
    [SerializeField] private float hitRate;                  //명중률
    [SerializeField] private float speed;                    //속도
    [SerializeField] private float strength;                 //힘
    [SerializeField] private float staminaRecoveryCount;     //기력회복횟수     내공레벨에따라 기력회복횟수값 다르게 33 44 555 6 77
    [SerializeField] private float skillRerollCount;         //스킬리롤횟수

    [SerializeField] private float hp_growthvalue;
    [SerializeField] private float stamina_growthvalue;
    [SerializeField] private float attackPower_growthvalue;
    [SerializeField] private float defensePower_growthvalue;
    [SerializeField] private float critical_growthvalue;
    [SerializeField] private float criticalDamageRate_growthvalue;
    [SerializeField] private float hitRate_growthvalue;
    [SerializeField] private float speed_growthvalue;
    [SerializeField] private float strength_growthvalue;
    [SerializeField] private float staminaRecoveryCount_growthvalue;
    [SerializeField] private float skillRerollCount_growthvalue;

    //공통 스탯
    [SerializeField] private float defenseConstant;          //방어상수
    [SerializeField] private float defenseRate;              //방어율 = 방어력/(방어력+방어상수) 

    //경지 보너스
    [SerializeField] private float hp_bonus_realm;
    [SerializeField] private float stamina_bonus_realm;
    [SerializeField] private float attackPower_bonus_realm;
    [SerializeField] private float defensePower_bonus_realm;
    [SerializeField] private float critical_bonus_realm;
    [SerializeField] private float criticalDamageRate_bonus_realm;
    [SerializeField] private float hitRate_bonus_realm;
    [SerializeField] private float speed_bonus_realm;
    [SerializeField] private float strength_bonus_realm;
    [SerializeField] private float staminaRecoveryCount_bonus_realm;
    [SerializeField] private int skillRerollCount_bonus_realm;


    public string ObjectName { get => objectName; set => objectName = value; }
    public Sprite Sprite { get => sprite; set => sprite = value; }


    // === 무공 레벨 관련 ===

    public int ExternalPower_Level   // 외공 레벨
    {
        get => externalPower_Level;
        set
        {
            externalPower_Level = Mathf.Max(0, value);
            UpdateTotalPower();  // 자동 갱신
        }
    }

    public int InnerPower_Level   // 내공 레벨
    {
        get => innerPower_Level;
        set
        {
            innerPower_Level = Mathf.Max(0, value);
            UpdateTotalPower();  // 자동 갱신
        }
    }

    public int TotalPower_Level => GetTotalPower();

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
    public float StaminaRecoveryCount   // 기력회복횟수
    {
        get => staminaRecoveryCount;
        set => staminaRecoveryCount = (value < 0) ? 0 : value;
    }

    public float SkillRerollCount   // 스킬리롤횟수
    {
        get => skillRerollCount;
        set => skillRerollCount = (value < 0) ? 0 : value;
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
    public float StaminaRecoveryCount_growthvalue   // 속도 성장치
    {
        get => staminaRecoveryCount_growthvalue;
        set => staminaRecoveryCount_growthvalue = (value < 0) ? 0 : value;
    }

    public float SkillRerollCount_growthvalue   // 힘 성장치
    {
        get => skillRerollCount_growthvalue;
        set => skillRerollCount_growthvalue = (value < 0) ? 0 : value;
    }


    //공통 스탯
    public float DefenseConstant   // 방어상수
    {
        get => defenseConstant;
        set => defenseConstant = (value < 0) ? 0 : value;
    }

    public float DefenseRate => GetDefenseRate();   //계산값이라 프로퍼티 setter 안쓰는게 나을듯

    //경지 보너스
    public float HpBonus_Realm
    {
        get => hp_bonus_realm;
        set => hp_bonus_realm = value;
    }

    public float StaminaBonus_Realm
    {
        get => stamina_bonus_realm;
        set => stamina_bonus_realm = value;
    }

    public float AttackPowerBonus_Realm
    {
        get => attackPower_bonus_realm;
        set => attackPower_bonus_realm = value;
    }

    public float DefensePowerBonus_Realm
    {
        get => defensePower_bonus_realm;
        set => defensePower_bonus_realm = value;
    }

    public float CriticalBonus_Realm
    {
        get => critical_bonus_realm;
        set => critical_bonus_realm = value;
    }

    public float CriticalDamageRateBonus_Realm
    {
        get => criticalDamageRate_bonus_realm;
        set => criticalDamageRate_bonus_realm = value;
    }

    public float HitRateBonus_Realm
    {
        get => hitRate_bonus_realm;
        set => hitRate_bonus_realm = value;
    }

    public float SpeedBonus_Realm
    {
        get => speed_bonus_realm;
        set => speed_bonus_realm = value;
    }

    public float StrengthBonus_Realm
    {
        get => strength_bonus_realm;
        set => strength_bonus_realm = value;
    }

    public float StaminaRecoveryCountBonus_Realm
    {
        get => staminaRecoveryCount_bonus_realm;
        set => staminaRecoveryCount_bonus_realm = value;
    }

    public int SkillRerollCountBonus_Realm
    {
        get => skillRerollCount_bonus_realm;
        set => skillRerollCount_bonus_realm = value;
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
        Sprite = source.Sprite;

        //캐릭터 레벨
        ExternalPower_Level = source.ExternalPower_Level;
        InnerPower_Level = source.InnerPower_Level;
        Realm = source.Realm;

        //성장 스텟
        Hp = source.Hp;
        Stamina = source.Stamina;
        AttackPower = source.AttackPower;
        DefensePower = source.DefensePower;
        CritRate = source.CritRate;
        CriticalDamageRate = source.CriticalDamageRate;
        HitRate = source.HitRate;
        Speed = source.Speed;
        Strength = source.Strength;
        StaminaRecoveryCount = source.StaminaRecoveryCount;
        SkillRerollCount = source.SkillRerollCount;

        Hp_growthvalue = source.Hp_growthvalue;
        Stamina_growthvalue = source.Stamina_growthvalue;
        AttackPower_growthvalue = source.AttackPower_growthvalue;
        DefensePower_growthvalue = source.DefensePower_growthvalue;
        CritRate_growthvalue = source.CritRate_growthvalue;
        CritDamageRate_growthvalue = source.CritDamageRate_growthvalue;
        HitRate_growthvalue = source.HitRate_growthvalue;
        Speed_growthvalue = source.Speed_growthvalue;
        Strength_growthvalue = source.Strength_growthvalue;
        StaminaRecoveryCount_growthvalue = source.StaminaRecoveryCount_growthvalue;
        SkillRerollCount_growthvalue = source.SkillRerollCount_growthvalue;

        //공통스텟
        DefenseConstant = source.DefenseConstant;

        //경지보너스
        HpBonus_Realm = source.HpBonus_Realm;
        StaminaBonus_Realm = source.StaminaBonus_Realm;
        AttackPowerBonus_Realm = source.AttackPowerBonus_Realm;
        DefensePowerBonus_Realm = source.DefensePowerBonus_Realm;
        CriticalBonus_Realm = source.CriticalBonus_Realm;
        CriticalDamageRateBonus_Realm = source.CriticalDamageRateBonus_Realm;
        HitRateBonus_Realm = source.HitRateBonus_Realm;
        SpeedBonus_Realm = source.SpeedBonus_Realm;
        StrengthBonus_Realm = source.StrengthBonus_Realm;
        StaminaRecoveryCountBonus_Realm = source.StaminaRecoveryCountBonus_Realm;
        SkillRerollCountBonus_Realm = source.SkillRerollCountBonus_Realm;
    }

    public float GetTotalHp()
    {
        return hp * Mathf.Pow(hp_growthvalue, totalPower_Level - 2) + hp_bonus_realm;
    }

    public float GetTotalStamina()
    {
        return stamina + stamina_growthvalue * (externalPower_Level - 1) + stamina_bonus_realm;
    }

    public float GetTotalAttackPower()
    {
        return attackPower + attackPower_growthvalue * (totalPower_Level - 2) + attackPower_bonus_realm;
    }

    public float GetTotalDefensePower()
    {
        return defensePower + defensePower_growthvalue * (externalPower_Level - 1) + defensePower_bonus_realm;
    }

    public float GetTotalCriticalRate()
    {
        return critical + critical_growthvalue * (innerPower_Level - 1) + critical_bonus_realm;
    }

    public float GetTotalCriticalDamageRate()
    {
        return criticalDamageRate + criticalDamageRate_growthvalue * (externalPower_Level - 1) + criticalDamageRate_bonus_realm;
    }

    public float GetTotalHitRate()
    {
        return hitRate + hitRate_growthvalue * (innerPower_Level - 1) + hitRate_bonus_realm;
    }

    public float GetTotalSpeed()
    {
        return speed + speed_growthvalue * (innerPower_Level - 1) + speed_bonus_realm;
    }

    public float GetTotalStrength()
    {
        return strength + strength_growthvalue * (externalPower_Level - 1) + strength_bonus_realm;
    }

    public float GetTotalStaminaRecoveryCount()
    {
        return staminaRecoveryCount
            + staminaRecoveryCount_growthvalue * Mathf.Round((innerPower_Level - 1) / 3f)
            + staminaRecoveryCount_bonus_realm;
    }

    public int GetTotalSkillRerollCount()
    {
        return Mathf.RoundToInt(skillRerollCount) + skillRerollCount_bonus_realm;
    }
    public int GetTotalPower()
    {
        return innerPower_Level + externalPower_Level;
    }
    private void UpdateTotalPower()
    {
        totalPower_Level = externalPower_Level + innerPower_Level;
    }
    public float GetDefenseRate()
    {
        return defensePower / (defensePower + defenseConstant + 0.0001f); // 0 나눗셈 방지
    }

    //경지 보너스 값 적용, 실제값은 Get HP, Stamina 이렇게 가져와야됨, 경지 업데이트 되면 한번 Set 해줘야됨
    public void SetRealmBonus()
    {
        int realmIndex = (int)realm;

        HpBonus_Realm = g.HpRealmBonusDic.ContainsKey(realmIndex) ? g.HpRealmBonusDic[realmIndex] : 0f;
        StaminaBonus_Realm = g.StaminaRealmBonusDic.ContainsKey(realmIndex) ? g.StaminaRealmBonusDic[realmIndex] : 0f;
        AttackPowerBonus_Realm = g.AttackPowerRealmBonusDic.ContainsKey(realmIndex) ? g.AttackPowerRealmBonusDic[realmIndex] : 0f;
        DefensePowerBonus_Realm = g.DefensePowerRealmBonusDic.ContainsKey(realmIndex) ? g.DefensePowerRealmBonusDic[realmIndex] : 0f;
        CriticalBonus_Realm = g.CriticalRealmBonusDic.ContainsKey(realmIndex) ? g.CriticalRealmBonusDic[realmIndex] : 0f;
        CriticalDamageRateBonus_Realm = g.CriticalDamageRateRealmBonusDic.ContainsKey(realmIndex) ? g.CriticalDamageRateRealmBonusDic[realmIndex] : 0f;
        HitRateBonus_Realm = g.HitRateRealmBonusDic.ContainsKey(realmIndex) ? g.HitRateRealmBonusDic[realmIndex] : 0f;
        SpeedBonus_Realm = g.SpeedRealmBonusDic.ContainsKey(realmIndex) ? g.SpeedRealmBonusDic[realmIndex] : 0f;
        StrengthBonus_Realm = g.StrengthRealmBonusDic.ContainsKey(realmIndex) ? g.StrengthRealmBonusDic[realmIndex] : 0f;
        StaminaRecoveryCountBonus_Realm = g.StaminaRecoveryCountRealmBonusDic.ContainsKey(realmIndex) ? g.StaminaRecoveryCountRealmBonusDic[realmIndex] : 0f;
        SkillRerollCountBonus_Realm = g.SkillRerollCountRealmBonusDic.ContainsKey(realmIndex) ? g.SkillRerollCountRealmBonusDic[realmIndex] : 0;
    }
    // 공력에 따른 경지 설정
    public void SetRealmByTotalPower()
    {
        int power = TotalPower_Level;
        RealmTypes newRealm = RealmTypes.None;

        foreach (var kvp in g.RealmByPowerDic.OrderBy(k => k.Key))
        {
            if (power >= kvp.Key)
            {
                newRealm = kvp.Value;
            }
            else
            {
                break;
            }
        }

        realm = newRealm;
        SetRealmBonus(); // 보너스 스탯 적용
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
