using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class StartButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{


    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(6, 6);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(5, 5);
    }

    public void IniciarJuego()
    {
        SceneManager.LoadScene(1);
        

    }
    private void Update()
    {
        
    }
}
