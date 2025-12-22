using UnityEngine;

public class RotationNeedle : MonoBehaviour
{
    public int speed = 0;
    public float angleAt0 = 0;
    public float angleAt260 = 180f;

    private int currentSpeed = -1;
    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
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
            float angle = angleAt0 + (angleAt260 - angleAt0) * ((float)speed / 260f);
            transform.localEulerAngles = new Vector3(0, 0, angle);
        }
    }
}
