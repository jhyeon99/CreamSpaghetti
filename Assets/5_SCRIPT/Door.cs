using UnityEngine;
using System.Collections;

public class Door : MonoBehaviour
{
	public int doorNum;

	void Start()
	{

	}
	
	void LateUpdate()
	{
		Vector3 dPos = transform.position;

		if (doorNum == 1 && GameData.GetInstance().pDoorTime[0] > 0) GameData.GetInstance().pDoorTime[0] -= Time.deltaTime;
		if (Input.GetKeyDown(GameData.GetInstance().pControll[0].player.controllKey.down) && GameData.GetInstance().pDoorTime[0] <= 0 && GameData.GetInstance().pDoorAble[0])
		{
			Vector3 p1Pos = GameData.GetInstance().player[0].transform.position;
			if (Mathf.Sqrt(Mathf.Pow(dPos.x - p1Pos.x, 2) + Mathf.Pow(dPos.y - p1Pos.y, 2)) < 0.6f)
			{
				if (CnMData.GetInstance().mType == 0)
				{
					if (doorNum == 1) GameData.GetInstance().player[0].transform.position = new Vector3(-10.835f, -4.65f - 0.208f);
					else if (doorNum == 2) GameData.GetInstance().player[0].transform.position = new Vector3(-10.835f, -0.712f - 0.208f);
					else if (doorNum == 3) GameData.GetInstance().player[0].transform.position = new Vector3(11.11f, -1.93f - 0.208f);
					else if (doorNum == 4) GameData.GetInstance().player[0].transform.position = new Vector3(11.11f, 0.96f - 0.208f);
					else if (doorNum == 5) GameData.GetInstance().player[0].transform.position = new Vector3(6.37f, -4.82f - 0.208f);
					else if (doorNum == 6) GameData.GetInstance().player[0].transform.position = new Vector3(6.37f, -1.93f - 0.208f);
				}
				else if (CnMData.GetInstance().mType == 1)
				{
					if (doorNum == 1) GameData.GetInstance().player[0].transform.position =	new Vector3(10.558f, -1.27f - 0.208f);
					else if (doorNum == 2) GameData.GetInstance().player[0].transform.position = new Vector3(10.558f, 4.85f - 0.208f);
					else if (doorNum == 3) GameData.GetInstance().player[0].transform.position = new Vector3(-10.36f, -2.53f - 0.208f);
					else if (doorNum == 4) GameData.GetInstance().player[0].transform.position = new Vector3(-9.87f, 4.16f - 0.208f);
				}

				GameData.GetInstance().pDoorTime[0] = 0.5f;
				GameData.GetInstance().pDoorUse[0] = true;
				GameData.GetInstance().player[0].GetComponent<Rigidbody2D>().velocity = Vector2.zero;
				GameData.GetInstance().pControll[0].player.move.hold = false;
			}
		}

		if (doorNum == 1 && GameData.GetInstance().pDoorTime[1] > 0) GameData.GetInstance().pDoorTime[1] -= Time.deltaTime;
		if (Input.GetKeyDown(GameData.GetInstance().pControll[1].player.controllKey.down) && GameData.GetInstance().pDoorTime[1] <= 0 && GameData.GetInstance().pDoorAble[1])
		{
			Vector3 p2Pos = GameData.GetInstance().player[1].transform.position;
			if (Mathf.Sqrt(Mathf.Pow(dPos.x - p2Pos.x, 2) + Mathf.Pow(dPos.y - p2Pos.y, 2)) < 0.6f)
			{
				if (CnMData.GetInstance().mType == 0)
				{
					if (doorNum == 1) GameData.GetInstance().player[1].transform.position = new Vector3(-10.835f, -4.65f - 0.208f);
					else if (doorNum == 2) GameData.GetInstance().player[1].transform.position = new Vector3(-10.835f, -0.712f - 0.208f);
					else if (doorNum == 3) GameData.GetInstance().player[1].transform.position = new Vector3(11.11f, -1.93f - 0.208f);
					else if (doorNum == 4) GameData.GetInstance().player[1].transform.position = new Vector3(11.11f, 0.96f - 0.208f);
					else if (doorNum == 5) GameData.GetInstance().player[1].transform.position = new Vector3(6.37f, -4.82f - 0.208f);
					else if (doorNum == 6) GameData.GetInstance().player[1].transform.position = new Vector3(6.37f, -1.93f - 0.208f);
				}
				else if (CnMData.GetInstance().mType == 1)
				{
					if (doorNum == 1) GameData.GetInstance().player[1].transform.position =	new Vector3(10.558f, -1.27f - 0.208f);
					else if (doorNum == 2) GameData.GetInstance().player[1].transform.position = new Vector3(10.558f, 4.85f - 0.208f);
					else if (doorNum == 3) GameData.GetInstance().player[1].transform.position = new Vector3(-10.36f, -2.53f - 0.208f);
					else if (doorNum == 4) GameData.GetInstance().player[1].transform.position = new Vector3(-9.87f, 4.16f - 0.208f);
				}

				GameData.GetInstance().pDoorTime[1] = 0.5f;
				GameData.GetInstance().pDoorUse[1] = true;
				GameData.GetInstance().player[1].GetComponent<Rigidbody2D>().velocity = Vector2.zero;
				GameData.GetInstance().pControll[1].player.move.hold = false;
			}
		}
	}
}
