using Unity.VisualScripting;
using UnityEngine;

public class DisparoPato : MonoBehaviour
{
    [SerializeField] private GameObject globo;
    [SerializeField] private Vector3 posicionPlayer;
    [SerializeField] private float velocity;
    private float rotacion;
    private void MovimientoBala()
    {
        transform.position +=posicionPlayer * velocity *Time.deltaTime ;
    }

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        globo = GameObject.Find("Ballon");
        if (globo != null) { posicionPlayer = (globo.transform.position - transform.position).normalized;  }  
    }

    // Update is called once per frame
    void Update()
    {

        if (globo != null) { MovimientoBala(); }
    }
}
