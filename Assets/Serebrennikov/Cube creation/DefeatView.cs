using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Serebrennikov {
    public class DefeatView : MonoBehaviour, IDefeat {
        [SerializeField] GameObject _window;
        [SerializeField] Button _button;
        void Start() {
            Application.targetFrameRate = 60;
            Time.timeScale = 1f;
            _button.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
        }
        public void Defeat() {
            _window.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
