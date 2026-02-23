// CubeFactory.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\CubeFactory.csCubeFactory.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    public class CubeFactory {
        List<GameObject> _listToProcess = new();
        public IReadOnlyList<GameObject> ListToProcess => _listToProcess;
        public void Add(GameObject item) {
            _listToProcess.Add(item);
        }
        public void Remove(GameObject item) {
            _listToProcess.Remove(item);
        }
    }
}
