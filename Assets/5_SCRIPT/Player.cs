using UnityEngine;
using System.Collections;

public class Player
{
	public GameObject gameObject;
	public SpriteRenderer spriteRenderer;
	public Rigidbody2D rigidbody2D;
	public Animator animator;

	public ControllKey controllKey;

	public GameObject playerNum;
	public int ranPos;
	public UI ui;
	public Hp hp;
	public Move move;
	public Attack attack;
}
