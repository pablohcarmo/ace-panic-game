using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour {

	[Header("Settings")]
	public	static	Rigidbody2D		playerRB;
	private			Animator		anime;
	public	static	float			movimentoX;
	private			bool			facingRight, run;
	public			float			speed;

	public	static	int				pontos;
	public			Text			pontuacao;
	public			GameObject[]	colliders; // IDLE = 0, RUN = 1

	void Start () {
		playerRB = GetComponent <Rigidbody2D> ();
		anime    = GetComponent <Animator> ();
		facingRight = true;
		colliders [1].SetActive (false);
		pontos = 0;
		pontuacao.text = "00";
	}

	void Update () {
		pontuacao.text = pontos.ToString ("00");
		anime.SetBool ("run", run);
		movimentoX = Input.GetAxis ("Horizontal");
		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);

		if (movimentoX > 0 && !facingRight) {
			Flip ();
		}
		if (movimentoX < 0 && facingRight) {
			Flip ();
		}
		if (movimentoX != 0) {
			colliders [1].SetActive (true);
			colliders [0].SetActive (false);
			run = true;
		} else {
			colliders [1].SetActive (false);
			colliders [0].SetActive (true);
			run = false;
		}
	}

	void Flip() {
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	void OnTriggerEnter2D(Collider2D collider) {
		switch (collider.tag) {
		case "Thorns":
			PlayerPrefs.SetInt ("pontos", pontos);
			if (pontos > PlayerPrefs.GetInt ("recorde")) {
				PlayerPrefs.SetInt ("recorde", pontos);
			}
			PlayerPrefs.Save ();
			SceneManager.LoadScene ("screen");
			break;

		case "Coin":
			Destroy(collider.gameObject);
			break;
		}
	}

	public void Left() {
		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);
	}

	public void Right() {
		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);
	}
}