using UnityEngine;
using UnityEngine.Windows;

public class Player : Entity
{
	[SerializeField] protected float moveSpeed = 3.5f;
	[SerializeField] private float jumpForce = 8;
	private float xInput;
	private bool canJump = true;

	protected override void Update()
	{
		base.Update();
		HandleInput();
	}

	private void HandleInput()
	{
		xInput = UnityEngine.Input.GetAxisRaw("Horizontal");
		if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
			TryToJump();
		if (UnityEngine.Input.GetKeyDown(KeyCode.Mouse0))
			HandleAttack();
	}
	protected override void HandleMovement()
	{
		if (canMove)
			rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y); //vector2 == 2d vector, (aslýnda burda her karede parantez içindeki degerler gibi güncelliyor yani hareket etmis oluyo)
		else
			rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
	}
	private void TryToJump()
	{
		if (isGrounded && canJump)
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
	}
	public override void EnableMovement(bool enable)
	{
		base.EnableMovement(enable);
		canJump = enable;
	}
	protected override void Die()
	{
		base.Die();
		UI.instance.EnableGameOverUI();
	}
}
