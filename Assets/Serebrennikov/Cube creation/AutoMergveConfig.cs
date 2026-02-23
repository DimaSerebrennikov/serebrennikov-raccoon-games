// AutoMergveConfig.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\AutoMergveConfig.csAutoMergveConfig.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    [CreateAssetMenu(menuName = "Game/AutoMergveConfig")]
    public class AutoMergveConfig : ScriptableObject {
        public float UpOffset = 1.0f;
        public float AwayOffset = 1.5f;
        public float UpFrac = 0.35f;
        public float AwayFrac = 0.35f;
        public float SnapFrac = 0.30f;
    }
}
