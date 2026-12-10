using Unity.Mathematics;
using UnityEngine;

public class Pato : MonoBehaviour
{
    [SerializeField] private AudioClip disparoSound;
    [SerializeField] private EnemyManager enemy;
    [SerializeField] private GameObject bala;
    [SerializeField] private Ballon ballon;
    [SerializeField] private Animator animator;
    [SerializeField] private float tiempoRecarga;
    [SerializeField] private float tiempoAnimacion;
    [SerializeField] private float tiempoAnimacionActual;
    [SerializeField] private float recargaActual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Disparo()
    {
        if (enemy.muerto == false)
        {
            recargaActual -= Time.deltaTime;
            if (recargaActual <= 0 && ballon != null)
            {
                tiempoAnimacionActual -= Time.deltaTime;
                animator.Play("Pato Laser");

            }
        }
    }


    void Start()
    {
        animator.Play("Pato Idle");
        ballon = GameObject.Find("Ballon").GetComponent<Ballon>();
        tiempoAnimacionActual = tiempoAnimacion;
        recargaActual = tiempoRecarga;
    }

    // Update is called once per frame
    void Update()
    {
        if (tiempoAnimacionActual <= 0) { animator.Play("Pato Idle");SoundManager.instance.ReproducirSonido(disparoSound); Instantiate(bala, transform.position, Quaternion.Euler(0, 0, 0)); recargaActual = tiempoRecarga; tiempoAnimacionActual = tiempoAnimacion; }
            Disparo();
        
    }
}
