using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;


public class Player : Character
{
    public static Player PlayerObject { get; set; }
    Player PlayerTemp;
    public bool Init()
    {
        if (PlayerObject == null)
        {
            // 씬에서 Inventory 컴포넌트 찾기
            PlayerObject = GameObject.FindObjectOfType<Player>();
            if (PlayerObject == null)
            {
                GameObject go = new GameObject("Player");
                PlayerObject = go.AddComponent<Player>();
                UnityEngine.Object.DontDestroyOnLoad(go);
            }
        }

        PlayerTemp = Managers.Resource.Load<GameObject>("Player").GetComponent<Player>();
        PlayerObject.CloneFrom(PlayerTemp);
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
