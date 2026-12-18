using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_TopDown : MonoBehaviour
{
	public GameObject Player;
	[Space]
	public Anim_Control_TopDown Anim;
	
	private Rigidbody Player_Rigi;
	[Space]
	public float SpeedWalk, SpeedRun, TimeStamina, SmothRot;
	private float SuaveRotVeloc, Stamina, Speed, vertical, horizontal, Anim_Id;
	
    void Start(){
     Player_Rigi  = Player.GetComponent<Rigidbody>();
    }
    
    void Update(){
	 Move();	
	}
	
	void Speed_Control(){
	 if(Input.GetKey(KeyCode.LeftShift)){
	  if(Stamina < TimeStamina){
	   Stamina += Time.deltaTime;
	   
	   Speed = SpeedRun;
	   
	   Anim_Id = 2;
       Anim_Controle_Aux();
	  }else{
	   Speed = SpeedWalk;

	   Anim_Id = 1;
	   Anim_Controle_Aux();
	  }
	 }else{
	  Speed = SpeedWalk;
	  
	  Anim_Id = 1;
      Anim_Controle_Aux();
	   
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	}
	
	void Move(){
	 vertical = Input.GetAxis("Vertical");
	 horizontal = Input.GetAxis("Horizontal");
	  
	 Vector3 Direction = new Vector3( horizontal, 0f, vertical).normalized;
	 
	 if(Direction.magnitude > 0f){
	  float RotatDir = Mathf.Atan2(Direction.x, Direction.z)*Mathf.Rad2Deg;
	  float AnguloRot = Mathf.SmoothDampAngle(transform.eulerAngles.y, RotatDir, ref SuaveRotVeloc, SmothRot); 
	  transform.rotation = Quaternion.Euler(0f, AnguloRot, 0f);
	   
	  Speed_Control();
	 }else{
	  Speed = 0;
	  
	  Anim_Id = 0;
      Anim_Controle_Aux();
	  
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	 
	 Player_Rigi.linearVelocity = new Vector3(horizontal*Speed,Player_Rigi.linearVelocity.y,vertical*Speed);
    }
	
	void Anim_Controle_Aux(){
	 if(Anim_Id == 0){
	  Anim.Idle_Anim();
	 }
	 if(Anim_Id == 1){
	  Anim.Walk_Anim();
	 }
	 if(Anim_Id == 2){
	  Anim.Run_Anim();
	 }
	}
}
