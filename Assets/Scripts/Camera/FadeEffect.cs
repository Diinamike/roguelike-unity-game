using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeEffect : MonoBehaviour
{
	public static FadeEffect Instance; // Singleton для доступа из любого места

	public Image fadeImage;
	public float fadeDuration = 0.2f; // Длительность fade

	void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}

	void Start()
	{
		// Убеждаемся что экран прозрачный в начале
		if (fadeImage != null)
		{
			Color c = fadeImage.color;
			c.a = 0;
			fadeImage.color = c;
		}
	}

	// Fade out (затемнение), затем callback, затем fade in (осветление)
	public void FadeOutAndIn(System.Action callback)
	{
		StartCoroutine(FadeSequence(callback));
	}

	IEnumerator FadeSequence(System.Action callback)
	{
		// Fade out (затемнение)
		yield return StartCoroutine(Fade(0, 1, fadeDuration));

		// Выполняем действие (телепортация)
		callback?.Invoke();

		// Fade in (осветление)
		yield return StartCoroutine(Fade(1, 0, fadeDuration));
	}

	IEnumerator Fade(float startAlpha, float endAlpha, float duration)
	{
		float elapsedTime = 0;
		Color c = fadeImage.color;

		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			c.a = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
			fadeImage.color = c;
			yield return null;
		}

		c.a = endAlpha;
		fadeImage.color = c;
	}
}