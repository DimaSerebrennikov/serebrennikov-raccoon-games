// CubeView.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\CubeView.csCubeView.cs
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
namespace Serebrennikov {
    public class CubeView : MonoBehaviour {
        [SerializeField] Merging _merging;
        [SerializeField] TextMeshPro[] _tmp;
        void Start() {
            for (int i = 0; i < _tmp.Length; i++) {
                _tmp[i].text = _merging.Value.ToString();
            }
        }
    }
}
