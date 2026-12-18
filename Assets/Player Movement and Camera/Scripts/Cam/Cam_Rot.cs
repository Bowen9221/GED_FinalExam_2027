using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam_Rot : MonoBehaviour
{
	[Space]
	public GameObject CamX, CamY;
    [Space]
	[Range(-100f,100f)] public float Sensitivity;
	
	[Header("Lock_Rotation")]
	[Space]
	[Range(0f,360f)] public float Trave_X_P;
	[Range(0f,-360f)] public float Trave_X_N;
	[Space]
	[Range(0f,360f)] public float Trave_Y_P;
	[Range(0f,-360f)] public float Trave_y_N;
	
	[Header("Free_Rotation")]
	[Space]
    [Range(0f,1f)] public int E_L_X;
	[Range(0f,1f)] public int E_L_Y;
	
	private Vector2 Eixo;
	
    void Start(){
     Eixo.x = 0;
	 Eixo.y = 0;	
		
	 if(Sensitivity == 0){
	  Sensitivity = 5;
	 }		
    }

    void Update(){
	 Eixo.y += Input.GetAxis("Mouse X") * Sensitivity;
     Eixo.x -= Input.GetAxis("Mouse Y") * Sensitivity;
		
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

	 CamX.transform.localRotation = Quaternion.Euler(Eixo.x, 0f, 0f);
	 CamY.transform.localRotation = Quaternion.Euler(0f, Eixo.y, 0f);
    }
}