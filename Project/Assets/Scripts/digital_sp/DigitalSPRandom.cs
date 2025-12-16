using UnityEngine;
using System.Reflection;
using System.Collections.Generic;

public enum RandomValueType
{
    Int,
    String
}

[System.Serializable]
public class TargetConfig
{
    [Tooltip("Target script that will receive the random value")]
    public MonoBehaviour targetScript;

    [Tooltip("Name of the method to invoke on the target script (e.g. SetText)")]
    public string methodName;

    [Tooltip("Type of value passed to the target method")]
    public RandomValueType targetType;
}


public class DigitalSPRandom : MonoBehaviour
{
    [Header("Timing")]
    [Tooltip("Time interval (in seconds) between each random update")]
    public float interval = 0.2f;

    [Header("Random Configuration")]
    [Tooltip("Maximum delta applied per update")]
    [Min(0)]
    public int deltaMax = 10;

    [Tooltip("Maximum allowed value after applying delta")]
    public int maxValue = 100;

    [Tooltip("Minimum allowed value after applying delta")]
    public int minValue = 0;

    [Header("Targets")]
    [Tooltip("List of target configurations that will receive the generated value")]
    public List<TargetConfig> targets = new List<TargetConfig>();

    private float timer = 0f;
    private int currentValue = 0;
    void CallTarget(TargetConfig target,object value)
    {
        if (target.targetScript == null || string.IsNullOrEmpty(target.methodName))
            Debug.LogError("Invalid target configuration.");
        else
        {
            //Debug.Log("oke co target");
            MethodInfo method = target.targetScript.GetType().GetMethod(target.methodName);

            if (method != null)
            {
                method.Invoke(target.targetScript, new object[] { value });
            }
            else
            {
                Debug.LogWarning("Method not found: " + target.methodName);
            }
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;

            if (deltaMax <= 0)
                deltaMax = -deltaMax;
            currentValue -= Random.Range(-deltaMax, deltaMax);
            if (currentValue > maxValue)
            {
                currentValue = maxValue;
            }
            if (currentValue < minValue)
            {
                currentValue = minValue;
            }

            foreach (var target in targets)
            {
                switch (target.targetType)
                {
                    case RandomValueType.Int:
                        CallTarget(target, currentValue);
                        break;
                    case RandomValueType.String:
                        //Debug.Log("Calling target with string value: " + value.ToString() + "");
                        CallTarget(target, currentValue.ToString());
                        break;
                }
            }


            //Debug.Log("Random value: " + currentValue);
        }
    }

}
