using UnityEngine;
using TMPro;
using TypingGame.Config;
using UnityEngine.InputSystem; // New Input System

namespace TypingGame.UI
{
    public class TypingUIController : MonoBehaviour
    {
        [Header("UI References (assign in Inspector)")]
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private GameConfig gameConfig;

        [Header("Rules")]
        [SerializeField] private bool trimWhitespace = true;         // remove leading/trailing spaces
        [SerializeField] private bool ignoreCase = false;            // case-insensitive compare

        private int lastConfirmFrame = -1; // debounce guard

        private void Start()
        {
            if (inputField == null || resultText == null || gameConfig == null)
            {
                Debug.LogError("[TypingUIController] Missing references."); 
                return;
            }

            inputField.lineType = TMP_InputField.LineType.SingleLine;
            inputField.text = string.Empty;
            inputField.onSubmit.AddListener(_ => OnConfirm()); // Enter / mobile “Done”
            FocusInput();

            resultText.text = "Ready...";
        }

        private void OnDestroy()
        {
            if (inputField != null)
                inputField.onSubmit.RemoveListener(_ => OnConfirm()); // safe cleanup
        }

        // Public entry (Button OnClick and Enter both call this)
        public void OnConfirm()
        {
            // Debounce: ignore repeated triggers in the same frame
            if (Time.frameCount == lastConfirmFrame) return;
            lastConfirmFrame = Time.frameCount;

            if (inputField == null || resultText == null || gameConfig == null) return;

            var typed  = inputField.text ?? string.Empty;
            var target = gameConfig.targetText ?? string.Empty;

            if (trimWhitespace)
            {
                typed  = typed.Trim();
                target = target.Trim();
            }

            bool isCorrect = ignoreCase
                ? string.Equals(typed, target, System.StringComparison.OrdinalIgnoreCase)
                : string.Equals(typed, target, System.StringComparison.Ordinal);

            resultText.text = isCorrect ? "Correct!" : $"Wrong (target: {target})";
            FocusInput();
        }

        private void Update()
        {
            // Strictly New Input System polling (optional but handy on desktop)
            if (inputField == null || !inputField.isFocused) return;
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
                OnConfirm();
        }

        private void FocusInput()
        {
            inputField.ActivateInputField();
            inputField.Select();
        }
    }
}