using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace RGR
{
    [RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
    public sealed class PrototypeProp : MonoBehaviour
    {
        public enum Kind { Ball, Selector, Restore, Key }
        public Kind kind;
        public XRGrabInteractable Grab { get; private set; }
        Rigidbody body;
        Vector3 home;
        Quaternion homeRotation;

        void Awake()
        {
            Grab = GetComponent<XRGrabInteractable>();
            body = GetComponent<Rigidbody>();
            home = body.position;
            homeRotation = body.rotation;
        }

        public void ReturnHome()
        {
            if (Grab.isSelected) Grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)Grab);
            if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; }
            body.position = home;
            body.rotation = homeRotation;
            transform.SetPositionAndRotation(home, homeRotation);
        }

        void FixedUpdate()
        {
            Vector3 p = body.position;
            if (!Grab.isSelected && (p.y < -2f || Mathf.Abs(p.x) > 25f || p.z < -13f || p.z > 61f))
                ReturnHome();
        }
    }
}
