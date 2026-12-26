using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
	public enum Mode
	{
		Story = 0,
		Endless = 1,
		Penis = 2
	}

	public Mode currentMode;

	public string LoadScene;

	public void StartGame()
	{
		if (currentMode == Mode.Story)
		{
			PlayerPrefs.SetString("CurrentMode", "story");
		}
		if (currentMode == Mode.Endless)
		{
			PlayerPrefs.SetString("CurrentMode", "endless");
		}
		if (currentMode == Mode.Penis)
		{
			PlayerPrefs.SetString("CurrentMode", "penis");
		}
		SceneManager.LoadSceneAsync(LoadScene);
	}
}
