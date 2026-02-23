using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    public interface IFocusCreation {
        public void OnCreation(GameObject focused);
    }
}