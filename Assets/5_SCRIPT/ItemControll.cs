using UnityEngine;
using System.Collections;

public class ItemControll : MonoBehaviour
{
	public int itemNum;
	Rigidbody2D rig2D;

	void Start()
	{
		rig2D = GetComponent<Rigidbody2D>();
	}
	
	void Update()
	{
		if (Mathf.Abs(transform.position.x) > 15 || Mathf.Abs(transform.position.y) > 15)
		{
			Destroy(gameObject);
		}
	}

	void OnTriggerEnter2D(Collider2D col)
	{
		if (itemNum == 1 || itemNum == 2)
		{
			if (col.gameObject.CompareTag("Ground") || col.gameObject.CompareTag("Fround"))
			{
				if (itemNum == 1)
				{
					GameObject obj = Instantiate(GameData.GetInstance().effect[9]);
					obj.transform.position = transform.position;
					obj.transform.localEulerAngles = new Vector3(0, 0, transform.localEulerAngles.z);
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[16], Vector3.zero);
				}
				else if (itemNum == 2)
				{
					GameObject obj = Instantiate(GameData.GetInstance().effect[8]);
					obj.transform.position = transform.position;
					obj.transform.localEulerAngles = new Vector3(0, 0, 0);
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[20], Vector3.zero);
				}
				Destroy(gameObject);
			}
		}
		if (itemNum == 3)
		{
			if (col.gameObject.CompareTag("Ground") || col.gameObject.CompareTag("Fround") || col.gameObject.CompareTag("Floor") && rig2D.velocity.y < 0)
			{
				GameObject obj = Instantiate(GameData.GetInstance().item[3]);
				obj.transform.position = transform.position;
				Destroy(gameObject);
			}
		}
	}
}
