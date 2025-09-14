using UnityEngine;
using System.Collections;

public class SettingButton : MonoBehaviour
{
	public GameObject main;
	public GameObject bgmOn;
	public GameObject bgmOff;
	public GameObject seOn;
	public GameObject seOff;

	void Start()
	{
		bgmOn.SetActive(CnMData.GetInstance().bgm);
		bgmOff.SetActive(!CnMData.GetInstance().bgm);
		seOn.SetActive(CnMData.GetInstance().se);
		seOff.SetActive(!CnMData.GetInstance().se);
	}

	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			main.SetActive(true);
			gameObject.SetActive(false);
		}
	}

	public void BGM()
	{
		CnMData.GetInstance().bgm = !CnMData.GetInstance().bgm;
		bgmOn.SetActive(CnMData.GetInstance().bgm);
		bgmOff.SetActive(!CnMData.GetInstance().bgm);
		if (!CnMData.GetInstance().bgm) Camera.main.gameObject.GetComponent<AudioSource>().volume = 0;
		if (CnMData.GetInstance().bgm) Camera.main.gameObject.GetComponent<AudioSource>().volume = 0.15f;
	}

	public void SE()
	{
		CnMData.GetInstance().se = !CnMData.GetInstance().se;
		seOn.SetActive(CnMData.GetInstance().se);
		seOff.SetActive(!CnMData.GetInstance().se);
	}
}
