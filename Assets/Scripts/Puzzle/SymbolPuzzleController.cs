using System;
using UnityEngine;
using UnityEngine.Events;

namespace LostExplorer
{
    /// <summary>Put this on the shrine puzzle. Each symbol stone calls Press with its own name.</summary>
    public sealed class SymbolPuzzleController : MonoBehaviour
    {
        [SerializeField] private ProgressManager progress;

        [Tooltip("The symbol names, first symbol at the top.")]
        [SerializeField] private string[] correctOrder = new string[0];

        [Tooltip("On: solving the puzzle also gives the King's Crest. Off: another object must give it.")]
        [SerializeField] private bool giveCrestWhenSolved = true;

        [Header("Use these for lights and sounds")]
        public UnityEvent<int> onProgressed = new UnityEvent<int>();
        public UnityEvent onFailed = new UnityEvent();
        public UnityEvent onSolved = new UnityEvent();

        private ShrinePuzzle shrine;

        private void Awake()
        {
            if (progress == null)
            {
                Debug.LogError("[Puzzle] Drag the ProgressManager into the Progress field.", this);
                return;
            }

            try
            {
                shrine = new ShrinePuzzle(progress.State, correctOrder, giveCrestWhenSolved);
            }
            catch (ArgumentException error)
            {
                Debug.LogError("[Puzzle] Check the Correct Order list. " + error.Message, this);
                return;
            }

            shrine.Puzzle.Progressed += count => onProgressed.Invoke(count);
            shrine.Puzzle.Failed += () => onFailed.Invoke();
            shrine.Puzzle.Solved += () => onSolved.Invoke();
        }

        public void Press(string symbol)
        {
            if (shrine == null) return; // Awake already showed the reason.
            if (!shrine.Press(symbol)) Debug.Log("[Puzzle] The symbols need Light first.");
        }
    }
}
