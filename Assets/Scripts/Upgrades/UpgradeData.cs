using UnityEngine;

namespace Assets.Scripts.Upgrades
{
	public enum UpgradeType
	{
		HealthBoost,      // +20 HP + регенерації
		DamageBoost,      // +20 урона
		ExtraProjectile,  // +1 знаряддя (для зброї, яка стріляє кількома снарядами)
		SpeedBoost,       // +0.5 швидкості (movement speed)
		AttackSpeedBoost  // +0.1 швидкості атаки (attack speed)
	}

	[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Game/Upgrade")]
	public class UpgradeData : ScriptableObject
	{
		[Header("Visual")]
		public Sprite cardSprite;
		public string upgradeName;
		[TextArea(3, 5)]
		public string description;

		[Header("Upgrade Settings")]
		public UpgradeType upgradeType;

		[Header("Values")]
		public int healthBonus = 20;
		public float healthRegenPerSecond = 2f; // Для регенерації
		public int damageBonus = 20;
		public int projectileBonus = 1;
		public float speedBonus = 0.5f;
		public float attackSpeedBonus = 0.1f;
	}
}