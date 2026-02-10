using UnityEngine;

public class DiceUI : MonoBehaviour
{
    public static DiceUI Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void Open()
    {
        gameObject.SetActive(true);

        GetComponentInChildren<UiText>().ResetUI();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
