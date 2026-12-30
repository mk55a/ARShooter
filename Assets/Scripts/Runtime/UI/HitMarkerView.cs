using ARShooter.Core.Targets;
using ARShooter.Targets;
using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>Shows the <see cref="HitMarker"/> on the HUD whenever a shot lands, and lets it fade.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class HitMarkerView : MonoBehaviour
    {
        [Tooltip("Component that tells when shots land (PracticeTarget).")]
        [SerializeField] private MonoBehaviour _target;

        [Tooltip("How long the marker shows (Tuning/Targets/HitFeel).")]
        [SerializeField] private HitFeelTuning _feel;

        private IHitSource _hits;
        private HitMarker _marker;
        private float _left;
        private float _length;
        private bool _broke;

        void Awake()
        {
            _hits = _target as IHitSource;
            if (_hits == null) { Fail("Target needs a component that implements IHitSource (PracticeTarget)."); return; }
            if (_feel == null) Fail("Feel is empty: assign Tuning/Targets/HitFeel.");
        }

        void OnEnable()
        {
            if (!enabled || _hits == null) return;
            _marker = GetComponent<UIDocument>().rootVisualElement.Q<HitMarker>("hit-marker");
            if (_marker == null) { Fail("Hud.uxml has no HitMarker called hit-marker. Assign UI/Hud/Hud.uxml."); return; }
            _hits.Struck += OnStruck;
        }

        void OnDisable()
        {
            if (_hits != null) _hits.Struck -= OnStruck;
        }

        private void OnStruck(TargetHit hit)
        {
            _broke = hit.Broke;
            _length = _broke ? _feel.MarkerBreakSeconds : _feel.MarkerSeconds;
            _left = _length;
        }

        // After the shots of this frame, so the marker appears on the same frame as the hit.
        void LateUpdate()
        {
            _marker.Show(_length > 0f ? Mathf.Max(_left / _length, 0f) : 0f, _broke);
            _left -= Time.deltaTime;
        }

        private void Fail(string message)
        {
            Debug.LogError($"{nameof(HitMarkerView)}: {message}", this);
            enabled = false;
        }

        void OnValidate() => _target = InterfaceField.Resolve<IHitSource>(_target);
    }
}
