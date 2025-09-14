using UnityEngine;
using System.Collections;

public class Spawn : MonoBehaviour
{
	public GameObject sup;
	float delayTime;

	void Start()
	{
		delayTime = Random.Range(7, 14);
	}
	
	void Update()
	{
		delayTime -= Time.deltaTime;
		if (delayTime <= 0)
		{
			GameObject obj = Instantiate(sup);
			obj.transform.position = transform.position;
			delayTime = Random.Range(17, 24);
		}
	}
}
