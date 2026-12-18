using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformMove : MonoBehaviour
{
	[Header("Max_Distance")]
	[Space]
	public int XRange;
	public int YRange;
	
	[Header("Mov_Activation_Axis")]
	[Space]
	[Range(0f,1f)]public int XAtiv;
	[Range(0f,1f)]public int YAtiv;
	
	[Header("Speed_Value")]
	[Space]
	public float Speed_X;
	public float Speed_Y;
	
	[Header("Auxiliaries_Sys")]
	private int AlternX, AlternY;
	private float CooX, CooY, OriCooX, OriCooY, PosyCooXP, PosyCooYP, PosyCooXN, PosyCooYN;
	
	void Start(){
     OriCooX = transform.position.x;
	 OriCooY = transform.position.y;
	 PosyCooXP = OriCooX + XRange;
	 PosyCooYP = OriCooY + YRange;
	 PosyCooXN = OriCooX - XRange;
	 PosyCooYN = OriCooY - YRange;
    }
	
    void FixedUpdate(){
	 if(XAtiv == 1){
	  CooX = transform.position.x;
	 
	  if(AlternX == 0){
	   if(CooX <  PosyCooXP){
        transform.Translate(Speed_X*Time.deltaTime,0f,0f); 
	   }else{AlternX = 1;}
	  }
	  if(AlternX == 1){
	   if(CooX >  PosyCooXN){
        transform.Translate(-Speed_X*Time.deltaTime,0f,0f); 
	   }else{AlternX = 0;}
	  }
	 }
	 
	 if(YAtiv == 1){
	  CooY = transform.position.y;
	 
	  if(AlternY == 0){
	   if(CooY <  PosyCooYP){
        transform.Translate(0f,Speed_Y*Time.deltaTime,0f); 
	   }else{AlternY = 1;}
	  }
	  if(AlternY == 1){
	   if(CooY >  PosyCooYN){
        transform.Translate(0f,-Speed_Y*Time.deltaTime,0f); 
	   }else{AlternY = 0;}
	  }
     }
	}
	
	void OnCollisionEnter(Collision col){
	 col.transform.SetParent(transform);
    }
	
	void OnCollisionExit(Collision col){
	 col.transform.SetParent(null);
    }
}
