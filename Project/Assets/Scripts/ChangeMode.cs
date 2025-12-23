using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeMode : MonoBehaviour
{
    public GameObject gaugeEco;
    public GameObject gaugeComfort;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            bool aIsActive = gaugeEco.activeSelf;

            gaugeEco.SetActive(!aIsActive);
            gaugeComfort.SetActive(aIsActive);
        }
    }
}
