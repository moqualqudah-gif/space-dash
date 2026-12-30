using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour {
	public void SceneChange (string sceneName){
		SceneManager.LoadScene(sceneName);
	}
	public void QuitGame() {
        Debug.Log("Quit");
        Application.Quit();
    }
} 