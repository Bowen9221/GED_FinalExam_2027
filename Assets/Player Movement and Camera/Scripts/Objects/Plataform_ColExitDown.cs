using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plataform_ColExitDown : MonoBehaviour
{
	public float TimeDestroy;
	
	void OnCollisionExit(Collision col){
	 gameObject.GetComponent<Rigidbody>().isKinematic = false;
	 
	 Destroy(gameObject, TimeDestroy);
    }
}
