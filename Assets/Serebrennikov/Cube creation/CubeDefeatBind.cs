// CubeDefeatBind.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\CubeDefeatBind.csCubeDefeatBind.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class CubeDefeatBind : MonoBehaviour {
        CubeFactory _service;
        [Inject]
        void Construct(CubeFactory service) {
            _service = service;
        }
        void Start() {
            _service.Add(gameObject);
        }
        void OnDestroy() {
            _service.Remove(gameObject);
        }
    }
}
