using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ScreenShaderController : MonoBehaviour
{
    public Material glitchMat;
    public float noiseAmount;
    public float glitchStrength;
    public float colorNoiseAmount;
    public float colorGlitchStrength;
    public Color glitchColor;

    public Animator anim;

    void Update()
    {
        glitchMat.SetFloat("_NoiseAmount", noiseAmount);
        glitchMat.SetFloat("_GlitchStrength", glitchStrength);
        glitchMat.SetFloat("_ColorNoiseAmount", colorNoiseAmount);
        glitchMat.SetFloat("_ColorGlitchStrength", colorGlitchStrength);
        glitchMat.SetColor("_GlitchColor", glitchColor);
    }

    public void PlayGlitchAnimation()
    {
        anim.Play("MalDeathGlitchAnimation");
    }
}
