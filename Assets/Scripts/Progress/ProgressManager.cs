using UnityEngine;

namespace LostExplorer
{
    /// <summary>Holds the player's progress and the current area. Put one in the game scene.</summary>
    public sealed class ProgressManager : MonoBehaviour
    {
        [SerializeField] private GameArea startArea = GameArea.Mountain;

        public ProgressState State { get; } = new ProgressState();

        public GameArea CurrentArea { get; private set; }

        private void Awake()
        {
            CurrentArea = startArea;
        }

        /// <summary>Call this when the player walks into an area. The guide uses it to choose hints.</summary>
        public void SetArea(GameArea area)
        {
            CurrentArea = area;
        }

        public void ResetProgress()
        {
            State.Reset();
            CurrentArea = startArea;
        }
    }
}
