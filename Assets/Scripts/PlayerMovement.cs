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
      // 2 Numbers  Name                                 Type
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        //           These dots above show what the thing before can do.  
        Debug.Log("Input: " + input);
        // ^ I should remember debug.log ^

        Vector3 direction = new Vector3(input.x, 0, input.y);
        characterController.SimpleMove(speed * direction);
        //With character controller, there is no need for delta time
    }
}
