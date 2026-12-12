using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class StartButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private AudioClip sonidoPasarMouse,sonidoClick;

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(3, 5);
        SoundManager.instance.ReproducirSonido(sonidoPasarMouse);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(2, 4);
    }

    public void IniciarJuego()
    {
        SoundManager.instance.ReproducirSonido(sonidoClick);
        SceneManager.LoadScene(1);
        

    }
    private void Update()
    {
        
    }
}
