using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    public class ProjectileHit : MonoBehaviour
    {
        internal CannonController Cannon { get; set; }

        private readonly HashSet<TargetHit> _targets = new HashSet<TargetHit>();

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.TryGetComponent<TargetHit>(out var target))
                return;
            if (!_targets.Add(target))
                return;

            target.Paint();
            Cannon.RegisterHit();
        }
    }
}
