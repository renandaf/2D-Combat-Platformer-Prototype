using System.Collections.Generic;
using Cinemachine;
using MEC;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwapManager: Singleton<SceneSwapManager>
{
    [Header("Scene Data")]
    [SerializeField] private SceneData _initialScene;
    [SerializeField] private  List<SceneData> _sceneDataOrder = new List<SceneData>();
    
    [Header("Camera Data")]
    [SerializeField] private CinemachineConfiner2D _cameraConfiner;
    
    public SceneData CurrentScene{ get; private set;}
    
    private int _currentIndex;
    
    private SceneData _prevScene;
    private SceneData _nextScene;

    private void Start()
    {
        InitialLoad();
    }

    public void Reset()
    {
        if (_prevScene != null)
        {
            if (SceneManager.GetSceneByName(_prevScene).isLoaded)
            {
                SceneManager.UnloadSceneAsync(_prevScene);
            }
        }
        if (CurrentScene != null)
        {
            if (SceneManager.GetSceneByName(CurrentScene).isLoaded)
            {
                SceneManager.UnloadSceneAsync(CurrentScene);
            }
        }
        if (_nextScene != null)
        {
            if (SceneManager.GetSceneByName(_nextScene).isLoaded)
            {
                SceneManager.UnloadSceneAsync(_nextScene);
            }
        }
        _prevScene = null;
        _nextScene = null;
        
        InitialLoad();
    }

    private void InitialLoad()
    {
        int temp = _sceneDataOrder.FindIndex(x => x.SceneName == _initialScene.SceneName);
        if(temp == -1) return; 
        
        _currentIndex = temp;
        CurrentScene = _sceneDataOrder[_currentIndex];
     
        if (_currentIndex >= 0)
        {
            if (_currentIndex != 0)
            {
                _prevScene =  _sceneDataOrder[_currentIndex - 1];
            }
            if (!(_currentIndex + 1 >= _sceneDataOrder.Count))
            {
                _nextScene =  _sceneDataOrder[_currentIndex + 1];
            }
        }

        if (!SceneManager.GetSceneByName(CurrentScene).isLoaded)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(CurrentScene,LoadSceneMode.Additive);
            Timing.RunCoroutine(SetConfinerCoroutine(operation));
        }
        else
        {
            SetCameraConfiner(CurrentScene);
        }
        
        if (_nextScene != null)
        {
            if (!SceneManager.GetSceneByName(_nextScene).isLoaded)
            {
                SceneManager.LoadSceneAsync(_nextScene,LoadSceneMode.Additive);
            }
           
        }
        if (_prevScene != null)
        {
            if (!SceneManager.GetSceneByName(_prevScene).isLoaded)
            {
                SceneManager.LoadSceneAsync(_prevScene, LoadSceneMode.Additive);
            }
        }
    }

    IEnumerator<float> SetConfinerCoroutine(AsyncOperation op)
    {
        yield return Timing.WaitUntilDone(op);
        SetCameraConfiner(CurrentScene);
    }
    
    private void SetCameraConfiner(SceneData scene)
    {
        Scene currentScene = SceneManager.GetSceneByName(scene);
        GameObject[] roots = currentScene.GetRootGameObjects();
        foreach (GameObject go in roots)
        {
            ConfinerData confinerComponent = go.GetComponentInChildren<ConfinerData>();
            if (confinerComponent != null)
            {
                _cameraConfiner.m_BoundingShape2D = confinerComponent.Confiner;
            }
        }
    }

    public void NextScene()
    {
        if (_currentIndex + 1 >= _sceneDataOrder.Count) return;
        if(_prevScene != null) SceneManager.UnloadSceneAsync(_prevScene);
        
        _currentIndex++;

        _prevScene = CurrentScene;
        CurrentScene = _nextScene;
        if (_currentIndex + 1 >= _sceneDataOrder.Count)
        {
            _nextScene =  null;
        }
        else
        {
            _nextScene = _sceneDataOrder[_currentIndex + 1];
        }
        
        if (!SceneManager.GetSceneByName(CurrentScene).isLoaded)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(CurrentScene,LoadSceneMode.Additive);
            Timing.RunCoroutine(SetConfinerCoroutine(operation));
        }
        else
        {
            SetCameraConfiner(CurrentScene);
        }
        
        if (_nextScene != null)
        {
            if (!SceneManager.GetSceneByName(_nextScene).isLoaded)
            {
                SceneManager.LoadSceneAsync(_nextScene,LoadSceneMode.Additive);
            }
           
        }
    }
    
    public void PrevScene()
    {
        if (_currentIndex == 0) return;
        if(_nextScene != null) SceneManager.UnloadSceneAsync(_nextScene);
        
        _currentIndex--;
        
        _nextScene = CurrentScene;
        CurrentScene = _prevScene;
        if (_currentIndex  == 0)
        {
            _prevScene =  null;
        }
        else
        {
            _prevScene = _sceneDataOrder[_currentIndex - 1];
        }
        
        if (!SceneManager.GetSceneByName(CurrentScene).isLoaded)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(CurrentScene,LoadSceneMode.Additive);
            Timing.RunCoroutine(SetConfinerCoroutine(operation));
        }
        else
        {
            SetCameraConfiner(CurrentScene);
        }
        
        if (_prevScene != null)
        {
            if (!SceneManager.GetSceneByName(_prevScene).isLoaded)
            {
                SceneManager.LoadSceneAsync(_prevScene, LoadSceneMode.Additive);
            }
        }
    }
}
