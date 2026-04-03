using UnityEngine;

namespace DuesExMachina.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;

        private Rigidbody _rb;
        private Vector3 _input;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        private void Update()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            _input = new Vector3(horizontal, 0f, vertical).normalized;
        }

        private void FixedUpdate()
        {
            if (_input.sqrMagnitude <= 0f)
            {
                return;
            }

            Vector3 targetPosition = _rb.position + _input * (moveSpeed * Time.fixedDeltaTime);
            _rb.MovePosition(targetPosition);
        }
    }
}
