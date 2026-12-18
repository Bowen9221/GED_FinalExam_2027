using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cam_Fix : MonoBehaviour
{
    public Transform Player;
	[Space]
	public float SmothRot;
	[Space]
	public Vector3 Config;

    void FixedUpdate(){
	 transform.position = Vector3.Lerp(transform.position,Player.position + Config,SmothRot);
    }
}
