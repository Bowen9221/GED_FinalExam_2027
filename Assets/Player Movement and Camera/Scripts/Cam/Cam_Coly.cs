using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam_Coly : MonoBehaviour
{
	public Camera Cam;
	[Space]
	public LayerMask CamLayerSelect;
	[Space]
    public Transform CamColy, Player;
	
	private RaycastHit Hit;
	[Space]
	public Vector3 Ajust, LocyRetorn;
	[Space]
	public float SmothRot;
	[Space]
	[Range(0f,1f)] public int DrawLine_Rays;
	
    void Update(){			
     if(Physics.Linecast(transform.position, CamColy.transform.position, out Hit, CamLayerSelect,  QueryTriggerInteraction.Ignore)){
      Cam.transform.position = Hit.point + Ajust;
     }
     else{
      Cam.transform.localPosition = LocyRetorn;
     }
	 
	 if(DrawLine_Rays == 1){
	  Debug.DrawLine(transform.position, Hit.point);
	 }
    }
	
	void FixedUpdate(){
	 transform.position = Vector3.Lerp(transform.position,Player.position+LocyRetorn,SmothRot);
    }
}
