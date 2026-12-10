using UnityEngine;

public class Spawneo : MonoBehaviour
{
    [SerializeField] private GameObject[] enemigos;
    [SerializeField] private Vector3[] posicionSpawneo;
    private Vector3 posicionSpawn;
    [SerializeField] private float tiempoSpawneo;
    [SerializeField] private Ballon ballon;
    private int valorEnemigo;
    private float tiempoActual;


    private void Spawn()
    {if (ballon.exploto == false)
        {
            valorEnemigo = Mathf.RoundToInt(Random.Range(0, 2));
            tiempoActual -= Time.deltaTime;
            if (tiempoActual <= 0)
            {
                posicionSpawn = new Vector3(posicionSpawneo[0].x, Random.Range(posicionSpawneo[0].y, posicionSpawneo[1].y), 0);
                Instantiate(enemigos[valorEnemigo], posicionSpawn, Quaternion.Euler(0, 0, 0));
                tiempoActual = tiempoSpawneo;

            }
        }
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tiempoActual = tiempoSpawneo;
    }

    // Update is called once per frame
    void Update()
    {
        Spawn();
    }
}
