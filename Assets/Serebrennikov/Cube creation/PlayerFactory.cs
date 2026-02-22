using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerFactory : MonoBehaviour {
    [SerializeField] GameObject _playerPrefab;
    [SerializeField] float _force = 10f;
    [SerializeField] InputActionReference _castAction;
    [SerializeField] Transform _spawnPoint;
    [SerializeField] float _spawnDelaySeconds = 0.15f;
    GameObject _currentPlayer;
    CancellationTokenSource _spawnCts;
    void Start() {
        Create();
    }
    void OnEnable() {
        InputAction action = _castAction.action;
        action.started += OnCastStarted;
        action.Enable();
    }
    void OnDisable() {
        InputAction action = _castAction.action;
        action.started -= OnCastStarted;
        action.Disable();
        _spawnCts?.Cancel();
        _spawnCts?.Dispose();
        _spawnCts = null;
    }
    void Create() {
        Vector3 adjustedPosition = _spawnPoint.position + Vector3.up * (_playerPrefab.transform.localScale.y / 2f);
        _currentPlayer = Instantiate(_playerPrefab, adjustedPosition, Quaternion.identity);
    }
    void OnCastStarted(InputAction.CallbackContext context) {
        if (_currentPlayer == null) {
            return;
        }
        Rigidbody rb = _currentPlayer.GetComponent<Rigidbody>();
        rb.AddForce(_currentPlayer.transform.forward * _force, ForceMode.Impulse);
        ScheduleSpawnAfterDelay().Forget();
    }
    async UniTaskVoid ScheduleSpawnAfterDelay() {
        _spawnCts?.Cancel();
        _spawnCts?.Dispose();
        _spawnCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
        CancellationToken token = _spawnCts.Token;
        bool canceled = await UniTask.Delay((int)(_spawnDelaySeconds * 1000f), DelayType.DeltaTime, cancellationToken: token).SuppressCancellationThrow();
        if (canceled) {
            return;
        }
        Create();
    }
}
