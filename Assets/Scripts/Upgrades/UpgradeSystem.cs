using UnityEngine;
using Assets.Scripts.Player;
using Assets.Scripts.Weapon;

namespace Assets.Scripts.Upgrades
{
	public class UpgradeSystem : MonoBehaviour
	{
		public static UpgradeSystem Instance { get; private set; }

		[Header("References")]
		[SerializeField] private WeaponSystem weaponSystem;

		private bool hasHealthRegen = false;
		private float healthRegenAmount = 0f;
		private float regenTimer = 0f;

		private void Awake()
		{
			Instance = this;

			ResetUpgrades();
		}

		private void ResetUpgrades()
		{
			hasHealthRegen = false;
			healthRegenAmount = 0f;
			regenTimer = 0f;
		}

		private void Update()
		{
			if (hasHealthRegen && !Player.Player.Instance.IsDead())
			{
				regenTimer += Time.deltaTime;
				if (regenTimer >= 1f)
				{
					Player.Player.Instance.Heal(Mathf.RoundToInt(healthRegenAmount));
					regenTimer = 0f;
				}
			}
		}

		public void ApplyUpgrade(UpgradeData upgrade)
		{
			switch (upgrade.upgradeType)
			{
				case UpgradeType.HealthBoost:
					ApplyHealthBoost(upgrade);
					break;

				case UpgradeType.DamageBoost:
					ApplyDamageBoost(upgrade);
					break;

				case UpgradeType.ExtraProjectile:
					ApplyExtraProjectile(upgrade);
					break;

				case UpgradeType.SpeedBoost:
					ApplySpeedBoost(upgrade);
					break;

				case UpgradeType.AttackSpeedBoost:
					ApplyAttackSpeedBoost(upgrade);
					break;
			}

			Debug.Log($"Applied upgrade: {upgrade.upgradeName}");
		}

		private void ApplyHealthBoost(UpgradeData upgrade)
		{
			Player.Player.Instance.IncreaseMaxHealth(upgrade.healthBonus);
			Player.Player.Instance.Heal(upgrade.healthBonus);

			hasHealthRegen = true;
			healthRegenAmount += upgrade.healthRegenPerSecond;

			Debug.Log($"Health +{upgrade.healthBonus}, Regen: {healthRegenAmount}/sec");
		}

		private void ApplyDamageBoost(UpgradeData upgrade)
		{
			weaponSystem.UpgradeDamage(upgrade.damageBonus);
			Debug.Log($"Damage +{upgrade.damageBonus}");
		}

		private void ApplyExtraProjectile(UpgradeData upgrade)
		{
			weaponSystem.UpgradeProjectileCount(upgrade.projectileBonus);
			weaponSystem.UpgradeSpreadAngle(15f);
			Debug.Log($"Projectiles +{upgrade.projectileBonus}");
		}

		private void ApplySpeedBoost(UpgradeData upgrade)
		{
			Player.Player.Instance.IncreaseMovementSpeed(upgrade.speedBonus);
			Debug.Log($"Speed +{upgrade.speedBonus}");
		}

		private void ApplyAttackSpeedBoost(UpgradeData upgrade)
		{
			weaponSystem.UpgradeFireRate(upgrade.attackSpeedBonus);
			Debug.Log($"Attack Speed +{upgrade.attackSpeedBonus}");
		}
	}
}