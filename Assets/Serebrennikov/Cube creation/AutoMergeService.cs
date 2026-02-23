using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class AutoMergeService {
        CubeFactory _factory;
        MergingSystem _mergingSystem;
        bool _isRunning;
        AutoMergveConfig _config;
        [Inject]
        void Construct(CubeFactory factory, MergingSystem mergingSystem, AutoMergveConfig config) {
            _factory = factory;
            _mergingSystem = mergingSystem;
            _config = config;
        }
        float upOffset => _config.UpOffset;
        float awayOffset => _config.AwayOffset;
        float upFrac => _config.UpFrac;
        float awayFrac => _config.AwayFrac;
        float snapFrac => _config.SnapFrac;
        public async UniTask StartAsync() {
            if (_isRunning) {
                return;
            }
            _isRunning = true;
            try {
                Dictionary<int, Merging> map = new();
                for (int i = 0; i < _factory.ListToProcess.Count; i++) {
                    if (_factory.ListToProcess[i].TryGetComponent<Merging>(out Merging result)) {
                        if (map.TryGetValue(result.Value, out Merging yes)) {
                            if (yes.Processing || result.Processing) continue;
                            await Animate(result, yes, 0.5f);
                            break;
                        }
                        map[result.Value] = result;
                    }
                }
            }
            finally {
                _isRunning = false;
            }
        }
        public async UniTask Animate(Merging a, Merging b, float durationSeconds) {
            a.Processing = true;
            b.Processing = true;
            Transform ta = a.transform;
            Transform tb = b.transform;
            a.Rb.isKinematic = true;
            a.Rb.detectCollisions = false;
            b.Rb.isKinematic = true;
            b.Rb.detectCollisions = false;
            Vector3 startA = ta.position;
            Vector3 startB = tb.position;
            float fracSum = upFrac + awayFrac + snapFrac;
            float upTime = durationSeconds * (upFrac / fracSum);
            float awayTime = durationSeconds * (awayFrac / fracSum);
            float snapTime = durationSeconds * (snapFrac / fracSum);
            Vector3 dir = startA - startB;
            if (dir.sqrMagnitude < 0.0001f) {
                dir = Vector3.right;
            } else {
                dir.Normalize();
            }
            Vector3 mid = (startA + startB) * 0.5f;
            Vector3 upA = startA + Vector3.up * upOffset;
            Vector3 upB = startB + Vector3.up * upOffset;
            await MovePairLinear(ta, tb, startA, startB, upA, upB, upTime);
            if (ta == null || tb == null) return;
            Vector3 awayA = upA + dir * (awayOffset * 0.5f);
            Vector3 awayB = upB - dir * (awayOffset * 0.5f);
            await MovePairLinear(ta, tb, upA, upB, awayA, awayB, awayTime);
            if (ta == null || tb == null) return;
            Vector3 snapTarget = mid + Vector3.up * upOffset;
            await MovePairSnap(ta, tb, awayA, awayB, snapTarget, snapTime);
            if (ta == null || tb == null) return;
            _mergingSystem.Create(a, b);
        }
        static async UniTask MovePairLinear(Transform ta, Transform tb, Vector3 fromA, Vector3 fromB, Vector3 toA, Vector3 toB, float timeSeconds) {
            float elapsed = 0f;
            while (elapsed < timeSeconds) {
                if (ta == null || tb == null) return;
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / timeSeconds);
                ta.position = Vector3.Lerp(fromA, toA, t);
                tb.position = Vector3.Lerp(fromB, toB, t);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
            if (ta != null) ta.position = toA;
            if (tb != null) tb.position = toB;
        }
        static async UniTask MovePairSnap(Transform ta, Transform tb, Vector3 fromA, Vector3 fromB, Vector3 snapTarget, float timeSeconds) {
            float elapsed = 0f;
            while (elapsed < timeSeconds) {
                if (ta == null || tb == null) return;
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / timeSeconds);

                // "Sudden" feel: accelerate hard toward the end (ease-in).
                // If you want it to slam immediately, use EaseOut instead.
                t = t * t * t; // cubic ease-in
                ta.position = Vector3.Lerp(fromA, snapTarget, t);
                tb.position = Vector3.Lerp(fromB, snapTarget, t);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }
            if (ta != null) ta.position = snapTarget;
            if (tb != null) tb.position = snapTarget;
        }
    }
}
