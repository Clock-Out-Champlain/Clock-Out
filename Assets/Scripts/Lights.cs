using UnityEngine;
using System.Collections;

public class Lights : MonoBehaviour
{
    public GameObject officeLight;
    public GameObject redLight1;
    public GameObject redLight2;
    public GameObject redLight3;
    public GameObject redLight4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        officeLight.SetActive(true);
        redLight1.SetActive(true);
        redLight2.SetActive(true);
        redLight3.SetActive(true);
        redLight4.SetActive(true);
    }

    public void TurnOffOfficeLight()
    {
        officeLight.SetActive(false);
    }
}
