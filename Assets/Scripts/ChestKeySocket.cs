using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace RGR
{
    public sealed class ChestKeySocket : XRSocketInteractor
    {
        public XRGrabInteractable key;
        public Transform keyTip;
        public Renderer releaseHint;
        float releasedUntil = -1f;

        public bool ReadyToRelease => !hasSelection && key.isSelected && TipInOpening();
        public bool KeySeated => IsSelecting(key) &&
            Vector3.Distance(key.transform.position, attachTransform.position) < .025f &&
            Quaternion.Angle(key.transform.rotation, attachTransform.rotation) < 8f;

        bool TipInOpening()
        {
            var tip = transform.InverseTransformPoint(keyTip.position);
            return tip.z >= -.18f && tip.z <= .045f && tip.x * tip.x + tip.y * tip.y <= .14f * .14f
                && transform.InverseTransformPoint(key.transform.position).z < .03f;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            key.selectExited.AddListener(OnKeyReleased);
        }

        protected override void OnDisable()
        {
            key.selectExited.RemoveListener(OnKeyReleased);
            releasedUntil = -1f;
            releaseHint.enabled = false;
            base.OnDisable();
        }

        void OnKeyReleased(SelectExitEventArgs args)
        {
            if (args.isCanceled || args.interactorObject is XRSocketInteractor) return;
            // Remember the release pose before gravity or the hand's throw velocity moves the key.
            releasedUntil = TipInOpening() ? Time.time + .18f : -1f;
        }

        public override void GetValidTargets(List<IXRInteractable> targets)
        {
            base.GetValidTargets(targets);
            if ((hasSelection || Time.time <= releasedUntil) && !targets.Contains(key))
                targets.Add(key);
        }

        public override bool CanHover(IXRHoverInteractable item) =>
            ReferenceEquals(item, key) && base.CanHover(item);

        public override bool CanSelect(IXRSelectInteractable item) =>
            ReferenceEquals(item, key) && (IsSelecting(key) || Time.time <= releasedUntil) && base.CanSelect(item);

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            releasedUntil = -1f;
        }

        void LateUpdate() => releaseHint.enabled = ReadyToRelease;
    }
}
