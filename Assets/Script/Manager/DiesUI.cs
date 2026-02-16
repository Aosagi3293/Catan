using UnityEngine;

public class DiceUI : MonoBehaviour
{
    public static DiceUI Instance;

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

    public void Open()
    {
        gameObject.SetActive(true);

        GetComponentInChildren<UiText>().ResetUI();

        SoundManager.Instance.PlayRouletteAudio();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
