using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MapPop : MonoBehaviour
{
	public GameObject charPop;
	public Image mapImg;
	public Sprite[] mapSpr = new Sprite[3];
	int mType;

	void Start()
	{

	}
	
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			mType--;
			if (mType < 0)
			{
				mType = 2;
			}

			mapImg.sprite = mapSpr[mType];
		}

		if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			mType++;
			if (mType > 2)
			{
				mType = 0;
			}

			mapImg.sprite = mapSpr[mType];
		}

		if (Input.GetKeyDown(KeyCode.Escape))
		{
			charPop.SetActive(true);
			gameObject.SetActive(false);
		}

		if (Input.GetKeyDown(KeyCode.Return))
		{
			CnMData.GetInstance().mType = mType;
			SceneManager.LoadScene(1);
		}
	}
}
