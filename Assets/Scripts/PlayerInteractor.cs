using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    public float interactDistance = 2;
    public InputActionReference interactAction;

    private void Update()
    {
        //"Ctrl" + "." is good, lets you rename a variable you changed the name of
        Transform cameraTransform = Camera.main.transform;
        RaycastHit raycastHitInfo;
        bool didRayCastHit = Physics.Raycast(cameraTransform.position, cameraTransform.forward, out raycastHitInfo, interactDistance);
            //Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, interactDistance);
        Debug.DrawRay(cameraTransform.position, cameraTransform.forward * interactDistance, Color.lawnGreen);

        if (didRayCastHit)
        {
            string hitObjectName = raycastHitInfo.collider.gameObject.name;
            //Debug.Log("Raycast hit something" + hitObjectName);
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
