using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Scripts.UI
{
	public class UpgradeUI : MonoBehaviour
	{
		public static UpgradeUI Instance { get; private set; }

		[Header("UI References")]
		[SerializeField] private GameObject upgradePanel;
		[SerializeField] private UpgradeCard[] upgradeCards;

		[Header("Available Upgrades")]
		[SerializeField] private List<Upgrades.UpgradeData> allUpgrades;

		[Header("Animation Settings")]
		[SerializeField] private float delayBetweenCards = 0.15f;

		private void Awake()
		{
			Instance = this;
			upgradePanel.SetActive(false);
		}

		public void ShowUpgradeUI()
		{
			Time.timeScale = 0f;

			// СНАЧАЛА активируем панель
			upgradePanel.SetActive(true);

			List<Upgrades.UpgradeData> selectedUpgrades = GetRandomUpgrades(3);

			for (int i = 0; i < upgradeCards.Length; i++)
			{
				if (i < selectedUpgrades.Count)
				{
					// ИЗМЕНЕН ПОРЯДОК:
					// 1. Сначала активируем карточку
					upgradeCards[i].gameObject.SetActive(true);

					// 2. Потом настраиваем данные
					upgradeCards[i].Setup(selectedUpgrades[i]);

					// 3. И только теперь запускаем анимацию
					CardAnimator animator = upgradeCards[i].GetComponent<CardAnimator>();
					if (animator != null)
					{
						animator.AnimateIn(i * delayBetweenCards);
					}
				}
				else
				{
					upgradeCards[i].gameObject.SetActive(false);
				}
			}
		}

		public void HideUpgradeUI()
		{
			upgradePanel.SetActive(false);
			Time.timeScale = 1f;
		}

		private List<Upgrades.UpgradeData> GetRandomUpgrades(int count)
		{
			return allUpgrades.OrderBy(x => Random.value).Take(count).ToList();
		}
	}
}