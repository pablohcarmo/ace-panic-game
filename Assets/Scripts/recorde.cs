using UnityEngine.UI;
using UnityEngine;
using System.Collections;

public class recorde : MonoBehaviour {

	public	Text	pontos;
	public	Text	record;

	void Start () {
		pontos.text = PlayerPrefs.GetInt ("pontos").ToString ();
		record.text = PlayerPrefs.GetInt ("recorde").ToString ();
	}
	
	void Update () {
	}
}
