// ScoreView.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\ScoreView.csScoreView.cs
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class ScoreView : MonoBehaviour {
        [SerializeField] TextMeshPro _tmp;
        MergingSystem _mergingSystem;
        int score;
        [Inject]
        void Construct(MergingSystem mergingSystem) {
            _mergingSystem = mergingSystem;
        }
        void Start() {
            _mergingSystem.OnCreate += a => {
                score += a;
                _tmp.text = score.ToString();
            };
        }
    }
}
