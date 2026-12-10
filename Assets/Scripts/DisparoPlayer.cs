using Unity.VisualScripting;
using UnityEngine;

public class DisparoPlayer : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private AtaquePlayer ataque;
    private Vector3 direccion;
    [SerializeField]private float velocity = 10f;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ataque = GameObject.FindGameObjectWithTag("Player").GetComponent<AtaquePlayer>();
        direccion = -ataque.direccionAtaque.normalized;
    }

    // Update is called once per frame
    void Update()
    {
     
    }
    private void FixedUpdate()
    {


        rigidbody.linearVelocity = direccion * velocity;
    }
}
