using UnityEngine;
using System.Collections;

public class Title : MonoBehaviour
{
	public GameObject charPop;
	public GameObject setPop;
	public GameObject credPop;
	public GameObject arrow;

	int tType = 0;

	void Start()
	{

	}

	void Update()
	{
		if (!charPop.activeSelf)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				if (tType > 0)
				{
					tType--;

					if (tType == 0) arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -85);
					else if (tType == 1) arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -125);
					else if (tType == 2) arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -165);
				}
			}

			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				if (tType < 2)
				{
					tType++;

					if (tType == 0)	arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -85);
					else if (tType == 1) arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -125);
					else if (tType == 2) arrow.transform.localPosition = new Vector3(arrow.transform.localPosition.x, -165);
				}
			}

			if (Input.GetKeyDown(KeyCode.Return))
			{
				if (tType == 0) charPop.SetActive(true);
				else if (tType == 1)
				{
					setPop.SetActive(true);
					gameObject.SetActive(false);
				}
				else if (tType == 2)
				{
					credPop.SetActive(true);
					gameObject.SetActive(false);
				}
			}
		}
	}
}
