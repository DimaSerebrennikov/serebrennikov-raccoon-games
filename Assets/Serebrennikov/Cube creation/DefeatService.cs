using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Zenject;
namespace Serebrennikov {
    public class DefeatService : IFixedTickable {
        DefeatConfig _config;
        CubeFactory _factory;
        IDefeat _defeat;
        [Inject]
        void Construct(DefeatConfig config, CubeFactory factory, IDefeat defeat) {
            _config = config;
            _factory = factory;
            _defeat = defeat;
        }
        public void FixedTick() {
            for (int i = 0; i < _factory.ListToProcess.Count; i++) {
                if (_factory.ListToProcess[i].transform.position.y < _config.MinimalY) {
                    _defeat.Defeat();
                }
            }
        }
    }
}
