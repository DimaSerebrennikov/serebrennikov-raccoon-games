using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Serebrennikov {
    [CreateAssetMenu(menuName = "Game/Defeat Config")]
    public sealed class DefeatConfig : ScriptableObject {
        public float MinimalY = -1f;
    }
}