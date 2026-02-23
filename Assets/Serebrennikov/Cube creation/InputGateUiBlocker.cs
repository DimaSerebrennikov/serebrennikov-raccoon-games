using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;
namespace Serebrennikov {
    public class InputGateUiBlocker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
        InputGate _gate;
        [Inject]
        void Construct(IInputGate gate) {
            _gate = gate as InputGate;
        }
        public void OnPointerEnter(PointerEventData eventData) {
            _gate?.Block();
        }
        public void OnPointerExit(PointerEventData eventData) {
            _gate?.Unblock();
        }
    }
}