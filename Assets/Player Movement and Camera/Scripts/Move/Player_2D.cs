using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_2D : MonoBehaviour
{
    public GameObject Player;
	
	private Rigidbody2D Player_Rigi;
	
	private ContactPoint2D contact;
	
	private Collision2D AuxCol;
	[Space]
	public Transform Local;
	
	private RaycastHit2D Ray_Forward;
	private RaycastHit2D[] Ray_Down = new RaycastHit2D[3];
	[Space]
	public float SpeedWalk, SpeedRun, ForceJump1, ForceJump2, TimeStamina, Range_Ray_Down, Range_Ray_Direction;
	[HideInInspector] public float Speed, Stamina, Jump;
	private float horizontal, ColyMe;
	[Space]
    [Range(0f,1f)] public int DrawLine_Rays;
	private int CanJump, Direction_Me, DobleJump;
	private int[] AuxCanJump = new int[3];

	private Vector2 Auxcontact;
	[Space]
	public  Vector3[] Ray_Col_Adjust = new Vector3[3];
	
    void Start(){
	 Player_Rigi  = Player.GetComponent<Rigidbody2D>();
	  
	 Speed = SpeedWalk;
    }
	
	void Detect_Direction(){
	 Physics2D.queriesHitTriggers = false;
	 
	 Ray_Forward = Physics2D.Raycast(contact.point, Vector2.right, Range_Ray_Direction);
	 
	 if(CanJump == 0 && ColyMe == 1){
	  if(Auxcontact.x > Local.position.x){
	   Direction_Me = 1;
	  }else{
	   Direction_Me = -1;
	  }
	 }
	 else{
	   Direction_Me = 0;
	  }
	 
	 if(DrawLine_Rays == 1){
	  Debug.DrawLine(Local.position, Ray_Forward.point);
	 }
	}
	
	void Detect_Down(){
	 Physics2D.queriesHitTriggers = false;
	 
	 Ray_Down[0] = Physics2D.Raycast(Local.position + Ray_Col_Adjust[0], -Vector2.up, Range_Ray_Down);
	 Ray_Down[1] = Physics2D.Raycast(Local.position + Ray_Col_Adjust[1], -Vector2.up, Range_Ray_Down);
	 Ray_Down[2] = Physics2D.Raycast(Local.position + Ray_Col_Adjust[2], -Vector2.up, Range_Ray_Down);
		 
	 if(Ray_Down[0].collider != null && Ray_Down[0].collider.name != "Player"){
	  AuxCanJump[0] = 1;
	 }
	 else{
	  AuxCanJump[0] = 0;
	 }

	 if(Ray_Down[1].collider != null && Ray_Down[1].collider.name != "Player"){
	  AuxCanJump[1] = 1;
	 }
	 else{
	  AuxCanJump[1] = 0;
	 }
	 
	 if(Ray_Down[2].collider != null && Ray_Down[2].collider.name != "Player"){
	  AuxCanJump[2] = 1;
	 }
	 else{
	  AuxCanJump[2] = 0;
	 }
	 
	 CanJump = AuxCanJump[0] + AuxCanJump[1] + AuxCanJump[2];
	 
	 if(DrawLine_Rays == 1){
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[0], Ray_Down[0].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[1], Ray_Down[1].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[2], Ray_Down[2].point);
	 }
	}
	
    void Update(){
	 Detect_Direction();
	 Detect_Down();
	 
	 Up_Me();
	 
	 Control_Speed();
	 
	 Move();
    }
	
	void Up_Me(){
	 if(Input.GetKeyDown(KeyCode.Space)){
	  if(DobleJump == 0){
	   Jump = ForceJump1;
	   
	   Player_Rigi.linearVelocity = new Vector3(0f,Jump,0f);
	   
	   DobleJump = 1;
		
	   return;
	  }
	   
	  if(DobleJump == 1){
	   Jump = ForceJump2;

	   Player_Rigi.linearVelocity = new Vector3(0f,Jump,0f);
		
	   DobleJump = 2;
		
		return;
	  }
	 }
    }
	
	void Control_Speed(){
	 if(horizontal != 0){
	  if(Input.GetKey(KeyCode.LeftShift)){
	   if(Stamina < TimeStamina){
	    Stamina += Time.deltaTime;
		 
	    Speed = SpeedRun;
	   }
	   else{
	    Speed = SpeedWalk;
	   }
	  }
	  else{
	   Speed = SpeedWalk;
	
	   if(Stamina > 0){
	    Stamina -= Time.deltaTime;
	   }
	  }
	 }
	 else{
	  Speed = 0;
	  
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	}
	
	void Move(){
	 horizontal = Input.GetAxis("Horizontal");
	  
	 Vector2 Direction = new Vector2 (horizontal, 0f);
	 
	 if(Direction.magnitude > 0f){
	  if(horizontal > 0 && transform.rotation.y != 0f){
	   transform.rotation = Quaternion.Euler(0f, 0f, 0f);
	  }
	  if(horizontal < 0 && transform.rotation.y != 180f){
	   transform.rotation = Quaternion.Euler(0f, 180f, 0f);
	  }
	 }else{
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	 
	 if(Direction_Me == 1 && horizontal > 0){
	  horizontal = 0;
	 }
	 if(Direction_Me == -1 && horizontal < 0){
	  horizontal = 0;
	 }
	 
	 Player_Rigi.linearVelocity = new Vector2(horizontal*Speed,Player_Rigi.linearVelocity.y);
    }
	
	void OnCollisionEnter2D(Collision2D col){
	 AuxCol = col;
	 
	 contact = AuxCol.contacts[0];
	 
	 Auxcontact = contact.point;
	 
	 if(ColyMe == 0){
	  ColyMe = 1;
	 }
	 
	 if(CanJump != 0 && DobleJump != 0){
	  DobleJump = 0;
	  
	  Jump = 0;
	  
	  Player_Rigi.linearVelocity = new Vector3(0f,0f,0f);
	 }
    }
	
	void OnCollisionStay2D(Collision2D col){
	 AuxCol = col;
	 
	 contact = AuxCol.contacts[0];
	 
	 Auxcontact = contact.point;
	 
	 if(ColyMe == 0){
	  ColyMe = 1;
	 }
    }
	
	void OnCollisionExit2D(Collision2D col){
	 Auxcontact = Local.position;
	 
	 if(ColyMe == 1){
	  ColyMe = 0;
	 }
    }
}
