using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class MergingSystem {
        readonly MergingConfig _config;
        readonly DiContainer _container;
        public event Action<int> OnCreate = a => {};
        public MergingSystem(MergingConfig config, DiContainer container) {
            _config = config;
            _container = container;
        }
        public void Create(Merging source, Merging target) {
            if (source.Value != target.Value) return;
            source.Processing = true;
            target.Processing = true;
            int doubled = source.Value * 2;
            OnCreate(source.Value / 2);
            Vector3 velocity = source.LinearVelocity + target.LinearVelocity;
            Vector3 position = (source.transform.position + target.transform.position) * 0.5f;
            UnityEngine.Object.Destroy(source.gameObject);
            UnityEngine.Object.Destroy(target.gameObject);
            GameObject n = _container.InstantiatePrefab(_config.CubePrefab, position, Quaternion.identity, null);
            if (n.TryGetComponent<Rigidbody>(out Rigidbody rb)) {
                rb.AddForce(Vector3.up * _config.SpawnImpulse, ForceMode.Impulse);
                Vector3 randomTorque = UnityEngine.Random.insideUnitSphere * _config.TorqueAmount;
                rb.AddTorque(randomTorque, ForceMode.Impulse);
                rb.AddForce(velocity * _config.VelocityInheritanceCoef, ForceMode.VelocityChange); /*inherits velocity, why not*/
            }
            if (n.TryGetComponent<Merging>(out Merging merging)) {
                merging.Value = doubled;
            }
        }
    }
}
