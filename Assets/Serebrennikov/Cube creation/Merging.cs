// Merging.csC:\Users\DimaS\Serebrennikov Raccoon Games\Assets\Serebrennikov\Cube creation\Merging.csMerging.cs
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class Merging : MonoBehaviour {
    [SerializeField] Rigidbody _sourceRb;
    [SerializeField] float _minImpact;
    void OnCollisionEnter(Collision other) {
        if (!other.gameObject.TryGetComponent<Merging>(out _)) { return; }
        Rigidbody targetRb = other.gameObject.GetComponent<Rigidbody>();
        Vector3 directionToTarget = targetRb.transform.position - _sourceRb.transform.position;
        directionToTarget.Normalize();
        if (Vector3.Dot(_sourceRb.linearVelocity, directionToTarget) > _minImpact) {
            Destroy(other.gameObject);
        }
    }
}
