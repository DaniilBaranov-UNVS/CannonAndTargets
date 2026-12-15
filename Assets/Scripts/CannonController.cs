using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    [RequireComponent(typeof(TrajectoryRenderer))]
    public class CannonController : MonoBehaviour
    {
        [SerializeField] private Transform _muzzle;
        [SerializeField] private QuadraticDrag _projectilePrefab;
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _turnSpeed = 70f;
        [SerializeField] private float _launchSpeed = 35f;
        [SerializeField] private Vector2 _massRange = new Vector2(2f, 6f);
        [SerializeField] private Vector2 _radiusRange = new Vector2(0.1f, 0.2f);
        [SerializeField] private float _nextMass;
        [SerializeField] private float _nextRadius;

        private TrajectoryRenderer _trajectory;
        private int _shots;
        private int _hits;

        private void OnGUI()
        {
            GUI.Box(new Rect(12f, 12f, 170f, 56f), GUIContent.none);
            GUI.Label(new Rect(24f, 18f, 145f, 22f), $"Выстрелы: {_shots}");
            GUI.Label(new Rect(24f, 39f, 145f, 22f), $"Попадания: {_hits}");
        }

        internal void RegisterHit()
        {
            _hits++;
        }

        private void Start()
        {
            _trajectory = GetComponent<TrajectoryRenderer>();
            PickNextProjectile();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                Move(keyboard);
                if (keyboard.spaceKey.wasPressedThisFrame)
                    Fire();
            }

            _trajectory.Draw(_muzzle.position, _muzzle.forward * _launchSpeed, _nextMass, _nextRadius);
        }

        private void Move(Keyboard keyboard)
        {
            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            Vector3 direction = new Vector3(x, 0f, z).normalized;
            transform.position += direction * (_moveSpeed * Time.deltaTime);

            float turn = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);
            transform.Rotate(0f, turn * _turnSpeed * Time.deltaTime, 0f);
        }

        private void Fire()
        {
            QuadraticDrag projectile = Instantiate(_projectilePrefab, _muzzle.position, Quaternion.identity);
            projectile.SetPhysicalParams(_nextMass, _nextRadius, _trajectory.DragCoefficient,
                _trajectory.AirDensity, _trajectory.Wind, _muzzle.forward * _launchSpeed);
            projectile.gameObject.AddComponent<ProjectileHit>().Cannon = this;
            _shots++;
            PickNextProjectile();
        }

        private void PickNextProjectile()
        {
            _nextMass = Random.Range(_massRange.x, _massRange.y);
            _nextRadius = Random.Range(_radiusRange.x, _radiusRange.y);
        }
    }
}
