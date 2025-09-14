using UnityEngine;
using System.Collections;

public class CameraZoom : MonoBehaviour
{
	public GameObject[] player;
	float closeUp;
	float lastSize;
	Vector3 lastPos;

	void Start()
	{
		
	}
	
	void Update()
	{
		if (transform.localScale.z == 1 || transform.localScale.z == 1.3f)
		{
			Camera.main.orthographicSize =
				Mathf.Max(Mathf.Abs(player[0].transform.position.x - player[1].transform.position.x) + Mathf.Abs(player[0].transform.position.y - player[1].transform.position.y) * 16 / 9) * 0.5f;
			Camera.main.orthographicSize = Mathf.Max(Camera.main.orthographicSize, 2.5f);
			Camera.main.orthographicSize = Mathf.Min(Camera.main.orthographicSize, 6.74f);
			lastSize = Camera.main.orthographicSize;

			transform.position = new Vector3((player[0].transform.position.x + player[1].transform.position.x) / 2, (player[0].transform.position.y + player[1].transform.position.y) / 2, -10);
			lastPos = transform.position;
		}
		else
		{
			Camera.main.orthographicSize = Mathf.Lerp(lastSize, 2, closeUp < 1 ? closeUp : 1);
			if (transform.localScale.z == 1.1f)
			{
				transform.position = Vector3.Lerp(lastPos, player[0].transform.position, closeUp < 1 ? closeUp : 1);
			}
			if (transform.localScale.z == 1.2f)
			{
				transform.position = Vector3.Lerp(lastPos, player[1].transform.position, closeUp < 1 ? closeUp : 1);
			}

			closeUp += Time.deltaTime * 4;

			transform.position = new Vector3(transform.position.x, transform.position.y, -10);
		}


		if (transform.position.y + Camera.main.orthographicSize > 6.74f)
		{
			transform.position = new Vector3(transform.position.x, 6.74f - Camera.main.orthographicSize, -10);
		}
		if (transform.position.y - Camera.main.orthographicSize < -6.74f)
		{
			transform.position = new Vector3(transform.position.x, -6.74f + Camera.main.orthographicSize, -10);
		}
		if (transform.position.x + Camera.main.orthographicSize * 16 / 9 > 12)
		{
			transform.position = new Vector3(12 - Camera.main.orthographicSize * 16 / 9, transform.position.y, -10);
		}
		if (transform.position.x - Camera.main.orthographicSize * 16 / 9 < -12)
		{
			transform.position = new Vector3(-12 + Camera.main.orthographicSize * 16 / 9, transform.position.y, -10);
		}
	}
}
