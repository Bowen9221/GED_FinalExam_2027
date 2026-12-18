using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Rot : MonoBehaviour
{
    public GameObject Player;
	[Space]
	private Vector2 EixoPR;
	[Space]
	[Range(-100f,100f)] public float Rotation;
	[Space]
	[Range(0f,360f)] public float Trave_Y_PP;
	[Range(0f,-360f)] public float Trave_y_NP;
	[Space]
	[Range(0f,1f)] public int E_L_Y_P;
    
    void Start(){
     EixoPR.y = 0;
		
	 if(Rotation == 0){
	  Rotation = 5;
	 }		
    }

    void Update(){
     EixoPR.y += Input.GetAxis("Mouse X") * Rotation;
		
	 if(E_L_Y_P == 0){//Y
	  if(EixoPR.y > Trave_Y_PP){
	   EixoPR.y = Trave_Y_PP;
      }
		
	  if(EixoPR.y < Trave_y_NP){
	   EixoPR.y = (Trave_y_NP);
	  }
	 }
		
	 Player.transform.localRotation = Quaternion.Euler(0f, EixoPR.y, 0f);
    }
}
