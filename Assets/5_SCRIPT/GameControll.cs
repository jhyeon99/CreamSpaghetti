using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameControll : MonoBehaviour
{
	public GameObject[] map;
	bool result;
	bool downOnce;
	float drawTime;

	void Start()
	{
		map[CnMData.GetInstance().mType].SetActive(true);
	}
	
	void Update()
	{
		if (GameData.GetInstance().playerWin[0] != GameData.GetInstance().playerWin[1] && !downOnce && !result)
		{
			downOnce = true;
			drawTime = 1;
		}

		if (drawTime > 0 && GameData.GetInstance().playerWin[0] != GameData.GetInstance().playerWin[1])
		{
			drawTime -= Time.deltaTime;
			if (drawTime <= 0)
			{
				if (GameData.GetInstance().playerWin[0])
				{
					GameData.GetInstance().winNotice[0].SetActive(true);
					transform.localScale = new Vector3(1, 1, 1.1f);
				}
				if (GameData.GetInstance().playerWin[1])
				{
					GameData.GetInstance().winNotice[1].SetActive(true);
					transform.localScale = new Vector3(1, 1, 1.2f);
				}

				result = true;
			}
		}

		if (GameData.GetInstance().playerWin[0] && GameData.GetInstance().playerWin[1] && !result)
		{
			GameData.GetInstance().winNotice[2].SetActive(true);

			result = true;
			transform.localScale = new Vector3(1, 1, 1.3f);
		}

		if (Input.GetKey(KeyCode.Escape))
		{
			SceneManager.LoadScene(0);
		}

		if (result && Input.GetKey(KeyCode.Space))
		{
			SceneManager.LoadScene(1);
		}
	}
}
