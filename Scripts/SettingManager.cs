using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{

    public AudioMixer masterMixer;
    public Slider audioSlider;


    //사운드
    public void AudioControl()
    {
        float sound = audioSlider.value;

        if (sound == -40f)
        {
            masterMixer.SetFloat("BGM", -80f);
            masterMixer.SetFloat("SFX", -80f);
        }
        else
        {
            masterMixer.SetFloat("BGM", sound);
            masterMixer.SetFloat("SFX", sound);
        }

    }

}