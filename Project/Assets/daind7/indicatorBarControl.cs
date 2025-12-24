using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class indicatorBarControl : MonoBehaviour
{
    [Range(-50f, 100f)]
    public float power_value = 0f;

    public Image speedPower;

    [Header("Speed Settings")]
    private float startupSpeed = 120f;
    private float loopSpeed = 20f;

    private Animator animator;
    private RectTransform indicatorBar;

    void Awake()
    {
        animator = GetComponent<Animator>();
        indicatorBar = GetComponent<RectTransform>();
    }

    void Start()
    {
        StartCoroutine(PowerSequence());
    }

    void Update()
    {
        animator.SetFloat("Power", power_value);


        if (speedPower != null)
        {
            speedPower.fillAmount = Mathf.Clamp01(power_value / 100f);
        }
    }

    void LateUpdate()
    {
        if (power_value > 65f)
        {
            indicatorBar.localEulerAngles = new Vector3(0f, -180f, 0f);
        }
        else if (power_value < -20f)
        {
            indicatorBar.localEulerAngles = new Vector3(1f, 4f, 40f);
        }
        else
        {
            indicatorBar.localEulerAngles = Vector3.zero;
        }

    }

    IEnumerator PowerSequence()
    {
        yield return MovePower(-40f, 95f, startupSpeed);

        yield return MovePower(95f, 30f, startupSpeed);

        while (true)
        {
            float target;

            if (Random.value < 0.5f)
            {
                target = Random.Range(20f, power_value - 5f);
            }
            else
            {
                target = Random.Range(power_value + 5f, 30f);
            }

            target = Mathf.Clamp(target, 20f, 30f);

            yield return MovePower(power_value, target, loopSpeed);
            yield return new WaitForSeconds(0.15f);
        }

    }

    IEnumerator MovePower(float from, float to, float speed)
    {
        power_value = from;

        while (!Mathf.Approximately(power_value, to))
        {
            power_value = Mathf.MoveTowards(
                power_value,
                to,
                speed * Time.deltaTime
            );
            yield return null;
        }
    }
}
