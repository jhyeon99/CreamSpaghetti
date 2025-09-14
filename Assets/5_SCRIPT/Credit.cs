using UnityEngine;
using System.Collections;

public class Credit : MonoBehaviour
{
	public GameObject main;

	void Start()
	{

	}
	
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			main.SetActive(true);
			gameObject.SetActive(false);
		}
	}
}
