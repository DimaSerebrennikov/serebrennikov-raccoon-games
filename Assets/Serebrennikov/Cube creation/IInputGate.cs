using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    public interface IInputGate {
        Func<bool> IsReady { get; set; }
    }
}