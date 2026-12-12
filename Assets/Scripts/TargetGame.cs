using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace RGR
{
    public sealed class TargetGame : MonoBehaviour
    {
        public TargetSelector selector;
        public GameBallSocket socket;
        public XRSimpleInteractable playButton;
        public GripTravel fireHandle;
        public Transform leverPivot;
        public Light flash;
        public XRGrabInteractable restoreToken;
        public Transform animationStart;
        public Transform animatedBall;
        public Transform impactMark;
        public AmmoChest chest;
        public Material scoredMaterial;
        public AudioSource effects;
        public CourtyardEffects courtyardEffects;
        public AudioClip launchSound;
        public AudioClip pointSound;
        public int Shots { get; private set; }
        public int Hits { get; private set; }
        public bool InFlight { get; private set; }
        public string Message { get; private set; } = "Піднесіть кулю до отвору ствола.";
        bool firedOnGrip;
        Vector3 barrelRest;
        float triggerPulse;
        Renderer[] faces;
        Material[] original;
        readonly Dictionary<Collider, int> scoringSurfaces = new Dictionary<Collider, int>();
        // Art-directed drop over a normalized flight in the courtyard.
        readonly AnimationCurve drop = new AnimationCurve(
            new Keyframe(0, 0, 0, 0), new Keyframe(.3f, 1.6f, 10, 10),
            new Keyframe(.65f, 8, 28, 28), new Keyframe(1, 23, 54, 54));

        public const int ArcSamples = 126;
        public Vector3 ArcPoint(Vector3 from, Vector3 direction, int sample)
        {
            float fraction = sample / (float)ArcSamples;
            return from + direction * (50f * fraction) + Vector3.down * drop.Evaluate(fraction);
        }
        public bool SweepArc(Vector3 start, Vector3 chord, out RaycastHit hit)
        {
            return Physics.SphereCast(start, animatedBall.lossyScale.x * .5f, chord.normalized,
                out hit, chord.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }
        public static Vector3 ContactMark(RaycastHit hit) => hit.point + hit.normal * .018f;

        void Awake()
        {
            barrelRest = selector.barrel.localPosition;
            faces = new Renderer[selector.targets.Length];
            original = new Material[faces.Length];
            for (int i = 0; i < faces.Length; i++)
            {
                var board = selector.targets[i].parent;
                faces[i] = board.Find("Target face").GetComponent<Renderer>();
                original[i] = faces[i].sharedMaterial;
                scoringSurfaces.Add(faces[i].GetComponent<Collider>(), i);
                foreach (var ring in new[] { "Middle ring", "Centre" })
                    if (board.Find(ring).TryGetComponent<Collider>(out var surface))
                        scoringSurfaces.Add(surface, i);
            }
            animatedBall.gameObject.SetActive(false);
            impactMark.gameObject.SetActive(false);
        }

        void OnEnable()
        {
            playButton.selectEntered.AddListener(BeginGrip);
            playButton.activated.AddListener(Trigger);
            restoreToken.activated.AddListener(RestoreWithToken);
        }

        void OnDisable()
        {
            playButton.selectEntered.RemoveListener(BeginGrip);
            playButton.activated.RemoveListener(Trigger);
            restoreToken.activated.RemoveListener(RestoreWithToken);
        }

        void BeginGrip(SelectEnterEventArgs args) => firedOnGrip = false;
        void Trigger(ActivateEventArgs args)
        {
            if (!playButton.isSelected) return;
            triggerPulse = 1;
            Play();
        }
        void Update()
        {
            var pull = Mathf.Clamp01(Vector3.Dot(fireHandle.Offset, -leverPivot.parent.forward) / .16f);
            triggerPulse = Mathf.MoveTowards(triggerPulse, 0, 5f * Time.deltaTime);
            leverPivot.localRotation = Quaternion.Euler(-38f * Mathf.Max(triggerPulse, pull), 0, 0);
            if (pull >= .93f) Play();
        }
        void Play()
        {
            if (InFlight || firedOnGrip) return;
            firedOnGrip = true;
            var ball = socket.LoadedBall;
            if (!ball) { Message = "Піднесіть кулю до отвору ствола."; return; }
            if (!socket.Ready) { Message = "Зачекайте, доки засвітиться обідок."; return; }
            InFlight = true;
            Shots++;
            impactMark.gameObject.SetActive(false);
            ball.gameObject.SetActive(false);
            if (courtyardEffects) courtyardEffects.PlayShot(animationStart.position, selector.barrel.rotation, launchSound);
            else effects.PlayOneShot(launchSound);
            StartCoroutine(Animate(ball));
        }

        IEnumerator Animate(PrototypeProp ball)
        {
            Vector3 from = animationStart.position;
            Vector3 direction = selector.barrel.forward;
            Message = "Куля в польоті.";
            animatedBall.position = from;
            animatedBall.gameObject.SetActive(true);
            const float duration = 2.1f;
            int struck = -1;
            bool touchedSurface = false;
            int sample = 0;
            Vector3 start = from;
            for (float time = 0; sample < ArcSamples && !touchedSurface;)
            {
                time = Mathf.Min(time + Time.deltaTime, duration);
                float playhead = (time / duration) * ArcSamples;
                // Sweep the same short chords at every render rate, including frames spanning several chords.
                while (sample < ArcSamples && playhead > sample)
                {
                    Vector3 end = ArcPoint(from, direction, sample + 1);
                    Vector3 chord = end - start;
                    float progress = Mathf.Min(1f, playhead - sample);
                    if (SweepArc(start, chord, out var hit) && hit.distance <= progress * chord.magnitude)
                    {
                        touchedSurface = true;
                        animatedBall.position = start + chord.normalized * hit.distance;
                        impactMark.position = ContactMark(hit);
                        impactMark.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                        impactMark.gameObject.SetActive(true);
                        if (scoringSurfaces.TryGetValue(hit.collider, out var index)) struck = index;
                        break;
                    }
                    animatedBall.position = Vector3.Lerp(start, end, progress);
                    if (progress < 1f) break;
                    start = end;
                    sample++;
                }
                float recoil = Mathf.Min(time / .055f, 1) * (1 - Mathf.SmoothStep(0, 1, time / .30f));
                selector.barrel.localPosition = barrelRest - selector.barrel.localRotation * Vector3.forward * (.12f * recoil);
                flash.enabled = time < .09f;
                yield return null;
            }
            flash.enabled = false;
            selector.barrel.localPosition = barrelRest;
            if (touchedSurface) yield return new WaitForSeconds(.16f);
            animatedBall.gameObject.SetActive(false);
            if (!chest)
            {
                ball.ReturnHome();
                ball.gameObject.SetActive(true);
            }
            InFlight = false;
            if (struck < 0)
            {
                Message = "Промах. Спробуйте інший напрямок або нахил.";
                yield break;
            }
            if (faces[struck].sharedMaterial == scoredMaterial)
            {
                Message = "Цю мішень уже зараховано.";
                yield break;
            }
            faces[struck].sharedMaterial = scoredMaterial;
            Hits++;
            effects.PlayOneShot(pointSound);
            bool cleared = System.Array.TrueForAll(faces, face => face.sharedMaterial == scoredMaterial);
            Message = cleared ? "Усі мішені вражено! Відновіть їх для нового кола."
                              : "Влучання! Оберіть наступну мішень.";
        }

        void RestoreWithToken(ActivateEventArgs args) => RestoreTargets();
        public void RestoreTargets()
        {
            for (int i = 0; i < faces.Length; i++) faces[i].sharedMaterial = original[i];
            Message = "Мішені відновлено.";
        }
    }
}
