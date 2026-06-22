using Assets.Scripts.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
	public class UpgradeCard : MonoBehaviour
	{
		[Header("UI Elements")]
		[SerializeField] private Image cardImage;
		[SerializeField] private Text nameText;
		[SerializeField] private Text descriptionText;
		[SerializeField] private Button selectButton;

		private Upgrades.UpgradeData upgradeData;

		private void Awake()
		{
			selectButton.onClick.AddListener(OnCardSelected);
		}

		public void Setup(Upgrades.UpgradeData upgrade)
		{
			upgradeData = upgrade;
			cardImage.sprite = upgrade.cardSprite;
			nameText.text = upgrade.upgradeName;
			descriptionText.text = upgrade.description;
		}

		private void OnCardSelected()
		{
			Debug.Log("Button clicked!"); // ДОБАВЬТЕ ЭТУ СТРОКУ

			if (SoundManager.Instance != null)
			{
				SoundManager.Instance.PlayCardAppearSound();
			}

			// Применяем улучшение
			Upgrades.UpgradeSystem.Instance.ApplyUpgrade(upgradeData);

			// Закрываем UI выбора улучшений
			UpgradeUI.Instance.HideUpgradeUI();
		}
	}
}