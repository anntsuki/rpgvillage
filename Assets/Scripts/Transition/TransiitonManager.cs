using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MFarm.Transition
{
    public class TransiitonManager : MonoBehaviour
    {
        public string startSceneName = String.Empty;


        private void OnEnable()
        {
            EventHandler.TransitionEvent += OnTransitionEvent;
        }

        private void OnDisable()
        {
            EventHandler.TransitionEvent -= OnTransitionEvent;
        }

        private void OnTransitionEvent(string sceneToGo, Vector3 positionToGo)
        {
            StartCoroutine(Transition(sceneToGo, positionToGo));
        }

        private void Start()
        {
            StartCoroutine(LoadSceneSetActive(startSceneName));

        }

        /// <summary>
        /// 到传送点传送到另一个场景地图
        /// </summary>
        /// <param name="sceneName">要加载的场景地图名称</param>
        /// <param name="targetPosition">传送点坐标</param>
        /// <returns></returns>
        private IEnumerator Transition(string sceneName, Vector3 targetPosition)
        {
            EventHandler.CallBeforeSceneLoadEvent();
            
            yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
            
            // 移动人物坐标
            EventHandler.CallMoveToPosition(targetPosition);
            
            yield return LoadSceneSetActive(sceneName);
            
            EventHandler.CallAfterSceneLoadEvent();
        }

        /// <summary>
        /// 加载场景并设置为激活
        /// </summary>
        /// <param name="sceneName">场景名</param>
        /// <returns></returns>
        private IEnumerator LoadSceneSetActive(String sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

            Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);

            SceneManager.SetActiveScene(newScene);
        }
    }
}
