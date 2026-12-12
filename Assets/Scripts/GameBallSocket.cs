using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace RGR
{
    public sealed class GameBallSocket : XRSocketInteractor, IXRSelectFilter
    {
        public Renderer indicator;
        public Material emptyMaterial, readyMaterial;
        public AudioSource speaker;
        public AudioClip seatingSound;
        public XRGrabInteractable gameBall;
        public XRGrabInteractable[] extraBalls = System.Array.Empty<XRGrabInteractable>();
        readonly List<XRGrabInteractable> balls = new List<XRGrabInteractable>();
        XRGrabInteractable released;
        public PrototypeProp LoadedBall => hasSelection ? interactablesSelected[0].transform.GetComponent<PrototypeProp>() : null;
        public bool Ready { get; private set; }
        public bool InReach
        {
            get
            {
                if (hasSelection) return false;
                foreach (var ball in balls)
                    if (ball.isSelected && InMouth(ball.transform.position)) return true;
                return false;
            }
        }

        Vector3 entry, capture;
        float time;
        float releaseDeadline = -1f;
        bool highlighted;
        MaterialPropertyBlock highlight;
        const float SeatTime = .54f;

        protected override void Awake()
        {
            base.Awake();
            balls.Add(gameBall);
            foreach (var ball in extraBalls)
                if (ball && !balls.Contains(ball)) balls.Add(ball);
            entry = attachTransform.localPosition;
            highlight = new MaterialPropertyBlock();
            var amber = new Color(1f,.65f,.12f);
            highlight.SetColor("_BaseColor",amber);
            highlight.SetColor("_Color",amber);
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            foreach (var ball in balls)
            {
                ball.selectExited.AddListener(OnBallReleased);
                ball.selectFilters.Add(this);
            }
        }
        protected override void OnDisable()
        {
            foreach (var ball in balls)
            {
                ball.selectExited.RemoveListener(OnBallReleased);
                ball.selectFilters.Remove(this);
            }
            released = null;
            releaseDeadline = -1f;
            base.OnDisable();
        }
        bool InMouth(Vector3 world)
        {
            var p = transform.InverseTransformPoint(world);
            return p.z >= -.10f && p.z <= .58f && p.x*p.x+p.y*p.y <= .36f*.36f;
        }
        bool Pending => released && released.isActiveAndEnabled && Time.time <= releaseDeadline;
        bool Eligible(IXRInteractable item)
        {
            if (hasSelection) return ReferenceEquals(item, interactablesSelected[0]);
            if (Pending) return ReferenceEquals(item, released);
            return item is XRGrabInteractable ball && balls.Contains(ball) && InMouth(ball.transform.position);
        }

        void OnBallReleased(SelectExitEventArgs args)
        {
            if (hasSelection || Pending || args.isCanceled || ReferenceEquals(args.interactorObject,this)) return;
            var ball = (XRGrabInteractable)args.interactableObject;
            if (!InMouth(ball.transform.position)) return;
            // Remember where the hand opened even if release velocity carries the ball past the rim on the next physics tick.
            released = ball;
            releaseDeadline = Time.time + .16f;
        }
        public override void GetValidTargets(List<IXRInteractable> targets)
        {
            base.GetValidTargets(targets);
            IXRInteractable retained = hasSelection ? interactablesSelected[0] : Pending ? released : null;
            if (retained != null && !targets.Contains(retained)) targets.Add(retained);
        }
        bool IXRSelectFilter.canProcess => isActiveAndEnabled;
        bool IXRSelectFilter.Process(IXRSelectInteractor hand, IXRSelectInteractable item)
        {
            if (ReferenceEquals(hand,this)) return true;
            if (hasSelection) return !ReferenceEquals(item, interactablesSelected[0]);
            return !Pending || !ReferenceEquals(item, released);
        }
        public override bool CanHover(IXRHoverInteractable item) => Eligible(item) && base.CanHover(item);
        public override bool CanSelect(IXRSelectInteractable item) => Eligible(item) && base.CanSelect(item);

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);
            capture = transform.InverseTransformPoint(args.interactableObject.transform.position);
            attachTransform.localPosition = capture;
            releaseDeadline = -1f;
            time = 0;
            Ready = false;
        }
        void LateUpdate()
        {
            bool near = InReach;
            if (highlighted != near)
            {
                indicator.SetPropertyBlock(near ? highlight : null);
                highlighted = near;
            }
            if (!hasSelection || Ready) return;
            time += Time.deltaTime;
            // Ease to the centre in front of the rim before continuing down the bore.
            var t = Mathf.Clamp01(time / SeatTime);
            var lip = new Vector3(0,0,Mathf.Max(entry.z, capture.z));
            attachTransform.localPosition = t < .38f
                ? Vector3.Lerp(capture,lip,Mathf.SmoothStep(0,1,t/.38f))
                : Vector3.Lerp(lip,entry + Vector3.back*.69f,Mathf.SmoothStep(0,1,(t-.38f)/.62f));
            if (time < SeatTime) return;
            Ready = true;
            indicator.sharedMaterial = readyMaterial;
            speaker.PlayOneShot(seatingSound);
        }
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            Ready = false;
            time = 0;
            releaseDeadline = -1f;
            if (attachTransform) attachTransform.localPosition = entry;
            if (indicator) indicator.sharedMaterial = emptyMaterial;
        }
    }
}
