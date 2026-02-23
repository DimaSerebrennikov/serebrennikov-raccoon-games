using System;
using System.Collections.Generic;
using System.IO;
using Serebrennikov;
using UnityEngine;
using Zenject;
public class GameInstaller : MonoInstaller {
    [SerializeField] DefeatView _defeatView;
    [SerializeField] MergingConfig _mergingConfig;
    [SerializeField] DefeatConfig _defeatConfig;
    [SerializeField] AutoMergveConfig _autoMergeConfig;
    public override void InstallBindings() {
        Container.Bind<IDefeat>().FromInstance(_defeatView).AsSingle();
        Container.BindInstance(_mergingConfig).AsSingle();
        Container.BindInstance(_autoMergeConfig).AsSingle();
        Container.BindInstance(_defeatConfig).AsSingle();
        Container.Bind<MergingSystem>().AsSingle();
        Container.BindInterfacesAndSelfTo<DefeatService>().AsSingle();
        Container.Bind<CubeFactory>().AsSingle();
        Container.Bind<AutoMergeService>().AsSingle();
        Container.Bind<IInputGate>().To<InputGate>().AsSingle();
        Container.Bind<InputGate>().FromResolve();
        Container.Bind<IFocusCreation>()
            .To<RandomCreationValueInMerging>()
            .AsSingle();
    }
}
