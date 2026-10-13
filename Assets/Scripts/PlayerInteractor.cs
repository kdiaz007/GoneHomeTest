using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public float interactDistance = 2;
    public InputActionReference interactAction;

    private void Update()
    {
        bool didRayCastHit = Physics.Raycast
            (
                Camera.main.transform.position, Camera.main.transform.forward, interactDistance
            );
        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * interactDistance, Color.lawnGreen);

        if (didRayCastHit)
        {

        }

    }

    private void OnEnable()
    {
        interactAction.action.performed += OnInteractPerformed;
    }

    private void OnInteractPerformed(InputAction.CallbackContext callbackContext)
    {
        //do interact logic

    }

}
