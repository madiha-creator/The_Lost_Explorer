using System.Linq;
using LostExplorer.Island;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// Tells the ProgressManager in which AreaZone the player is. It compares positions,
    /// because the player has no collider and would not start a trigger.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AreaTracker : MonoBehaviour
    {
        private ProgressManager progress;
        private Transform player;
        private AreaZone[] zones;

        private void Start()
        {
            progress = FindAnyObjectByType<ProgressManager>();
            var explorer = FindAnyObjectByType<IslandPlayerController>();
            zones = FindObjectsByType<AreaZone>();
            if (progress != null && explorer != null && zones.Length > 0)
            {
                player = explorer.transform;
                return;
            }
            Debug.LogError("[World] The areas need a ProgressManager, a Player and at least one AreaZone. "
                + "Click Screens > Island > Add Gameplay.", this);
            enabled = false;
        }

        private void Update()
        {
            Vector3 position = player.position;
            GameArea area = AreaCircle.Find(zones.Where(zone => zone != null).Select(zone => zone.Circle),
                position.x, position.z, progress.CurrentArea);
            if (area != progress.CurrentArea) progress.SetArea(area);
        }
    }
}
