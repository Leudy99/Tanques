using UnityEngine;
using UnityEngine.AI;

namespace Tanks.Complete
{
    public class EnemyBlocker : MonoBehaviour
    {
        public Transform targetP1;
        public Transform targetP2;

        private NavMeshAgent agent;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        private void Update()
        {
            if (agent == null) return;

            Transform t = GetClosestTarget();
            if (t != null)
                agent.SetDestination(t.position);
        }

        private Transform GetClosestTarget()
        {
            if (targetP1 == null && targetP2 == null) return null;
            if (targetP1 == null) return targetP2;
            if (targetP2 == null) return targetP1;

            float d1 = Vector3.Distance(transform.position, targetP1.position);
            float d2 = Vector3.Distance(transform.position, targetP2.position);
            return d1 <= d2 ? targetP1 : targetP2;
        }
    }
}
