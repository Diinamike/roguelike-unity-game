using UnityEngine;

namespace Assets.Scripts.Weapon
{
	[CreateAssetMenu(fileName = "WeaponStats", menuName = "Game/Weapon Stats")]
	public class WeaponStats : ScriptableObject
	{
		[Header("Basic Stats")]
		public int damage = 10;
		public float fireRate = 1f;
		public float projectileSpeed = 15f;
		public float projectileLifetime = 3f;

		[Header("Projectile Visual")]
		public Sprite projectileSprite;
		public float projectileScale = 1f;

		[Header("Upgrades")]
		public int projectileCount = 1;
		public float spreadAngle = 0f;
		public bool isPiercing = false;
		public int maxPierceCount = 0;

		[Header("Effects")]
		public bool hasKnockback = false;
		public float knockbackForce = 5f;

		public WeaponStats Clone()
		{
			WeaponStats clone = CreateInstance<WeaponStats>();
			clone.damage = this.damage;
			clone.fireRate = this.fireRate;
			clone.projectileSpeed = this.projectileSpeed;
			clone.projectileLifetime = this.projectileLifetime;
			clone.projectileSprite = this.projectileSprite;
			clone.projectileScale = this.projectileScale;
			clone.projectileCount = this.projectileCount;
			clone.spreadAngle = this.spreadAngle;
			clone.isPiercing = this.isPiercing;
			clone.maxPierceCount = this.maxPierceCount;
			clone.hasKnockback = this.hasKnockback;
			clone.knockbackForce = this.knockbackForce;
			return clone;
		}
	}
}