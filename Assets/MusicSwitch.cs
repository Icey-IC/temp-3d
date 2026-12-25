using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicSwitch : MonoBehaviour
{
    public Toggle Tog;
    public Slider musicslider;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<AudioSource>().enabled = false;
    }

    public void Music()
    {
        if (Tog.isOn)
        {
            GetComponent<AudioSource>().enabled = true;
            GetComponent<AudioSource>().Play();
        }
        if (!Tog.isOn)
        {
            GetComponent<AudioSource>().enabled = false;
            GetComponent<AudioSource>().Stop();
        }

    }

    public void MusicVolume()
    {
        GetComponent<AudioSource>().volume = musicslider.value;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
