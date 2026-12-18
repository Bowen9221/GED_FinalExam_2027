using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anim_Control_Platform : MonoBehaviour
{
	public Player_Platform Player;
	[Space]
    public Animator LocalAnim;

	[Header("Animations_Parameters")]
	[Space]
	public string Idle;
	public string Walk;
	public string Jump1;
	public string Jump2;
	public string Down;
	
    public void Idle_Anim(){
	 if(Player.Jump == 0){
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Jump1,false);
	  LocalAnim.SetBool(Jump2,false);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(Idle,true);
	 }
	}
	 
	public void Walk_Anim(){
	 if(Player.Jump == 0){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Jump1,false);
	  LocalAnim.SetBool(Jump2,false);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(Walk,true);
	 }
	}
	 
	public void Jump1_Anim(){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Jump2,false);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(Jump1,true);
	}
	 
	public void Jump2_Anim(){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Jump1,false);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(Jump2,true);
    }
	
	public void Down_Anim(){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Jump1,false);
	  LocalAnim.SetBool(Jump2,false);
	  LocalAnim.SetBool(Down,true);
    }
}