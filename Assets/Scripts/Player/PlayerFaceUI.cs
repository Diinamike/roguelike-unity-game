using UnityEngine;

namespace Assets.Scripts.UI
{
	public class PlayerFaceUI : MonoBehaviour
	{
		[Header("References")]
		[SerializeField] private Animator faceAnimator;

		private const string HEALTH_STATE_PARAM = "HealthState";
		private const string TAKE_DAMAGE_TRIGGER = "TakeDamage";

		private int currentHealthState = 0;
		private int lastHealth = -1;

		private void Start()
		{
			// Підписуємося на подію зміни здоров'я гравця
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnHealthChanged += UpdateFaceState;
			}

			// Устанавливаем начальное состояние
			UpdateFaceState(Player.Player.Instance.GetCurrentHealth(), Player.Player.Instance.GetMaxHealth());
		}

		private void OnDestroy()
		{
			// Отписываемся от событий
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnHealthChanged -= UpdateFaceState;
			}
		}

		private void UpdateFaceState(int currentHealth, int maxHealth)
		{
			float healthPercentage = (float)currentHealth / maxHealth;

			int newHealthState;

			if (healthPercentage > 0.75f)
				newHealthState = 0;
			else if (healthPercentage > 0.5f)
				newHealthState = 1;
			else if (healthPercentage > 0.25f)
				newHealthState = 2;
			else
				newHealthState = 3;

			if (newHealthState != currentHealthState)
			{
				currentHealthState = newHealthState;
				faceAnimator.SetInteger(HEALTH_STATE_PARAM, currentHealthState);
			}

			// Анімація отримання шкоди, якщо поточне здоров'я менше попереднього
			if (lastHealth > 0 && currentHealth < lastHealth)
			{
				faceAnimator.SetTrigger(TAKE_DAMAGE_TRIGGER);
			}

			lastHealth = currentHealth;
		}

		private void TriggerHurtAnimation()
		{
			faceAnimator.SetTrigger(TAKE_DAMAGE_TRIGGER);
		}
	}
}