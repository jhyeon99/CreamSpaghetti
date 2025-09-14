using UnityEngine;
using System.Collections;

public class Cloud : MonoBehaviour
{
	public float speed;

	void Start()
	{
		
	}
	
	void Update()
	{
		transform.position += new Vector3(speed * Time.deltaTime, 0);
		if (transform.position.x > 24)
		{
			transform.position = new Vector3(0, transform.position.y);
		}
	}
}
