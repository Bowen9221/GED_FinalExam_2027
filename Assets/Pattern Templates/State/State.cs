using UnityEngine;


public enum STATE
{
    Default,
    ph1,
    ph2,
    //Add More Where Needed

}


public class State : MonoBehaviour
{
    [SerializeField] STATE state;
    private void Start()
    {
        state = STATE.Default;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            state = STATE.ph1;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            state = STATE.ph2;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            state = STATE.Default;
        }


        ModifyState(state);
        Debug.Log(state);
    }

    void ModifyState(STATE CurrState)
    {
        switch ((CurrState)) { 
            case STATE.Default:
            break;
        case STATE.ph1:
            PH1();
            break;
        case STATE.ph2:
            PH2();
            break;

        }
    }

    
    void PH1()
    {
        //Do Stuff
    }

    void PH2()
    {
        //Do More Stuff
    }
}
