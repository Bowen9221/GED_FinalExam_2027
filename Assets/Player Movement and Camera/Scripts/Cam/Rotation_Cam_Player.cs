using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation_Cam_Player : MonoBehaviour
{
	[Space]
    public GameObject Player, Cam;

	private Vector2 Eixo, EixoPR;
	
	[Header("Value")]
	[Space]
	[Range(-100f,100f)] public float Sensitivity;
	[Range(-100f,100f)] public float Rotation;
	
	[Header("Lock_Rotation")]
	[Space]
	[Range(0f,360f)] public float Trave_X_P;
	[Range(0f,-360f)] public float Trave_X_N;
	[Space]
	[Range(0f,360f)] public float Trave_Y_P;
	[Range(0f,-360f)] public float Trave_y_N;
	[Space]
	[Range(0f,360f)] public float Trave_Y_PP;
	[Range(0f,-360f)] public float Trave_y_NP;
	
	[Header("Free_Rotation")]
	[Space]
    [Range(0f,1f)] public int E_L_X;
	[Range(0f,1f)] public int E_L_Y;
	[Range(0f,1f)] public int E_L_Y_P;
    
    void Start(){
     Eixo.x = 0;
     Eixo.y = 0;
		
	 EixoPR.y = 0;
		
	 if(Rotation == 0){
	  Rotation = 5;
	 }	
		
	 if(Sensitivity == 0){
	  Sensitivity = 5;
	 }		
    }

    
    void Update(){
	 Eixo.y += Input.GetAxis("Mouse X") * Sensitivity;
     Eixo.x -= Input.GetAxis("Mouse Y") * Sensitivity;
		
     EixoPR.y += Input.GetAxis("Mouse X") * Rotation;
		
	 if(E_L_X == 0){//X
	  if(Eixo.x > Trave_X_P){
	   Eixo.x = Trave_X_P;
	  }
		
	  if(Eixo.x < Trave_X_N){
	   Eixo.x = (Trave_X_N);
	  }
	 }
		
	 if(E_L_Y == 0){//Y
	  if(Eixo.y > Trave_Y_P){
	   Eixo.y = Trave_Y_P;
	  }
		
	  if(Eixo.y < Trave_y_N){
	   Eixo.y = (Trave_y_N);
	  }
	 }
		
	 if(E_L_Y_P == 0){//Y
	  if(EixoPR.y > Trave_Y_PP){
	   EixoPR.y = Trave_Y_PP;
	  }
		
	  if(EixoPR.y < Trave_y_NP){
	   EixoPR.y = (Trave_y_NP);
	  }
     }

	 Cam.transform.localRotation = Quaternion.Euler(Eixo.x, Eixo.y, 0f);
	 
	 Player.transform.localRotation = Quaternion.Euler(0f, EixoPR.y, 0f);
    }
}
