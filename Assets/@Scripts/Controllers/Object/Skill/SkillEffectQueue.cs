using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class SkillEffectQueue
{
    // 스킬 효과 실제로 적용되는 큐
    // 스킬 효과 적용시 Queue 에 넣고, 효과 적용될 시점에 Queue 안의 모든 효과 적용, Duration -1 이후 다시 효과 넣기, Duration 0되면 삭제
    // 동일 효과 최대 중첩 수 고려 어떻게 할지 생각 필요

    public ESkillEffectName EffectName;                     // 효과 이름
    public int Duration;                                    // 지속 시간 (턴 단위)
    public int MaxStack;                                    // 최대 중첩 수
    public float Probability;                               // 발동 확률 % 기준


    // 사용될값
    public EEffectBaseStat EffectBaseStat;
    public EEffectTarget EffectTarget;
    public EEffectStat EffectStat;
    public EEffectType EffectType;
    public EEffectTriggerTiming EffectTriggerTiming;
    public float ApplyEffectStatValue = 0;
    public float SavedEffectStatValue = 0;
    public float ApplyEffectBaseStatValue = 0;

    // ↓ 적용/복구용 상태
    public bool HasBeenApplied;              // 최초 1회라도 적용된 적 있는지 (Stat 전용)
    public bool AppliedThisTurn;             // 이번 턴에 적용됐는지, Turn 당 한번씩 확인되도록, Turn마다 초기화
    public float AppliedDelta;               // 적용 시 실제 변경된 값 (복구용)

    // 중첩 관리용
    public int CurrentStack = 1;


    //  중첩 처리
    public void AddStack()
    {
        if (CurrentStack < MaxStack)
            CurrentStack++;
        else
            CurrentStack = MaxStack;
    }

    //  피해 Tick (턴마다 호출)
    public float StackValue()
    {
        return AppliedDelta * CurrentStack;
    }
}
