using DuesExMachina.Core;
using UnityEngine;

namespace DuesExMachina.Gameplay
{
    public sealed class GameController : MonoBehaviour
    {
        [Header("Session")]
        [SerializeField, Min(5f)] private float chapterDurationSeconds = 60f;
        [SerializeField, Min(1)] private int orbsToSpawn = 8;
        [SerializeField] private Vector2 arenaExtents = new Vector2(12f, 8f);
        [SerializeField] private ResourceOrb orbPrefab;

        public PlayerController Player { get; private set; }
        public int RemainingOrbs { get; private set; }
        public float RemainingTime { get; private set; }
        public bool SessionActive { get; private set; }
        public bool SessionWon { get; private set; }

        private void Start()
        {
            RemainingTime = chapterDurationSeconds;
            SpawnFallbackArena();
            SpawnOrbs();
            SessionActive = true;
        }

        private void Update()
        {
            if (!SessionActive)
            {
                return;
            }

            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                EndSession(won: false);
            }
        }

        public void SetPlayer(PlayerController player)
        {
            Player = player;
            player.Initialize(this);
        }

        public void CollectOrb(ResourceOrb orb)
        {
            if (!SessionActive)
            {
                return;
            }

            RemainingOrbs = Mathf.Max(0, RemainingOrbs - 1);
            GameState.Instance.AddSignal(1);
            Destroy(orb.gameObject);

            if (RemainingOrbs == 0)
            {
                EndSession(won: true);
            }
        }

        private void EndSession(bool won)
        {
            SessionActive = false;
            SessionWon = won;

            if (won)
            {
                GameState.Instance.AdvanceChapter();
            }
        }

        private void SpawnOrbs()
        {
            RemainingOrbs = orbsToSpawn;
            for (var i = 0; i < orbsToSpawn; i++)
            {
                var position = new Vector3(
                    Random.Range(-arenaExtents.x, arenaExtents.x),
                    0.5f,
                    Random.Range(-arenaExtents.y, arenaExtents.y));

                var orb = InstantiateOrb(position);
                orb.Initialize(this);
            }
        }

        private ResourceOrb InstantiateOrb(Vector3 position)
        {
            if (orbPrefab != null)
            {
                return Instantiate(orbPrefab, position, Quaternion.identity, transform);
            }

            var orbRoot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orbRoot.name = "SignalOrb";
            orbRoot.transform.SetPositionAndRotation(position, Quaternion.identity);
            orbRoot.transform.localScale = Vector3.one * 0.7f;
            orbRoot.transform.SetParent(transform);

            if (orbRoot.TryGetComponent<MeshRenderer>(out var renderer))
            {
                renderer.material.color = new Color(0.1f, 0.8f, 1f);
            }

            var orb = orbRoot.AddComponent<ResourceOrb>();
            if (orbRoot.TryGetComponent<SphereCollider>(out var collider))
            {
                collider.isTrigger = true;
            }
            return orb;
        }

        private void SpawnFallbackArena()
        {
            if (GameObject.Find("ArenaFloor") != null)
            {
                return;
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "ArenaFloor";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(
                Mathf.Max(1f, arenaExtents.x / 5f),
                1f,
                Mathf.Max(1f, arenaExtents.y / 5f));

            if (floor.TryGetComponent<MeshRenderer>(out var renderer))
            {
                renderer.material.color = new Color(0.12f, 0.12f, 0.14f);
            }
        }
    }
}
