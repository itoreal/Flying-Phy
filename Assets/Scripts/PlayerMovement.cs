using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private AudioClip inflarClip, musicaJuego;
    private float duracionSonido;
    private float duracionSonidoOriginal = 0.745f;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject ballon;
    [SerializeField] private Ballon ballonScript ;
    [SerializeField] private BoxCollider2D collider;
    private Vector3 dimencionesBallon;
    [SerializeField] private Camera cam;
    [SerializeField] private Rigidbody2D rigidbody2D;
    [SerializeField] private float velocity;
    [SerializeField] private float potenciaJump;
    private Vector2 horizontal;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void Inflar()
    {
        ballon.transform.position = new Vector2(ballon.transform.position.x, ballon.transform.position.y + Time.deltaTime );
        ballon.transform.localScale = new Vector2(ballon.transform.localScale.x + Time.deltaTime, ballon.transform.localScale.y + Time.deltaTime);
        rigidbody2D.gravityScale = rigidbody2D.gravityScale - Time.deltaTime * 0.1f;
        duracionSonido -= Time.deltaTime;
        if (duracionSonido <= 0) { SoundManager.instance.ReproducirSonido(inflarClip); duracionSonido = duracionSonidoOriginal; }
    }
    private void desinflar()
    {
        if (ballon.transform.localScale.x > dimencionesBallon.x)
        {
            animator.Play("Player Idle");
            ballon.transform.position = new Vector2(ballon.transform.position.x, ballon.transform.position.y - Time.deltaTime * 0.5f);
            ballon.transform.localScale = new Vector2(ballon.transform.localScale.x - Time.deltaTime * 0.5f, ballon.transform.localScale.y - Time.deltaTime *0.5f);
            rigidbody2D.gravityScale = rigidbody2D.gravityScale + Time.deltaTime * 0.05f;
        }
        else { ballon.transform.localScale = dimencionesBallon;rigidbody2D.gravityScale = 1; }
    }
    private void Jump()
    {
        if (!ballonScript.exploto)
        {
            if (Input.GetMouseButtonDown(0))
            {
                SoundManager.instance.ReproducirSonido(inflarClip);
                duracionSonido = duracionSonidoOriginal;
            }
            if (Input.GetMouseButton(0))
            {
                animator.Play("Cerdo Soplando");
                horizontal = cam.ScreenToWorldPoint(Input.mousePosition);
                if (transform.position.x < horizontal.x) { velocity = 3; }
                if (transform.position.x > horizontal.x) { velocity = -3; }
                rigidbody2D.totalForce = new Vector2(rigidbody2D.totalForce.x, 0);
                rigidbody2D.linearVelocityX = velocity;
                rigidbody2D.linearVelocityY = potenciaJump;
                Inflar();
            }
            else { desinflar(); }
        }
    }
    private void Death()
    {
        animator.Play("Player Death");
        collider.enabled = false; 
        rigidbody2D.linearVelocityX = 0;
        
    }
    
    
    void Start()
    {
        SoundManager.instance.ReproducirMusica(musicaJuego);
        duracionSonido = duracionSonidoOriginal;
        dimencionesBallon = ballon.transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        if (rigidbody2D.linearVelocityX < 0) { transform.localScale = new Vector3(1, 1, 1); }
        if (rigidbody2D.linearVelocityX > 0) { transform.localScale = new Vector3(-1, 1, 1); }
        Jump();
        if (ballonScript.exploto) { Death();}
    }
}
