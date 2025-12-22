using UnityEngine;
using UnityEngine.UI;

public class SpeedBarControl : MonoBehaviour
{   
    public float fillAt0 = 0.1f;
    public float fillAt260 = 0.9f;
    public int speed = 0;
    private int currentSpeed = -1;
    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
    }
    private Image image;
    void Awake()
    {
        image = GetComponent<Image>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentSpeed != speed)
        {
            currentSpeed = speed;
            image.fillAmount = fillAt0 + (fillAt260 - fillAt0) * (float)speed / 260;
        }
    }
}
