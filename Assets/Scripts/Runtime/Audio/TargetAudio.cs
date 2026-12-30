using ARShooter.Core.Combat;
using ARShooter.Core.Targets;
using ARShooter.Targets;
using UnityEngine;

namespace ARShooter.Audio
{
    /// <summary>
    /// The target's sounds, played from where it is: a tink for every hit that lands, glass when it breaks and its
    /// own shot. Two sources, because changing a source's pitch also bends the sounds it is still playing.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TargetAudio : MonoBehaviour
    {
        [Tooltip("The target to listen to.")]
        [SerializeField] private PracticeTarget _target;

        [Tooltip("Sounds and pitches (Tuning/Targets/HitFeel).")]
        [SerializeField] private HitFeelTuning _feel;

        [Tooltip("Plays the hits; its pitch changes with every hit.")]
        [SerializeField] private AudioSource _hits;

        [Tooltip("Plays the break and the target's own shot, always at normal pitch.")]
        [SerializeField] private AudioSource _voice;

        void Awake()
        {
            if (_target != null && _feel != null && _hits != null && _voice != null) return;
            Debug.LogError($"{nameof(TargetAudio)}: Target, Feel (Tuning/Targets/HitFeel), Hits and Voice must all be set.", this);
            enabled = false;
        }

        void OnEnable()
        {
            if (_target == null) return;
            _target.Struck += OnStruck;
            _target.Fired += OnFired;
        }

        void OnDisable()
        {
            if (_target == null) return;
            _target.Struck -= OnStruck;
            _target.Fired -= OnFired;
        }

        private void OnStruck(TargetHit hit)
        {
            if (hit.Broke)
            {
                Play(_voice, _feel.BreakClip, hit.Point);
                return;
            }

            _hits.pitch = HitPitch.For(hit.HealthLeft, _feel.FirstHitPitch, _feel.LastHitPitch);
            Play(_hits, _feel.HitClip, hit.Point);
        }

        private void OnFired(Vector3 from) => Play(_voice, _feel.TargetFireClip, from);

        private static void Play(AudioSource source, AudioClip clip, Vector3 where)
        {
            if (clip == null) return;
            source.transform.position = where;
            source.PlayOneShot(clip);
        }
    }
}
