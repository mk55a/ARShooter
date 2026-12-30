using System;
using ARShooter.Core.Combat;
using ARShooter.Core.Targets;
using ARShooter.Player;
using ARShooter.Shots;
using UnityEngine;

namespace ARShooter.Targets
{
    /// <summary>
    /// The solo opponent: a phone-sized slab in a ring that floats into the room, warns, and shoots at the
    /// player. It is phone-shaped because in the two-player duel you shoot at a phone. It picks open spots in
    /// front of the player, so it never appears inside a wall.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PracticeTarget : MonoBehaviour, IDamageable, IHitSource
    {
        private const int PlaceAttempts = 10;
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [Tooltip("Toughness, rhythm and shot (Tuning/Targets/PracticeTarget).")]
        [SerializeField] private TargetTuning _tuning;

        [Tooltip("How it reacts to a hit (Tuning/Targets/HitFeel).")]
        [SerializeField] private HitFeelTuning _feel;

        [Header("Parts (inside the prefab)")]
        [Tooltip("The part that floats, holds the collider and turns to face the player.")]
        [SerializeField] private Transform _body;

        [Tooltip("The ring that spins.")]
        [SerializeField] private Transform _ring;

        [Tooltip("The shot it fires (child Bolt).")]
        [SerializeField] private EnemyBolt _bolt;

        [Tooltip("Renderers that brighten when it is hit or about to fire.")]
        [SerializeField] private Renderer[] _glowing = new Renderer[0];

        [Tooltip("Resting glow colour.")]
        [SerializeField, ColorUsage(false, true)] private Color _glow = new Color(1.2f, 0.2f, 0.03f);

        [Tooltip("Glow at the moment it fires.")]
        [SerializeField, ColorUsage(false, true)] private Color _glowBright = new Color(1.8f, 1f, 0.55f);

        [Header("Scene")]
        [Tooltip("Component that is the player (PlayerHealth on Player).")]
        [SerializeField] private MonoBehaviour _player;

        [Tooltip("Component that finds real surfaces (ArShotResolver on Player).")]
        [SerializeField] private MonoBehaviour _room;

        [Tooltip("The AR camera, to appear where the player is looking.")]
        [SerializeField] private Transform _phone;

        private IBoltTarget _playerTarget;
        private ISurfaceProbe _surfaces;
        private Health _health;
        private TargetCycle _cycle;
        private MaterialPropertyBlock _block;
        private Vector3 _home;
        private readonly HitKnock _knock = new HitKnock();
        private float _flash;
        private float _time;

        /// <summary>A shot landed on it, including the one that breaks it.</summary>
        public event Action<TargetHit> Struck;

        /// <summary>It fired its own shot, from this point.</summary>
        public event Action<Vector3> Fired;

        /// <summary>Broken by the player, at this point.</summary>
        public event Action<Vector3> Broken;

        /// <summary>Its shot was stopped by the room: point and surface direction.</summary>
        public event Action<Vector3, Vector3> ShotBlocked;

        /// <summary>False if the setup checks failed; it must then stay switched off.</summary>
        public bool IsReady => _cycle != null;

        public bool IsAlive => _cycle != null && _cycle.Phase != TargetPhase.Away && _health.IsAlive;

        void Awake()
        {
            _playerTarget = _player as IBoltTarget;
            _surfaces = _room as ISurfaceProbe;
            if (_tuning == null) { Fail("Tuning is empty: assign Tuning/Targets/PracticeTarget."); return; }
            if (_feel == null) { Fail("Feel is empty: assign Tuning/Targets/HitFeel."); return; }
            if (_body == null || _ring == null || _bolt == null) { Fail("Body, Ring and Bolt must be set (children in the prefab)."); return; }
            if (_playerTarget == null) { Fail("Player needs a component that implements IBoltTarget (PlayerHealth on Player)."); return; }
            if (_surfaces == null) { Fail("Room needs a component that implements ISurfaceProbe (ArShotResolver on Player)."); return; }
            if (_phone == null) { Fail("Phone is empty: drag in XR Origin > Camera Offset > Main Camera."); return; }

            _health = new Health(_tuning.Health);
            _cycle = new TargetCycle(_tuning, Environment.TickCount);
            _block = new MaterialPropertyBlock();
            _body.gameObject.SetActive(false);
            _bolt.Stop();
        }

        void OnEnable()
        {
            if (_bolt != null) _bolt.Blocked += OnBlocked;
        }

        void OnDisable()
        {
            if (_bolt != null) _bolt.Blocked -= OnBlocked;
            if (_cycle == null) return;
            GoAway();
            _bolt.Stop();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _time += dt;
            switch (_cycle.Tick(dt))
            {
                case TargetSignal.Appear:
                    if (TryPlace()) break;
                    GoAway();
                    return;
                case TargetSignal.Fire:
                    _bolt.Launch(_body.position, _playerTarget, _surfaces, _tuning);
                    Fired?.Invoke(_body.position);
                    break;
                case TargetSignal.Leave:
                    GoAway();
                    return;
            }

            if (_cycle.Phase != TargetPhase.Away) Animate(dt);
        }

        public void TakeDamage(float amount, Vector3 point, Vector3 direction)
        {
            if (!IsAlive) return;
            _flash = 1f;
            _knock.Add(direction, _feel.KnockDistance, _feel.KnockLimit);
            bool broke = _health.Damage(amount);
            Vector3 where = _body.position;
            if (broke) GoAway();
            Struck?.Invoke(new TargetHit(point, direction, _health.Fraction));
            if (broke) Broken?.Invoke(where);
        }

        private void GoAway()
        {
            _cycle.SendAway();
            _body.gameObject.SetActive(false);
        }

        private bool TryPlace()
        {
            Vector3 eye = _phone.position;
            Vector3 forward = Vector3.ProjectOnPlane(_phone.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.01f) return false;   // looking straight up or down: no "in front"
            forward.Normalize();

            for (int i = 0; i < PlaceAttempts; i++)
            {
                float angle = UnityEngine.Random.Range(-_tuning.MaxAngle, _tuning.MaxAngle);
                float distance = UnityEngine.Random.Range(_tuning.Distance.x, _tuning.Distance.y);
                Vector3 spot = eye + Quaternion.AngleAxis(angle, Vector3.up) * forward * distance
                    + Vector3.up * UnityEngine.Random.Range(_tuning.Height.x, _tuning.Height.y);
                Vector3 toSpot = spot - eye;
                float length = toSpot.magnitude;
                if (_surfaces.TryFindSurface(new Ray(eye, toSpot / length), length + _tuning.Clearance, out _, out _, out _)) continue;

                _home = spot;
                _flash = 0f;
                _knock.Reset();
                _health.Restore();
                _body.position = spot;
                _body.localScale = Vector3.zero;
                _body.gameObject.SetActive(true);
                return true;
            }

            return false;
        }

        private void Animate(float dt)
        {
            bool warning = _cycle.Phase == TargetPhase.Warning;
            float grown = _cycle.Phase == TargetPhase.Appearing ? _cycle.Progress : 1f;
            grown = 1f - (1f - grown) * (1f - grown);
            _knock.Tick(_feel.KnockReturnRate, dt);
            _body.position = _home + Vector3.up * (Mathf.Sin(_time * 1.7f) * _tuning.Bob) + _knock.Offset;
            _body.localScale = Vector3.one * Mathf.Max(grown, 0.001f);
            _body.rotation = Tilt() * Quaternion.LookRotation(_phone.position - _body.position);
            _ring.Rotate(Vector3.forward, (warning ? _tuning.RingSpinWarning : _tuning.RingSpin) * dt, Space.Self);

            float bright = warning ? _cycle.Progress * _cycle.Progress : 0f;
            Color glow = Color.Lerp(Color.Lerp(_glow, _glowBright, bright), _feel.Flash, _flash);
            _flash *= Mathf.Exp(-_feel.FlashFadeRate * dt);
            // As a vector: a property block would otherwise convert the colour once more and turn the orange red.
            _block.SetVector(EmissionColor, glow);
            for (int i = 0; i < _glowing.Length; i++) _glowing[i].SetPropertyBlock(_block);
        }

        /// <summary>Leans the top away from the shot, as if it were hit above its middle.</summary>
        private Quaternion Tilt()
        {
            Vector3 push = _knock.Offset;
            float share = _feel.KnockLimit > 0f ? push.magnitude / _feel.KnockLimit : 0f;
            return share > 0.001f
                ? Quaternion.AngleAxis(share * _feel.KnockTilt, Vector3.Cross(Vector3.up, push))
                : Quaternion.identity;
        }

        private void OnBlocked(Vector3 point, Vector3 normal) => ShotBlocked?.Invoke(point, normal);

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(PracticeTarget)}: {message}", this);
            enabled = false;
        }

        void OnValidate()
        {
            _player = InterfaceField.Resolve<IBoltTarget>(_player);
            _room = InterfaceField.Resolve<ISurfaceProbe>(_room);
        }
    }
}
