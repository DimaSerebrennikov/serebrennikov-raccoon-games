using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class FocusService : MonoBehaviour {
        [SerializeField] GameObject _playerPrefab;
        [SerializeField] Transform _spawnPoint;
        [SerializeField] float _spawnDelaySeconds = 0.15f;
        [SerializeField] float _target = 0.5f;
        public GameObject Focused { get; set; }
        float _time;
        DiContainer _container;
        IFocusCreation _focusCreation;
        [Inject] void Construct(DiContainer container, IFocusCreation focusCreation) {
            _container = container;
            _focusCreation = focusCreation;
        }
        void Start() {
            Create();
        }
        void Update() {
            if (Focused != null) return;
            _time += Time.deltaTime;
            if (_time > _target) {
                Create();
                _time = 0f;
            }
        }
        void Create() {
            Vector3 adjustedPosition = _spawnPoint.position + Vector3.up * (_playerPrefab.transform.localScale.y / 2f);
            Focused = _container.InstantiatePrefab(_playerPrefab, adjustedPosition, Quaternion.identity, null);
            _focusCreation.OnCreation(Focused);
        }
    }
}
