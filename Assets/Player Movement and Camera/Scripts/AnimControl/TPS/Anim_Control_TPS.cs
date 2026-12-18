using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anim_Control_TPS : MonoBehaviour
{
	public Player_TPS Player;
	[Space]
    public Animator LocalAnim;

	[Header("Animations_Parameters")]
	[Space]
	public string Idle;
	public string Walk;
	public string Run;
	public string Jump;
	public string Down;
	public string IdleCrouched;
	public string WalkCrouched;
	
	
    public void Idle_Anim(){
	 if(Player.AuxJump == 0){
	  if(Player.lower == 1){
	   LocalAnim.SetBool(Idle,true);
	   LocalAnim.SetBool(Walk,false);
	   LocalAnim.SetBool(Run,false);
	   LocalAnim.SetBool(Jump,false);
	   LocalAnim.SetBool(Down,false);
	   LocalAnim.SetBool(IdleCrouched,false);
	   LocalAnim.SetBool(WalkCrouched,false);
	   }else{
	   LocalAnim.SetBool(Idle,false);
	   LocalAnim.SetBool(Walk,false);
	   LocalAnim.SetBool(Run,false);
	   LocalAnim.SetBool(Jump,false);
	   LocalAnim.SetBool(Down,false);
	   LocalAnim.SetBool(IdleCrouched,true);
	   LocalAnim.SetBool(WalkCrouched,false);
	  }
	 }
	}
	
	public void Walk_Anim(){
     if(Player.AuxJump == 0){
	  if(Player.lower == 1){
	   LocalAnim.SetBool(Idle,false);
	   LocalAnim.SetBool(Walk,true);
	   LocalAnim.SetBool(Run,false);
	   LocalAnim.SetBool(Jump,false);
	   LocalAnim.SetBool(Down,false);
	   LocalAnim.SetBool(IdleCrouched,false);
	   LocalAnim.SetBool(WalkCrouched,false);
	  }else{
       LocalAnim.SetBool(Idle,false);
	   LocalAnim.SetBool(Walk,false);
	   LocalAnim.SetBool(Run,false);
	   LocalAnim.SetBool(Jump,false);
	   LocalAnim.SetBool(Down,false);
	   LocalAnim.SetBool(IdleCrouched,false);
	   LocalAnim.SetBool(WalkCrouched,true);  
	  }
	 }
	}
	 
	public void Run_Anim(){
     if(Player.AuxJump == 0 && Player.lower == 1){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Run,true);
	  LocalAnim.SetBool(Jump,false);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(IdleCrouched,false);
	  LocalAnim.SetBool(WalkCrouched,false);
	 }
	}
	
	public void Jump_Anim(){
	 if(Player.AuxJump != 0 && Player.lower == 1){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Run,false);
	  LocalAnim.SetBool(Jump,true);
	  LocalAnim.SetBool(Down,false);
	  LocalAnim.SetBool(IdleCrouched,false);
	  LocalAnim.SetBool(WalkCrouched,false);
	 }
	}
	
	public void Down_Anim(){
     if(Player.AuxJump == 0){
	  LocalAnim.SetBool(Idle,false);
	  LocalAnim.SetBool(Walk,false);
	  LocalAnim.SetBool(Run,false);
	  LocalAnim.SetBool(Jump,false);
	  LocalAnim.SetBool(Down,true);
	  LocalAnim.SetBool(IdleCrouched,false);
	  LocalAnim.SetBool(WalkCrouched,false);
	 }
	}
}
