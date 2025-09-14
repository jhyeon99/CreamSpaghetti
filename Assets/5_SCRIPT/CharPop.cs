using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CharPop : MonoBehaviour
{
	public GameObject mapPop;
	public Image[] player = new Image[2];
	public GameObject[] arrow = new GameObject[2];
	int[] pType = new int[2];
	int selectType;

	void Start()
	{
		CnMData.GetInstance().pType = new int[2];
		pType[0] = 0;
		pType[1] = 0;
		player[0].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
		player[1].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
		selectType = 0;
	}

	void Update()
	{
		if (selectType < 2)
		{
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				pType[selectType]--;
				if (pType[selectType] < 0)
				{
					pType[selectType] = 7;
				}
				if (pType[selectType] == 0) player[selectType].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
				else if (pType[selectType] == 1) player[selectType].color = new Color((255 * 0.004f), (159 * 0.004f), (217 * 0.004f));
				else if (pType[selectType] == 2) player[selectType].color = new Color((128 * 0.004f), (175 * 0.004f), (255 * 0.004f));
				else if (pType[selectType] == 3) player[selectType].color = new Color((148 * 0.004f), (250 * 0.004f), (219 * 0.004f));
				else if (pType[selectType] == 4) player[selectType].color = new Color((153 * 0.004f), (220 * 0.004f), (147 * 0.004f));
				else if (pType[selectType] == 5) player[selectType].color = new Color((229 * 0.004f), (243 * 0.004f), (129 * 0.004f));
				else if (pType[selectType] == 6) player[selectType].color = new Color((255 * 0.004f), (235 * 0.004f), (133 * 0.004f));
				else if (pType[selectType] == 7) player[selectType].color = new Color((255 * 0.004f), (161 * 0.004f), (102 * 0.004f));
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				pType[selectType]++;
				if (pType[selectType] > 7)
				{
					pType[selectType] = 0;
				}
				if (pType[selectType] == 0) player[selectType].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
				else if (pType[selectType] == 1) player[selectType].color = new Color((255 * 0.004f), (159 * 0.004f), (217 * 0.004f));
				else if (pType[selectType] == 2) player[selectType].color = new Color((128 * 0.004f), (175 * 0.004f), (255 * 0.004f));
				else if (pType[selectType] == 3) player[selectType].color = new Color((148 * 0.004f), (250 * 0.004f), (219 * 0.004f));
				else if (pType[selectType] == 4) player[selectType].color = new Color((153 * 0.004f), (220 * 0.004f), (147 * 0.004f));
				else if (pType[selectType] == 5) player[selectType].color = new Color((229 * 0.004f), (243 * 0.004f), (129 * 0.004f));
				else if (pType[selectType] == 6) player[selectType].color = new Color((255 * 0.004f), (235 * 0.004f), (133 * 0.004f));
				else if (pType[selectType] == 7) player[selectType].color = new Color((255 * 0.004f), (161 * 0.004f), (102 * 0.004f));
			}

			if (Input.GetKeyDown(KeyCode.Return))
			{
				if (++selectType == 2)
				{
					mapPop.SetActive(true);
					CnMData.GetInstance().pType[0] = pType[0];
					CnMData.GetInstance().pType[1] = pType[1];
				}

				if (selectType == 0)
				{
					arrow[0].SetActive(true);
					arrow[1].SetActive(false);
				}
				else if (selectType == 1)
				{
					arrow[0].SetActive(false);
					arrow[1].SetActive(true);
				}
			}
		}
	
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (selectType == 0) gameObject.SetActive(false);
			else if (selectType == 1)
			{
				selectType = 0;
			}
			else
			{
				selectType = 0;
				player[0].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
				player[1].color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
			}

			if (selectType == 0)
			{
				arrow[0].SetActive(true);
				arrow[1].SetActive(false);
			}
			else if (selectType == 1)
			{
				arrow[0].SetActive(false);
				arrow[1].SetActive(true);
			}
		}
	}
}
