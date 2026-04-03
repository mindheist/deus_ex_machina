using UnityEngine;

namespace DuesExMachina.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class ResourceOrb : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        [SerializeField] private float spinSpeed = 90f;

        public int Value => Mathf.Max(1, value);

        private void Reset()
        {
            var orbCollider = GetComponent<Collider>();
            orbCollider.isTrigger = true;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }
    }
}
