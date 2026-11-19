using System;
using Code.Core.Contracts;
using Code.Core.Data;
using Code.Gameplay.Player.View;
using Code.Infrastructure.Inputs;
using Code.Infrastructure.SaveLoad;
using UnityEngine;
using Zenject;

namespace Code.Gameplay.Player
{
    public sealed class PlayerMover : IInitializable, IDisposable, ITickable, IPlayerMover, ISaveLoad, ISpeedMultiplier
    {
        private readonly IPlayerMoverView _moverView;
        private readonly IInputService _inputService;
        private readonly ISaveLoadAggregate _saveLoadAggregate;

        private readonly float _baseSpeed;
        private float _speed;

        private Vector3 _direction;
        private Vector2 _inputDirection;
        private bool _isMoving;

        public event Action<Vector2, float> DirectionChanged;

        public PlayerMover(IPlayerMoverView moverView, IInputService inputService, PlayerConfig config, ISaveLoadAggregate saveLoadAggregate)
        {
            _moverView = moverView;
            _inputService = inputService;
            _baseSpeed = config.MoveSpeed;
            _speed = config.MoveSpeed;
            _saveLoadAggregate = saveLoadAggregate;

            _saveLoadAggregate.Register(this);
        }

        public void Initialize()
        {
            _inputService.MoveKeyPressed += MoveKeyPressed;
            _inputService.MoveKeyReleased += MoveKeyReleased;
        }

        private void MoveKeyReleased()
        {
            _isMoving = false;
            _inputDirection = Vector2.zero;
            _direction = Vector3.zero;
            DirectionChanged?.Invoke(_direction, 0f);
        }

        private void MoveKeyPressed(Vector2 direction)
        {
            _isMoving = true;
            _inputDirection = direction;
            ApplySpeed();
        }

        private void ApplySpeed()
        {
            _direction = (Vector3)_inputDirection * _speed;
            DirectionChanged?.Invoke(_inputDirection, _direction.magnitude);
        }

        public void Dispose()
        {
            _inputService.MoveKeyPressed -= MoveKeyPressed;
            _inputService.MoveKeyReleased -= MoveKeyReleased;
        }

        public void Tick()
        {
            _moverView.Move(_direction * Time.deltaTime);
        }

        public void Save(PlayerProgress progress)
        {
            progress.PlayerPosition = _moverView.GetPosition();
        }

        public void Load(PlayerProgress progress)
        {
            _moverView.SetPosition(progress.PlayerPosition);
        }

        public void SetSpeedMultiplier(float mult)
        {
            _speed = _baseSpeed * mult;

            if (_isMoving)
                ApplySpeed();
        }
    }
}