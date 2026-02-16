using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class UiText : MonoBehaviour
{
    Button diceA;
    Button diceB;
    Label totalLog;

    bool isRolling = true;

    bool isAStopped = false;
    bool isBStopped = false;

    bool isTotalShowing = false;

    private void Start()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        diceA = root.Q<Button>("DiesALog");
        diceB = root.Q<Button>("DiesBLog");
        totalLog = root.Q<Label>("TotalLog");

        // クリックイベント登録
        diceA.clicked += StopDiceA;
        diceB.clicked += StopDiceB;

        // 非表示
        root.style.display = DisplayStyle.None;
    }

    public void ResetUI()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // 表示
        root.style.display = DisplayStyle.Flex;

        diceA = root.Q<Button>("DiesALog");
        diceB = root.Q<Button>("DiesBLog");
        totalLog = root.Q<Label>("TotalLog");

        // クリックイベント登録
        diceA.clicked += StopDiceA;
        diceB.clicked += StopDiceB;

        // ボタン表示
        diceA.style.display = DisplayStyle.Flex;
        diceB.style.display = DisplayStyle.Flex;

        // テキスト非表示
        totalLog.style.display = DisplayStyle.None;

        isRolling = true;

        isAStopped = false;
        isBStopped = false;

        isTotalShowing = false;

        diceA.text = "";
        diceB.text = "";
    }

    private void Update()
    {
        if(!isAStopped) diceA.text = $"{Random.Range(1, 7)}";
        if(!isBStopped) diceB.text = $"{Random.Range(1, 7)}";
    }

    void StopDiceA()
    {
        SoundManager.Instance.PlayClickAudio();

        if(isAStopped) return;

        isAStopped = true;

        int value = GameManager.Instance.diesAResult;
        diceA.text = $"{value}";

        CheckBothStopped();
    }

    void StopDiceB()
    {
        SoundManager.Instance.PlayClickAudio();
        
        if(isBStopped) return;

        isBStopped = true;

        int value = GameManager.Instance.diesBResult;
        diceB.text = $"{value}";

        CheckBothStopped();
    }

    // 両方停止確認
    void CheckBothStopped()
    {
        if(isAStopped && isBStopped)
        {
            isRolling = false;

            SoundManager.Instance.StopRouletteAudio();

            StartCoroutine(ShowTotalAfterDelay());
        }
    }

    // 1.5秒後トータルログ非表示
    IEnumerator ShowTotalAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);

        int total =
            GameManager.Instance.diesAResult +
            GameManager.Instance.diesBResult;

        totalLog.text = $"合計：{total}";
        totalLog.style.display = DisplayStyle.Flex;

        // ボタン非表示
        diceA.style.display = DisplayStyle.None;
        diceB.style.display = DisplayStyle.None;

        isTotalShowing = true;
        
        // 資源配布

        ResourceDistributor.Instance.Distribute(total);

        yield return new WaitForSeconds(2f);
        EndDiceUI();
    }

    // UI終了
    void EndDiceUI()
    {
        totalLog.style.display = DisplayStyle.None;

        DiceUI.Instance.Close();

        // ターン進行
        TurnManager.Instance.ChangeState(TurnState.Action);
    }
}
