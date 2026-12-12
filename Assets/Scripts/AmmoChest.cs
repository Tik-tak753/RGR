using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace RGR
{
    public sealed class AmmoChest : MonoBehaviour, IXRSelectFilter
    {
        public Transform hinge;
        public ChestKeySocket keySocket;
        public XRGrabInteractable[] rounds;
        public bool Unlocked { get; private set; }
        public bool IsOpen => openAmount >= 1f;
        float openAmount;

        void OnEnable()
        {
            foreach (var round in rounds)
                round.selectFilters.Add(this);
        }
        void OnDisable()
        {
            foreach (var round in rounds)
            {
                if (!round) continue;
                round.selectFilters.Remove(this);
            }
        }
        bool IXRSelectFilter.canProcess => isActiveAndEnabled;
        bool IXRSelectFilter.Process(IXRSelectInteractor hand, IXRSelectInteractable item)
        {
            if (!IsOpen) return false;
            if (!(hand is GameBallSocket)) return true;
            // A nearby muzzle should only pick up a ball once it is outside the chest.
            Vector3 p = transform.InverseTransformPoint(item.transform.position);
            return Mathf.Abs(p.x) > .78f || Mathf.Abs(p.z) > .51f || p.y < 0 || p.y > .90f;
        }
        void FixedUpdate()
        {
            if (IsOpen) return;
            if (!Unlocked)
            {
                if (!keySocket.KeySeated) return;
                Unlocked = true;
            }
            openAmount = Mathf.MoveTowards(openAmount, 1f, Time.fixedDeltaTime / .48f);
            hinge.localRotation = Quaternion.Euler(105f * Mathf.SmoothStep(0,1,openAmount),0,0);
        }
    }
}
