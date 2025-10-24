using UnityEngine;

namespace TypingGame.Config
{
    /// <summary>
    /// Simple configuration holder.
    /// In later phases, replace this with a ScriptableObject,
    /// or load per-language phrases from JSON.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "TypingGame/GameConfig", order = 0)]
    public class GameConfig : ScriptableObject
    {
        [Header("Typing Target (for Stage 1 Prototype)")]
        [Tooltip("The text the player must type correctly.")]
        public string targetText = "hello";
    }
}
