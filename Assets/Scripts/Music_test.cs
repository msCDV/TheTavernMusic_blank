using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;

public class Music_test : MonoBehaviour
{

    public FMODUnity.StudioEventEmitter tavernEmitter;
    bool isMusicPlaying = false;

    // Start is called before the first frame update
    void Start()
    {
        tavernEmitter.SetParameter("Switch_parts", 0);
        tavernEmitter.Play();
        isMusicPlaying = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (isMusicPlaying)
            {
                tavernEmitter.Stop();
                isMusicPlaying = !isMusicPlaying;
            }
            else
            {
                tavernEmitter.Play();
                isMusicPlaying = !isMusicPlaying;
            }
        }                
    }
}
