using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class gameController : MonoBehaviour {

	public void playAgain(){
		SceneManager.LoadScene (Application.loadedLevelName);
	}

	public void StopGame() {
		SceneManager.LoadScene ("screen");
	}

}
