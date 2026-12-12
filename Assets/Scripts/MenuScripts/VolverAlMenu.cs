using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class VolverAlMenu : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    [SerializeField] private AudioClip sonidoPasarMouse,sonidoClick;

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(2, 3,1);
        SoundManager.instance.ReproducirSonido(sonidoPasarMouse);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(1, 2,1);
    }
    public void VolverMenu()
    {
        SoundManager.instance.ReproducirSonido(sonidoClick);
        SceneManager.LoadScene(0);
        
    }
    private void Update()
    {
        
    }


}
