// MovingController.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\MovingController.csMovingController.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
namespace Serebrennikov {
    public class MovingController : MonoBehaviour {
        [SerializeField] InputActionReference _castAction;
        [SerializeField] InputActionReference _pointerPosAction;
        [SerializeField] FocusService _model;
        [SerializeField] Transform _leftPt;
        [SerializeField] Transform _rightPt;
        [SerializeField] float _dragSensitivity = 500f;
        Vector2 _startScreenPos;
        Vector2 _currentScreenPos;
        bool _isDragging;
        IInputGate _gate;
        [Inject]
        void Construct(IInputGate gate) {
            _gate = gate;
        }
        void OnEnable() {
            InputAction action = _castAction.action;
            action.started += OnPointerDown;
            action.canceled += OnPointerUp;
            action.Enable();
            _pointerPosAction.action.Enable();
        }
        void OnDisable() {
            InputAction action = _castAction.action;
            action.started -= OnPointerDown;
            action.canceled -= OnPointerUp;
            action.Disable();
            _pointerPosAction.action.Disable();
        }
        void OnPointerDown(InputAction.CallbackContext context) {
            if (_model == null || _model.Focused == null || !_gate.IsReady()) {
                return;
            }
            _startScreenPos = _pointerPosAction.action.ReadValue<Vector2>();
            _currentScreenPos = _startScreenPos;
            _isDragging = true;
        }
        void OnPointerUp(InputAction.CallbackContext context) {
            _isDragging = false;
        }
        void Update() {
            if (!_isDragging) {
                return;
            }
            if (_model == null || _model.Focused == null) {
                return;
            }
            if (_leftPt == null || _rightPt == null) {
                return;
            }
            _currentScreenPos = _pointerPosAction.action.ReadValue<Vector2>();
            float deltaX = _currentScreenPos.x - _startScreenPos.x;
            float normalized = Mathf.Clamp(deltaX / Mathf.Max(1f, _dragSensitivity), -1f, 1f);
            float t = (normalized + 1f) * 0.5f;
            Transform focusedTr = _model.Focused.transform;
            Vector3 targetPos = Vector3.Lerp(_leftPt.position, _rightPt.position, t);
            Vector3 pos = focusedTr.position;
            pos.x = targetPos.x;
            focusedTr.position = pos;
        }
    }
}
