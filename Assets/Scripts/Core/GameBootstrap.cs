using UnityEngine;

namespace DuesExMachina.Core
{
    /// <summary>
    /// Creates and wires essential runtime systems if the scene has not been configured manually.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameController gameControllerPrefab;
        [SerializeField] private PlayerController playerPrefab;
        [SerializeField] private HUDController hudPrefab;

        private void Awake()
        {
            EnsureGameStateExists();
            EnsureGameplayRootExists();
        }

        private static void EnsureGameStateExists()
        {
            if (GameState.Instance != null)
            {
                return;
            }

            var stateRoot = new GameObject("GameState");
            stateRoot.AddComponent<GameState>();
        }

        private void EnsureGameplayRootExists()
        {
            if (FindObjectOfType<GameController>() != null)
            {
                return;
            }

            var gameplayRoot = new GameObject("Gameplay");
            var gameController = InstantiateOrCreate(gameControllerPrefab, "GameController", gameplayRoot.transform);
            var player = InstantiateOrCreate(playerPrefab, "Player", gameplayRoot.transform);

            gameController.SetPlayer(player);
            player.transform.position = new Vector3(0f, 1f, 0f);
            ConfigurePlayerVisual(player.gameObject);

            var cameraObject = Camera.main != null ? Camera.main.gameObject : CreateCamera();
            var followCamera = cameraObject.GetComponent<FollowCamera>();
            if (followCamera == null)
            {
                followCamera = cameraObject.AddComponent<FollowCamera>();
            }
            followCamera.Target = player.transform;

            var hud = InstantiateOrCreate(hudPrefab, "HUD", gameplayRoot.transform);
            hud.Bind(gameController);
        }

        private static T InstantiateOrCreate<T>(T prefab, string fallbackName, Transform parent) where T : Component
        {
            if (prefab != null)
            {
                return Instantiate(prefab, parent);
            }

            var fallback = new GameObject(fallbackName);
            fallback.transform.SetParent(parent, false);
            return fallback.AddComponent<T>();
        }

        private static GameObject CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 12f, -10f);
            cameraObject.transform.rotation = Quaternion.Euler(35f, 0f, 0f);

            var cameraComponent = cameraObject.AddComponent<Camera>();
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color(0.07f, 0.07f, 0.12f);
            return cameraObject;
        }

        private static void ConfigurePlayerVisual(GameObject playerObject)
        {
            if (playerObject.GetComponentInChildren<MeshFilter>() != null)
            {
                return;
            }

            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "PlayerVisual";
            visual.transform.SetParent(playerObject.transform, false);
            visual.transform.localPosition = Vector3.zero;

            if (visual.TryGetComponent<Collider>(out var collider))
            {
                collider.enabled = false;
            }
        }
    }
}
