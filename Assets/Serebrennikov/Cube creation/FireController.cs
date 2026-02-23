using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
namespace Serebrennikov {
    public class FireController : MonoBehaviour {
        [SerializeField] InputActionReference _castAction;
        [SerializeField] FocusService _model;
        [SerializeField] float _force = 10f;
        [SerializeField] float _upwardBias;
        [SerializeField] float _torqueAmount = 5f;
        IInputGate _gate;
        [Inject]
        void Construct(IInputGate gate) {
            _gate = gate;
        }
        void OnEnable() {
            InputAction action = _castAction.action;
            action.canceled += OnPointerUp;
            action.Enable();
        }
        void OnDisable() {
            InputAction action = _castAction.action;
            action.canceled -= OnPointerUp;
            action.Disable();
        }
        void OnPointerUp(InputAction.CallbackContext context) {
            if (!_gate.IsReady()) return;
            if (_model.Focused == null) return;
            Rigidbody rb = _model.Focused.GetComponent<Rigidbody>();
            rb.AddForce((_model.Focused.transform.forward + Vector3.up * _upwardBias).normalized * _force, ForceMode.Impulse);
            Vector3 randomTorque = UnityEngine.Random.insideUnitSphere * _torqueAmount;
            rb.AddTorque(randomTorque, ForceMode.Impulse);
            _model.Focused = null;
        }
    }
}
