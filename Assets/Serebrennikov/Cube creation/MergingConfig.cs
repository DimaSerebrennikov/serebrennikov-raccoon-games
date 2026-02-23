// MergingConfig.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\MergingConfig.csMergingConfig.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    [CreateAssetMenu(menuName = "Game/Merging Config")]
    public sealed class MergingConfig : ScriptableObject {
        public GameObject CubePrefab;
        public float SpawnImpulse = 2f;
        public float TorqueAmount = 0.7f;
        public float VelocityInheritanceCoef = 0.75f;
    }
}
