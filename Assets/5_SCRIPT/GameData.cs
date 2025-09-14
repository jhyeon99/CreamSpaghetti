using UnityEngine;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
	private static GameData instance;
	public static GameData GetInstance()
	{
		if (!instance)
		{
			instance = FindObjectOfType(typeof(GameData)) as GameData;
		}

		return instance;
	}

	public GameObject[] bullet;
	public GameObject[] item;

	public GameObject[] player = new GameObject[2];
	public PlayerControll[] pControll = new PlayerControll[2];
	public float[] pDoorTime = new float[2];
	public bool[] pDoorAble = new bool[2];
	public bool[] pDoorUse = new bool[2];
	public List<GameObject> supList = new List<GameObject>(); 
	public GameObject[] effect;
	public AudioClip[] sound;
	public Sprite[] itemSpr;
	public bool[] playerWin;
	public GameObject[] winNotice;
}
