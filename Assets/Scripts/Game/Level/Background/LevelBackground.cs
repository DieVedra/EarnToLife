using NaughtyAttributes;
using R3;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.Serialization;

public class LevelBackground : MonoBehaviour
{
    private const float _fullWidthMultiplier = 2f;
    private const float _skyCoverageMultiplier = 1.05f;
    private const string _cloudUvProperty = "_CloudUV";

    [SerializeField, HorizontalLine(color: EColor.Green)] private Transform _cameraTransform;
    [SerializeField] private Camera _renderCamera;

    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _skyTransform;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _skyTopBorderPoint;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _skyDownBorderPoint;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _cloudTopBorderPoint;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _cloudDownBorderPoint;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _pointBorderLevelTop;
    [SerializeField, BoxGroup("ParallaxY Settings")] private Transform _pointBorderLevelDown;

    [SerializeField, BoxGroup("Cloud Settings")] private SpriteRenderer _cloudRenderer;
    [SerializeField, BoxGroup("Cloud Settings")] private float _cloudWindSpeed = 0.5f;
    [FormerlySerializedAs("_cloudCarParallax")]
    [SerializeField, BoxGroup("Cloud Settings"), Range(0f, 1f)] private float _cloudCameraParallax = 0.04f;

    [SerializeField, BoxGroup("Street Background")] private Transform _streetGroup;
    [SerializeField, BoxGroup("Far Background")] private SpriteRenderer _farPanorama;
    [SerializeField, BoxGroup("Far Background")] private Transform _farStart;
    [SerializeField, BoxGroup("Far Background")] private Transform _farEnd;

    [SerializeField, Expandable] private LevelBackgroundSpriteProvider _levelBackgroundSpriteProvider;

    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();
    private GameOverSignal _gameOverSignal;
    private GamePause _gamePause;
    private Transform _cloudTransform;
    private MaterialPropertyBlock _cloudProperties;
    private float _streetOriginX;
    private float _streetWidth;
    private int _streetIndex = int.MinValue;
    private FarBackgroundParallax _farParallax;
    private int _cloudUvId;
    private Vector2 _skySpriteSize;
    private float _cloudTileWidth;
    private float _cameraStartX;
    private float _windOffset;

    [Inject]
    private void Construct(GamePause gamePause, GameOverSignal gameOverSignal)
    {
        _gamePause = gamePause;
        _gameOverSignal = gameOverSignal;
        if (_streetGroup != null)
        {
            _streetGroup.SetParent(transform.parent, true);
            _streetOriginX = _streetGroup.GetChild(0).position.x;
            _streetWidth = _streetGroup.GetChild(1).position.x - _streetOriginX;
            UpdateStreet();
        }
        transform.SetParent(_cameraTransform);
        Sprite skySprite = _levelBackgroundSpriteProvider.SkyGradient;
        _skyTransform.GetComponent<SpriteRenderer>().sprite = skySprite;
        _skySpriteSize = skySprite.bounds.size;
        FitSkyToViewport();

        _cloudTransform = _cloudRenderer.transform;
        _cloudTileWidth = _cloudRenderer.sprite.bounds.size.x;
        _cloudProperties = new MaterialPropertyBlock();
        _cloudUvId = Shader.PropertyToID(_cloudUvProperty);
        _cloudRenderer.GetPropertyBlock(_cloudProperties);
        _cameraStartX = _renderCamera.transform.position.x;
        UpdateCloudUV(0f, 0f);

        if (_farPanorama != null && _farStart != null && _farEnd != null)
        {
            _farParallax = new FarBackgroundParallax(_farPanorama, _renderCamera, _farStart, _farEnd);
            _farParallax.UpdatePosition();
        }

        _gameOverSignal.OnGameOver += StopUpdating;
        Observable.EveryUpdate(UnityFrameProvider.PostLateUpdate)
            .TakeWhile(_ => this != null && _cameraTransform != null && _renderCamera != null)
            .Subscribe(_ => UpdateBackground())
            .AddTo(_subscriptions);
    }

    private void UpdateBackground()
    {
        FitSkyToViewport();
        float cameraTravel = _renderCamera.transform.position.x - _cameraStartX;
        UpdateStreet();
        _farParallax?.UpdatePosition();
        if (_gamePause.IsPause)
        {
            return;
        }

        float height = Mathf.InverseLerp(_pointBorderLevelDown.position.y, _pointBorderLevelTop.position.y, transform.position.y);
        SetLocalHeight(_skyTransform, Mathf.Lerp(_skyTopBorderPoint.localPosition.y, _skyDownBorderPoint.localPosition.y, height));
        SetLocalHeight(_cloudTransform, Mathf.Lerp(_cloudTopBorderPoint.localPosition.y, _cloudDownBorderPoint.localPosition.y, height));
        UpdateCloudUV(Time.deltaTime, cameraTravel);
    }

    private void UpdateStreet()
    {
        if (_streetWidth <= 0f)
        {
            return;
        }

        int center = Mathf.FloorToInt((_renderCamera.transform.position.x - _streetOriginX) / _streetWidth);
        if (center == _streetIndex)
        {
            return;
        }

        _streetIndex = center;
        int count = _streetGroup.childCount;
        int first = center - 1;
        for (int offset = 0; offset < count; offset++)
        {
            int slot = first + offset;
            int index = (slot % count + count) % count;
            Transform section = _streetGroup.GetChild(index);
            Vector3 position = section.position;
            position.x = _streetOriginX + slot * _streetWidth;
            section.position = position;
        }
    }

    private void FitSkyToViewport()
    {
        Transform view = _renderCamera.transform;
        Transform parent = _skyTransform.parent;
        Vector3 position = _skyTransform.localPosition;
        Vector3 centerOffset = _skyTransform.position - view.position;
        float offsetX = Mathf.Abs(Vector3.Dot(centerOffset, view.right));

        position.y = _skyTopBorderPoint.localPosition.y;
        float topOffset = Vector3.Dot(parent.TransformPoint(position) - view.position, view.up);
        position.y = _skyDownBorderPoint.localPosition.y;
        float bottomOffset = Vector3.Dot(parent.TransformPoint(position) - view.position, view.up);
        float offsetY = Mathf.Max(Mathf.Abs(topOffset), Mathf.Abs(bottomOffset));

        float viewHalfHeight = _renderCamera.orthographicSize * _skyCoverageMultiplier;
        float requiredWidth = (viewHalfHeight * _renderCamera.aspect + offsetX) * _fullWidthMultiplier;
        float requiredHeight = (viewHalfHeight + offsetY) * _fullWidthMultiplier;
        Vector3 parentScale = parent.lossyScale;
        Vector3 scale = _skyTransform.localScale;
        float scaleX = requiredWidth / (_skySpriteSize.x * Mathf.Abs(parentScale.x));
        float scaleY = requiredHeight / (_skySpriteSize.y * Mathf.Abs(parentScale.y));

        if (!Mathf.Approximately(scale.x, scaleX) || !Mathf.Approximately(scale.y, scaleY))
        {
            _skyTransform.localScale = new Vector3(scaleX, scaleY, scale.z);
        }
    }

    private void UpdateCloudUV(float deltaTime, float cameraTravel)
    {
        float worldTileWidth = _cloudTileWidth * Mathf.Abs(_cloudTransform.parent.lossyScale.x);
        float viewportWidth = _renderCamera.orthographicSize * _renderCamera.aspect * _fullWidthMultiplier;
        Transform view = _renderCamera.transform;
        float centerOffset = Vector3.Dot(_cloudTransform.position - view.position, view.right);
        float tileCount = Mathf.Max(1f, (viewportWidth + Mathf.Abs(centerOffset) * _fullWidthMultiplier) / worldTileWidth);
        Vector3 scale = _cloudTransform.localScale;
        if (scale.x != tileCount)
        {
            scale.x = tileCount;
            _cloudTransform.localScale = scale;
        }

        float cameraOffset = cameraTravel * _cloudCameraParallax / worldTileWidth;

        _windOffset = Mathf.Repeat(_windOffset + _cloudWindSpeed * deltaTime / worldTileWidth, 1f);
        // Keep the cloud pattern anchored to the render camera while Cinemachine settles.
        float viewOffset = centerOffset / worldTileWidth;
        float offset = Mathf.Repeat(cameraOffset - _windOffset + viewOffset, 1f);
        _cloudProperties.SetVector(_cloudUvId, new Vector4(offset, tileCount, 0f, 0f));
        _cloudRenderer.SetPropertyBlock(_cloudProperties);
    }

    private void SetLocalHeight(Transform target, float height)
    {
        Vector3 position = target.localPosition;
        if (position.y != height)
        {
            position.y = height;
            target.localPosition = position;
        }
    }

    private void StopUpdating()
    {
        _subscriptions.Clear();
    }

    private void OnDestroy()
    {
        if (_gameOverSignal != null)
        {
            _gameOverSignal.OnGameOver -= StopUpdating;
        }

        _subscriptions.Dispose();
    }
}
