using UnityEngine;
namespace Assets.Scripts.Player
{
	public class PlayerVisual : MonoBehaviour
	{
		private Animator animator;
		private SpriteRenderer spriteRenderer;
		private const string IS_MOVING = "IsMoving";
		private const string DIE_TRIGGER = "Die"; // змінили на "Die" для відповідності анімації смерті

		private bool deathTriggered = false; // прапорець, щоб уникнути повторного запуску анімації смерті

		private void Awake()
		{
			animator = GetComponentInChildren<Animator>();
			spriteRenderer = GetComponent<SpriteRenderer>();
		}

		private void Update()
		{
			if (animator != null)
			{
				animator.SetBool(IS_MOVING, Player.Instance.IsMoving());

				// Тригер смерті, якщо гравець мертвий і анімація ще не була запущена
				if (Player.Instance.IsDead() && !deathTriggered)
				{
					animator.SetTrigger(DIE_TRIGGER);
					deathTriggered = true;
				}
			}

			// Не повертаємо гравця, якщо він мертвий
			if (!Player.Instance.IsDead())
			{
				AdjustPlayerFacingDirection();
			}
		}

		private void AdjustPlayerFacingDirection()
		{
			Vector2 movementVector = GameInput.Instance.GetMovementVector();
			if (movementVector.x < 0)
			{
				transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else if (movementVector.x > 0)
			{
				transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}
}