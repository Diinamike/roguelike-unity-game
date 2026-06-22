using UnityEngine;

namespace Assets.Scripts.Enemy
{
	public class EnemyVisual : MonoBehaviour
	{
		private Animator animator;
		private MeleeEnemy meleeEnemy;
		private Transform player;

		private const string IS_MOVING = "IsMoving";
		private const string ATTACK_TRIGGER = "Attack";
		private const string RUN_ATTACK_TRIGGER = "RunAttack";
		private const string DIE_TRIGGER = "Die";

		private bool deathTriggered = false;
		private bool wasAttacking = false;

		private void Awake()
		{
			animator = GetComponentInChildren<Animator>();
			if (animator == null)
			{
				Debug.LogError($"{gameObject.name} Animator not found in children!");
			}

			meleeEnemy = GetComponent<MeleeEnemy>();
			if (meleeEnemy == null)
			{
				Debug.LogError($"{gameObject.name} MeleeEnemy component not found!");
			}
		}

		private void Start()
		{
			player = Player.Player.Instance.transform;

			// Подписываемся на события атаки
			if (meleeEnemy != null)
			{
				meleeEnemy.OnAttackTriggered += TriggerAttackAnimation;
				meleeEnemy.OnRunAttackTriggered += TriggerRunAttackAnimation;
				Debug.Log($"{gameObject.name} subscribed to attack events");
			}

			// Подписываемся на событие смерти
			Enemy enemy = GetComponent<Enemy>();
			if (enemy != null)
			{
				enemy.OnDeath += TriggerDeathAnimation;
			}
		}

		private void OnDestroy()
		{
			if (meleeEnemy != null)
			{
				meleeEnemy.OnAttackTriggered -= TriggerAttackAnimation;
				meleeEnemy.OnRunAttackTriggered -= TriggerRunAttackAnimation;
			}

			Enemy enemy = GetComponent<Enemy>();
			if (enemy != null)
			{
				enemy.OnDeath -= TriggerDeathAnimation;
			}
		}

		private void Update()
		{
			if (animator == null || meleeEnemy == null) return;

			// Обновляем движение
			animator.SetBool(IS_MOVING, meleeEnemy.IsMoving());

			// Альтернативный способ (если события не работают)
			// Проверяем атаку напрямую
			bool isAttackingNow = meleeEnemy.IsAttacking();
			if (isAttackingNow && !wasAttacking)
			{
				// Начало атаки - запускаем нужный триггер
				if (meleeEnemy.IsMovingWhileAttacking())
				{
					animator.SetTrigger(RUN_ATTACK_TRIGGER);
					Debug.Log($"{gameObject.name} RunAttack animation triggered!");
				}
				else
				{
					animator.SetTrigger(ATTACK_TRIGGER);
					Debug.Log($"{gameObject.name} Attack animation triggered!");
				}
			}
			wasAttacking = isAttackingNow;

			// Поворачиваем врага к игроку
			if (!meleeEnemy.IsDead())
			{
				AdjustFacingDirection();
			}
		}

		private void TriggerAttackAnimation()
		{
			if (animator != null)
			{
				animator.SetTrigger(ATTACK_TRIGGER);
				Debug.Log($"{gameObject.name} Attack animation triggered via event!");
			}
		}

		private void TriggerRunAttackAnimation()
		{
			if (animator != null)
			{
				animator.SetTrigger(RUN_ATTACK_TRIGGER);
				Debug.Log($"{gameObject.name} RunAttack animation triggered via event!");
			}
		}

		private void TriggerDeathAnimation()
		{
			if (animator != null && !deathTriggered)
			{
				animator.SetTrigger(DIE_TRIGGER);
				deathTriggered = true;
			}
		}

		private void AdjustFacingDirection()
		{
			if (player == null) return;

			Vector3 directionToPlayer = player.position - transform.position;

			if (directionToPlayer.x < 0)
			{
				transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else if (directionToPlayer.x > 0)
			{
				transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}
}