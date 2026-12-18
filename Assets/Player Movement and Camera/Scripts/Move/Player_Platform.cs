using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Platform : MonoBehaviour
{
	public GameObject Player;
	[Space]
	public Anim_Control_Platform Anim;
	
	private Rigidbody Player_Rigi;
	
    [Space]
	[Range(-3.5f,-35f)] public float Fall_Down_Speed;
	[Space]
	public float Speed_Me, SmothRot;
	
	[Header("Jump_Value")]
	[Space]
	public float ForceJump1;
	public float ForceJump2;
	
	[Header("Raycast_Sys")]
	[Space]
	public Transform Local;
	[Range(0f,1f)] public int DrawLine_Rays;
	public float Range_Down;
	private RaycastHit[] Ray = new RaycastHit[3];
	public Vector3[] Ray_Col_Adjust = new Vector3[3];
	
	[Header("Auxiliaries_Sys")]
	[HideInInspector]public  float Speed, Jump;
	private float SuaveRotVeloc, DobleJump, horizontal, Anim_Id;
	private int CanJump, ColyMe;
	private int[] AuxCanJump = new int[3];
	private Vector3 Direction;
	
    void Start(){
     Player_Rigi  = Player.GetComponent<Rigidbody>();
    }
 
    void Detect_Down(){
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[0], -Local.up, out Ray[0], Range_Down)){
	  AuxCanJump[0] = 1;
	 }
	 else{
	  AuxCanJump[0] = 0;	 
	 }

	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[1], -Local.up, out Ray[1], Range_Down)){
	  AuxCanJump[1] = 1;
	 }
	 else{
	  AuxCanJump[1] = 0;	 
	 }
	 
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[2], -Local.up, out Ray[2], Range_Down)){
	  AuxCanJump[2] = 1;
	 }
	 else{
	  AuxCanJump[2] = 0;	 
	 }
	 
	 CanJump = AuxCanJump[0] + AuxCanJump[1] + AuxCanJump[2];
	 
	 if(DrawLine_Rays == 1){
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[0], Ray[0].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[1], Ray[1].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[2], Ray[2].point);
	 }
	}
	 
	void Update(){
	 Detect_Down();
	 
	 Up_Me();
	 
	 Speed_Control();
	 
	 Move();
	 
	 if(CanJump != 0){ 
	  
	 }else{
	  if(Player_Rigi.linearVelocity.y <= Fall_Down_Speed && CanJump == 0){
	   Anim_Id = 4;
	   Anim_Controle_Aux();
	  }
	 }
	}
	
	void Up_Me(){
	  if(Input.GetKeyDown(KeyCode.Space)){
	   if(DobleJump == 0){
	    Anim_Id = 2;
		Anim_Controle_Aux();
	   
	    Jump = ForceJump1;
	   
	    Player_Rigi.linearVelocity = new Vector3(0f,Jump,0f);
	   
	    DobleJump = 1;
		
		return;
	   }
	   
	   if(DobleJump == 1){
		Anim_Id = 3;
		Anim_Controle_Aux();
		
		Jump = ForceJump2;
		
		Player_Rigi.linearVelocity = new Vector3(0f,Jump,0f);
		
		DobleJump = 2;
		
		return;
	   }
	  }
	 }
	 
	void Speed_Control(){
	  horizontal = Input.GetAxis("Horizontal");
	 
	  Direction = new Vector3(horizontal, 0f, 0f).normalized;
	 
	  if(Direction.magnitude > 0f){
	   Speed = Speed_Me;
	   
	   if(Player_Rigi.linearVelocity.y > -3.5f){
	    Anim_Id = 1;
		Anim_Controle_Aux();
	   }
	   
	   float RotatDir = Mathf.Atan2(Direction.x, 0f)*Mathf.Rad2Deg;
	   float AnguloRot = Mathf.SmoothDampAngle(transform.eulerAngles.y, RotatDir, ref SuaveRotVeloc, SmothRot);
	   
	   transform.rotation = Quaternion.Euler(0f, AnguloRot, 0f);
	  }else{
	   Speed = 0f;
	   
	   if(CanJump != 0){
	    Anim_Id = 0;
		Anim_Controle_Aux();
	   }
	  }
	 }
	
	void Move(){
	 if(ColyMe == 0 && CanJump == 0 || ColyMe == 1 && CanJump != 0){
	  Player_Rigi.linearVelocity = new Vector3(horizontal*Speed,Player_Rigi.linearVelocity.y,0f);
	 }
	}
	
	void Anim_Controle_Aux(){
	 if(Anim_Id == 0){
	  Anim.Idle_Anim();
	 }
	 if(Anim_Id == 1){
	  Anim.Walk_Anim();
	 }
	 if(Anim_Id == 2){
	  Anim.Jump1_Anim();
	 }
	 if(Anim_Id == 3){
	  Anim.Jump2_Anim();
	 }
	 if(Anim_Id == 4){
	  Anim.Down_Anim();
	 }
	}
	
	void OnCollisionEnter(Collision col){
	 if(ColyMe == 0){
	  ColyMe = 1;
	 }
	 
	 if(CanJump != 0 && DobleJump != 0){
	  DobleJump = 0;
	  
	  Jump = 0;
	  
	  Player_Rigi.linearVelocity = new Vector3(0f,0f,0f);
	 }
    }

	void OnCollisionExit(Collision col){
	 if(ColyMe == 1){
	  ColyMe = 0;
	 }
    }
}
