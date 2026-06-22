using Assets.Scripts.Player;
using Assets.Scripts.Audio;
using UnityEngine;

namespace Assets.Scripts.Weapon
{
	public class WeaponSystem : MonoBehaviour
	{
		[Header("Weapon Settings")]
		[SerializeField] private WeaponStats baseWeaponStats; // Базові характеристики зброї (не змінюються)
		[SerializeField] private GameObject projectilePrefab;
		[SerializeField] private Transform firePoint;

		private WeaponStats currentWeaponStats; // Текущі характеристики (змінюються)
		private float lastFireTime;

		// ИЗМЕНИТЕ Awake на Start
		private void Start()
		{
			// Створюємо копію базових характеристик зброї для поточних характеристик
			if (baseWeaponStats != null)
			{
				currentWeaponStats = baseWeaponStats.Clone();
				Debug.Log($"Weapon initialized - Damage: {currentWeaponStats.damage}, FireRate: {currentWeaponStats.fireRate}");
			}
			else
			{
				Debug.LogError("Base Weapon Stats is not assigned!");
			}
		}

		private void Update()
		{
			if (Player.Player.Instance == null || Player.Player.Instance.IsDead())
				return;

			if (currentWeaponStats == null) 
			{
				Debug.LogError("Current Weapon Stats is null!");
				return;
			}

			if (GameInput.Instance.IsFireButtonPressed())
			{
				TryFire();
			}
		}

		private void TryFire()
		{
			if (Time.time >= lastFireTime + currentWeaponStats.fireRate)
			{
				Fire();
				lastFireTime = Time.time;
			}
		}

		private void Fire()
		{
			if (SoundManager.Instance != null)
			{
				SoundManager.Instance.PlayGunshotSound();
			}

			Vector3 mouseWorldPos = GameInput.GetMouseWorldPosition();
			Vector3 shootDirection = (mouseWorldPos - firePoint.position).normalized;
			shootDirection.y = 0;

			if (currentWeaponStats.projectileCount == 1)
			{
				SpawnProjectile(shootDirection);
			}
			else
			{
				float angleStep = currentWeaponStats.spreadAngle / (currentWeaponStats.projectileCount - 1);
				float startAngle = -currentWeaponStats.spreadAngle / 2f;

				for (int i = 0; i < currentWeaponStats.projectileCount; i++)
				{
					float currentAngle = startAngle + (angleStep * i);
					Vector3 direction = Quaternion.Euler(0, currentAngle, 0) * shootDirection;
					SpawnProjectile(direction);
				}
			}
		}

		private void SpawnProjectile(Vector3 direction)
		{
			GameObject projectileObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
			Projectile projectile = projectileObj.GetComponent<Projectile>();

			if (projectile != null)
			{
				projectile.Initialize(currentWeaponStats, direction);
			}
		}

		// Методи для покращення характеристик зброї
		public void UpgradeDamage(int amount)
		{
			currentWeaponStats.damage += amount;
			Debug.Log($"Damage upgraded to: {currentWeaponStats.damage}");
		}

		public void UpgradeFireRate(float amount)
		{
			currentWeaponStats.fireRate = Mathf.Max(0.05f, currentWeaponStats.fireRate - amount);
			Debug.Log($"Fire rate upgraded to: {currentWeaponStats.fireRate}");
		}

		public void UpgradeProjectileCount(int amount)
		{
			currentWeaponStats.projectileCount += amount;
			Debug.Log($"Projectile count upgraded to: {currentWeaponStats.projectileCount}");
		}

		public void UpgradeSpreadAngle(float angle)
		{
			currentWeaponStats.spreadAngle = angle;
			Debug.Log($"Spread angle set to: {currentWeaponStats.spreadAngle}");
		}

		public void EnablePiercing(int pierceCount)
		{
			currentWeaponStats.isPiercing = true;
			currentWeaponStats.maxPierceCount = pierceCount;
			Debug.Log($"Piercing enabled: {pierceCount}");
		}

		public void UpgradeProjectileSpeed(float amount)
		{
			currentWeaponStats.projectileSpeed += amount;
			Debug.Log($"Projectile speed upgraded to: {currentWeaponStats.projectileSpeed}");
		}
	}
}