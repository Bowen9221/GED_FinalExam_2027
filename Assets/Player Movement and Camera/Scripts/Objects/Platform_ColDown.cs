using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform_ColDown : MonoBehaviour
{
	public float TimeDestroy;
	
	void OnCollisionEnter(Collision col){
	 gameObject.GetComponent<Rigidbody>().isKinematic = false;
	 
	 Destroy(gameObject, TimeDestroy);
    }
}
