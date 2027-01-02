using LostExplorer.Island;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// Lifts the explorer model onto the planks of the vine bridge. The player script always keeps the player
    /// at height 0, so without this the explorer walks through the planks.
    /// </summary>
    // Runs after ExplorerAnimator, which puts the model back in its place in every frame.
    [DefaultExecutionOrder(50)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WorldController))]
    public sealed class BridgeWalk : MonoBehaviour
    {
        private const float MetresPerSecond = 4f;

        private WorldController world;
        private Transform player;
        private Transform model;
        private float groundHeight;
        private float lift;

        private void Start()
        {
            world = GetComponent<WorldController>();
            var explorer = FindAnyObjectByType<IslandPlayerController>();
            if (explorer == null || explorer.model == null || world.VineBridge == null)
            {
                enabled = false; // WorldController already showed what is missing.
                return;
            }
            player = explorer.transform;
            model = explorer.model;
            groundHeight = model.localPosition.y;
        }

        private void LateUpdate()
        {
            lift = Mathf.MoveTowards(lift, Height(), MetresPerSecond * Time.deltaTime);
            if (lift <= 0f) return;
            Vector3 position = model.localPosition;
            position.y = groundHeight + lift;
            model.localPosition = position;
        }

        private float Height()
        {
            if (!world.IsBridgeReady) return 0f;
            Transform bridge = world.VineBridge.transform;
            Vector3 onBridge = bridge.InverseTransformPoint(player.position);
            return BridgeDeck.HeightAt(onBridge.x, onBridge.z) * bridge.lossyScale.y;
        }
    }
}
