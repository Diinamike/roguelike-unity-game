using UnityEngine;

namespace Assets.Scripts.Audio
{
	public class SoundManager : MonoBehaviour
	{
		public static SoundManager Instance { get; private set; }

		[Header("Audio Sources")]
		[SerializeField] private AudioSource footstepAudioSource;
		[SerializeField] private AudioSource weaponAudioSource;
		[SerializeField] private AudioSource hitAudioSource;
		[SerializeField] private AudioSource uiAudioSource;

		[Header("Footstep Sounds")]
		[SerializeField] private AudioClip[] footstepSounds;
		[SerializeField] private float footstepInterval = 0.5f;
		private float footstepTimer = 0f;

		[Header("Weapon Sounds")]
		[SerializeField] private AudioClip[] gunshotSounds;

		[Header("Hit Sounds")] // ДОБАВЬТЕ
		[SerializeField] private AudioClip[] hitSounds;

		[Header("UI Sounds")]
		[SerializeField] private AudioClip cardAppearSound;

		private void Awake()
		{
			Instance = this;
		}

		private void Update()
		{
			HandleFootsteps();
		}

		private void HandleFootsteps()
		{
			if (Player.Player.Instance != null && Player.Player.Instance.IsMoving() && !Player.Player.Instance.IsDead())
			{
				footstepTimer -= Time.deltaTime;

				if (footstepTimer <= 0f)
				{
					PlayRandomFootstep();
					footstepTimer = footstepInterval;
				}
			}
			else
			{
				footstepTimer = 0f;
			}
		}

		public void PlayCardAppearSound()
		{
			if (cardAppearSound != null && uiAudioSource != null)
			{
				uiAudioSource.PlayOneShot(cardAppearSound);
			}
		}
		private void PlayRandomFootstep()
		{
			if (footstepSounds.Length == 0) return;

			AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
			footstepAudioSource.PlayOneShot(clip);
		}

		public void PlayGunshotSound()
		{
			if (gunshotSounds.Length == 0) return;

			AudioClip clip = gunshotSounds[Random.Range(0, gunshotSounds.Length)];
			weaponAudioSource.PlayOneShot(clip);
		}

		// ДОБАВЬТЕ ЭТОТ МЕТОД
		public void PlayHitSound()
		{
			if (hitSounds.Length == 0) return;

			AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
			hitAudioSource.PlayOneShot(clip);
		}
	}
}