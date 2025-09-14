using UnityEngine;
using System.Collections;

public class ClearEffect : MonoBehaviour
{
	public float lifeTime;

	void Start()
	{

	}
	
	void Update()
	{
		lifeTime -= Time.deltaTime;
		if (lifeTime <= 0)
		{
			Destroy(gameObject);
		}
	}
}
