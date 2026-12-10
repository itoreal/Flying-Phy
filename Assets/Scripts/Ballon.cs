using UnityEngine;

public class Ballon : MonoBehaviour
{
    [SerializeField] public AudioClip audioPop, musicaMuerte;
    [SerializeField] private LineRenderer hilo;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject volverMenu;
    private float tienpoPop = 0.42f;
    public bool exploto;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy")||collision.collider.CompareTag("AtaqueEnemy"))
        { 
            exploto = true;
            animator.Play("Ballon Pop");
            SoundManager.instance.ReproducirSonido(audioPop);
            SoundManager.instance.ReproducirMusica(musicaMuerte);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("AtaqueEnemy"))
        {
            exploto = true;
            SoundManager.instance.ReproducirSonido(audioPop);
            SoundManager.instance.ReproducirMusica(musicaMuerte);

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (exploto == true) { tienpoPop -= Time.deltaTime; animator.Play("Ballon Pop");}
        if (tienpoPop <= 0) {volverMenu.SetActive(true) ; Destroy(gameObject); }
        hilo.SetPosition(0, player.transform.position);
        hilo.SetPosition(1, transform.position );
    }
}
