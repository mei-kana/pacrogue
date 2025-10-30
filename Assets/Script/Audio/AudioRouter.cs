using UnityEngine;

public class AudioRouter : MonoBehaviour
{
    public AudioSource introBgm;
    public AudioSource normalBgm;
    public AudioSource scaredBgm;
    public AudioSource ghostDeadBgm;

    void StopAll()
    {
        if (introBgm) introBgm.Stop();
        if (normalBgm) normalBgm.Stop();
        if (scaredBgm) scaredBgm.Stop();
        if (ghostDeadBgm) ghostDeadBgm.Stop();
    }

    public void PlayIntro()
    {
        StopAll();
        if (introBgm) introBgm.Play();
    }
    public void PlayNormal()
    {
        StopAll();
        if (normalBgm) normalBgm.Play();
    }
    public void PlayScared()
    {
        StopAll();
        if (scaredBgm) scaredBgm.Play();
    }
    public void PlayGhostDead()
    {
        StopAll();
        if (ghostDeadBgm) ghostDeadBgm.Play();
    }
}