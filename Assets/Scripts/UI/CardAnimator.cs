using Assets.Scripts.Audio;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.UI
{
	public class CardAnimator : MonoBehaviour
	{
		[Header("Animation Settings")]
		[SerializeField] private float animationDuration = 0.6f;
		[SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

		[Header("Rotation")]
		[SerializeField] private bool useRotation = true;
		[SerializeField] private float startRotation = 180f;

		[Header("Bounce")]
		[SerializeField] private bool useBounce = true;
		[SerializeField] private float bounceAmount = 1.2f;

		private Vector3 originalScale;
		private Quaternion originalRotation;

		private void Awake()
		{
			originalScale = transform.localScale;
			originalRotation = transform.localRotation;
		}

		public void AnimateIn(float delay)
		{
			transform.localScale = Vector3.zero;
			if (useRotation)
			{
				transform.localRotation = Quaternion.Euler(0, 0, startRotation);
			}

			StartCoroutine(AnimateCoroutine(delay));
		}

		private IEnumerator AnimateCoroutine(float delay)
		{
			yield return new WaitForSecondsRealtime(delay);

			// Проигрываем звук
			if (SoundManager.Instance != null)
			{
				SoundManager.Instance.PlayCardAppearSound();
			}

			float elapsedTime = 0f;

			while (elapsedTime < animationDuration)
			{
				elapsedTime += Time.unscaledDeltaTime;
				float progress = elapsedTime / animationDuration;
				float curveValue = scaleCurve.Evaluate(progress);

				// Масштаб с bounce эффектом
				float scaleMultiplier = curveValue;
				if (useBounce && progress > 0.5f)
				{
					float bounceProgress = (progress - 0.5f) * 2f;
					scaleMultiplier = curveValue * (1f + (1f - bounceProgress) * (bounceAmount - 1f));
				}

				transform.localScale = originalScale * scaleMultiplier;

				// Поворот
				if (useRotation)
				{
					float rotation = Mathf.Lerp(startRotation, 0, curveValue);
					transform.localRotation = Quaternion.Euler(0, 0, rotation);
				}

				yield return null;
			}

			transform.localScale = originalScale;
			transform.localRotation = originalRotation;
		}
	}
}