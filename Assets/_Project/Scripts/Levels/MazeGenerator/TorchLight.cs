using UnityEngine;

public class TorchLight : MonoBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private float _baseIntensity = 2f;
    [SerializeField] private float _flickerAmount = 0.2f;
    [SerializeField] private float _flickerSpeed = 6f;

    [Header("Culling")]
    [SerializeField] private bool _enableCulling = true;
    [SerializeField] private float _cullDistance = 16f;
    [SerializeField] private float _checkInterval = 0.25f;

    private float _seed;
    private float _timer;
    private Camera _cam;

    private void Awake()
    {
        if (_light == null) _light = GetComponentInChildren<Light>();
        _seed = Random.value * 100f;
        _timer = Random.value * _checkInterval; 
        if (_light != null) _light.enabled = true; 
    }

    private Camera FindCamera()
    {
        if (_cam != null && _cam.isActiveAndEnabled) return _cam;
        _cam = Camera.main;
        if (_cam == null) _cam = FindAnyObjectByType<Camera>();
        return _cam;
    }

    private void Update()
    {
        if (_light == null) return;

        if (_enableCulling)
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = _checkInterval;
                var cam = FindCamera();
                if (cam == null)
                {
                    _light.enabled = true; // fail-safe: don't turn off if no camera
                }
                else
                {
                    float sqrDist = (cam.transform.position - transform.position).sqrMagnitude;
                    _light.enabled = sqrDist < _cullDistance * _cullDistance;
                }
            }
            if (!_light.enabled) return;
        }

        float n = Mathf.PerlinNoise(_seed, Time.time * _flickerSpeed);
        _light.intensity = _baseIntensity * (1f - _flickerAmount + n * _flickerAmount * 2f);
    }
}