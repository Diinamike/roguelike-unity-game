using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	[SerializeField] private Button startButton;
	[SerializeField] private Button exitButton;

	private void Awake()
	{
		startButton.onClick.AddListener(StartGame);
		exitButton.onClick.AddListener(ExitGame);
	}

	public void StartGame()
	{
		SceneManager.LoadScene("OutdoorsScene");
	}

	public void ExitGame()
	{
		Debug.Log("Вихід з гри");
		Application.Quit();
	}
}