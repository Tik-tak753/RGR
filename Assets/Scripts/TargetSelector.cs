using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace RGR
{
    public sealed class TargetSelector : MonoBehaviour
    {
        public Transform barrel, marker;
        public Transform swivel;
        public Transform[] targets;
        public XRSimpleInteractable dial;
        public XRGrabInteractable tool;
        public GripTravel handle;
        public int Index { get; private set; } = -1;

        Vector3 startArm;
        Vector2 startAngles;
        Vector2 startArmAngles;
        Transform StationaryFrame => swivel ? swivel.parent : barrel.parent;

        void Awake() => marker.gameObject.SetActive(false);

        void OnEnable()
        {
            dial.selectEntered.AddListener(Begin);
            tool.activated.AddListener(MarkNext);
        }
        void OnDisable()
        {
            dial.selectEntered.RemoveListener(Begin);
            tool.activated.RemoveListener(MarkNext);
        }

        void Begin(SelectEnterEventArgs args)
        {
            var frame = StationaryFrame;
            startArm = frame.InverseTransformVector(dial.transform.position - barrel.position);
            startArmAngles = Angles(startArm);
            startAngles = Angles(frame.InverseTransformDirection(barrel.forward));
        }

        static Vector2 Angles(Vector3 arm) => new Vector2(
            Mathf.Atan2(arm.x, arm.z) * Mathf.Rad2Deg,
            Mathf.Atan2(arm.y, new Vector2(arm.x, arm.z).magnitude) * Mathf.Rad2Deg);

        void Update()
        {
            if (!handle.Held) return;
            Vector3 desiredArm = startArm + StationaryFrame.InverseTransformVector(handle.Offset);
            // Near the pivot there is no reliable horizontal direction.
            if (new Vector2(desiredArm.x, desiredArm.z).sqrMagnitude < .04f) return;
            var desired = Angles(desiredArm);
            float turn = startAngles.x + Mathf.DeltaAngle(startArmAngles.x, desired.x);
            float tilt = startAngles.y - (desired.y - startArmAngles.y);
            float pitch = -Mathf.Clamp(tilt, -5f, 41f);
            if (swivel)
            {
                swivel.localRotation = Quaternion.Euler(0, turn, 0);
                barrel.localRotation = Quaternion.Euler(pitch, 0, 0);
            }
            else
                barrel.localRotation = Quaternion.Euler(pitch, Mathf.Clamp(turn,-42f,42f), 0);
        }

        void MarkNext(ActivateEventArgs args)
        {
            Index = (Index + 1) % targets.Length;
            marker.position = targets[Index].position + Vector3.up * 2f;
            marker.gameObject.SetActive(true);
        }
    }
}
