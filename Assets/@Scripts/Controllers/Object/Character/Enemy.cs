using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Enemy : Character
{

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        CharacterType = ECharacterType.Enemy;
        CharacterState = ECharacterState.Idle;

        return true;
    }

}
