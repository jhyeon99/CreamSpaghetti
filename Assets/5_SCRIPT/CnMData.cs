using UnityEngine;
using System.Collections;

public class CnMData : MonoBehaviour
{
	private static CnMData instance;
	public static CnMData GetInstance()
	{
		if (!instance)
		{
			instance = FindObjectOfType(typeof(CnMData)) as CnMData;
			if (!instance)
			{
				instance = new GameObject("CnMData").AddComponent<CnMData>();
			}
		}

		return instance;
	}

	public void Awake()
	{
		DontDestroyOnLoad(this);
	}

	public int[] pType = new int[2];
	public int mType;
	public bool bgm = true;
	public bool se = true;
}
