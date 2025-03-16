using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Player : Character
{
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        CharacterType = ECharacterType.Player;
        CharacterState = ECharacterState.Idle;
       
        return true;
    }

    void Update()
    {
       
    }

    private void HandleOnMoveDirChanged(Vector2 dir)
    {
        //_moveDir = dir;
        //Debug.Log(dir);
    }

    private void HandleOnJoystickStateChanged(EJoystickState joystickState)
    {
        //switch (joystickState)
        //{
        //    case Define.EJoystickState.PointerDown:
        //        CreatureState = Define.ECreatureState.Move;
        //        break;
        //    case Define.EJoystickState.Drag:
        //        break;
        //    case Define.EJoystickState.PointerUp:
        //        CreatureState = Define.ECreatureState.Idle;
        //        break;
        //    default:
        //        break;
        //}
    }
}
