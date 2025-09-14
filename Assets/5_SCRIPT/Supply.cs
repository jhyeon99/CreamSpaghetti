using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Supply : MonoBehaviour
{
	public int type;
	public Sprite[] supSpr;
	SpriteRenderer spr;
	float lifeTime;

	void Start()
	{
		lifeTime = Random.Range(13, 18);
		type = Random.Range(1, 15);
		spr = GetComponent<SpriteRenderer>();
		spr.sprite = supSpr[type - 1];
		GameData.GetInstance().supList.Add(gameObject);
	}

	void Update()
	{
		lifeTime -= Time.deltaTime;

		if (lifeTime <= 0)
		{
			GameData.GetInstance().supList.Remove(gameObject);
			Destroy(gameObject);
		}
		else if (lifeTime <= 0.4f) spr.enabled = true;
		else if (lifeTime <= 0.8f) spr.enabled = false;
		else if (lifeTime <= 1.2f) spr.enabled = true;
		else if (lifeTime <= 1.6f) spr.enabled = false;
		else if (lifeTime <= 2) spr.enabled = true;
		else if (lifeTime <= 2.4f) spr.enabled = false;
	}
}
