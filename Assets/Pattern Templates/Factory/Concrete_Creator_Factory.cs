using Unity.VisualScripting;
using UnityEngine;

public class Concrete_Creator_Factory : Abstract_Creator_Factory
{
    public GameObject placeholderObj;

    public override BaseClass SpawnEnemy()
    {
        GameObject returnGO = Instantiate(placeholderObj, transform.position, Quaternion.identity);
        return returnGO.GetComponent<BaseClass>();
    }
}




//-------------------------------------------
//    Update base class to fit your script needs
