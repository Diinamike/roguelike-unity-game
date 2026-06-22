using System;
using UnityEngine;

namespace Assets.Scripts.Enemy
{
	public abstract class Enemy : MonoBehaviour
	{
		[Header("Enemy Stats")]
		[SerializeField] protected int maxHealth = 50;
		[SerializeField] protected float moveSpeed = 2f;
		[SerializeField] protected int damage = 10;
		[SerializeField] protected int experienceReward = 25;

		[Header("Detection")]
		[SerializeField] protected float detectionRange = 8f;
		[SerializeField] protected float attackRange = 1.5f;

		protected int currentHealth;
		protected bool isDead = false;
		protected Transform player;
		protected Rigidbody rb;

		public event Action<int, int> OnHealthChanged;
		public event Action OnDeath;

		protected virtual void Awake()
		{
			currentHealth = maxHealth;
			rb = GetComponent<Rigidbody>();
		}

		protected virtual void Start()
		{
			player = Player.Player.Instance.transform;
		}

		protected virtual void FixedUpdate()
		{
			if (isDead || player == null) return;

			float distanceToPlayer = Vector3.Distance(transform.position, player.position);

			if (distanceToPlayer <= detectionRange)
			{
				HandleBehavior(distanceToPlayer);
			}
		}

		protected abstract void HandleBehavior(float distanceToPlayer);

		public virtual void TakeDamage(int damageAmount)
		{
			if (isDead) return;

			currentHealth -= damageAmount;
			currentHealth = Mathf.Max(0, currentHealth);

			OnHealthChanged?.Invoke(currentHealth, maxHealth);

			if (currentHealth <= 0)
			{
				Die();
			}
		}

		protected virtual void Die()
		{
			if (isDead) return;
			isDead = true;

			// Даем игроку опыт
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.AddExperience(experienceReward);
			}

			OnDeath?.Invoke();

			// Останавливаем физику
			rb.linearVelocity = Vector3.zero;
			rb.isKinematic = true;

			Debug.Log($"{gameObject.name} died!");

			// Запускаем анимацию исчезновения
			StartCoroutine(DissolveAndDestroy());
		}

		// Новый метод для исчезновения врага
		private System.Collections.IEnumerator DissolveAndDestroy()
		{
			// Ждем 10 секунд перед началом исчезновения
			yield return new WaitForSeconds(10f);

			// Плавно опускаем врага под пол за 2 секунды
			float dissolveTime = 2f;
			float elapsed = 0f;
			Vector3 startPosition = transform.position;
			Vector3 endPosition = startPosition + Vector3.down * 2f; // Опускаем на 2 метра вниз

			while (elapsed < dissolveTime)
			{
				elapsed += Time.deltaTime;
				float t = elapsed / dissolveTime;
				transform.position = Vector3.Lerp(startPosition, endPosition, t);

				// Опционально: делаем врага прозрачным
				SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
				if (spriteRenderer != null)
				{
					Color color = spriteRenderer.color;
					color.a = Mathf.Lerp(1f, 0f, t);
					spriteRenderer.color = color;
				}

				yield return null;
			}

			// Уничтожаем объект
			Destroy(gameObject);
		}

		public bool IsDead() => isDead;
		public bool IsInAttackRange(float distance) => distance <= attackRange;
		public int GetDamage() => damage;
	}
}