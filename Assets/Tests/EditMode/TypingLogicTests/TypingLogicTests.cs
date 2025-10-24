using NUnit.Framework;
using UnityEngine;
using TMPro;
using TypingGame.UI;
using TypingGame.Config;

public class TypingLogicTests
{
    // コントローラと "正しいラベル" を明示的に保持して返す
    private (TypingUIController ctrl, TMP_InputField input, TextMeshProUGUI label)
        CreateController(string targetText)
    {
        var host = new GameObject("UIControllerHost");

        // 入力欄（最低限：textComponent が必要）
        var inputGO = new GameObject("InputField_Text");
        inputGO.transform.SetParent(host.transform);
        var inputField = inputGO.AddComponent<TMP_InputField>();

        var textGO = new GameObject("Text");
        textGO.transform.SetParent(inputGO.transform);
        var text = textGO.AddComponent<TextMeshProUGUI>();
        inputField.textComponent = text;

        // 結果ラベル（← これを検証対象にする）
        var labelGO = new GameObject("Text_Result");
        labelGO.transform.SetParent(host.transform);
        var label = labelGO.AddComponent<TextMeshProUGUI>();

        // 設定 SO
        var config = ScriptableObject.CreateInstance<GameConfig>();
        config.targetText = targetText;

        // コントローラ本体
        var ctrl = host.AddComponent<TypingUIController>();

        // private serialized fields を差し込み（Startは呼ばない）
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        typeof(TypingUIController).GetField("inputField", flags).SetValue(ctrl, inputField);
        typeof(TypingUIController).GetField("resultText", flags).SetValue(ctrl, label);
        typeof(TypingUIController).GetField("gameConfig", flags).SetValue(ctrl, config);

        // Start() の代わりに、テストに必要な初期状態だけ整える
        inputField.lineType = TMP_InputField.LineType.SingleLine;
        label.text = "Ready...";

        return (ctrl, inputField, label);
    }

    [Test]
    public void ExactMatch_Returns_Correct()
    {
        var t = CreateController("hello");
        t.input.text = "hello";

        t.ctrl.OnConfirm();  // 直接呼ぶ

        Assert.AreEqual("Correct!", t.label.text);
    }

    [Test]
    public void WrongMatch_Shows_TargetText()
    {
        var t = CreateController("hello");
        t.input.text = "HELLO";

        t.ctrl.OnConfirm();

        StringAssert.StartsWith("Wrong (target:", t.label.text);
    }
}