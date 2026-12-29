using Assets.Scripts.SpawnZones;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts
{
    public class SaveZone : Respawnable
    {
        [SerializeField] private Transform _model;

        [Header("Appear Animation")]
        [SerializeField] private float _growOvershoot = 1.1f;
        [SerializeField] private float _growDuration = 0.9f;

        [SerializeField] private float _subsidenceDuration = 0.2f;

        [SerializeField] private float _positionShakeDuration = 0.8f;
        [SerializeField] private Vector3 _positionShakeStrength = new(0.04f, 0f, 0.04f);
        [SerializeField] private int _positionShakeVibrato = 15;
        [SerializeField] private float _positionShakeRandomness = 90;

        [SerializeField] private float _rotationShakeDuration = 0.8f;
        [SerializeField] private Vector3 _rotationShakeStrength = new(0f, 0f, 1.5f);
        [SerializeField] private int _rotationShakeVibrato = 15;
        [SerializeField] private float _rotationShakeRandomness = 90;

        private readonly List<HitBox> _entitiesInside = new();

        private Vector3 _initialScale;

        private TweenCallback _appearCallback;

        public event Action Appeared;

        private void Awake()
        {
            _initialScale = _model.localScale;
            _appearCallback = () => { Appeared?.Invoke(); };
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<HitBox>(out var hitBox))
                return;

            _entitiesInside.Add(hitBox);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.TryGetComponent<HitBox>(out var hitBox))
                return;

            _entitiesInside.Remove(hitBox);
        }

        public void Initialize()
        {
            PlayAppearence();
        }

        public bool IsSaved(HitBox hitBox)
        {
            return _entitiesInside.Contains(hitBox);
        }

        protected override void OnRespawn()
        {
            PlayAppearence();
        }

        private void PlayAppearence()
        {
            _model.DOKill();

            _model.localScale = new Vector3(
                _initialScale.x,
                0f,
                _initialScale.z
            );

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                _model.DOScaleY(
                    _initialScale.y * _growOvershoot,
                    _growDuration
                ).SetEase(Ease.OutQuad)
            );

            sequence.Append(
                _model.DOScaleY(
                    _initialScale.y,
                    _subsidenceDuration
                ).SetEase(Ease.OutQuad)
            );

            sequence.Join(_model.DOShakePosition(
                _positionShakeDuration,
                _positionShakeStrength,
                _positionShakeVibrato,
                _positionShakeRandomness
            ));

            sequence.Join(_model.DOShakeRotation(
                _rotationShakeDuration,
                _rotationShakeStrength,
                _rotationShakeVibrato,
               _rotationShakeRandomness
            ));

            sequence.AppendCallback(_appearCallback);
        }
    }
}
