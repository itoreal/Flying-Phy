using UnityEngine;

public class Avion : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField]private EnemyManager enemymanager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void CambiarAnimaciones()
    {
        if (enemymanager.ballon != null)
        {
            if (enemymanager.ballon.transform.position.y < transform.position.y) { animator.Play("Avion Down"); }
            if (enemymanager.ballon.transform.position.y == transform.position.y) { animator.Play("Avion"); }
            if (enemymanager.ballon.transform.position.y > transform.position.y) { animator.Play("Avion Arriba"); }
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CambiarAnimaciones();
    }
}
