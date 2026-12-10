using UnityEngine;

public class CerdoMenu : MonoBehaviour
{
    [SerializeField] private AudioClip oink;
    [SerializeField] private AudioClip musicaMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Oink()
    {
        SoundManager.instance.ReproducirSonido(oink);
    }


    void Start()
    {
        SoundManager.instance.ReproducirMusica(musicaMenu);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
