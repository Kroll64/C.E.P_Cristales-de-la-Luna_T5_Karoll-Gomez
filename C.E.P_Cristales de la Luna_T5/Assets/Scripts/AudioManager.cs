using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource musica;

    public void ToggleMute()
    {
        musica.mute = !musica.mute;
    }
}