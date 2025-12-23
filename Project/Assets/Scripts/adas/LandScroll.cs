using UnityEngine;

public class LaneScroll : MonoBehaviour
{
    public float scrollSpeed = 1f;

    private Material mat;
    private Vector2 offset;

    public void SetSpeed(int newSpeed)
    {
        scrollSpeed = newSpeed/500f;
    }

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        offset = mat.mainTextureOffset;
    }

    void Update()
    {
        offset.y -= scrollSpeed * Time.deltaTime;
        mat.mainTextureOffset = offset;
    }
}
