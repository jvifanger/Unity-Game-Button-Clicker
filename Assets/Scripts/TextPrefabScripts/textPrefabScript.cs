using UnityEngine;
using UnityEngine.UI;
using TMPro;

//Ja este codigo existe em cada texto clone, ele funciona para o tempo de vida separado de cada um e para editar o texto dentro dele e colocar o valor exato ganhado
public class textPrefabScript : MonoBehaviour
{
    private float prefabTimer = 3f;

    void Start()
    {
        Destroy(gameObject, prefabTimer);
    }

    public void Configurar(int valor, Transform parent)
    {
        GetComponent<TextMeshProUGUI>().text = "+" + valor;
        transform.SetParent(parent, false);
    }
}
