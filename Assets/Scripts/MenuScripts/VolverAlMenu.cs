using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class VolverAlMenu : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(5, 5);

    }
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(4, 4);
    }
    public void VolverMenu()
    {
        SceneManager.LoadScene(0);
    }
    private void Update()
    {
        
    }


}
