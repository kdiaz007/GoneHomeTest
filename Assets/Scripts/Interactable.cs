using UnityEngine;

/// <summary>
/// The player can interact with interactable by standing near them,
/// looking at this, and then pressing interact button.
/// </summary>

public class Interactable : MonoBehaviour
{
    private void Interact()
    {
        Debug.Log("You Interacted with me :D ");
    }
}
