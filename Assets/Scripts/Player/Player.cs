using System;
using UnityEngine;

namespace Assets.Scripts.Player
{
	public class Player : MonoBehaviour
	{
		public static Player Instance { get; private set; }

		[Header("Player Stats")]
		[SerializeField] private int maxHealth = 100;
		[SerializeField] private int currentHealth;
		[SerializeField] private int currentExperience = 0;
		[SerializeField] private int experienceToNextLevel = 100;
		[SerializeField] private int currentLevel = 1;
		[SerializeField] private float movingSpeed = 3f;

		private int baseMaxHealth;
		private float baseMovingSpeed;

		private new Rigidbody rigidbody;
		private readonly float minMovingSpeed = 0.1f;
		private bool isMoving = false;
		private bool isDead = false;

		public int GetCurrentHealth() => currentHealth;
		public int GetMaxHealth() => maxHealth;
		public int GetCurrentExperience() => currentExperience;
		public int GetExperienceToNextLevel() => experienceToNextLevel;
		public int GetCurrentLevel() => currentLevel;

		public event Action<int, int> OnHealthChanged;
		public event Action<int, int> OnExperienceChanged;
		public event Action<int> OnLevelUp;
		public event Action OnPlayerDeath;

		private void Awake()
		{
			Instance = this;
			rigidbody = GetComponent<Rigidbody>();

			baseMaxHealth = maxHealth;
			baseMovingSpeed = movingSpeed;

			ResetToBase();
		}

		private void ResetToBase()
		{
			maxHealth = baseMaxHealth;
			currentHealth = maxHealth;
			movingSpeed = baseMovingSpeed;
			currentExperience = 0;
			currentLevel = 1;
			experienceToNextLevel = 100;
			isDead = false;
		}

		private void FixedUpdate()
		{
			HandleMovement();
		}

		private void HandleMovement()
		{
			if (isDead)
			{
				isMoving = false;
				return;
			}

			Vector2 inputVector = GameInput.Instance.GetMovementVector();
			inputVector = inputVector.normalized;
			Vector3 moveDirection = new(inputVector.x, 0f, inputVector.y);
			rigidbody.MovePosition(rigidbody.position + moveDirection * (movingSpeed * Time.fixedDeltaTime));

			if (Math.Abs(inputVector.x) > minMovingSpeed || Math.Abs(inputVector.y) > minMovingSpeed)
			{
				isMoving = true;
			}
			else
			{
				isMoving = false;
			}
		}

		public bool IsMoving()
		{
			return isMoving;
		}

		public bool IsDead()
		{
			return isDead;
		}

		public Vector3 GetPlayerScreenPosition()
		{
			Vector3 playerScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
			return playerScreenPosition;
		}

		public void TakeDamage(int damage)
		{
			currentHealth -= damage;
			currentHealth = Mathf.Max(0, currentHealth);
			OnHealthChanged?.Invoke(currentHealth, maxHealth);

			if (currentHealth <= 0)
			{
				Die();
			}
		}

		public void Heal(int healAmount)
		{
			currentHealth += healAmount;
			currentHealth = Mathf.Min(currentHealth, maxHealth);
			OnHealthChanged?.Invoke(currentHealth, maxHealth);
		}

		private void Die()
		{
			if (isDead) return;
			isDead = true;
			OnPlayerDeath?.Invoke();
			Debug.Log("Player died!");
			rigidbody.linearVelocity = Vector3.zero;
			rigidbody.isKinematic = true;
		}

		public void AddExperience(int amount)
		{
			currentExperience += amount;
			OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);

			while (currentExperience >= experienceToNextLevel)
			{
				LevelUp();
			}
		}

		private void LevelUp()
		{
			currentLevel++;
			currentExperience -= experienceToNextLevel;
			experienceToNextLevel = Mathf.RoundToInt(experienceToNextLevel * 1.5f);
			maxHealth += 10;

			if ((currentHealth + (maxHealth / 2)) > maxHealth)
			{
				currentHealth = maxHealth;
			}
			else
			{
				currentHealth += maxHealth / 2;
			}

			OnLevelUp?.Invoke(currentLevel);
			OnHealthChanged?.Invoke(currentHealth, maxHealth);
			OnExperienceChanged?.Invoke(currentExperience, experienceToNextLevel);

			Debug.Log($"Level Up! New level: {currentLevel}");

			UI.UpgradeUI.Instance?.ShowUpgradeUI();
		}

		public void IncreaseMaxHealth(int amount)
		{
			maxHealth += amount;
			OnHealthChanged?.Invoke(currentHealth, maxHealth);
		}

		public void IncreaseMovementSpeed(float amount)
		{
			movingSpeed += amount;
			Debug.Log($"Movement speed increased to: {movingSpeed}");
		}
	}
}