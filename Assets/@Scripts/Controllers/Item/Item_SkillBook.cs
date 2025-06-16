using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item_SkillBook : MonoBehaviour
{
    public SkillBookType skillBook_Type;            // 무공서 분류
    public SkillBookGrade skillBook_Grade;          // 무공서 등급

    public enum SkillBookType
    {
        SkillManual,            // 무술서
        InnerArt,               // 내공심법서
        MovementArt             // 보법서
    }

    public enum SkillBookGrade
    {
        Low,        // 하급
        Medium,     // 중급
        High,       // 상급
        Supreme,    // 최상급
        Ascended    // 상승 (초월, 승급된 느낌)
    }

}
