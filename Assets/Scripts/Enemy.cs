using UnityEngine;

public class Enemy : Entity
{
	private bool playerDetected;
	[SerializeField] protected float moveSpeed = 3.5f; //"Bu deðiþken yazýlýmsal olarak private kalsýn (baþka scriptler buna dokunamasýn), ama ben bu deðeri Unity Inspector panelinden (arayüzden) görüp deðiþtirebilmek istiyorum."
	protected override void Update()
	{
		base.Update();
		HandleAttack();
	}

	protected override void HandleAttack()
	{
		//if player detected, anim.settriggeratack)
		if (playerDetected)
			anim.SetTrigger("attack");
	}
	protected override void HandleMovement()
	{
		if (canMove)
			rb.linearVelocity = new Vector2(facingDir * moveSpeed, rb.linearVelocity.y); // xInput deðil, facingDir!
		else
			rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
	}
	protected override void HandleCollision()
	{
		playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatisTarget);
	}
	protected override void Die()
	{
		base.Die();
		UI.instance.AddKillCount();
	}
}
