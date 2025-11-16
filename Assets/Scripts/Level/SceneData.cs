using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SceneData
{
   [SerializeField] private Object _sceneAsset;
   
   [SerializeField] private string _sceneName;
   public string SceneName => _sceneName;
   
   //Example usage
   //SceneData myScene;
   //string sceneName = myScene;   // no .SceneName needed
   public static implicit operator string(SceneData sceneData)
   {
      return sceneData.SceneName;
   }
}