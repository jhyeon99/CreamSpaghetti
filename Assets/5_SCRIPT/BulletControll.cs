using UnityEngine;
using System.Collections;

public class BulletControll : MonoBehaviour
{
	public int bulletNum;
	float rad;
	float smokeTime;

	void Start()
	{
		rad = (transform.localEulerAngles.z + 90) * Mathf.Deg2Rad;
	}

	void Update()
	{
		if (bulletNum != 8)
		{
			Vector3 c = transform.position;
			Vector3 p = transform.position + new Vector3(0, 1, 0);
			Vector3 n = transform.position;

			n.x = (p.x - c.x) * Mathf.Cos(rad) * BulletData.GetInstance().bullet[bulletNum - 1].speed * Time.deltaTime - (p.y - c.y) * Mathf.Sin(rad) * BulletData.GetInstance().bullet[bulletNum - 1].speed * Time.deltaTime + c.x;
			n.y = (p.x - c.x) * Mathf.Sin(rad) * BulletData.GetInstance().bullet[bulletNum - 1].speed * Time.deltaTime + (p.y - c.y) * Mathf.Cos(rad) * BulletData.GetInstance().bullet[bulletNum - 1].speed * Time.deltaTime + c.y;

			transform.position = n;
		}

		if (bulletNum == 9)
		{
			smokeTime += Time.deltaTime;
			if (smokeTime >= 0.04f)
			{
				smokeTime = 0;
				GameObject obj = Instantiate(GameData.GetInstance().effect[3]);
				obj.transform.position = transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, rad * Mathf.Rad2Deg);
			}
		}

		if (Mathf.Abs(transform.position.x) > 15 || Mathf.Abs(transform.position.y) > 15)
		{
			Destroy(gameObject);
		}
	}

	void OnTriggerEnter2D(Collider2D col)
	{
		if (col.gameObject.CompareTag("Ground") || col.gameObject.CompareTag("Fround"))
		{
			if (bulletNum == 8 || bulletNum == 9)
			{
				GameObject obj = null;
				if (bulletNum == 9) obj = Instantiate(GameData.GetInstance().effect[6]);
				else if (bulletNum == 8) obj = Instantiate(GameData.GetInstance().effect[7]);
				obj.transform.position = transform.position;

				Vector3 bPos = obj.transform.position;
				Vector3 p1Pos = GameData.GetInstance().player[0].transform.position;
				if (Mathf.Sqrt(Mathf.Pow(bPos.x - p1Pos.x, 2) + Mathf.Pow(bPos.y - p1Pos.y, 2)) < 2)
				{
					GameData.GetInstance().pControll[0].player.rigidbody2D.velocity = p1Pos.y > bPos.y ? new Vector3(0, 6) : new Vector3(0, 1.4f);
					if (bPos.x < p1Pos.x) GameData.GetInstance().pControll[0].player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
					else GameData.GetInstance().pControll[0].player.gameObject.transform.localScale	= new Vector3(-0.6f, 0.6f, 1);
					GameData.GetInstance().pControll[0].player.move.stun3 = true;
					GameData.GetInstance().pControll[0].player.attack.shot = false;
					GameData.GetInstance().pControll[0].player.attack.shotTime = 0;
					GameData.GetInstance().pControll[0].player.attack.itemShot = false;
					GameData.GetInstance().pControll[0].player.attack.throwTime = 0;
					GameData.GetInstance().pControll[0].player.attack.shotAngle = 0;
					GameData.GetInstance().pControll[0].player.hp.hp -= 30;
					GameData.GetInstance().pControll[0].player.move.knockTime = 0;
					GameData.GetInstance().pControll[0].player.move.sleepTime = 0;
					GameData.GetInstance().pControll[0].player.hp.hurtTime = 5;
					GameData.GetInstance().pControll[0].player.hp.hpBar.fillAmount
						= GameData.GetInstance().pControll[0].player.hp.hp * 0.01f;
				}
			
				Vector3 p2Pos = GameData.GetInstance().player[1].transform.position;
				if (Mathf.Sqrt(Mathf.Pow(bPos.x - p2Pos.x, 2) + Mathf.Pow(bPos.y - p2Pos.y, 2)) < 2)
				{
					GameData.GetInstance().pControll[1].player.rigidbody2D.velocity = p2Pos.y > bPos.y ? new Vector3(0, 6) : new Vector3(0, 1.4f);
					if (bPos.x < p2Pos.x) GameData.GetInstance().pControll[1].player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
					else GameData.GetInstance().pControll[1].player.gameObject.transform.localScale = new Vector3(-0.6f, 0.6f, 1);
					GameData.GetInstance().pControll[1].player.move.stun3 = true;
					GameData.GetInstance().pControll[1].player.attack.shot = false;
					GameData.GetInstance().pControll[1].player.attack.shotTime = 0;
					GameData.GetInstance().pControll[1].player.attack.itemShot = false;
					GameData.GetInstance().pControll[1].player.attack.throwTime = 0;
					GameData.GetInstance().pControll[1].player.attack.shotAngle = 0;
					GameData.GetInstance().pControll[1].player.hp.hp -= 30;
					GameData.GetInstance().pControll[1].player.move.knockTime = 0;
					GameData.GetInstance().pControll[1].player.move.sleepTime = 0;
					GameData.GetInstance().pControll[1].player.hp.hurtTime = 5;
					GameData.GetInstance().pControll[1].player.hp.hpBar.fillAmount
						= GameData.GetInstance().pControll[1].player.hp.hp * 0.01f;
				}

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[17], Vector3.zero);
			}
			else
			{
				GameObject obj = Instantiate(GameData.GetInstance().effect[2]);
				obj.transform.position = transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, Random.Range(0, 360));
				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[Random.Range(7, 12)], Vector3.zero);
			}

			Destroy(gameObject);
		}
	}
}
