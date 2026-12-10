using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private AudioClip muerteSonido;
    [SerializeField] private BoxCollider2D collider2D;
    [SerializeField] private Renderer render;
    [SerializeField] private Material deathMaterial;
    [SerializeField] public GameObject ballon;
    public bool muerto;
    private float tiempoDestruir = 1;
    private float tiempoDestruirActual;
    [SerializeField] public float velocity;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Ataque"))
        {
            collider2D.enabled = false;
            Destroy(collision.gameObject);
            Death();
           
        }

        
    }
    private void Death()
    {
        render.material = deathMaterial;
        muerto = true;
        SoundManager.instance.ReproducirSonido(muerteSonido);
    }
    private void TiempoMuerte()
    {
        if (muerto == true)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y - 1 * Time.deltaTime);
            tiempoDestruirActual -= Time.deltaTime;
            if (tiempoDestruirActual <= 0) { Destroy(gameObject); }
        }
    }
    void Start()
    {
        ballon = GameObject.Find("Ballon");
        tiempoDestruirActual = tiempoDestruir;
    }

    // Update is called once per frame
    void Update()
    {   if (ballon != null && muerto == false)
        {
            transform.position = Vector2.MoveTowards(transform.position, ballon.transform.position, velocity * Time.deltaTime);
            if (transform.position.x < ballon.transform.position.x) { transform.localScale = new Vector3(-3, 3, 1); }
            if (transform.position.x > ballon.transform.position.x) { transform.localScale = new Vector3(3, 3, 1); }
        }
        TiempoMuerte();
    }
}
