using UnityEngine;
using System.Collections;

public class buttonFunctions : MonoBehaviour {

	//MOVEMENT
	public	float		speed;

	//CAM N SCREEN
	public	Camera		cam;
	public	GameObject	screen1, screen2;

	private	float	  startTime;
	private	float	  JourneyLenght;
	public  Transform posA;
	public  Transform posB;
	private string	  idMovimento;

	void Start(){
		posA = screen1.transform;
		posB = screen2.transform;

		cam.GetComponent<Transform> ();
		idMovimento = "";
	}

	void Update(){

		if (idMovimento != "") {
			float distancia = (Time.time - startTime) * speed;
			float journey = distancia / JourneyLenght;
			
			switch (idMovimento)
			{
				case "AB":
					cam.transform.position = Vector3.Lerp (posA.position, posB.position, journey);
					if (cam.transform.position == posB.position)
					{
						idMovimento = "";
					}
					break;
					
				case "BA":
					cam.transform.position = Vector3.Lerp (posB.position, posA.position, journey);
					if (cam.transform.position == posA.position)
					{
						idMovimento = "";
					}
					break;
			}
		}
	}

	public void	OnTouchDown(string comando)
	{
		switch (comando)
		{
			case "Credits":
				movimentoAtoB();
				break;

			case "CreditsClosed":
					movimentoBtoA();
				break;
		}
	}

	public void playAgain()
	{
		Application.LoadLevel ("game");
	}

	void movimentoAtoB()
	{
		idMovimento = "AB";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posA.position, posB.position);
	}

	void movimentoBtoA()
	{
		idMovimento = "BA";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posB.position, posA.position);		
	}
}