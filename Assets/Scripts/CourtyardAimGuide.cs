using UnityEngine;

namespace RGR
{
    public sealed class CourtyardAimGuide : MonoBehaviour
    {
        public TargetGame game;
        public GripTravel grip;
        public LineRenderer beam;
        public Transform tip;
        readonly Vector3[] points = new Vector3[TargetGame.ArcSamples + 1];

        void LateUpdate()
        {
            bool visible = grip.Held && !game.InFlight;
            beam.enabled = visible;
            bool contact = false;
            if (visible)
            {
                Vector3 from = game.animationStart.position;
                Vector3 direction = game.selector.barrel.forward;
                points[0] = from;
                int count = 1;
                for (int i = 1; i <= TargetGame.ArcSamples; i++)
                {
                    Vector3 end = game.ArcPoint(from, direction, i);
                    Vector3 start = points[count - 1];
                    Vector3 chord = end - start;
                    if (game.SweepArc(start, chord, out var hit))
                    {
                        points[count++] = start + chord.normalized * hit.distance;
                        tip.position = TargetGame.ContactMark(hit);
                        contact = true;
                        break;
                    }
                    points[count++] = end;
                }
                beam.positionCount = count;
                beam.SetPositions(points);
            }
            if (tip.gameObject.activeSelf != contact) tip.gameObject.SetActive(contact);
        }

        void OnDisable()
        {
            if (beam) beam.enabled = false;
            if (tip) tip.gameObject.SetActive(false);
        }
    }
}
