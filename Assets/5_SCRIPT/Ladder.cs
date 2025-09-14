using UnityEngine;
using System.Collections;

public class Ladder : MonoBehaviour
{
	void Start()
	{

	}
	
	void Update()
	{

	}

	void OnTriggerEnter2D(Collider2D col)
	{
		if (col.CompareTag("Player") && !col.isTrigger)
		{
			GameData.GetInstance().pDoorAble[GameData.GetInstance().player[0] == col ? 0 : 1] = true;
		}
	}

	void OnTriggerExit2D(Collider2D col)
	{
		if (col.CompareTag("Player") && !col.isTrigger)
		{
			GameData.GetInstance().pDoorAble[GameData.GetInstance().player[0] == col ? 0 : 1] = false;
		}
	}
}
