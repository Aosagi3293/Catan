using UnityEngine;

public enum GameState
{
    Start,
    Setup,
    Play,
    Result
}

public class GameManager : MonoBehaviour
{
    // シングルトンの実装
    public static GameManager Instance {get; private set;}

    public int diesAResult;
    public int diesBResult;

    private void Awake()
    {
        // If文でInstanceがnullでない、かつInstanceが自分自身でない場合はインスタンスを破壊する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // そうでなければInstanceに自分自身を代入する
        Instance = this;
    }

    // ダイスの結果を記録s
    public void DiceResult(int i, int dies)
    {
        if(i == 0) diesAResult = dies;
        else diesBResult = dies;
    }
}
