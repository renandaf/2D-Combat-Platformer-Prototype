using UnityEngine;

[ExecuteInEditMode]
public class ParallaxController : MonoBehaviour
{
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");
    [SerializeField] private Transform _mainCamera;
    private Vector3 _cameraStartPosition;
    private float _distance;

    private GameObject[] _backgroundLayers;
    private Material[] _backgroundMaterials;
    private float[] _backgroundSpeeds;

    [SerializeField, Range(0.01f, 0.05f)] private float _parallaxControllerSpeed;

    private float _farthestBackground;
    
    [SerializeField] private bool _autoAssignSpeed;

    private void Start()
    {
        _cameraStartPosition = _mainCamera.position;

        int backCount = transform.childCount;
        _backgroundMaterials = new Material[backCount];
        _backgroundSpeeds = new float[backCount];
        _backgroundLayers = new GameObject[backCount];

        for (int i = 0; i < backCount; i++)
        {
            _backgroundLayers[i] = transform.GetChild(i).gameObject;
            _backgroundMaterials[i] = _backgroundLayers[i].GetComponent<Renderer>().sharedMaterial;
            if(!_autoAssignSpeed) _backgroundSpeeds[i] = _backgroundLayers[i].GetComponent<Parallax>().GetSpeed();
        }

        if(_autoAssignSpeed) BackSpeedCalculate(backCount);
        
        SetLayers();
    }
    
    private void SetLayers()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Parallax layer = transform.GetChild(i).GetComponent<Parallax>();
 
            if (layer != null)
            {
                layer.name = "Layer-" + i;
            }
        }
    }
    
    private void BackSpeedCalculate(int backCount)
    {
        for (int i = 0; i < backCount; i++)
        {
            if (_backgroundLayers[i].transform.position.z - _mainCamera.position.z > _farthestBackground)
            {
                _farthestBackground = _backgroundLayers[i].transform.position.z - _mainCamera.position.z;
            }
        }

        for (int i = 0; i < backCount; i++)
        {
            _backgroundSpeeds[i] = 1 - (_backgroundLayers[i].transform.position.z - _mainCamera.position.z) / _farthestBackground;

        }
    }

    private void LateUpdate()
    {
        _distance = _mainCamera.position.x - _cameraStartPosition.x;
        transform.position = new Vector3(_mainCamera.position.x, transform.position.y, 0);
        for (int i = 0; i < _backgroundLayers.Length; i++)
        {
            float speed = _backgroundSpeeds[i] * _parallaxControllerSpeed;
            _backgroundMaterials[i].SetTextureOffset(MainTex, new Vector2(_distance, 0) * speed);
        }
    }
}