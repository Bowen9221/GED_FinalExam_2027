using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anim_Control_FPS : MonoBehaviour
{
	public Player_FPS Player;
	[Space]
    public Animator LocalAnim;
	
	[Header("Animations_Parameters")]
	[Space]
	public string Idle;
	public string Walk;
	public string Run;
	public string Jump;
    
    public void Idle_Anim(){
	 if(Player.AuxJump == 0){
	  LocalAnim.SetBool(Idle,true);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Run,false);
	  LocalAnim.SetBool(Jump,false);
	 }
	}
	
    public void Walk_Anim(){
	 if(Player.AuxJump == 0){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,true);
	  LocalAnim.SetBool(Run,false);
	  LocalAnim.SetBool(Jump,false);
	 }
	}
	 
	public void Run_Anim(){
	 if(Player.AuxJump == 0){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Run,true);
	  LocalAnim.SetBool(Jump,false);
	 }
    }
	
	public void Jump_Anim(){
	 LocalAnim.SetBool(Idle,false);
	 LocalAnim.SetBool(Walk,false);
	 LocalAnim.SetBool(Run,false);
	 LocalAnim.SetBool(Jump,true);
    }
}
