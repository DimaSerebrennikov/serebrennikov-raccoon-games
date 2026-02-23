// AutoMergeBoosterView.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\AutoMergeBoosterView.csAutoMergeBoosterView.cs
using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;
namespace Serebrennikov {
    public class AutoMergeBoosterView : MonoBehaviour, IPointerDownHandler {
        AutoMergeService _service;
        [SerializeField] GameObject _blockOverlay;
        bool _locked;
        [Inject]
        void Construct(AutoMergeService service) {
            _service = service;
        }
        public void OnPointerDown(PointerEventData eventData) {
            Run().Forget();
        }
        async UniTaskVoid Run() {
            if (_locked) {
                return;
            }
            _locked = true;
            if (_blockOverlay != null) {
                _blockOverlay.SetActive(true);
            }
            try {
                await _service.StartAsync();
            }
            finally {
                if (_blockOverlay != null) {
                    _blockOverlay.SetActive(false);
                }
                _locked = false;
            }
        }
    }
}
