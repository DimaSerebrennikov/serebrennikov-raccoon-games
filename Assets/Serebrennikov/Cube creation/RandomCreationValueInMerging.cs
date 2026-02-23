using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    public class RandomCreationValueInMerging : IFocusCreation {
        public void OnCreation(GameObject focused) {
            if (focused.TryGetComponent<Merging>(out Merging result)) {
                result.Value = UnityEngine.Random.value < 0.75f ? 2 : 4;
            }
        }
    }
}