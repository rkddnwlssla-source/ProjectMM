using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class Simulation_PlayerStatusLevel : MonoBehaviour
{
    // UI Panel 혹은 버튼에 타입 받아쓰려고 만듬
    [SerializeField] public PlayerStatLevelType PlayerStatLevelType = PlayerStatLevelType.None;
}
