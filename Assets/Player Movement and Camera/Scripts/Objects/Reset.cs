using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reset : MonoBehaviour
{
	public Vector3 Retorn;
	
    void OnCollisionEnter(Collision col){
	 col.transform.position = Retorn;
    }
}
