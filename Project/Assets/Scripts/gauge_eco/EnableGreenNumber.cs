using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Number
{
    public GameObject numberCanvas;
    public int numberValue;

}



public class EnableGreenNumber : MonoBehaviour
{
    public int speed = 0;
    private int currentSpeed = -1;
    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
    }
    public List<Number> targets = new List<Number>();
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
            foreach (var target in targets)
            {
                if (currentSpeed >= target.numberValue)
                {
                    target.numberCanvas.SetActive(true);
                }
                else
                {
                    target.numberCanvas.SetActive(false);
                }
            }
        }

    }
}
