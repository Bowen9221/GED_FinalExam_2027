using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_2D_TopDown : MonoBehaviour
{

	BulletSpawner _bs;


    public GameObject Player;
	[SerializeField] GameObject _bulletPrefab;
	
	private Rigidbody2D Player_Rigi;
	[Space]
	public float SpeedWalk, SpeedRun, TimeStamina;
	[HideInInspector] public float Speed, Stamina;
	private float horizontal, vertical;

    void Start(){
	 Player_Rigi  = Player.GetComponent<Rigidbody2D>();
		_bs = FindAnyObjectByType<BulletSpawner>();
	  
	 Speed = SpeedWalk;
    }
	
    void Update(){
	 Control_Speed();
		Fire();
	 Move();
    }
	
	void Control_Speed(){ 
	 if(horizontal != 0 || vertical !=0){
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
	 vertical = Input.GetAxis("Vertical");
	 horizontal = Input.GetAxis("Horizontal");
	  
	 Vector2 Direction = new Vector2 (horizontal, vertical);
	 
	 if(Direction.magnitude > 0f){
	  
	 }else{
	  if(Stamina > 0){
	   Stamina -= Time.deltaTime;
	  }
	 }
	 
	 Player_Rigi.linearVelocity = new Vector2(horizontal*Speed,vertical*Speed);
    }

	void Fire()
	{
		if (Input.GetMouseButtonDown(0))
		{
			_bs.SpawnBullet();
		}
	}
	
}
