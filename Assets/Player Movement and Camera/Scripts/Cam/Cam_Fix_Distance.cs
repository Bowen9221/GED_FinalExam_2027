using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam_Fix_Distance : MonoBehaviour
{
    public Transform Player;
	[Space]
	public float SmothRot;
	[Space]
	public Vector2 Config;
	private Vector2 Distance_Vector;
	
	void Update(){
	 Distance_Vector.x = transform.position.x - Player.position.x;
	 Distance_Vector.y = transform.position.y - Player.position.y;
	}
	
    void FixedUpdate(){
	 if(Distance_Vector.x > Config.x || Distance_Vector.x < -Config.x){
		
	  Vector3 AuxVectorP1 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
	  Vector3 AuxVectorD1 = new Vector3(Player.position.x, transform.position.y, transform.position.z);
	   
	  transform.position = Vector3.Lerp(AuxVectorP1, AuxVectorD1,SmothRot);
	 }
	
	 if(Distance_Vector.y > Config.y || Distance_Vector.y < -Config.y){
	  Vector3 AuxVectorP2 = new Vector3(transform.position.x, transform.position.y, transform.position.z);
	  Vector3 AuxVectorD2 = new Vector3(transform.position.x, Player.position.y, transform.position.z);
	   
	  transform.position = Vector3.Lerp(AuxVectorP2, AuxVectorD2,SmothRot);
	 }
    }
}
