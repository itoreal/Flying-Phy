using UnityEngine;

public class Cascada : MonoBehaviour
{
    [SerializeField] private Ballon ballon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ballon.exploto = true;
            SoundManager.instance.ReproducirSonido(ballon.audioPop);
            SoundManager.instance.ReproducirMusica(ballon.musicaMuerte);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
