using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HoverGrabCheck : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable grabInteractable;
    public void ChangeToLayer(bool isActive)
    {
        if (isActive)
        {
            //grabInteractable.interactionLayers = LayerMask.NameToLayer("Socket");
            grabInteractable.interactionLayers = InteractionLayerMask.GetMask("Socket");
            Debug.Log("ACTIVE");
            //gameObject.layer = LayerMask.NameToLayer("Socket");
        }
        else
        {
            //grabInteractable.interactionLayers = LayerMask.NameToLayer("Default");
            grabInteractable.interactionLayers = InteractionLayerMask.GetMask("Default");
            Debug.Log("MUY MAL");
            //gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
}
