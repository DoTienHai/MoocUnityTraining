using UnityEngine;
using UnityEngine.UI;

public class RotationPowerNeedle : MonoBehaviour
{
    public int power = 0;
    public int minValue = -100;
    public int maxValue = 100;

    [Header("Needle Settings")]
    public GameObject needleObject;
    public float angleAtMin = 0;
    public float angleAt0 = 0;
    public float angleAtMax = 180f;

    [Header("Power Bar Settings")]
    public GameObject powerBar;
    public float groupPowerBarFillAt0 = 0.1f;
    public float groupPowerBarFillAtMax = 0.9f;

    [Header("Charge Bar Settings")]
    public GameObject chargeBar;
    public float chargeBarFillAt0 = 0.1f;
    public float chargeBarFillAtMin = 0.1f;


    private int currentValue = -1;
    public void SetPower(int newPower)
    {
        power = newPower;
    }
    private Image powerImage;
    private Image chargeImage;
    void Awake()
    {
        powerImage = powerBar.GetComponent<Image>();
        chargeImage = chargeBar.GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (currentValue != power)
        {
            currentValue = power;
            if (currentValue >= 0) // power
            {
                chargeBar.SetActive(false);
                powerBar.SetActive(true);
                float angle = angleAt0 + (angleAtMax - angleAt0) * ((float)(power - 0) / (maxValue - 0));
                needleObject.transform.localEulerAngles = new Vector3(0, 0, angle);
                powerImage.fillAmount = groupPowerBarFillAt0 + (groupPowerBarFillAtMax - groupPowerBarFillAt0) * (float)(power - 0) / (maxValue - 0);
            }
            else // charge
            {
                powerBar.SetActive(false);
                chargeBar.SetActive(true);
                float angle = angleAtMin + (angleAt0 - angleAtMin) * ((float)(power - minValue) / (0 - minValue));
                needleObject.transform.localEulerAngles = new Vector3(0, 0, angle);
                chargeImage.fillAmount = chargeBarFillAt0 - (chargeBarFillAt0 - chargeBarFillAtMin) * (float)(0 - power) / (0 - minValue);
            }
        }
    }
}
