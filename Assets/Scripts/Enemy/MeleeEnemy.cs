using UnityEngine;

namespace Assets.Scripts.Enemy
{
	public class MeleeEnemy : Enemy
	{
		[Header("Melee Settings")]
		[SerializeField] private float attackCooldown = 1.5f;
		[SerializeField] private float attackAnimationDuration = 0.5f;
		[SerializeField] private float damageDelay = 0.3f;
		[SerializeField] private bool canAttackWhileMoving = true;

		[Header("AI Behavior")]
		[SerializeField] private float chaseSpeed = 2f; // Скорость преследования
		[SerializeField] private float retreatSpeed = 1.5f; // Скорость отступления
		[SerializeField] private float circleSpeed = 1.8f; // Скорость обхода
		[SerializeField] private float minRetreatDistance = 0.8f; // Минимальная дистанция отступления
		[SerializeField] private float maxChaseDistance = 6f; // Максимальная дистанция погони
		[SerializeField] private float circleDistance = 2.5f; // Дистанция для обхода
		[SerializeField] private float behaviorChangeInterval = 2f; // Как часто меняем поведение
		[SerializeField] private float dodgeChance = 0.3f; // Шанс увернуться (0-1)

		private float lastAttackTime;
		private float lastBehaviorChangeTime;
		private bool isAttacking = false;
		private bool isMoving = false;
		private bool isMovingWhileAttacking = false;

		private EnemyBehaviorState currentBehavior = EnemyBehaviorState.Chase;
		private Vector3 circleDirection = Vector3.right;
		private bool shouldDodge = false;

		private enum EnemyBehaviorState
		{
			Chase,      // Преследование
			Circle,     // Обход по кругу
			Retreat,    // Отступление
			Attack      // Атака
		}

		public event System.Action OnAttackTriggered;
		public event System.Action OnRunAttackTriggered;

		protected override void Start()
		{
			base.Start();
			lastBehaviorChangeTime = Time.time;
			// Случайное начальное направление обхода
			circleDirection = Random.value > 0.5f ? Vector3.right : Vector3.left;
		}

		protected override void HandleBehavior(float distanceToPlayer)
		{
			// Периодически меняем поведение для непредсказуемости
			if (Time.time >= lastBehaviorChangeTime + behaviorChangeInterval)
			{
				ChooseNewBehavior(distanceToPlayer);
				lastBehaviorChangeTime = Time.time;
			}

			// Если слишком близко - всегда отступаем
			if (distanceToPlayer < minRetreatDistance && !isAttacking)
			{
				currentBehavior = EnemyBehaviorState.Retreat;
			}

			// Если слишком далеко - всегда преследуем
			if (distanceToPlayer > maxChaseDistance)
			{
				currentBehavior = EnemyBehaviorState.Chase;
			}

			// Выполняем текущее поведение
			switch (currentBehavior)
			{
				case EnemyBehaviorState.Chase:
					ChasePlayer(distanceToPlayer);
					break;

				case EnemyBehaviorState.Circle:
					CircleAroundPlayer(distanceToPlayer);
					break;

				case EnemyBehaviorState.Retreat:
					RetreatFromPlayer();
					break;

				case EnemyBehaviorState.Attack:
					AttackPlayer(distanceToPlayer);
					break;
			}
		}

		private void ChooseNewBehavior(float distanceToPlayer)
		{
			// Шанс увернуться
			shouldDodge = Random.value < dodgeChance;

			// Если в радиусе атаки - приоритет атаке
			if (distanceToPlayer <= attackRange && Time.time >= lastAttackTime + attackCooldown)
			{
				currentBehavior = EnemyBehaviorState.Attack;
				return;
			}

			// Выбираем случайное поведение с весами
			float rand = Random.value;

			if (distanceToPlayer > circleDistance)
			{
				// Далеко - чаще преследуем
				currentBehavior = rand < 0.7f ? EnemyBehaviorState.Chase : EnemyBehaviorState.Circle;
			}
			else if (distanceToPlayer < minRetreatDistance * 1.5f)
			{
				// Близко - чаще отступаем или обходим
				if (rand < 0.4f)
					currentBehavior = EnemyBehaviorState.Retreat;
				else if (rand < 0.8f)
					currentBehavior = EnemyBehaviorState.Circle;
				else
					currentBehavior = EnemyBehaviorState.Chase;
			}
			else
			{
				// Средняя дистанция - микс поведений
				if (rand < 0.3f)
					currentBehavior = EnemyBehaviorState.Chase;
				else if (rand < 0.7f)
					currentBehavior = EnemyBehaviorState.Circle;
				else
					currentBehavior = EnemyBehaviorState.Retreat;
			}

			// Меняем направление обхода
			if (currentBehavior == EnemyBehaviorState.Circle)
			{
				circleDirection = Random.value > 0.5f ? Vector3.right : Vector3.left;
			}
		}

		private void ChasePlayer(float distanceToPlayer)
		{
			if (isDead || isAttacking) return;

			// Прямое преследование
			Vector3 direction = (player.position - transform.position).normalized;
			direction.y = 0;

			// Добавляем небольшое случайное отклонение для естественности
			if (shouldDodge)
			{
				Vector3 perpendicular = Vector3.Cross(direction, Vector3.up).normalized;
				direction += perpendicular * Random.Range(-0.3f, 0.3f);
				direction.Normalize();
			}

			MoveInDirection(direction, chaseSpeed);

			// Если достаточно близко - пробуем атаковать
			if (distanceToPlayer <= attackRange)
			{
				TryAttack();
			}
		}

		private void CircleAroundPlayer(float distanceToPlayer)
		{
			if (isDead || isAttacking) return;

			Vector3 toPlayer = (player.position - transform.position).normalized;
			toPlayer.y = 0;

			// Вектор перпендикулярный направлению к игроку (для обхода)
			Vector3 tangent = Vector3.Cross(toPlayer, Vector3.up).normalized;
			tangent *= (circleDirection == Vector3.right ? 1f : -1f);

			// Корректируем дистанцию
			Vector3 moveDirection;
			if (distanceToPlayer < circleDistance * 0.8f)
			{
				// Слишком близко - отдаляемся
				moveDirection = (-toPlayer + tangent).normalized;
			}
			else if (distanceToPlayer > circleDistance * 1.2f)
			{
				// Слишком далеко - приближаемся
				moveDirection = (toPlayer + tangent).normalized;
			}
			else
			{
				// Идеальная дистанция - обходим
				moveDirection = tangent;
			}

			MoveInDirection(moveDirection, circleSpeed);

			// Иногда атакуем во время обхода
			if (distanceToPlayer <= attackRange && Random.value < 0.3f)
			{
				TryAttack();
			}
		}

		private void RetreatFromPlayer()
		{
			if (isDead || isAttacking) return;

			// Отступаем от игрока
			Vector3 direction = (transform.position - player.position).normalized;
			direction.y = 0;

			// Добавляем небольшое боковое движение
			Vector3 perpendicular = Vector3.Cross(direction, Vector3.up).normalized;
			direction += perpendicular * Random.Range(-0.4f, 0.4f);
			direction.Normalize();

			MoveInDirection(direction, retreatSpeed);
		}

		private void AttackPlayer(float distanceToPlayer)
		{
			if (canAttackWhileMoving && distanceToPlayer <= attackRange * 1.2f)
			{
				// Немного двигаемся к игроку во время атаки
				Vector3 direction = (player.position - transform.position).normalized;
				direction.y = 0;
				MoveInDirection(direction, moveSpeed * 0.5f);
			}
			else
			{
				isMoving = false;
			}

			TryAttack();
		}

		private void MoveInDirection(Vector3 direction, float speed)
		{
			if (isDead) return;

			Vector3 newPosition = rb.position + direction * (speed * Time.fixedDeltaTime);
			rb.MovePosition(newPosition);

			isMoving = direction.magnitude > 0.01f;
		}

		private void TryAttack()
		{
			if (Time.time >= lastAttackTime + attackCooldown && !isAttacking)
			{
				StartAttack();
				lastAttackTime = Time.time;
			}
		}

		private void StartAttack()
		{
			if (isDead) return;

			isAttacking = true;
			isMovingWhileAttacking = isMoving;
			currentBehavior = EnemyBehaviorState.Attack; // Фиксируем состояние атаки

			// Запускаем нужную анимацию атаки
			if (isMovingWhileAttacking)
			{
				OnRunAttackTriggered?.Invoke();
			}
			else
			{
				OnAttackTriggered?.Invoke();
			}

			// Наносим урон с задержкой
			Invoke(nameof(DealDamage), damageDelay);

			// Сбрасываем флаг атаки после полной анимации
			Invoke(nameof(ResetAttack), attackAnimationDuration);
		}

		private void DealDamage()
		{
			if (isDead) return;

			if (player != null)
			{
				float distanceToPlayer = Vector3.Distance(transform.position, player.position);

				if (distanceToPlayer <= attackRange)
				{
					if (Player.Player.Instance != null && !Player.Player.Instance.IsDead())
					{
						Player.Player.Instance.TakeDamage(damage);
						Debug.Log($"{gameObject.name} dealt {damage} damage!");
					}
				}
			}
		}

		private void ResetAttack()
		{
			isAttacking = false;
			isMovingWhileAttacking = false;
			// После атаки выбираем новое поведение
			ChooseNewBehavior(Vector3.Distance(transform.position, player.position));
		}

		protected override void Die()
		{
			CancelInvoke(nameof(DealDamage));
			CancelInvoke(nameof(ResetAttack));
			isAttacking = false;
			isMoving = false;
			isMovingWhileAttacking = false;
			base.Die();
		}

		public bool IsMoving() => isMoving;
		public bool IsAttacking() => isAttacking;
		public bool IsMovingWhileAttacking() => isMovingWhileAttacking;

		/*
		// Визуализация поведения в редакторе
		private void OnDrawGizmosSelected()
		{
			if (player == null) return;

			// Радиус атаки
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(transform.position, attackRange);

			// Дистанция обхода
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(transform.position, circleDistance);

			// Минимальная дистанция отступления
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(transform.position, minRetreatDistance);

			// Максимальная дистанция погони
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(transform.position, maxChaseDistance);
		}
		*/
	}
}