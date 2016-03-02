using UnityEngine;
using System.Collections;

public class espinho : MonoBehaviour {

	public	static	Rigidbody2D		espinhoRB;
	private			int				atrito;
	public			int				atritoMin, atritoMax;
	public			Vector3			posEspinho;
	private			bool			pontuado;
	public			GameObject		espinhoPrefab;

	private			Player			jogador;
	private			Collider2D		espinhoCollider;

	void Start(){
		espinhoRB = GetComponent<Rigidbody2D> ();
		atrito = Random.Range (atritoMin, atritoMax);
		espinhoRB.drag = atrito;
		posEspinho = transform.position;
		jogador = FindObjectOfType<Player> ();
		espinhoCollider = GetComponent<Collider2D> ();
		pontuado = false;
	}

	void Update() {
		Destroy (this.gameObject, 4f);

		if (!pontuado && jogador != null) {
			int idCollider = 0;
			if (jogador.colliders [1].activeSelf) {
				idCollider = 1;
			}
			float yPlayer = jogador.colliders [idCollider].GetComponent<Collider2D> ().bounds.min.y;
			float yEspinho = espinhoCollider.bounds.max.y;

			if (yEspinho < yPlayer) {
				Player.pontos += 1;
				pontuado = true;
			}
		}
	}

	void OnBecameInvisible() {
		Instantiate (espinhoPrefab, posEspinho, transform.localRotation);
	//	Destroy (this.gameObject, 4f);
	}
}

