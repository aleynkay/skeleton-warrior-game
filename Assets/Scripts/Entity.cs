using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
	protected Animator anim;
	protected Rigidbody2D rb;
	protected Collider2D col;
	protected SpriteRenderer sr;


	[SerializeField] private int maxHealth = 1;
	[SerializeField] private int currentHealth;
	[SerializeField] private Material damageMaterial;
	[SerializeField] private float damageFeedbackDuration = .1f;
	private Coroutine damageFeedbackCoroutine;

	[SerializeField] protected float attackRadius;
	[SerializeField] protected Transform attackPoint;
	[SerializeField] protected LayerMask whatisTarget;

	[SerializeField] private float groundCheckDistance;
	protected bool isGrounded;
	[SerializeField] private LayerMask whatisGround;

	//facing direction details
	protected int facingDir = 1;
	protected bool canMove = true;
	protected bool isFacingRight = true;


	protected virtual void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
		col = GetComponent<Collider2D>();
		anim = GetComponentInChildren<Animator>();
		sr = GetComponentInChildren<SpriteRenderer>();


		currentHealth = maxHealth;
	}

	protected virtual void Update()
	{
		HandleCollision();
		HandleMovement();
		HandleAnimations();
		HandleFlip();
	}

	public void DamageTargets()
	{
		Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatisTarget);

		foreach (Collider2D enemy in enemyColliders)
		{
			Entity entityTarget = enemy.GetComponent<Entity>();
			entityTarget.TakeDamage();
		}
	}

	private void TakeDamage()
	{
		currentHealth = currentHealth - 1;
		PlayDamageFeedback();

		if (currentHealth <= 0)
			Die();
	}

	protected virtual void Die()
	{
		anim.enabled = false;
		col.enabled = false;
		rb.gravityScale = 12;
		rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);

		Destroy(gameObject, 3);
	}

	private void PlayDamageFeedback()
	{
		if (damageFeedbackCoroutine != null)
			StopCoroutine(damageFeedbackCoroutine);

		StartCoroutine(DamageFeedbackCo());
	}

	private IEnumerator DamageFeedbackCo()
	{
		Material originalMat = sr.material;
		sr.material = damageMaterial;
		yield return new WaitForSeconds(damageFeedbackDuration);

		sr.material = originalMat;
	}

	public virtual void EnableMovement(bool enable)
	{
		canMove = enable;
	}

	protected void HandleAnimations()
	{
		anim.SetFloat("xVelocity", rb.linearVelocity.x);
		anim.SetFloat("yVelocity", rb.linearVelocity.y);
		anim.SetBool("isGrounded", isGrounded); //animator kýsmýndaki parametreyi güncelliyor
	}

	protected virtual void HandleAttack()
	{
		if (isGrounded)
			anim.SetTrigger("attack");

	}

	protected virtual void HandleMovement()
	{

	}

	protected virtual void HandleCollision()
	{
		isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatisGround); //raycast = hayali lazer
	}

	protected virtual void HandleFlip()
	{
		if (rb.linearVelocity.x > 0 && isFacingRight == false)
			Flip();
		else if (rb.linearVelocity.x < 0 && isFacingRight == true)
			Flip();
	}

	public void Flip()
	{
		transform.Rotate(0, 180, 0);
		isFacingRight = !isFacingRight;  // her çaðrýldýgýnda tersine çevircek
		facingDir = facingDir * -1;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance)); //çizgi çekiyor, oyuncudan yere kadar
		if(attackPoint != null)
			Gizmos.DrawWireSphere(attackPoint.position, attackRadius); // karakterin saldýrý menzilini çiziyor
	}
}
