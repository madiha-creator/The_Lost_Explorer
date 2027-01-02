using UnityEngine;

namespace LostExplorer
{
    /// <summary>One area of the island. Move this object, or change the radius, to change the area.</summary>
    public sealed class AreaZone : MonoBehaviour
    {
        [SerializeField] private GameArea area;
        [SerializeField] private float radius = 5f;

        public AreaCircle Circle => new AreaCircle(area, transform.position.x, transform.position.z, radius);

        public void Setup(GameArea newArea, float newRadius)
        {
            area = newArea;
            radius = newRadius;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
