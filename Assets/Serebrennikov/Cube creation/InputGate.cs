using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    public sealed class InputGate : IInputGate {
        bool _blocked;
        public Func<bool> IsReady { get; set; }
        public InputGate() {
            IsReady = () => !_blocked;
        }
        public void Block() {
            _blocked = true;
        }
        public void Unblock() {
            _blocked = false;
        }
    }
}