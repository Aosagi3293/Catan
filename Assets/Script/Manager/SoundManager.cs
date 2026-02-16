using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance {get; private set;}

    [SerializeField] private AudioSource rouletteAudio;
    [SerializeField] private AudioSource clickAudio;
    [SerializeField] private AudioSource bGM;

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

    private void Start()
    {
        PlayBGM();
    }

    // ダイスロールの開始（ループ）
    public void PlayRouletteAudio()
    {
        rouletteAudio.Play();
    }

    // ダイスロールの停止
    public void StopRouletteAudio()
    {
        rouletteAudio.Stop();
    }

    // クリック音（単発）
    public void PlayClickAudio()
    {
        clickAudio.Play();
    }

    // BGM（ループ）
    public void PlayBGM()
    {
        bGM.Play();
    }
}
