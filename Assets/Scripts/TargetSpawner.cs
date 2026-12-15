using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    public class TargetSpawner : MonoBehaviour
    {
        [SerializeField] private Rigidbody _targetPrefab;
        [SerializeField] private int _maxTargets = 4;
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField] private float _targetLifetime = 12f;
        [SerializeField] private Vector2 _spawnArea = new Vector2(24f, 12f);
        [SerializeField] private Vector2 _massRange = new Vector2(1f, 5f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.4f, 1f);
        [SerializeField] private Vector2 _speedRange = new Vector2(2f, 5f);

        private readonly List<Rigidbody> _targets = new List<Rigidbody>();
        private float _timeUntilSpawn;

        private void Update()
        {
            _timeUntilSpawn -= Time.deltaTime;
            if (_timeUntilSpawn > 0f)
                return;

            _timeUntilSpawn = _spawnInterval;
            _targets.RemoveAll(target => target == null);
            if (_targets.Count < _maxTargets)
                SpawnTarget();
        }

        private void SpawnTarget()
        {
            float x = Random.Range(-_spawnArea.x / 2f, _spawnArea.x / 2f);
            float z = Random.Range(-_spawnArea.y / 2f, _spawnArea.y / 2f);
            Vector3 position = transform.position + new Vector3(x, 0f, z);
            Rigidbody target = Instantiate(_targetPrefab, position, Quaternion.identity);

            float radius = Random.Range(_radiusRange.x, _radiusRange.y);
            target.transform.localScale = Vector3.one * (2f * radius);
            target.mass = Random.Range(_massRange.x, _massRange.y);
            target.useGravity = false;
            float speed = Random.Range(_speedRange.x, _speedRange.y);
            target.linearVelocity = Vector3.right * (Random.value < 0.5f ? -speed : speed);

            target.gameObject.AddComponent<TargetHit>();
            _targets.Add(target);
            Destroy(target.gameObject, _targetLifetime);
        }
    }
}
