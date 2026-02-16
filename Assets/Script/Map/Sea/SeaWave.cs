using UnityEngine;

public class SeaWave : MonoBehaviour
{
    Renderer rend;
    Vector2 offset;

    [SerializeField] float speedX = 0.02f;
    [SerializeField] float speedY = 0.0f;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        offset.x += speedX * Time.deltaTime;
        offset.y += speedY * Time.deltaTime;

        rend.material.SetTextureOffset("_BaseMap", offset);
    }
}