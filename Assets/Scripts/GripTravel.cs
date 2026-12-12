using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// For a distant grip, rotation of the controller also moves the virtual hand.
namespace RGR
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public sealed class GripTravel : MonoBehaviour
    {
        XRSimpleInteractable control;
        Transform hand;
        Vector3 localContact, startContact;
        public bool Held => hand != null && control.isSelected;
        public Vector3 Offset => Held ? hand.TransformPoint(localContact) - startContact : Vector3.zero;

        void Awake() => control = GetComponent<XRSimpleInteractable>();
        void OnEnable() => control.selectEntered.AddListener(BeginGrip);
        void OnDisable() { control.selectEntered.RemoveListener(BeginGrip); hand = null; }

        void BeginGrip(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs e)
        {
            var device = e.interactorObject.transform.GetComponentInParent<TrackedPoseDriver>();
            hand = device ? device.transform : e.interactorObject.transform;
            startContact = transform.position;
            localContact = hand.InverseTransformPoint(startContact);
        }
    }
}
