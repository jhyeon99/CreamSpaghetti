using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerControll : MonoBehaviour
{
	public Player player = new Player();
	public int playerNum;

	public Player eplayer = new Player();
	public GameObject readyStart;
	float readyTime;

	void Start()
	{
		player.gameObject = gameObject;
		player.spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
		player.rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
		player.animator = gameObject.GetComponent<Animator>();

		player.playerNum = GameObject.Find("Player Num " + playerNum);

		player.ui.attackType = GameObject.Find("Attack Type " + playerNum).GetComponent<Image>();
		player.ui.gunType = GameObject.Find("Gun Type " + playerNum).GetComponent<Image>();
		player.ui.itemType = GameObject.Find("Item Type " + playerNum).GetComponent<Image>();

		player.hp.hp = 100;
		player.hp.hpBar = GameObject.Find("HP Bar " + playerNum).GetComponent<Image>();
		player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;

		player.attack.attackType = 0;
		player.attack.itemType = 0;
		player.move.sleepEffect = GameObject.Find("Sleep Effect " + playerNum);
		player.move.alcoholEffect = GameObject.Find("Alcohol Effect " + playerNum);
		player.move.legoEffect = GameObject.Find("Lego Effect " + playerNum);
		player.attack.axe = GameObject.Find("Axe " + playerNum);
		player.attack.axeAnim = player.attack.axe.GetComponent<Animator>();
		player.attack.katana = GameObject.Find("Katana " + playerNum);
		player.attack.katanaAnim = player.attack.katana.GetComponent<Animator>();
		player.attack.shotHand = new GameObject[3];
		for (int i = 0; i < player.attack.shotHand.Length; i++)
		{
			player.attack.shotHand[i] = GameObject.Find("Hand " + playerNum + "-" + (i + 1));
		}
		player.attack.gunObj = new GameObject[9];
		for (int i = 0; i < player.attack.gunObj.Length; i++)
		{
			player.attack.gunObj[i] = GameObject.Find("Gun " + playerNum + "-" + (i + 1));
		}
		player.attack.itemObj = new GameObject[3];
		for (int i = 0; i < player.attack.itemObj.Length; i++)
		{
			player.attack.itemObj[i] = GameObject.Find("Item " + playerNum + "-" + (i + 1));
		}
		player.ui.numOfBullet = GameObject.Find("Num Of Bullet " + playerNum).GetComponent<Text>();
		player.attack.itemParent = GameObject.Find("Set Angle " + playerNum);
		NewGunType(1);

		Color color = Color.white;
		if (CnMData.GetInstance().pType[playerNum - 1] == 0) color = new Color((255 * 0.004f), (117 * 0.004f), (102 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 1) color = new Color((255 * 0.004f), (159 * 0.004f), (217 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 2) color = new Color((128 * 0.004f), (175 * 0.004f), (255 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 3) color = new Color((148 * 0.004f), (250 * 0.004f), (219 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 4) color = new Color((153 * 0.004f), (220 * 0.004f), (147 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 5) color = new Color((229 * 0.004f), (243 * 0.004f), (129 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 6) color = new Color((255 * 0.004f), (235 * 0.004f), (133 * 0.004f));
		else if (CnMData.GetInstance().pType[playerNum - 1] == 7) color = new Color((255 * 0.004f), (161 * 0.004f), (102 * 0.004f));

		player.spriteRenderer.color = color;
		for (int i = 0; i < 3; i++) player.attack.shotHand[i].GetComponent<SpriteRenderer>().color = color;
		for (int i = 0; i < 2; i++) GameObject.Find("Head " + playerNum + "-" + (i + 1)).GetComponent<SpriteRenderer>().color = color;

		player.move.maxHigh = -8;

		if (playerNum == 1)
		{
			player.controllKey.up = KeyCode.W;
			player.controllKey.down = KeyCode.S;
			player.controllKey.left = KeyCode.A;
			player.controllKey.right = KeyCode.D;
			player.controllKey.punch = KeyCode.Alpha1;
			player.controllKey.shot = KeyCode.Alpha2;
			player.controllKey.item = KeyCode.Alpha3;

			player.ranPos = Random.Range(1, 5);
		}
		else if (playerNum == 2)
		{
			player.controllKey.up = KeyCode.UpArrow;
			player.controllKey.down = KeyCode.DownArrow;
			player.controllKey.left = KeyCode.LeftArrow;
			player.controllKey.right = KeyCode.RightArrow;
			player.controllKey.punch = KeyCode.N;
			player.controllKey.shot = KeyCode.M;
			player.controllKey.item = KeyCode.Comma;

			eplayer = GameObject.Find("Player 1").GetComponent<PlayerControll>().player;
			eplayer.gameObject.GetComponent<PlayerControll>().eplayer = player;

			player.ranPos = Random.Range(1, 5);
			while (player.ranPos == eplayer.ranPos)
			{
				player.ranPos = Random.Range(1, 5);
			}
		}

		if (CnMData.GetInstance().mType == 0)
		{
			if (player.ranPos == 1) player.gameObject.transform.position = new Vector3(-7.05f, -0.9200647f);
			else if (player.ranPos == 2) player.gameObject.transform.position = new Vector3(-4.17f, 1.495119f);
			else if (player.ranPos == 3) player.gameObject.transform.position = new Vector3(5.01f, -2.147341f);
			else if (player.ranPos == 4) player.gameObject.transform.position = new Vector3(8.05f, 0.7388861f);
		}
		else if (CnMData.GetInstance().mType == 1)
		{
			if (player.ranPos == 1) player.gameObject.transform.position = new Vector3(-9.34f, -0.4572042f);
			else if (player.ranPos == 2) player.gameObject.transform.position = new Vector3(-3.22f, -4.425005f);
			else if (player.ranPos == 3) player.gameObject.transform.position = new Vector3(9.05f, -1.502592f);
			else if (player.ranPos == 4) player.gameObject.transform.position = new Vector3(1.391f, 2.534f);
		}
		else if (CnMData.GetInstance().mType == 2)
		{
			if (player.ranPos == 1) player.gameObject.transform.position = new Vector3(-10, 0.09238532f);
			else if (player.ranPos == 2) player.gameObject.transform.position = new Vector3(-7.5f, -5.026453f);
			else if (player.ranPos == 3) player.gameObject.transform.position = new Vector3(11.3f, -5.030765f);
			else if (player.ranPos == 4) player.gameObject.transform.position = new Vector3(6.1f, 1.699886f);
		}

		readyTime = 1.35f;
		player.animator.SetTrigger("Player Idle");
		player.move.sleepEffect.SetActive(false);
		player.move.alcoholEffect.SetActive(false);
		player.move.legoEffect.SetActive(false);
		player.attack.axe.SetActive(false);
		player.attack.katana.SetActive(false);
		for (int i = 0; i < 3; i++)
		{
			player.attack.shotHand[i].SetActive(false);
		}
		Physics2D.IgnoreLayerCollision(7 + playerNum, 11, false);
		Physics2D.IgnoreLayerCollision(7 + playerNum, 12, false);
		Physics2D.IgnoreLayerCollision(7 + playerNum, 18, false);
	}

	void Update()
	{
		if (readyTime > 0)
		{
			readyTime -= Time.deltaTime;
			if (readyTime <= 0)
			{
				readyStart.SetActive(false);
			}
			return;
		}

		if (Input.GetKey(player.controllKey.down) && Input.GetKeyDown(player.controllKey.punch) && !player.move.ladder && !player.attack.shot && player.attack.shotTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0 && !player.move.stun3 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && player.move.sleepTime <= 0 && !player.move.hold && !player.attack.kick && player.hp.hp > 0)
		{
			for (int i = 0; i < GameData.GetInstance().supList.Count; i++)
			{
				Vector3 sPos = GameData.GetInstance().supList[i].transform.position;
				Vector3 pPos = player.gameObject.transform.position;
				if (Mathf.Sqrt(Mathf.Pow(sPos.x - pPos.x, 2) + Mathf.Pow(sPos.y - pPos.y, 2)) < 0.6f)
				{
					int type = GameData.GetInstance().supList[i].GetComponent<Supply>().type;
					if (type >= 1 && type <= 9)
					{
						NewGunType(type);
						if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[18], Vector3.zero);
					}
					else if (type >= 10 && type <= 11)
					{
						player.attack.attackType = type - 9;
						if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[19], Vector3.zero);
					}
					else if (type >= 12 && type <= 14)
					{
						player.attack.itemType = type - 11;
						if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[18], Vector3.zero);
					}
					GameObject temp = GameData.GetInstance().supList[i];
					GameData.GetInstance().supList.RemoveAt(i);
					Destroy(temp);
					player.attack.getItem = true;
					break;
				}
			}
		}

		Move();
		Shot();
		Ladder();

		GameData.GetInstance().pDoorAble[playerNum - 1] = player.move.rollTime <= 0 && !player.move.dive && player.attack.punchTime <= 0 && !player.attack.shot && player.attack.shotTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0 && !player.move.stun3 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && player.move.sleepTime <= 0 && !player.move.hold && !player.attack.kick && player.hp.hp > 0;
		
		if (player.hp.hp <= 0 && !GameData.GetInstance().playerWin[playerNum == 2 ? 0 : 1])
		{
			GameData.GetInstance().playerWin[playerNum == 2 ? 0 : 1] = true;
			player.attack.attackType = 0;
			player.attack.bullet = 0;
			player.attack.itemType = 0;
			player.move.knockTime = 0;
			player.move.sleepTime = 0;
			player.move.chaosTime = 0;
			player.move.veryOuchTime = 0;
			player.ui.numOfBullet.text = player.attack.bullet + "";
			Physics2D.IgnoreLayerCollision(7 + playerNum, 12, false);
			GameData.GetInstance().pDoorAble[playerNum - 1] = false;
		}

		if (player.hp.hurtTime > 0) player.hp.hurtTime -= Time.deltaTime;
		if (player.hp.hp > 0 && player.hp.hurtTime <= 0)
		{
			player.hp.hp += 4 * Time.deltaTime;
			if (player.hp.hp > 100) player.hp.hp = 100;
			player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;
		}

		Anim();
		UpdateUI();

		if (Input.GetKeyDown(KeyCode.O)) player.attack.attackType = player.attack.attackType < 2 ? player.attack.attackType + 1 : 0;
		if (Input.GetKeyDown(KeyCode.P)) NewGunType(player.attack.gunType < 9 ? player.attack.gunType + 1 : 1);
		if (Input.GetKeyDown(KeyCode.LeftBracket)) player.attack.itemType = player.attack.itemType < 3 ? player.attack.itemType + 1 : 0;
	}

	void Move()
	{
		if (player.hp.hp <= 0) return;
		if (player.attack.shot || player.attack.shotTime > 0 || player.attack.itemShot || player.move.ladder) return;

		float moveX = 0;

		if (Input.GetKey(player.controllKey.left) || Input.GetKey(player.controllKey.right))
		{
			if (Input.GetKey(player.controllKey.left)) moveX += -1.5f;
			if (Input.GetKey(player.controllKey.right)) moveX += 1.5f;
			if (player.move.lastXInput > 0 && player.move.lastXInput <= 0.25f) player.move.dash = true;
			if (player.move.dash) moveX *= 2;
			if (player.attack.shot || player.attack.shotTime > 0 || player.attack.itemShot) moveX = 0;
			player.move.lastXInput = 0;
		}
		else
		{
			player.move.dash = false;
			player.move.lastXInput += Time.deltaTime;
		}

		if (player.move.rollTime > 0) moveX = player.gameObject.transform.localScale.x == -0.6f ? 1.8f : -1.8f;
		if (player.move.dive) moveX = player.gameObject.transform.localScale.x == -0.6f ? 4.5f : -4.5f;

		if (player.move.veryOuchTime > 0) moveX *= 0.2f;
		if (player.move.stunTime > 0) moveX = 0;

		if (player.move.stun3) moveX = player.gameObject.transform.localScale.x == -0.6f ? -4 : 4;

		float moveY = player.rigidbody2D.velocity.y;
		if (moveY == 0)
		{
			player.move.jump = false;
			if (eplayer.move.hold)
			{
				eplayer.move.dash = false;
				eplayer.move.hold = false;
				eplayer.move.knockTime = 0.6f;
			}
			if (player.move.stunType == 3 && player.move.stunTime <= 0)
			{
				player.move.dash = false;
				player.move.stunType = 0;
				player.move.knockTime = 0.6f;
			}
			if (player.move.stun3)
			{
				player.move.dash = false;
				player.move.stun3 = false;
				player.move.knockTime = 0.6f;
			}
			if (player.move.maxHigh > -8)
			{
				if (player.move.maxHigh - player.gameObject.transform.position.y > 3 && !player.move.dive && !GameData.GetInstance().pDoorUse[playerNum - 1])
				{
					player.hp.hp -= 5;
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[12], Vector3.zero);
					player.hp.hurtTime = 5;
					player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;
					player.move.knockTime = 0.6f;
				}
				GameData.GetInstance().pDoorUse[playerNum - 1] = false;
				player.move.maxHigh = -8;
			}
			if (player.move.dive)
			{
				player.move.dive = false;
				player.move.rollTime = 0.4f;
			}
			if (player.move.knockTime > 0.6f)
			{
				player.move.knockTime = 0.6f;
			}
			player.attack.kick = false;
		}

		if (Input.GetKeyDown(player.controllKey.up)) player.move.willJump = true;
		if (!Input.GetKey(player.controllKey.up) || player.attack.punchTime > 0) player.move.willJump = false;
		if (player.move.willJump && moveY == 0 && !player.move.jump && player.move.rollTime <= 0 && player.attack.punchTime <= 0 && player.attack.shotTime <= 0 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && !player.move.stun3 && player.move.sleepTime <= 0)
		{
			player.move.jump = true;
			player.attack.shotAngle = 0;
			moveY = 6;
			if (player.move.veryOuchTime > 0) moveY = 2.8f;
		}

		if (Input.GetKey(player.controllKey.down) && moveY == 0 && player.move.sleepTime <= 0 && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3)
		{
			if (player.move.bowStartTime - player.move.bowEndTime > 0 && player.move.bowStartTime - player.move.bowEndTime <= 0.25f && player.move.bowEndTime > 0 && player.move.bowEndTime <= 0.25f && moveX == 0)
			{
				player.move.downTime = 0.25f;
			}
			if (Input.GetKeyDown(player.controllKey.down)) player.move.bowStartTime = 0;
			player.move.bow = true;
		}
		if (!Input.GetKey(player.controllKey.down))
		{
			if (player.move.bow)
			{
				player.move.bowEndTime = 0;
				player.move.bow = false;
			}
		}

		if (player.move.bow && moveX != 0 && moveY == 0 && player.move.rollTime <= 0 && player.move.rollDelayTime <= 0 && player.attack.punchCombo == 0 && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && !player.move.hold && GameData.GetInstance().pDoorTime[playerNum - 1] <= 0 && player.move.sleepTime <= 0)
		{
			if (!player.move.dash)
			{
				player.move.rollTime = 0.4f;
				if (Input.GetKey(player.controllKey.left))
					player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
				if (Input.GetKey(player.controllKey.right))
					player.gameObject.transform.localScale = new Vector3(-0.6f, 0.6f, 1);
			}
			else
			{
				player.move.dive = true;
				moveY = 3.5f;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[6], Vector3.zero);
			}
		}

		player.move.bowStartTime += Time.deltaTime;
		player.move.bowEndTime += Time.deltaTime;
		if (player.move.downTime > 0) player.move.downTime -= Time.deltaTime;
		if (player.move.rollTime > 0)
		{
			player.move.rollTime -= Time.deltaTime;
			if (player.move.rollTime <= 0)
			{
				player.move.dash = false;
				player.move.rollDelayTime = 0.6f;
			}
		}
		if (player.move.rollDelayTime > 0) player.move.rollDelayTime -= Time.deltaTime;
		if (player.move.knockTime > 0)
		{
			player.move.knockTime -= Time.deltaTime;
			if (player.move.knockTime <= 0)
			{
				player.move.dash = false;
			}
		}
		if (player.move.stunTime > 0)
		{
			player.move.stunTime -= Time.deltaTime;
			if (player.move.stunTime <= 0)
			{
				player.move.dash = false;
			}
		}
		if (player.move.sleepTime > 0)
		{
			player.move.sleepTime -= Time.deltaTime;
			if (player.move.sleepTime <= 0)
			{
				player.move.dash = false;
			}
		}
		if (player.move.chaosTime > 0)
		{
			player.move.chaosTime -= Time.deltaTime;
			if (player.move.chaosTime <= 0)
			{
				KeyCode temp = player.controllKey.up;
				player.controllKey.up = player.controllKey.down;
				player.controllKey.down = temp;
				temp = player.controllKey.left;
				player.controllKey.left = player.controllKey.right;
				player.controllKey.right = temp;
			}
		}
		if (player.move.veryOuchTime > 0) player.move.veryOuchTime -= Time.deltaTime;

		if (moveY > 0 || player.move.downTime > 0) Physics2D.IgnoreLayerCollision(7 + playerNum, 12, true);
		else Physics2D.IgnoreLayerCollision(7 + playerNum, 12, false);

		if (moveY > 0) Physics2D.IgnoreLayerCollision(7 + playerNum, 18, true);
		else Physics2D.IgnoreLayerCollision(7 + playerNum, 18, false);

		if (Input.GetKeyDown(player.controllKey.punch))
		{
			if (player.attack.getItem)
			{
				player.attack.getItem = false;
			}
			else
			{
				if (moveY == 0)
				{
					if (player.attack.punchTime <= 0.15f && player.attack.punchCombo < 3 && player.move.rollTime <= 0 && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && !player.move.dive && player.attack.shotTime <= 0 && player.move.sleepTime <= 0)
					{
						player.attack.punchTime = 0.4f;
						player.attack.punchCombo++;
						player.attack.punchPos = player.gameObject.transform.position;

						if (Input.GetKey(player.controllKey.left) != Input.GetKey(player.controllKey.right))
						{
							if (Input.GetKey(player.controllKey.left))
							{
								if (player.gameObject.transform.localScale.x == -0.6f) player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
							}
							if (Input.GetKey(player.controllKey.right))
							{
								if (player.gameObject.transform.localScale.x == 0.6f) player.gameObject.transform.localScale = new Vector3(-0.6f, 0.6f, 1);
							}
						}

						if (eplayer.move.rollTime <= 0 && !eplayer.move.dive && eplayer.move.knockTime <= 0)
						{
							Vector3 pPos = player.gameObject.transform.position + new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.6f : -0.6f, 0, 0);
							Vector3 ePos = eplayer.gameObject.transform.position;
							float range = 0;
							if (player.attack.attackType == 0) range = 0.65f;
							if (player.attack.attackType == 1) range = 0.95f;
							if (player.attack.attackType == 2) range = 1.25f;

							if (Mathf.Sqrt(Mathf.Pow(pPos.x - ePos.x, 2) + Mathf.Pow(pPos.y - ePos.y, 2)) < range)
							{
								if (player.attack.attackType == 0)
								{
									eplayer.hp.hp -= 5;
									CreateEffect(0, pPos, Random.Range(0, 360));
									if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[14], Vector3.zero);
								}
								else if (player.attack.attackType == 1)
								{
									eplayer.hp.hp -= 10;
									CreateEffect(1, pPos, Random.Range(0, 360));
									if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[14], Vector3.zero);
								}
								else if (player.attack.attackType == 2)
								{
									eplayer.hp.hp -= 8;
									CreateEffect(1, pPos, Random.Range(0, 360));
									if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[13], Vector3.zero);
								}
								eplayer.hp.hurtTime = 5;
								eplayer.move.knockTime = 0;
								eplayer.move.sleepTime = 0;
								
								eplayer.hp.hpBar.fillAmount = eplayer.hp.hp * 0.01f;
								player.spriteRenderer.sortingOrder = 2;
								eplayer.spriteRenderer.sortingOrder = 1;
								eplayer.gameObject.transform.localScale = new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.6f : -0.6f, 0.6f, 1);
								eplayer.attack.shotAngle = 0;
								if (eplayer.attack.shot || eplayer.attack.shotTime > 0)
								{
									eplayer.attack.shot = false;
									eplayer.attack.shotTime = 0;
									eplayer.attack.bullet = 0;
									eplayer.ui.numOfBullet.text = eplayer.attack.bullet + "";
								}

								if (eplayer.attack.itemShot)
								{
									eplayer.attack.itemShot = false;
									eplayer.attack.itemType = 0;
								}

								if (player.attack.punchCombo == 3 || eplayer.rigidbody2D.velocity.y != 0)
								{
									eplayer.move.stunType = 3;
									eplayer.rigidbody2D.velocity = new Vector2(0, eplayer.rigidbody2D.velocity.y + 2.7f);
									eplayer.move.stun3 = true;
								}
								else if (player.attack.punchCombo == 1)
								{
									eplayer.move.stunType = Random.Range(1, 3);
									eplayer.move.lastStunType = eplayer.move.stunType;
									eplayer.move.stunTime = 0.4f;
								}
								else if (player.attack.punchCombo == 2)
								{
									eplayer.move.stunType = eplayer.move.lastStunType == 2 ? 0 : 1;
									eplayer.move.stunTime = 0.4f;
								}
							}
						}
					}
				}
				else
				{
					if (!player.attack.kick && player.move.rollTime <= 0 && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && !player.move.dive && player.move.sleepTime <= 0)
					{
						player.attack.kick = true;

						if (eplayer.move.rollTime <= 0 && !eplayer.move.dive && eplayer.move.knockTime <= 0)
						{
							Vector3 pPos = player.gameObject.transform.position + new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.6f : -0.6f, -0.2f, 0);
							Vector3 ePos = eplayer.gameObject.transform.position;
							if (Mathf.Sqrt(Mathf.Pow(pPos.x - ePos.x, 2) + Mathf.Pow(pPos.y - ePos.y, 2)) < 0.65f)
							{
								eplayer.hp.hp -= 5;
								if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[14], Vector3.zero);
								CreateEffect(0, pPos, Random.Range(0, 360));
								eplayer.hp.hurtTime = 5;
								eplayer.move.knockTime = 0;
								eplayer.move.sleepTime = 0;
								eplayer.hp.hpBar.fillAmount = eplayer.hp.hp * 0.01f;
								player.spriteRenderer.sortingOrder = 2;
								eplayer.spriteRenderer.sortingOrder = 1;

								eplayer.move.stunType = 3;
								eplayer.rigidbody2D.velocity = new Vector2(0, eplayer.rigidbody2D.velocity.y + 2.7f);
								eplayer.move.stun3 = true;
								eplayer.gameObject.transform.localScale = new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.6f : -0.6f, 0.6f, 1);
								eplayer.attack.shotAngle = 0;
								if (eplayer.attack.shot || eplayer.attack.shotTime > 0)
								{
									eplayer.attack.shot = false;
									eplayer.attack.shotTime = 0;
									eplayer.attack.bullet = 0;
									eplayer.ui.numOfBullet.text = eplayer.attack.bullet + "";
								}
								if (eplayer.attack.itemShot)
								{
									eplayer.attack.itemShot = false;
									eplayer.attack.itemType = 0;
								}
							}
						}
					}
				}
			}
		}


		if (player.attack.punchTime > 0)
		{
			moveX = 0;
			player.attack.punchTime -= Time.deltaTime;
			if (player.attack.punchTime <= 0)
			{
				player.move.dash = false;
				player.attack.punchCombo = 0;
			}
		}

		if (player.attack.punchCombo == 3)
		{
			float lerpT = 1 - player.attack.punchTime * 5 / 2;
			player.gameObject.transform.position = Vector3.Lerp(player.attack.punchPos, player.attack.punchPos + new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.25f : -0.25f, 0, 0), lerpT);
		}

		if (player.move.dive && eplayer.move.rollTime <= 0 && !eplayer.move.dive && !eplayer.move.hold && eplayer.hp.hp > 0)
		{
			Vector3 pPos = player.gameObject.transform.position + new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.5f : -0.5f, 0, 0);
			Vector3 ePos = eplayer.gameObject.transform.position;
			if (Mathf.Sqrt(Mathf.Pow(pPos.x - ePos.x, 2) + Mathf.Pow(pPos.y - ePos.y, 2)) < 0.65f)
			{
				eplayer.move.hold = true;
				eplayer.move.sleepTime = 0;
				eplayer.attack.shotAngle = 0;
				eplayer.attack.punchTime = 0;
				player.spriteRenderer.sortingOrder = 2;
				eplayer.spriteRenderer.sortingOrder = 1;
				eplayer.gameObject.transform.localScale = new Vector3(player.gameObject.transform.localScale.x == -0.6f ? 0.6f : -0.6f, 0.6f, 1);
				if (eplayer.attack.shot || eplayer.attack.shotTime > 0)
				{
					eplayer.attack.shot = false;
					eplayer.attack.shotTime = 0;
					eplayer.attack.bullet = 0;
					eplayer.ui.numOfBullet.text = eplayer.attack.bullet + "";
				}
				if (eplayer.attack.itemShot)
				{
					eplayer.attack.itemShot = false;
					eplayer.attack.itemType = 0;
				}
			}
		}

		if (moveY != 0) player.move.maxHigh = Mathf.Max(player.move.maxHigh, player.gameObject.transform.position.y);

		if (player.move.hold)
			player.gameObject.transform.position = eplayer.gameObject.transform.position;
		else if (player.move.knockTime > 0 || player.move.sleepTime > 0)
			player.rigidbody2D.velocity = new Vector2(0, moveY);
		else
			player.rigidbody2D.velocity = new Vector2(moveX, moveY);

		bool ladder = false;

		if (player.move.ladderColCount > 0 && !player.move.ladder && player.move.rollTime <= 0 && !player.move.dive && player.attack.punchTime <= 0 && !player.attack.shot && player.attack.shotTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0 && !player.move.stun3 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && player.move.sleepTime <= 0 && !player.move.hold && !player.attack.kick)
		{
			if (Input.GetKey(player.controllKey.up) || Input.GetKey(player.controllKey.down))
			{
				player.move.ladder = true;
				player.move.moveLadder = 0;
				player.move.bow = false;
				player.move.dive = false;
				player.move.rollTime = 0;
				player.rigidbody2D.velocity = Vector2.zero;
				player.rigidbody2D.gravityScale = 0;
				Physics2D.IgnoreLayerCollision(7 + playerNum, 11, true);
				Physics2D.IgnoreLayerCollision(7 + playerNum, 12, true);
				ladder = true;
			}
		}

		if (!player.move.lastJump && player.move.jump && !ladder && CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[6], Vector3.zero);

		player.move.lastJump = player.move.jump;

		if (player.gameObject.transform.position.y < -8f)
		{
			player.hp.hp = 0;
			GameData.GetInstance().playerWin[playerNum == 2 ? 0 : 1] = true;
			player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;
			player.rigidbody2D.velocity = Vector2.zero;
			player.rigidbody2D.gravityScale = 0;
		}
	}

	void Ladder()
	{
		if (player.hp.hp <= 0) return;
		if (!player.move.ladder) return;

		if (Input.GetKey(player.controllKey.up))
		{
			player.gameObject.transform.position += new Vector3(0, 1.5f) * Time.deltaTime;
			player.move.moveLadder += 3 * Time.deltaTime;
		}
		if (Input.GetKey(player.controllKey.down))
		{
			player.gameObject.transform.position += new Vector3(0, -1.5f) * Time.deltaTime;
			player.move.moveLadder += 3 * Time.deltaTime;
		}
		if (Input.GetKey(player.controllKey.left))
		{
			player.gameObject.transform.position += new Vector3(-1.5f, 0) * Time.deltaTime;
			player.move.moveLadder += 3 * Time.deltaTime;
		}
		if (Input.GetKey(player.controllKey.right))
		{
			player.gameObject.transform.position += new Vector3(1.5f, 0) * Time.deltaTime;
			player.move.moveLadder += 3 * Time.deltaTime;
		}

		if (player.move.moveLadder < 0) player.move.moveLadder = 3.99f;
		if (player.move.moveLadder >= 4) player.move.moveLadder = 0;

		if (!(player.move.rollTime <= 0 && !player.move.dive && player.attack.punchTime <= 0 && !player.attack.shot && player.attack.shotTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0 && !player.move.stun3 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && player.move.sleepTime <= 0 && !player.move.hold && !player.attack.kick))
		{
			player.move.ladder = false;
			player.rigidbody2D.gravityScale = 1.5f;
			Physics2D.IgnoreLayerCollision(7 + playerNum, 11, false);
			Physics2D.IgnoreLayerCollision(7 + playerNum, 12, false);
			player.move.maxHigh = player.gameObject.transform.position.y;
			if (!player.move.stun3) player.move.knockTime = 100;
		}
	}

	void Shot()
	{
		if (player.hp.hp <= 0) return;
		if (player.move.ladder) return;

		if (!player.attack.shot && player.attack.shotTime <= 0 && player.attack.shotDelayTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0)
		{
			player.attack.shotAngle = 0;
		}

		if (Input.GetKeyDown(player.controllKey.shot) && player.move.rollTime <= 0 && player.rigidbody2D.velocity.y == 0 && player.attack.punchTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && player.move.knockTime <= 0 && player.attack.bullet > 0 && !player.attack.itemShot && player.move.sleepTime <= 0)
		{
			if (player.attack.gunType != 3 && player.attack.gunType != 4 || player.attack.bullet > 4)
			{
				player.attack.shot = true;
				player.spriteRenderer.sortingOrder = 2;
				eplayer.spriteRenderer.sortingOrder = 1;
				player.rigidbody2D.velocity = new Vector2(0, player.rigidbody2D.velocity.y);
			}
		}

		if (Input.GetKeyUp(player.controllKey.shot) && player.attack.shot && player.attack.shotTime <= 0 && player.attack.shotDelayTime <= 0)
		{
			if (player.attack.gunType == 1)
			{
				GameObject obj = Instantiate(GameData.GetInstance().bullet[0]);
				obj.transform.localPosition = player.attack.gunObj[0].transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[0], Vector3.zero);
			}

			if (player.attack.gunType == 2)
			{
				GameObject obj = Instantiate(GameData.GetInstance().bullet[1]);
				obj.transform.localPosition = player.attack.gunObj[1].transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[0], Vector3.zero);
			}

			if (player.attack.gunType == 3)
			{
				StartCoroutine(ShotDelay(5, 3, 2, 0.05f));

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[1], Vector3.zero);
			}

			if (player.attack.gunType == 4)
			{
				StartCoroutine(ShotDelay(5, 4, 4, 0.05f));

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[1], Vector3.zero);
			}

			if (player.attack.gunType == 5)
			{
				for (int i = 0; i < 8; i++)
				{
					GameObject obj = Instantiate(GameData.GetInstance().bullet[4]);
					obj.transform.localPosition = player.attack.gunObj[4].transform.position;
					obj.transform.localEulerAngles = new Vector3(0, 0, (player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle) + Random.Range(-6, 7));
				}
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[4], Vector3.zero);
			}

			if (player.attack.gunType == 6)
			{
				for (int i = 0; i < 5; i++)
				{
					GameObject obj = Instantiate(GameData.GetInstance().bullet[5]);
					obj.transform.localPosition = player.attack.gunObj[5].transform.position;
					obj.transform.localEulerAngles = new Vector3(0, 0, (player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle) + Random.Range(-4, 5));
				}
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[4], Vector3.zero);
			}

			if (player.attack.gunType == 7)
			{
				GameObject obj = Instantiate(GameData.GetInstance().bullet[6]);
				obj.transform.localPosition = player.attack.gunObj[6].transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
				player.attack.bullet -= 1;
				player.attack.snpPos = player.gameObject.transform.position;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[5], Vector3.zero);
			}

			if (player.attack.gunType == 8)
			{
				GameObject obj = Instantiate(GameData.GetInstance().bullet[7]);
				obj.transform.localPosition = player.attack.gunObj[7].transform.position + new Vector3(player.gameObject.transform.localScale.x == 0.6f ? -0.1f : 0.1f, 0, 0);
				obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
				float rad = (obj.transform.localEulerAngles.z + 180) * Mathf.Deg2Rad;
				obj.GetComponent<Rigidbody2D>().velocity = new Vector2(14 * Mathf.Cos(rad), 14 * Mathf.Sin(rad));
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[3], Vector3.zero);
			}

			if (player.attack.gunType == 9)
			{
				GameObject obj = Instantiate(GameData.GetInstance().bullet[8]);
				obj.transform.localPosition = player.attack.gunObj[8].transform.position;
				obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
				if (player.gameObject.transform.localScale.x == -0.6f) obj.transform.localScale = new Vector3(0.8f, -0.8f, 9);
				player.attack.bullet -= 1;

				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[3], Vector3.zero);
			}

			player.ui.numOfBullet.text = player.attack.bullet + "";

			player.attack.shotTime = BulletData.GetInstance().bullet[player.attack.gunType - 1].shotTime;
			if (player.attack.gunType >= 1 && player.attack.gunType <= 7) CreateEffect(4, player.attack.gunObj[player.attack.gunType - 1].transform.position, player.attack.shotAngle, player.gameObject.transform.localScale.x == -0.6f, player.attack.gunObj[player.attack.gunType - 1]);
			player.attack.shot = false;
		}

		if (Input.GetKeyDown(player.controllKey.punch))
		{
			if (player.attack.shot) player.attack.shot = false;
			if (player.attack.itemShot) player.attack.itemShot = false;
			player.attack.shotAngle = 0;
		}

		if (player.attack.shotTime > 0)
		{
			player.attack.shotTime -= Time.deltaTime;
			if (player.attack.shotTime <= 0)
			{
				player.move.dash = false;
				player.attack.shotDelayTime = BulletData.GetInstance().bullet[player.attack.gunType - 1].shotDelayTime;
			}
		}

		if (player.attack.shotDelayTime > 0)
		{
			player.attack.shotDelayTime -= Time.deltaTime;
			if (player.attack.shotDelayTime <= 0 && !Input.GetKey(player.controllKey.shot))
			{
				player.attack.shot = false;
				player.attack.shotAngle = 0;
			}
		}

		if (Input.GetKeyDown(player.controllKey.item) && player.move.rollTime <= 0 && player.rigidbody2D.velocity.y == 0 && player.attack.punchTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && player.move.knockTime <= 0 && player.attack.itemType != 0 && !player.attack.shot && player.move.sleepTime <= 0)
		{
			player.attack.itemShot = true;
			player.spriteRenderer.sortingOrder = 2;
			eplayer.spriteRenderer.sortingOrder = 1;
			player.rigidbody2D.velocity = new Vector2(0, player.rigidbody2D.velocity.y);
		}

		if (Input.GetKeyUp(player.controllKey.item) && player.attack.itemShot)
		{
			if (player.attack.itemType != 0)
			{
				StartCoroutine(ItemShotDelay(player.attack.itemType, 500, 0.3f));
				player.attack.itemType = 0;
			}

			player.attack.throwTime = 0.4f;
		}

		if (player.attack.throwTime > 0)
		{
			player.attack.throwTime -= Time.deltaTime;
			if (player.attack.throwTime <= 0)
			{
				player.move.dash = false;
				player.attack.itemShot = false;
				player.attack.shotAngle = 0;
			}
		}

		if (player.attack.shot || player.attack.shotTime > 0 || player.attack.itemShot)
		{
			if (Input.GetKey(player.controllKey.up)) player.attack.shotAngle += -180 * Time.deltaTime;
			if (Input.GetKey(player.controllKey.down)) player.attack.shotAngle += 180 * Time.deltaTime;
			if (player.attack.shotAngle < -90) player.attack.shotAngle = -90;
			if (player.attack.shotAngle > 90) player.attack.shotAngle = 90;
		}
	}

	void NewGunType(int n)
	{
		player.attack.gunType = n;
		player.attack.bullet = BulletData.GetInstance().bullet[player.attack.gunType - 1].bullet;
		player.ui.numOfBullet.text = player.attack.bullet + "";

		for (int i = 1; i <= player.attack.gunObj.Length; i++)
		{
			if (i == player.attack.gunType) player.attack.gunObj[i - 1].SetActive(true);
			else player.attack.gunObj[i - 1].SetActive(false);
		}

	}

	IEnumerator ShotDelay(int bulletNum, int gunType, float disp, float delayTime)
	{
		for (int i = 0; i < bulletNum; i++)
		{
			GameObject obj = Instantiate(GameData.GetInstance().bullet[gunType - 1]);
			obj.transform.localPosition = player.attack.gunObj[gunType - 1].transform.position;
			obj.transform.localEulerAngles = new Vector3(0, 0, (player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle) + Random.Range(-disp, disp + 1));

			if (player.attack.bullet > 0)
			{
				player.attack.bullet -= 1;
			}
			player.ui.numOfBullet.text = player.attack.bullet + "";

			CreateEffect(4, player.attack.gunObj[player.attack.gunType - 1].transform.position, player.attack.shotAngle, player.gameObject.transform.localScale.x == -0.6f, player.attack.gunObj[player.attack.gunType - 1]);

			yield return new WaitForSeconds(delayTime);
		}
	}

	IEnumerator ItemShotDelay(int itemType, float torque, float delayTime)
	{
		GameObject obj = Instantiate(GameData.GetInstance().item[itemType - 1]);
		obj.transform.localEulerAngles = new Vector3(0, 0, player.gameObject.transform.localScale.x == 0.6f ? player.attack.shotAngle : 180 - player.attack.shotAngle);
		float rad = (obj.transform.localEulerAngles.z + 90) * Mathf.Deg2Rad;
		Vector3 c = player.gameObject.transform.position;
		Vector3 t = c;
		if (itemType != 3) t += new Vector3(0, 0.8f, 0);
		else t += new Vector3(0, 0.3f, 0);
		Vector3 p = Vector3.zero;
		p.x = (t.x - c.x) * Mathf.Cos(rad) - (t.y - c.y) * Mathf.Sin(rad) + c.x;
		p.y = (t.x - c.x) * Mathf.Sin(rad) + (t.y - c.y) * Mathf.Cos(rad) + c.y;
		obj.transform.position = p;
		rad = (obj.transform.localEulerAngles.z + 180) * Mathf.Deg2Rad;
		obj.GetComponent<Rigidbody2D>().velocity = new Vector2(14 * Mathf.Cos(rad), 14 * Mathf.Sin(rad));
		obj.GetComponent<Rigidbody2D>().AddTorque(player.gameObject.transform.localScale.x == 0.6f ? torque : -torque, ForceMode2D.Force);

		yield return new WaitForSeconds(delayTime);
	}

	void CreateEffect(int effectNum, Vector3 pos, float angle, bool flip = false, GameObject parent = null)
	{
		GameObject obj = Instantiate(GameData.GetInstance().effect[effectNum]);
		obj.transform.position = pos;
		obj.transform.localEulerAngles = new Vector3(0, 0, angle);
		if (flip) obj.transform.localScale = new Vector3(-obj.transform.localScale.x, obj.transform.localScale.y);
		if (parent != null) obj.transform.parent = parent.transform;
	}

	void Anim()
	{
		if (player.move.rollTime <= 0 && !player.move.dive && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.stun3 && !player.move.hold && player.attack.punchTime <= 0 && player.hp.hp > 0 && player.attack.shotTime <= 0 && player.move.sleepTime <= 0)
		{
			if (Input.GetKey(player.controllKey.left) != Input.GetKey(player.controllKey.right))
			{
				if (Input.GetKey(player.controllKey.left))
				{
					if (player.gameObject.transform.localScale.x == -0.6f)
					{
						player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
						if (player.attack.shot) player.attack.shotAngle = 0;
					}
				}
				if (Input.GetKey(player.controllKey.right))
				{
					if (player.gameObject.transform.localScale.x == 0.6f)
					{
						player.gameObject.transform.localScale = new Vector3(-0.6f, 0.6f, 1);
						if (player.attack.shot) player.attack.shotAngle = 0;
					}
				}
			}
		}

		if (player.gameObject.transform.localScale.x == 0.6f)
		{
			player.playerNum.transform.localScale = new Vector3(0.4f, 0.3f, 1);
		}
		else if (player.gameObject.transform.localScale.x == -0.6f)
		{
			player.playerNum.transform.localScale = new Vector3(-0.4f, 0.3f, 1);
		}

		if (player.move.sleepTime > 0.2f) player.move.sleepEffect.SetActive(true);
		else player.move.sleepEffect.SetActive(false);
		if (player.move.sleepTime <= 0 && player.move.chaosTime > 0) player.move.alcoholEffect.SetActive(true);
		else player.move.alcoholEffect.SetActive(false);
		if (player.move.sleepTime <= 0 && player.move.veryOuchTime > 0) player.move.legoEffect.SetActive(true);
		else player.move.legoEffect.SetActive(false);

		if (player.attack.shot || player.attack.shotTime > 0)
		{
			player.attack.shotHand[BulletData.GetInstance().bullet[player.attack.gunType - 1].handType - 1].SetActive(true);
			player.attack.shotHand[BulletData.GetInstance().bullet[player.attack.gunType - 1].handType - 1].transform.eulerAngles = new Vector3(0, 0, player.attack.shotAngle);
			player.attack.shotHand[BulletData.GetInstance().bullet[player.attack.gunType - 1].handType - 1 == 1 ? 2 : 1].SetActive(false);
			player.attack.shotHand[2].SetActive(false);
			player.gameObject.transform.localScale = new Vector3(player.gameObject.transform.localScale.x, player.gameObject.transform.localScale.y, 2);
		}
		else if (player.attack.itemShot && player.attack.throwTime <= 0)
		{
			player.attack.shotHand[0].SetActive(false);
			player.attack.shotHand[1].SetActive(false);
			player.attack.shotHand[2].SetActive(true);
			player.attack.shotHand[2].transform.eulerAngles = new Vector3(0, 0, player.attack.shotAngle);
			for (int i = 1; i <= player.attack.itemObj.Length; i++)
			{
				if (i == player.attack.itemType) player.attack.itemObj[i - 1].SetActive(true);
				else player.attack.itemObj[i - 1].SetActive(false);
			}
			player.gameObject.transform.localScale = new Vector3(player.gameObject.transform.localScale.x, player.gameObject.transform.localScale.y, 2);
		}
		else
		{
			player.attack.shotHand[0].SetActive(false);
			player.attack.shotHand[1].SetActive(false);
			player.attack.shotHand[2].SetActive(false);
		}
		if (player.hp.hp <= 0)
		{
			player.attack.shotHand[0].SetActive(false);
			player.attack.shotHand[1].SetActive(false);
			player.attack.shotHand[2].SetActive(false);
			player.rigidbody2D.velocity = new Vector2(0, player.rigidbody2D.velocity.y);
		}

		bool axe = false;
		bool katana = false;
		
		if (player.hp.hp <= 0) player.animator.Play("Player Down");
		else if (player.move.stun3) player.animator.Play("Player RogDoll");
		else if (player.move.knockTime > 0.2f || player.move.sleepTime > 0.2f) player.animator.Play("Player Down");
		else if (player.move.stunTime > 0 && player.move.stunTime <= 0.3f)
		{
			if (player.move.stunType == 1) player.animator.Play("Player Stiff1");
			else player.animator.Play("Player Stiff2");
		}
		else if (player.move.hold) player.animator.Play("Player Hold");
		else if (player.move.ladder)
		{
			if (player.move.moveLadder < 1) player.animator.Play("Player Ladder1");
			else if (player.move.moveLadder < 2) player.animator.Play("Player Ladder2");
			else if (player.move.moveLadder < 3) player.animator.Play("Player Ladder3");
			else if (player.move.moveLadder < 4) player.animator.Play("Player Ladder4");
		}
		else if (player.move.knockTime > 0 || player.move.sleepTime > 0) player.animator.Play("Player Wake");
		else if (player.move.dive) player.animator.Play("Player Dive");
		else if (player.move.rollTime > 0) player.animator.Play("Player Roll");
		else if (player.rigidbody2D.velocity.y == 0)
		{
			if (player.rigidbody2D.velocity.x == 0)
			{
				if (player.attack.shot || player.attack.shotTime > 0 || player.attack.itemShot)
				{
					if (player.attack.itemShot && player.attack.throwTime > 0) player.animator.Play("Player Throw");
					else player.animator.Play("Player Shot");
				}
				else if (player.attack.punchTime > 0)
				{
					if (player.attack.attackType == 0)
					{
						if (player.attack.punchCombo == 1 || player.attack.punchCombo == 3) player.animator.Play("Player Punch1");
						else player.animator.Play("Player Punch2");
					}

					if (player.attack.attackType == 1)
					{
						axe = true;
						if (player.attack.punchCombo == 1)
						{
							player.animator.Play("Player Attack1");
							player.attack.axeAnim.Play("Axe1");
						}
						else if (player.attack.punchCombo == 2)
						{
							player.animator.Play("Player Attack2");
							player.attack.axeAnim.Play("Axe2");
						}
						else if (player.attack.punchCombo == 3)
						{
							player.animator.Play("Player Attack3");
							player.attack.axeAnim.Play("Axe3");
						}
					}

					if (player.attack.attackType == 2)
					{
						katana = true;
						if (player.attack.punchCombo == 1)
						{
							player.animator.Play("Player Attack1");
							player.attack.katanaAnim.Play("Katana1");
						}
						else if (player.attack.punchCombo == 2)
						{
							player.animator.Play("Player Attack2");
							player.attack.katanaAnim.Play("Katana2");
						}
						else if (player.attack.punchCombo == 3)
						{
							player.animator.Play("Player Attack3");
							player.attack.katanaAnim.Play("Katana3");
						}
					}
				}
				else if (player.move.bow) player.animator.Play("Player Bow");
				else player.animator.Play("Player Idle");
			}
			else
			{
				if (!player.move.dash) player.animator.Play("Player Walk");
				else player.animator.Play("Player Run");
			}
		}
		else
		{
			if (player.move.stunTime > 0.3f) player.animator.Play("Player Idle");
			else if (player.attack.kick) player.animator.Play("Player Kick");
			else if (player.move.jump) player.animator.Play("Player Jump");
			else if (!GameData.GetInstance().pDoorUse[playerNum - 1]) player.animator.Play("Player Fall");
			else player.animator.Play("Player Idle");
		}
		
		player.attack.axe.SetActive(axe);
		player.attack.katana.SetActive(katana);
	}

	void UpdateUI()
	{
		if (player.attack.attackType == 0)
		{
			player.ui.attackType.enabled = false;
		}
		else
		{
			player.ui.attackType.enabled = true;
			player.ui.attackType.sprite = GameData.GetInstance().itemSpr[player.attack.attackType + 8];
		}

		if (player.attack.bullet == 0)
		{
			player.ui.numOfBullet.enabled = false;
			player.ui.gunType.enabled = false;
		}
		else
		{
			player.ui.numOfBullet.enabled = true;
			player.ui.gunType.enabled = true;
			player.ui.gunType.sprite = GameData.GetInstance().itemSpr[player.attack.gunType - 1];
		}

		if (player.attack.itemType == 0)
		{
			player.ui.itemType.enabled = false;
		}
		else
		{
			player.ui.itemType.enabled = true;
			player.ui.itemType.sprite = GameData.GetInstance().itemSpr[player.attack.itemType + 10];
		}
	}

	void OnTriggerEnter2D(Collider2D col)
	{
		if (col.CompareTag("Bullet"))
		{
			if (player.hp.hp > 0 && !player.move.hold && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.dive && player.move.rollTime <= 0 && !player.move.stun3)
			{
				CreateEffect(5, col.transform.position, col.transform.localEulerAngles.z);
				if (col.GetComponent<BulletControll>().bulletNum == 7)
				{
					player.move.stunTime = 0.4f;
					player.hp.hp -= 20 + Mathf.Min(Mathf.Sqrt(Mathf.Pow(eplayer.attack.snpPos.x - player.gameObject.transform.position.x, 2) + Mathf.Pow(eplayer.attack.snpPos.y - player.gameObject.transform.position.y, 2)), 10) / 10 * 40;
					player.hp.hurtTime = 5;
					player.attack.shot = false;
					eplayer.attack.shotTime = 0;
					player.attack.itemShot = false;
					eplayer.attack.throwTime = 0;
					player.attack.shotAngle = 0;
				}
				else
				{
					player.hp.hp -= BulletData.GetInstance().bullet[col.GetComponent<BulletControll>().bulletNum - 1].shotDamage;
					if (col.GetComponent<BulletControll>().bulletNum == 8 || col.GetComponent<BulletControll>().bulletNum == 9)
					{
						GameObject obj = null;
						if (col.GetComponent<BulletControll>().bulletNum == 9) obj = Instantiate(GameData.GetInstance().effect[6]);
						else if (col.GetComponent<BulletControll>().bulletNum == 8) obj = Instantiate(GameData.GetInstance().effect[7]);
						obj.transform.position = transform.position;

						player.rigidbody2D.velocity = new Vector3(0, 6);
						if (col.transform.eulerAngles.z > 180) player.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1);
						else player.gameObject.transform.localScale = new Vector3(-0.6f, 0.6f, 1);
						player.move.stun3 = true;
						player.attack.shot = false;
						player.attack.shotTime = 0;
						player.attack.itemShot = false;
						player.attack.throwTime = 0;
						player.attack.shotAngle = 0;

						Vector3 bPos = obj.transform.position;
						Vector3 pPos = eplayer.gameObject.transform.position;
						if (Mathf.Sqrt(Mathf.Pow(bPos.x - pPos.x, 2) + Mathf.Pow(bPos.y - pPos.y, 2)) < 2)
						{
							eplayer.rigidbody2D.velocity = pPos.y > bPos.y ? new Vector3(0, 6) : new Vector3(0, 1.4f);
							eplayer.move.stun3 = true;
							eplayer.attack.shot = false;
							eplayer.attack.shotTime = 0;
							eplayer.attack.itemShot = false;
							eplayer.attack.throwTime = 0;
							eplayer.attack.shotAngle = 0;
							eplayer.hp.hp -= 30;
							eplayer.move.knockTime = 0;
							eplayer.move.sleepTime = 0;
							eplayer.hp.hurtTime = 5;
							eplayer.hp.hpBar.fillAmount = eplayer.hp.hp * 0.01f;
						}
						if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[17], Vector3.zero);
					}
				}
				player.hp.hurtTime = 5;
				player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;
				if (player.move.knockTime > 0.2f) player.move.knockTime = 0.2f;
				if (player.move.sleepTime > 0.2f) player.move.sleepTime = 0.2f;
				Destroy(col.gameObject);
			}
		}

		if (col.CompareTag("Item1"))
		{
			if (player.hp.hp > 0 && !player.move.hold && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.dive && player.move.rollTime <= 0 && !player.move.stun3)
			{
				CreateEffect(9, col.transform.position, col.transform.localEulerAngles.z);
				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[16], Vector3.zero);

				player.move.sleepTime = 6;
				player.attack.shot = false;
				player.attack.itemShot = false;
				Destroy(col.gameObject);

			}
		}

		if (col.CompareTag("Item2"))
		{
			if (player.hp.hp > 0 && !player.move.hold && player.move.knockTime <= 0 && player.move.stunTime <= 0 && !player.move.dive && player.move.rollTime <= 0 && !player.move.stun3)
			{
				CreateEffect(8, col.transform.position, 0);
				if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[20], Vector3.zero);

				KeyCode temp = player.controllKey.up;
				player.controllKey.up = player.controllKey.down;
				player.controllKey.down = temp;
				temp = player.controllKey.left;
				player.controllKey.left = player.controllKey.right;
				player.controllKey.right = temp;
				player.move.chaosTime = 10;
				Destroy(col.gameObject);
			}
		}

		if (col.CompareTag("Ladder"))
		{
			player.move.ladderColCount++;
		}

		if (col.CompareTag("Supply"))
		{
			if (!player.move.ladder && !player.attack.shot && player.attack.shotTime <= 0 && !player.attack.itemShot && player.attack.throwTime <= 0 && !player.move.stun3 && player.move.stunTime <= 0 && player.move.knockTime <= 0 && player.move.sleepTime <= 0 && !player.move.hold && !player.attack.kick && player.hp.hp > 0)
			{
				int supType = col.GetComponent<Supply>().type;
				if (supType >= 1 && supType <= 9 && player.attack.bullet == 0)
				{
					NewGunType(supType);
					GameData.GetInstance().supList.Remove(col.gameObject);
					Destroy(col.gameObject);
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[18], Vector3.zero);
				}
				else if (supType >= 10 && supType <= 11 && player.attack.attackType == 0)
				{
					player.attack.attackType = supType - 9;
					GameData.GetInstance().supList.Remove(col.gameObject);
					Destroy(col.gameObject);
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[19], Vector3.zero);
				}
				else if (supType >= 12 && supType <= 14 && player.attack.itemType == 0)
				{
					player.attack.itemType = supType - 11;
					GameData.GetInstance().supList.Remove(col.gameObject);
					Destroy(col.gameObject);
					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[18], Vector3.zero);
				}
			}
		}
	}

	void OnTriggerExit2D(Collider2D col)
	{
		if (col.CompareTag("Ladder"))
		{
			if (--player.move.ladderColCount == 0 && player.move.ladder)
			{
				player.move.ladder = false;
				if (player.gameObject.transform.position.y > col.transform.position.y + 1 && Input.GetKey(player.controllKey.up))
				{
					player.move.jump = true;
					player.move.lastJump = true;
					player.attack.shotAngle = 0;
					player.rigidbody2D.velocity = new Vector2(player.rigidbody2D.velocity.x, 6);
					if (player.move.veryOuchTime > 0) player.rigidbody2D.velocity = new Vector2(player.rigidbody2D.velocity.x, 2.8f);

					if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[6], Vector3.zero);
				}
				else player.rigidbody2D.velocity = new Vector2(0, -0.1f);
				player.rigidbody2D.gravityScale = 1.5f;
				Physics2D.IgnoreLayerCollision(7 + playerNum, 11, false);
				Physics2D.IgnoreLayerCollision(7 + playerNum, 12, false);
				player.move.maxHigh = player.gameObject.transform.position.y;
			}
		}
	}

	void OnCollisionEnter2D(Collision2D col)
	{
		if (col.gameObject.CompareTag("Item3 Ist"))
		{
			CreateEffect(10, col.transform.position, 0);

			player.move.veryOuchTime = 12.5f;
			player.hp.hp -= 20;
			player.hp.hurtTime = 5;
			player.hp.hpBar.fillAmount = player.hp.hp * 0.01f;
			Destroy(col.gameObject);

			if (CnMData.GetInstance().se) AudioSource.PlayClipAtPoint(GameData.GetInstance().sound[15], Vector3.zero);
		}
	}
}
