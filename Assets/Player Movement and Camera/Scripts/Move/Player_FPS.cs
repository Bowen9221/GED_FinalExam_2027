using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;

public class Player_FPS : MonoBehaviour
{
    public GameObject Player;
	private GameObject AuxCol;
	
	private Rigidbody Player_Rigi;
	[Space]
	public Anim_Control_FPS Anim;
	
	[Space]
	public float TimeStamina;
    
	[Header("Speed_Value")]
	[Space]
	public float Speed_Down;
	public float Speed_Up;
	public float SpeedWalkDown;
	public float SpeedWalkNorm;
	public float SpeedRun;
	public float Speed_Climb;
	
	[Header("Force_Value")]
	[Space]
	public float ForceJumpClimb;
	public float ForceJump;
	
	[Header("Raycast_Sys")]
	[Space]
	public Transform Local;
	[Range(0f,1f)] public int DrawLine_Rays;
	public LayerMask LayerSelect;
	private RaycastHit Ray_Dir_Mov;
	private RaycastHit[] Ray_Down = new RaycastHit[5], Ray_Top = new RaycastHit[5];
	public Vector3[] Ray_Col_Adjust = new Vector3[5];
	public float Range_Ray_Top;
	public float Range_Ray_Down;
	
	[Header("Croucher_Sys")]
	[Space]
	public Transform CamPosyNorm;
	public Transform CamPosyDown;
    public Vector3 LocalColyNorm;
	public Vector3	LocalColyDown;
	private Vector3 CamPosNorm, CamPosDown;
	public float HightColyNorm;
	public float HightColyDown;
	
	[Header("Climb_Sys")]
	[Space]
	public Transform Cam;
	[Range(0f,0.75f)] public  float Angle_Climb;
	public string Name_Climb;
	public string Name_Ground;
	
	[Header("Auxiliaries_Sys")]
	[HideInInspector] public int AuxJump;
	private int[] AuxCanJump = new int[5], AuxCanUp = new int[5];
	private int RayClinb, CanJump, CanUp, ColyMe, GroundToc, aux, Climb_Ok, Climb_Dir;
	[HideInInspector] public float Speed, Stamina, SpeedWalk;
	private float lower, AuxSub, Aux_Range_Ray_Down, angle, AuxSpeed, Vertical, horizontal, Speed_Cant_Jump, Anule, Anim_Id;
	
    void Start(){
      Player_Rigi  = Player.GetComponent<Rigidbody>();
	  
	  SpeedWalk = SpeedWalkNorm;
	  
	  Speed = SpeedWalk;
	  
	  lower = 1;
	  
	  CamPosNorm = CamPosyNorm.localPosition;
	  CamPosDown = CamPosyDown.localPosition;
    }
	
	void Detect_Down(){
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[0], -Local.up, out Ray_Down[0], Aux_Range_Ray_Down, LayerSelect,  QueryTriggerInteraction.Ignore)){
	  AuxCanJump[0] = 1;
	 }
	 else{
	  AuxCanJump[0] = 0;
	 }
	 
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[1], -Local.up, out Ray_Down[1], Aux_Range_Ray_Down, LayerSelect,  QueryTriggerInteraction.Ignore)){
	  AuxCanJump[1] = 1;
	 }
	 else{
	  AuxCanJump[1] = 0;
	 }
	 
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[2], -Local.up, out Ray_Down[2], Aux_Range_Ray_Down, LayerSelect,  QueryTriggerInteraction.Ignore)){
	  AuxCanJump[2] = 1;
	 }
	 else{
	  AuxCanJump[2] = 0;
	 }
	 
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[3], -Local.up, out Ray_Down[3], Aux_Range_Ray_Down, LayerSelect,  QueryTriggerInteraction.Ignore)){
	  AuxCanJump[3] = 1;
	 }
	 else{
	  AuxCanJump[3] = 0;
	 }
	 
	 if(Physics.Raycast(Local.position + Ray_Col_Adjust[4], -Local.up, out Ray_Down[4], Aux_Range_Ray_Down, LayerSelect,  QueryTriggerInteraction.Ignore)){
	  AuxCanJump[4] = 1;
	 }
	 else{
	  AuxCanJump[4] = 0;
	 }
	 
	 CanJump = AuxCanJump[0] + AuxCanJump[1] + AuxCanJump[2] + AuxCanJump[3] + AuxCanJump[4] + RayClinb;
	 
	 if(DrawLine_Rays == 1){
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[0], Ray_Down[0].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[1], Ray_Down[1].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[2], Ray_Down[2].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[3], Ray_Down[3].point);
	  Debug.DrawLine(Local.position + Ray_Col_Adjust[4], Ray_Down[4].point);
	 }
	}
	
	void Detect_Top(){
	 if(lower == 0.5f){
	  if(Physics.Raycast(Local.position + Ray_Col_Adjust[0], Local.up, out Ray_Top[0], Range_Ray_Top, LayerSelect,  QueryTriggerInteraction.Ignore)){
	   AuxCanUp[0] = 1;
	  }
	  else{
	   AuxCanUp[0] = 0;
	  }
	  
	  if(Physics.Raycast(Local.position + Ray_Col_Adjust[1], Local.up, out Ray_Top[1], Range_Ray_Top, LayerSelect,  QueryTriggerInteraction.Ignore)){
	   AuxCanUp[1] = 1;
	  }
	  else{
	   AuxCanUp[1] = 0;
	  }
	  
	  if(Physics.Raycast(Local.position + Ray_Col_Adjust[2], Local.up, out Ray_Top[2], Range_Ray_Top, LayerSelect,  QueryTriggerInteraction.Ignore)){
	   AuxCanUp[2] = 1;
	  }
	  else{
	   AuxCanUp[2] = 0;
	  }
	  
	  if(Physics.Raycast(Local.position + Ray_Col_Adjust[3], Local.up, out Ray_Top[3], Range_Ray_Top, LayerSelect,  QueryTriggerInteraction.Ignore)){
	   AuxCanUp[3] = 1;
	  }
	  else{
	   AuxCanUp[3] = 0;
	  }
	  
	  if(Physics.Raycast(Local.position + Ray_Col_Adjust[4], Local.up, out Ray_Top[4], Range_Ray_Top, LayerSelect,  QueryTriggerInteraction.Ignore)){
	   AuxCanUp[4] = 1;
	  }
	  else{
	   AuxCanUp[4] = 0;
	  }
	  
	  CanUp = AuxCanUp[0] + AuxCanUp[1] + AuxCanUp[2] + AuxCanUp[3] + AuxCanUp[4];
	  
	  if(DrawLine_Rays == 1){
	   Debug.DrawLine(Local.position + Ray_Col_Adjust[0], Ray_Top[0].point);
	   Debug.DrawLine(Local.position + Ray_Col_Adjust[1], Ray_Top[1].point);
	   Debug.DrawLine(Local.position + Ray_Col_Adjust[2], Ray_Top[2].point);
	   Debug.DrawLine(Local.position + Ray_Col_Adjust[3], Ray_Top[3].point);
	   Debug.DrawLine(Local.position + Ray_Col_Adjust[4], Ray_Top[4].point);
	  }
	 }
	}
	
	void Update(){
	 Control_Speed();
	 
	 Detect_Down();
	 
	 Detect_Top();
	 
	 if(CanJump != 0){
	  if(Aux_Range_Ray_Down != Range_Ray_Down){
	   Aux_Range_Ray_Down = Range_Ray_Down;
	  }
		 
	  Up_Me();
	 
	  Down_me();
	 
	  Move();
	 }else{
	  if(Player_Rigi.useGravity == false){Player_Rigi.useGravity = true;}
	  
	  if(Player_Rigi.linearVelocity.y >= 0f){
	   if(Aux_Range_Ray_Down != Range_Ray_Down){
	    Aux_Range_Ray_Down = Range_Ray_Down;
	   }
	   
	   Speed_Cant_Jump = Speed_Up;
	  }else{
	   AuxJump = 0;
	   
	   if(lower == 0.5f){
		lower = 1;
		
		Player.GetComponent<CapsuleCollider>().height = HightColyNorm;
		Player.GetComponent<CapsuleCollider>().center = LocalColyNorm;
		
		SpeedWalk = SpeedWalkNorm;
		
		Cam.localPosition = CamPosNorm;
		
		Anim_Id = 1;
		Anim_Controle_Aux();
	   }
		
	   if(Aux_Range_Ray_Down == Range_Ray_Down){
	    Aux_Range_Ray_Down = Range_Ray_Down - 0.2f;
	   }
	   
	   Speed_Cant_Jump = Speed_Down;
	  }
	  
	  if(ColyMe == 0 || Player_Rigi.linearVelocity.y == 0 && ColyMe == 1){
	   Player_Rigi.linearVelocity = transform.TransformVector(new Vector3(horizontal*Speed_Cant_Jump,Player_Rigi.linearVelocity.y,Vertical*Speed_Cant_Jump));
	  }
	 }
	 
	 if(Cam.localRotation.x > Angle_Climb && GroundToc == 0 || Cam.localRotation.x < -Angle_Climb){
	  Climb_Ok = 1;
	 }
	 
	 if(Cam.localRotation.x < Angle_Climb && Cam.localRotation.x > -Angle_Climb){
	  Climb_Ok = 0;
	  
	  Climb_Dir = 1;
	 }
    }
	
	void Up_Me(){
	 if(Input.GetKeyDown(KeyCode.Space) && lower == 1){
	  if(ColyMe == 1){
	   ColyMe = 0;
	  }
	   
	  if(RayClinb == 0){
	   AuxJump = 1;
	  
	   Anim_Id = 3;
	   Anim_Controle_Aux();
	   
	   Player_Rigi.AddForce(transform.up*ForceJump,ForceMode.Impulse);
	  }
	  
	  if(RayClinb == 1 && GroundToc == 0){ 
	   AuxJump = 1;
	  
	   Anim_Id = 3;
	   Anim_Controle_Aux();
	  }
	 }
    }

	void Down_me(){
	 if(aux == 1){
	  Down_Cam_Aux();
	  
	  return;
	 }
	 
	 if(Input.GetKeyDown(KeyCode.LeftControl) && CanUp == 0 && RayClinb == 0){
	  if(lower == 1){
	   StartCoroutine("Down_Cam");
	   
	   return;
	  }else{ 
	   StartCoroutine("Down_Cam");
	   
	   return;
	  }
	 }
	}
	
	void Down_Cam_Aux(){
	 if(lower == 1){
	  Cam.position = Vector3.Lerp(Cam.position, CamPosyDown.position, 0.1f);
	 }else{
	  Cam.position = Vector3.Lerp(Cam.position, CamPosyNorm.position, 0.1f); 
	 }
	}
	
	IEnumerator Down_Cam(){
	 aux = 1;
	 
	 yield return new WaitForSeconds(0.5f);
	 
	 if(lower == 1){
	  lower = 0.5f;
	  
	  Cam.localPosition = CamPosDown;
	  
	  Player.GetComponent<CapsuleCollider>().height = HightColyDown;
	  Player.GetComponent<CapsuleCollider>().center = LocalColyDown;
	  
	  SpeedWalk = SpeedWalkDown;
	 }else{
	  lower = 1;
	  
	  Cam.localPosition = CamPosNorm;
	  
	  Player.GetComponent<CapsuleCollider>().height = HightColyNorm;
	  Player.GetComponent<CapsuleCollider>().center = LocalColyNorm;
	  
	  SpeedWalk = SpeedWalkNorm;
	 }
	 
	 StopCoroutine("Down_Cam");
	 
	 aux = 0;
	}

	void Control_Speed(){
	 Vertical = Input.GetAxis("Vertical");
	 horizontal = Input.GetAxis("Horizontal");
	 
	 AuxSpeed = Vertical + horizontal;
	  
	 if(AuxSpeed != 0){
	  if(Input.GetKey(KeyCode.LeftShift) && Vertical > 0 && lower == 1 && RayClinb == 0){
	   if(Stamina < TimeStamina){
	    Stamina += Time.deltaTime;
		 
	    Speed = SpeedRun;
		
		if(Player_Rigi.linearVelocity.y >= -3.5f){
	     Anim_Id = 2;
		 Anim_Controle_Aux();
	    }
	   }
	   else{
	    Speed = SpeedWalk;
		
		if(Player_Rigi.linearVelocity.y >= -3.5f){
	     Anim_Id = 1;
		 Anim_Controle_Aux();
	    }
	   }
	  }
	  else{
	   Speed = SpeedWalk;
	   
	   if(Player_Rigi.linearVelocity.y >= -3.5f){
	    Anim_Id = 1;
		Anim_Controle_Aux();
	   }
	
	   if(Stamina > 0){
	    Stamina -= Time.deltaTime;
	   }
	  }
	 }
	 else{
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	 
	 if(AuxSpeed == 0){
	  Speed = 0;
	  
	  if(CanJump != 0){
	   Anim_Id = 0;
	   Anim_Controle_Aux();
	  }
	 }
	}
	
	void Move(){
	 if(RayClinb == 0 && AuxJump == 0){
	  if(Player_Rigi.useGravity == false){Player_Rigi.useGravity = true;}
	  
	  if(Physics.Raycast(transform.position, Vector3.down, out Ray_Dir_Mov, Range_Ray_Down)){
	   angle = Vector3.Angle(Vector3.up, Ray_Dir_Mov.normal);
	  }
	 
	  Player_Rigi.linearVelocity = Vector3.ProjectOnPlane(transform.TransformVector(new Vector3(horizontal*Speed,0f,Vertical*Speed)), Ray_Dir_Mov.normal);
	 }
	 
	 if(AuxCol != null && AuxJump == 1){
	  Player_Rigi.linearVelocity = AuxCol.transform.TransformVector(new Vector3(0f,0f,ForceJumpClimb));
	 }
	 
	 if(RayClinb == 1 && AuxJump == 0){
	  if(Player_Rigi.useGravity == true){Player_Rigi.useGravity = false;}
	  
	  if(Cam.localRotation.x < -Angle_Climb){
	   Climb_Dir = 1;
	  }
	  if(Cam.localRotation.x > Angle_Climb){
	   Climb_Dir = -1;
	  }
	  
	  if(GroundToc == 0){
	   if(Climb_Dir == 1){AuxSub = 0.5f;Anule = 0f;}
	   if(Climb_Dir == -1){AuxSub = 0f;Anule = 0f;}
	  }
	  
	  if(GroundToc == 1){
	   if(Climb_Dir == 1){
		if(Vertical < 0){
	     AuxSub = Speed_Climb;

		 Anule = 0f;
		}
		
		if(Vertical >= 0){
	     AuxSub = 0.5f;
		
		 Anule = 0f;
		}
	   }else{
		if(Vertical >= 0){
		 AuxSub = 0.5f;
		
		 Anule = 0f;
	    }
		
		if(Vertical < 0){
		 AuxSub = Speed_Climb;

		 Anule = 0f;
	    }
	   }
	  }
	  
	  Player_Rigi.linearVelocity = transform.TransformVector(new Vector3(horizontal*Speed_Climb,Vertical*((Speed_Climb*Climb_Dir) - Anule),Vertical*AuxSub));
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
	  Anim.Run_Anim(); 
	 }
	 if(Anim_Id == 3){
	  Anim.Jump_Anim(); 
	 }
	}
	
	void OnCollisionEnter(Collision col){
	 if(ColyMe != 1){
	  ColyMe = 1;
	 }
    }
	
	void OnCollisionStay(Collision col){
	 if(ColyMe != 1){
	  ColyMe = 1;
	 }
    }
	
	void OnCollisionExit(Collision col){
	 if(ColyMe == 1){
	  ColyMe = 0;
	 }
    }
	
	void OnTriggerEnter(Collider col){
	 if(lower == 1){	  
	  if(col.gameObject.name == Name_Climb && RayClinb == 0 && Climb_Ok == 1){
	   RayClinb = 1;
	   
	   AuxCol = col.gameObject;
	  }
	  if(col.gameObject.name == Name_Ground && GroundToc == 0){
	   GroundToc = 1;
	   
	   if(Climb_Ok == 1){
		Climb_Ok = 0;
		
		RayClinb = 0;
	   }
	  }
	 }
    }
	
	void OnTriggerStay(Collider col){
	 if(lower == 1){
	  if(col.gameObject.name == Name_Climb && RayClinb == 0 && Climb_Ok == 1){
	   if(AuxCol != col.gameObject){
		AuxCol = col.gameObject;
	   }
	   
	   if(RayClinb != 1){
	    RayClinb = 1;
	   }
	  }
	  
	  if(col.gameObject.name == Name_Ground && GroundToc == 1 && AuxJump == 1 && Player_Rigi.linearVelocity.y < 0){
	   AuxJump = 0; 
	  }
	 }
    }
	
	void OnTriggerExit(Collider col){
	 if(col.gameObject.name == Name_Climb && RayClinb == 1){
	  RayClinb = 0;
	  
	  AuxCol = null;
	 }
	 
	 if(col.gameObject.name == Name_Ground && GroundToc == 1){
	  GroundToc = 0; 
	  
	  if(AuxCol != null && RayClinb == 0){
	   AuxCol = null;
	   
	   AuxJump = 0;
	  }
	 }
    }

}
