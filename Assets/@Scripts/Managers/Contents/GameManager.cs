using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager
{
	//게임중 계속 들고 있을 변동값들
	public int SavedMainStoryNum;		//메인스토리 번호 저장용
	public bool BattleComplete;			//Battle 성공시 on


	#region Hero
	private Vector2 _moveDir;
	public Vector2 MoveDir
	{
		get { return _moveDir; }
		set
		{
			_moveDir = value;
			OnMoveDirChanged?.Invoke(value);
		}
	}

	private Define.EJoystickState _joystickState;
	public Define.EJoystickState JoystickState
	{
		get { return _joystickState; }
		set
		{
			_joystickState = value;
			OnJoystickStateChanged?.Invoke(_joystickState);
		}
	}
	#endregion

	#region Action
	public event Action<Vector2> OnMoveDirChanged;
	public event Action<Define.EJoystickState> OnJoystickStateChanged;
	#endregion
}
