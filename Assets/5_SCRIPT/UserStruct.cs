using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public struct ControllKey
{
	public KeyCode up;
	public KeyCode down;
	public KeyCode left;
	public KeyCode right;

	public KeyCode punch;
	public KeyCode shot;
	public KeyCode item;
};

public struct UI
{
	public Image attackType;
	public Image gunType;
	public Text numOfBullet;
	public Image itemType;
}

public struct Hp
{
	public float hp;
	public Image hpBar;
	public float hurtTime;
};

public struct Move
{
	public bool dash;
	public float lastXInput;

	public bool willJump;
	public bool jump;
	public bool lastJump;
	public float downTime;

	public bool bow;
	public float bowStartTime;
	public float bowEndTime;
	public float rollTime;
	public float rollDelayTime;
	public bool dive;
	public bool hold;
	public float knockTime;
	public float stunTime;
	public int stunType;
	public int lastStunType;
	public bool stun3;
	public float maxHigh;
	public float sleepTime;
	public float chaosTime;
	public float veryOuchTime;
	public int ladderColCount;
	public bool ladder;
	public float moveLadder;
	public GameObject sleepEffect;
	public GameObject alcoholEffect;
	public GameObject legoEffect;
};

public struct Attack
{
	public float punchTime;
	public int punchCombo;
	public Vector3 punchPos;
	public GameObject axe;
	public Animator axeAnim;
	public GameObject katana;
	public Animator katanaAnim;
	public bool kick;
	public bool shot;
	public float shotAngle;
	public float shotTime;
	public float shotDelayTime;
	public GameObject[] shotHand;
	public int gunType;
	public GameObject[] gunObj;
	public int bullet;
	public Vector3 snpPos;
	public int attackType;
	public GameObject[] itemObj;
	public bool itemShot;
	public int itemType;
	public float throwTime;
	public GameObject itemParent;
	public bool getItem;
};