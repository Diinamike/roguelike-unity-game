using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
	public class HealthBarUI : MonoBehaviour
	{
		[Header("References")]
		[SerializeField] private Image healthFillImage;

		[Header("Settings")]
		[SerializeField] private bool smoothTransition = true;
		[SerializeField] private float transitionSpeed = 5f;

		private float targetFillAmount = 1f;
		private float currentFillAmount = 1f;

		private void Start()
		{
			// Подписываемся на событие изменения здоровья
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnHealthChanged += UpdateHealthBar;

				// Устанавливаем начальное значение
				int currentHealth = Player.Player.Instance.GetCurrentHealth();
				int maxHealth = Player.Player.Instance.GetMaxHealth();
				UpdateHealthBar(currentHealth, maxHealth);
			}
		}

		private void OnDestroy()
		{
			// Отписываемся от события
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnHealthChanged -= UpdateHealthBar;
			}
		}

		private void Update()
		{
			// Плавное изменение заполненности
			if (smoothTransition && Mathf.Abs(currentFillAmount - targetFillAmount) > 0.001f)
			{
				currentFillAmount = Mathf.Lerp(currentFillAmount, targetFillAmount, Time.deltaTime * transitionSpeed);
				healthFillImage.fillAmount = currentFillAmount;
			}
		}

		private void UpdateHealthBar(int currentHealth, int maxHealth)
		{
			if (maxHealth <= 0) return;

			targetFillAmount = (float)currentHealth / maxHealth;

			if (!smoothTransition)
			{
				currentFillAmount = targetFillAmount;
				healthFillImage.fillAmount = currentFillAmount;
			}
		}

		// Опционально: изменение цвета в зависимости от количества HP
		public void UpdateHealthBarColor()
		{
			if (targetFillAmount > 0.6f)
			{
				healthFillImage.color = Color.green;
			}
			else if (targetFillAmount > 0.3f)
			{
				healthFillImage.color = Color.yellow;
			}
			else
			{
				healthFillImage.color = Color.red;
			}
		}
	}
}