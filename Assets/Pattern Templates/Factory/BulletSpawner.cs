using Unity.VisualScripting;
using UnityEngine;

public class BulletSpawner : BulletFactory
{
    public GameObject placeholderObj;
    public Transform Socket;


    public override BulletSubmission SpawnBullet()
    {
        GameObject returnGO = Instantiate(placeholderObj, Socket.position, Quaternion.identity);
        return returnGO.GetComponent<BulletSubmission>();
    }
}




//-------------------------------------------
//    Update base class to fit your script needs
