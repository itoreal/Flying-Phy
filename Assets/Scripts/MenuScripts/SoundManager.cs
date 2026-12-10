using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource efectos, musica;
    public static SoundManager instance { get; private set; }


    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }

    public void ReproducirSonido(AudioClip clip)
    {
        efectos.PlayOneShot(clip);
    }
    public void ReproducirMusica(AudioClip clip)
    {
        musica.clip = clip;
        musica.Play();
    }
  
}
