using UnityEngine;
using UnityEngine.UI;
using TMPro; // Если используешь TextMeshPro

namespace Assets.Scripts.UI
{
	public class ExperienceBarUI : MonoBehaviour
	{
		[Header("References")]
		[SerializeField] private Image expFillImage;
		[SerializeField] private UnityEngine.UI.Text levelText; // Опционально: текст уровня

		[Header("Settings")]
		[SerializeField] private bool smoothTransition = true;
		[SerializeField] private float transitionSpeed = 5f;

		private float targetFillAmount = 0f;
		private float currentFillAmount = 0f;

		private void Start()
		{
			// Подписываемся на события
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnExperienceChanged += UpdateExperienceBar;
				Player.Player.Instance.OnLevelUp += UpdateLevelText;

				// Устанавливаем начальные значения
				int currentExp = Player.Player.Instance.GetCurrentExperience();
				int expToNextLevel = Player.Player.Instance.GetExperienceToNextLevel();
				UpdateExperienceBar(currentExp, expToNextLevel);

				UpdateLevelText(Player.Player.Instance.GetCurrentLevel());
			}
		}

		private void OnDestroy()
		{
			// Отписываемся от событий
			if (Player.Player.Instance != null)
			{
				Player.Player.Instance.OnExperienceChanged -= UpdateExperienceBar;
				Player.Player.Instance.OnLevelUp -= UpdateLevelText;
			}
		}

		private void Update()
		{
			// Плавное изменение заполненности
			if (smoothTransition && Mathf.Abs(currentFillAmount - targetFillAmount) > 0.001f)
			{
				currentFillAmount = Mathf.Lerp(currentFillAmount, targetFillAmount, Time.deltaTime * transitionSpeed);
				expFillImage.fillAmount = currentFillAmount;
			}
		}

		private void UpdateExperienceBar(int currentExp, int expToNextLevel)
		{
			if (expToNextLevel <= 0) return;

			targetFillAmount = (float)currentExp / expToNextLevel;

			if (!smoothTransition)
			{
				currentFillAmount = targetFillAmount;
				expFillImage.fillAmount = currentFillAmount;
			}
		}

		private void UpdateLevelText(int level)
		{
			if (levelText != null)
			{
				levelText.text = $"Lv.{level}";
			}
		}
	}
}