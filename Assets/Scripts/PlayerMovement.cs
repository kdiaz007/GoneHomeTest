using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 7.0f;
    public InputActionReference moveAction;
    
    void Start ()
    {
        characterController = GetComponent<CharacterController>();
        //GetComponent searches my player for the charactercontroller and is better because it does it on its own.
    }

    private CharacterController characterController;

    // Update is called once per frame
    void Update()
    {
        /*Need to make player move forward based on camera forward
         * Instead of always moving the player "north" when forward input is given
        */



      // 2 Numbers  Name                                 Type
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        //           These dots above show what the thing before can do.  

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        

        forward.y = 0;
        right.y = 0;

        //Normalize vector length so speed is consistent regardless of direction
        forward.Normalize();
        right.Normalize();


        // Debug.Log("Input: " + input);
        // ^ I should remember debug.log ^

        Vector3 direction = forward * input.y + right * input.x;
        characterController.SimpleMove(speed * direction);
        //With character controller, there is no need for delta time
    }
}
