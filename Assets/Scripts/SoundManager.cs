using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource SFX_Source;
    public AudioClip flop, hit, point;

    public void Play_Flop()
    {
        SFX_Source.PlayOneShot(flop);
    }

    public void Play_Hit()
    {
        SFX_Source.PlayOneShot(hit);
    }

    public void Play_Point()
    {
        SFX_Source.PlayOneShot(point);
    }
}
