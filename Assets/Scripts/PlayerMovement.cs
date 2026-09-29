using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputActionReference moveAction;
    /* Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start ()
    {
        
    }
    */

    // Update is called once per frame
    void Update()
    {
      //Number  Name                                 Type
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        //           These dots above show what the thing before can do.  
        Debug.Log("Input: " + input);
     // ^ I should remember debug.log ^
    }
}
