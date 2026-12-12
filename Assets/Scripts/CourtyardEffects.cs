using System.Collections;
using UnityEngine;

namespace RGR
{
    public sealed class CourtyardEffects : MonoBehaviour
    {
        public TargetGame game;
        public ParticleSystem muzzleSmoke, targetFlecks;
        public AudioSource shotSpeaker;
        int hits;

        public void PlayShot(Vector3 origin, Quaternion rotation, AudioClip sound)
        {
            muzzleSmoke.transform.SetPositionAndRotation(origin, rotation);
            shotSpeaker.PlayOneShot(sound);
            muzzleSmoke.Emit(26);
            StartCoroutine(EmitAfterPuff());
        }

        IEnumerator EmitAfterPuff()
        {
            yield return new WaitForSeconds(.09f);
            var wisps = new ParticleSystem.EmitParams
            {
                startSize = 1.05f,
                startLifetime = 2.4f,
                applyShapeToPosition = true
            };
            muzzleSmoke.Emit(wisps, 12);
        }

        void LateUpdate()
        {
            if (hits != game.Hits)
            {
                hits = game.Hits;
                targetFlecks.transform.SetPositionAndRotation(game.impactMark.position, Quaternion.LookRotation(game.impactMark.up));
                targetFlecks.Emit(12);
            }
        }
    }
}
