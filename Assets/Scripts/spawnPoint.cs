using UnityEngine;
using System.Collections;

public class spawnPoint : MonoBehaviour {

	public	GameObject[]	Objects; //THORN = 0, COIN = 1
	public	Transform[] 	Positions;
	public	float			spawnRate;
	private	float 			tempTime;

	private int				random, rand;

	void Update () {
		tempTime += Time.deltaTime;
		if (tempTime >= spawnRate) {
			tempTime = 0;

			random = Random.Range (0, 1);

			switch (random) {
				case 0: // THORN
				GameObject tempPrefab0 = Instantiate (Objects [0]) as GameObject;

				rand = Random.Range (0, 6);
				switch (rand) {
				case 0:
					tempPrefab0.transform.position = Positions [0].position;
					break;

				case 1:
					tempPrefab0.transform.position = Positions [1].position;
					break;

				case 2:
					tempPrefab0.transform.position = Positions [2].position;
					break;

				case 3:
					tempPrefab0.transform.position = Positions [3].position;
					break;

				case 4:
					tempPrefab0.transform.position = Positions [4].position;
					break;

				case 5:
					tempPrefab0.transform.position = Positions [5].position;
					break;

				case 6:
					tempPrefab0.transform.position = Positions [6].position;
					break;
				}
				break;

			case 1: // COIN
				GameObject tempPrefab1 = Instantiate (Objects [1]) as GameObject;

				rand = Random.Range (0, 6);
				switch (rand) {
				case 0:
					tempPrefab1.transform.position = Positions [0].position;
					break;

				case 1:
					tempPrefab1.transform.position = Positions [1].position;
					break;

				case 2:
					tempPrefab1.transform.position = Positions [2].position;
					break;

				case 3:
					tempPrefab1.transform.position = Positions [3].position;
					break;

				case 4:
					tempPrefab1.transform.position = Positions [4].position;
					break;

				case 5:
					tempPrefab1.transform.position = Positions [5].position;
					break;

				case 6:
					tempPrefab1.transform.position = Positions [6].position;
					break;
				}
				break;
			}
		}
	}
}
