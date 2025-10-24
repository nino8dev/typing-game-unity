using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

using TypingGame.UI;
using TypingGame.Config;

public class TypingUiPlayTests
{
    private static int _sceneIndex = 0;

    [UnitySetUp]
    public IEnumerator SetupSceneEachTest()
    {
        // 毎回ユニークな一時シーンを作成して切り替え
        var scene = SceneManager.CreateScene($"TmpTestScene_{++_sceneIndex}");
        SceneManager.SetActiveScene(scene);
        yield return null;
    }

    private (TypingUIController ctrl, TMP_InputField input, TextMeshProUGUI label) BuildUi(string target)
    {
        // 既存の EventSystem を削除して1個だけ作成
        foreach (var es in Object.FindObjectsOfType<EventSystem>())
            Object.DestroyImmediate(es.gameObject);

        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        new GameObject("EventSystem", typeof(EventSystem));

        // 入力欄（最低限の構成）
        var inputGO = new GameObject("InputField_Text", typeof(RectTransform));
        inputGO.transform.SetParent(canvasGO.transform);
        var input = inputGO.AddComponent<TMP_InputField>();
        input.lineType = TMP_InputField.LineType.SingleLine;

        var textGO = new GameObject("Text", typeof(RectTransform));
        textGO.transform.SetParent(inputGO.transform);
        var text = textGO.AddComponent<TextMeshProUGUI>();
        input.textComponent = text;

        // 結果ラベル
        var labelGO = new GameObject("Text_Result", typeof(RectTransform));
        labelGO.transform.SetParent(canvasGO.transform);
        var label = labelGO.AddComponent<TextMeshProUGUI>();
        label.text = "Ready...";

        // 設定（ターゲット文字列を保持）
        var cfg = ScriptableObject.CreateInstance<GameConfig>();
        cfg.targetText = target;

        // コントローラ本体（Startは呼ばない）
        var host = new GameObject("UIController");
        var ctrl = host.AddComponent<TypingUIController>();

        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        typeof(TypingUIController).GetField("inputField", flags)?.SetValue(ctrl, input);
        typeof(TypingUIController).GetField("resultText", flags)?.SetValue(ctrl, label);
        typeof(TypingUIController).GetField("gameConfig", flags)?.SetValue(ctrl, cfg);

        // Enterキー（onSubmit）経路をテスト内で明示的に接続
        input.onSubmit.RemoveAllListeners();
        input.onSubmit.AddListener(_ => ctrl.OnConfirm());

        // 差し込みチェック
        Assert.AreSame(input, typeof(TypingUIController).GetField("inputField", flags)?.GetValue(ctrl));
        Assert.AreSame(label, typeof(TypingUIController).GetField("resultText", flags)?.GetValue(ctrl));
        Assert.AreSame(cfg, typeof(TypingUIController).GetField("gameConfig", flags)?.GetValue(ctrl));

        return (ctrl, input, label);
    }

    [UnityTest]
    public IEnumerator Confirm_By_Button_PublicAPI()
    {
        var t = BuildUi("hello");
        t.input.text = "hello";

        // ボタンクリック相当：OnConfirmを直接呼ぶ
        t.ctrl.OnConfirm();

        Assert.AreEqual("Correct!", t.label.text);
        yield return null;
    }

    [UnityTest]
    public IEnumerator Confirm_By_OnSubmit_Enter()
    {
        var t = BuildUi("hello");
        t.input.text = "hello";

        // Enterキー相当：onSubmitイベントを発火
        t.input.onSubmit?.Invoke(t.input.text);

        Assert.AreEqual("Correct!", t.label.text);
        yield return null;
    }
}