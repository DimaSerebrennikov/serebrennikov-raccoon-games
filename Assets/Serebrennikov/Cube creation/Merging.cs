// Merging.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\Merging.csMerging.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class Merging : MonoBehaviour {
        public int Value { get; set; } = 2;
        [SerializeField] Rigidbody _sourceRb;
        [SerializeField] float _minImpact;
        public Vector3 LinearVelocity => _sourceRb.linearVelocity;
        public Rigidbody Rb => _sourceRb;
        public bool Processing { get; set; }
        MergingSystem _system;
        [Inject]
        void Construct(MergingSystem system) {
            _system = system;
        }
        void OnCollisionEnter(Collision other) {
            if (!other.gameObject.TryGetComponent<Merging>(out Merging mergingTarget) || Processing || mergingTarget.Processing) {
                return;
            }
            Rigidbody targetRb = other.gameObject.GetComponent<Rigidbody>();
            Vector3 directionToTarget = targetRb.transform.position - _sourceRb.transform.position;
            directionToTarget.Normalize();
            if (Vector3.Dot(_sourceRb.linearVelocity, directionToTarget) > _minImpact) {
                _system.Create(this, mergingTarget);
            }
        }
    }
}
