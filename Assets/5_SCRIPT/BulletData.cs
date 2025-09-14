using UnityEngine;
using System.Collections;

public class BulletData : MonoBehaviour
{
	private static BulletData instance;
	public static BulletData GetInstance()
	{
		if (!instance)
		{
			instance = FindObjectOfType(typeof(BulletData)) as BulletData;
		}

		return instance;
	}

	public Bullet[] bullet;
}
