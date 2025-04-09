using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public static class Util
{
	public static T GetOrAddComponent<T>(GameObject go) where T : UnityEngine.Component
	{
		T component = go.GetComponent<T>();
		if (component == null)
			component = go.AddComponent<T>();

		return component;
	}

	//public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
	//{
	//	Transform transform = FindChild<Transform>(go, name, recursive);
	//	if (transform == null)
	//		return null;

	//	return transform.gameObject;
	//}

	//public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
	//{
	//	if (go == null)
	//		return null;

	//	if (recursive == false)
	//	{
	//		for (int i = 0; i < go.transform.childCount; i++)
	//		{
	//			Transform transform = go.transform.GetChild(i);
	//			if (string.IsNullOrEmpty(name) || transform.name == name)
	//			{
	//				T component = transform.GetComponent<T>();
	//				if (component != null)
	//					return component;
	//			}
	//		}
	//	}
	//	else
	//	{
	//		foreach (T component in go.GetComponentsInChildren<T>())
	//		{
	//			if (string.IsNullOrEmpty(name) || component.name == name)
	//				return component;
	//		}
	//	}

	//	return null;
	//}




	// 비활성 오브젝트도 찾을수 있게?
	public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
	{
		Transform transform = FindChild<Transform>(go, name, recursive);
		if (transform == null)
			return null;

		return transform.gameObject;
	}

	public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
	{
		if (go == null)
			return null;

		if (recursive == false)
		{
			// 비활성화된 오브젝트도 찾을 수 있도록 직접 탐색
			for (int i = 0; i < go.transform.childCount; i++)
			{
				Transform child = go.transform.GetChild(i);
				if (string.IsNullOrEmpty(name) || child.name == name)
				{
					T component = child.GetComponent<T>();
					if (component != null)
						return component;
				}
			}
		}
		else
		{
			// 재귀적으로 직접 탐색하여 비활성화 오브젝트도 찾기
			return FindChildRecursive<T>(go.transform, name);
		}

		return null;
	}

	private static T FindChildRecursive<T>(Transform parent, string name) where T : UnityEngine.Object
	{
		foreach (Transform child in parent)
		{
			if (string.IsNullOrEmpty(name) || child.name == name)
			{
				T component = child.GetComponent<T>();
				if (component != null)
					return component;
			}

			// 재귀 호출
			T found = FindChildRecursive<T>(child, name);
			if (found != null)
				return found;
		}

		return null;
	}







	public static T ParseEnum<T>(string value)
	{
		return (T)Enum.Parse(typeof(T), value, true);
	}
}