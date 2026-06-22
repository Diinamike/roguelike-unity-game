using Assets.Scripts.Audio;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Weapon
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(SpriteRenderer))]
	public class Projectile : MonoBehaviour
	{
		private int damage;
		private float speed;
		private float lifetime;
		private Vector3 direction;
		private bool isPiercing;
		private int maxPierceCount;
		private int currentPierceCount;
		private bool hasKnockback;
		private float knockbackForce;

		private Rigidbody rb;
		private HashSet<GameObject> hitEnemies = new HashSet<GameObject>(); // щоб не наносити урон одному врагу кілька разів

		private void Awake()
		{
			rb = GetComponent<Rigidbody>();
			rb.useGravity = false;
			rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
		}

		public void Initialize(WeaponStats stats, Vector3 shootDirection)
		{
			damage = stats.damage;
			speed = stats.projectileSpeed;
			lifetime = stats.projectileLifetime;
			direction = shootDirection.normalized;
			isPiercing = stats.isPiercing;
			maxPierceCount = stats.maxPierceCount;
			hasKnockback = stats.hasKnockback;
			knockbackForce = stats.knockbackForce;
			currentPierceCount = 0;

			// Налаштовуємо візуальні характеристики снаряду
			SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
			spriteRenderer.sprite = stats.projectileSprite;
			transform.localScale = Vector3.one * stats.projectileScale;

			// Повертаємо снаряд у напрямку руху
			float angle = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
			transform.rotation = Quaternion.Euler(90, -angle + 90, 0);

			// Запускаемо снаряд
			rb.linearVelocity = new Vector3(direction.x, 0, direction.z) * speed;

			// знищуємо через lifetime
			Destroy(gameObject, lifetime);
		}

		private void OnTriggerEnter(Collider other)
		{
			// Перевіряємо, чи це гравець, щоб уникнути взаємодії з ним
			if (other.CompareTag("Player"))
				return;

			// Перевіряємо, чи це ворог
			Enemy.Enemy enemy = other.GetComponent<Enemy.Enemy>();
			if (enemy != null && !enemy.IsDead())
			{
				// якщо ворог вже був вражений цим снарядом, пропускаємо
				if (hitEnemies.Contains(enemy.gameObject))
					return;

				if (SoundManager.Instance != null)
				{
					SoundManager.Instance.PlayHitSound();
				}

				// Наносимо урон ворогу
				enemy.TakeDamage(damage);
				hitEnemies.Add(enemy.gameObject);

				// відштовхуємо ворога назад, якщо є ефект knockback
				if (hasKnockback)
				{
					Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();
					if (enemyRb != null)
					{
						enemyRb.AddForce(direction * knockbackForce, ForceMode.Impulse);
					}
				}

				// Перевіряємо, чи снаряд може пробивати ворогів
				if (isPiercing && currentPierceCount < maxPierceCount)
				{
					currentPierceCount++;
					return; // Продовжуємо рух снаряду, не знищуючи його
				}

				// знищуємо снаряд після влучання у ворога, якщо він не пробиває
				Destroy(gameObject);
			}
			// зіткнення з перешкодами (стіни, об'єкти)
			else if (other.CompareTag("Wall") || other.CompareTag("Obstacle"))
			{
				Destroy(gameObject);
			}
		}
	}
}