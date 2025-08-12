using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class SkillEffectQueue : MonoBehaviour
{
    // 스킬 효과 실제로 적용되는 큐
    // 스킬 효과 적용시 Queue 에 넣고, 효과 적용될 시점에 Queue 안의 모든 효과 적용, Duration -1 이후 다시 효과 넣기, Duration 0되면 삭제
    // 동일 효과 최대 중첩 수 고려 어떻게 할지 생각 필요

    public ESkillEffectName EffectName;                     // 효과 이름
    public int Duration;                                    // 지속 시간 (턴 단위)
    public int MaxStack;                                    // 최대 중첩 수
    public float Probability;                               // 발동 확률 % 기준
}
