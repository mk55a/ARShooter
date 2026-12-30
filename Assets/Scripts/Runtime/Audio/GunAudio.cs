using ARShooter.Weapons;
using UnityEngine;

namespace ARShooter.Audio
{
    /// <summary>Plays the held gun's sounds when it fires, reloads or clicks empty. Clips are optional per weapon.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class GunAudio : MonoBehaviour
    {
        [Tooltip("The gun to listen to (GunController).")]
        [SerializeField] private MonoBehaviour _gun;

        [Tooltip("Random pitch change per shot, so rapid fire does not sound like one looped sample.")]
        [SerializeField, Range(0f, 0.3f)] private float _pitchVariation = 0.06f;

        private IGunReadout _readout;
        private AudioSource _source;

        void Awake()
        {
            _source = GetComponent<AudioSource>();
            _readout = _gun as IGunReadout;
            if (_readout != null) return;
            Debug.LogError($"{nameof(GunAudio)}: Gun needs a component that implements IGunReadout (GunController).", this);
            enabled = false;
        }

        void OnEnable()
        {
            if (_readout == null) return;
            _readout.Fired += OnFired;
            _readout.ReloadStarted += OnReload;
            _readout.MagazineEjected += OnReload;
            _readout.MagazineInserted += OnMagazineIn;
            _readout.DryFired += OnDryFire;
        }

        void OnDisable()
        {
            if (_readout == null) return;
            _readout.Fired -= OnFired;
            _readout.ReloadStarted -= OnReload;
            _readout.MagazineEjected -= OnReload;
            _readout.MagazineInserted -= OnMagazineIn;
            _readout.DryFired -= OnDryFire;
        }

        private void OnFired(ShotInfo shot)
        {
            if (shot.Weapon.FireClip == null) return;
            _source.pitch = 1f + Random.Range(-_pitchVariation, _pitchVariation);
            _source.PlayOneShot(shot.Weapon.FireClip);
        }

        private void OnReload() => Play(_readout.Current.ReloadClip);

        private void OnMagazineIn() => Play(_readout.Current.MagazineInClip);

        private void OnDryFire() => Play(_readout.Current.DryFireClip);

        private void Play(AudioClip clip)
        {
            if (clip == null) return;
            _source.pitch = 1f;
            _source.PlayOneShot(clip);
        }

        void OnValidate() => _gun = InterfaceField.Resolve<IGunReadout>(_gun);
    }
}
