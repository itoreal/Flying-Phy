using Unity.Mathematics;
using UnityEngine;

public class AtaquePlayer : MonoBehaviour
{
    [SerializeField] private AudioClip escupitajo;
    [SerializeField] private Ballon ballon; 
    public Vector3 direccionAtaque;
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject bullet;
    private bool recargando;
    [SerializeField]private float tiempoRecarga;
    private void LanzarBala()
    {
        if (!ballon.exploto)
        {
            if (Input.GetMouseButtonDown(1) && recargando == false) { direccionAtaque = transform.localPosition - cam.ScreenToWorldPoint(Input.mousePosition); Instantiate(bullet, transform.position, quaternion.Euler(0));SoundManager.instance.ReproducirSonido(escupitajo); recargando = true; }
            if (recargando) { tiempoRecarga -= Time.deltaTime; }
            if (tiempoRecarga <= 0) { recargando = false; tiempoRecarga = 0.2f; }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        LanzarBala();
        
    }
}
