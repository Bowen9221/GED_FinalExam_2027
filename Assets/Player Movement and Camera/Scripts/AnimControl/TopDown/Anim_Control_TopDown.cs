using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anim_Control_TopDown : MonoBehaviour
{
    public Animator LocalAnim;
	
	[Header("Animations_Parameters")]
	[Space]
	public string Idle;
	public string Walk;
	public string Run;
	
    public void Idle_Anim(){
	 LocalAnim.SetBool(Idle,true);
	 LocalAnim.SetBool(Walk,false);
	 LocalAnim.SetBool(Run,false);
	}
	 
    public void Walk_Anim(){
	 LocalAnim.SetBool(Idle,false);
	 LocalAnim.SetBool(Walk,true);
	 LocalAnim.SetBool(Run,false);
	}
	 
	public void Run_Anim(){
	 LocalAnim.SetBool(Idle,false);
	 LocalAnim.SetBool(Walk,false);
	 LocalAnim.SetBool(Run,true);
	}
}
