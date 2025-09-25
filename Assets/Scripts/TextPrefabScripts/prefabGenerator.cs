using System.Numerics;
using UnityEngine;


//Todo esse codigo é para gerar um numero que seja +1 ou +2 ou +5 em cima do botão, algo legal de colocar me jogos clickers
public class prefabGenerator : MonoBehaviour
{
    public GameObject textPrefab;//Aqui eu pego o prefab que eu criei do texto
    public RectTransform areaCanvas;//Aqui eu coloco o canvas da onde eu quero pegar a posição e gerar o texto

    public void gerarTexto(int valor)
    {
        GameObject prefabClone = Instantiate(textPrefab); //Como o texto é excluido depois de um tempo ele cria um clone do prefab para assim cada um tenha o seu tempo de vida proprio

        UnityEngine.Vector2 posAleatoria = new UnityEngine.Vector2( //Este comando é para calcular uma posição aleatoria dentro do canvas e gerar os pontos
            Random.Range(-areaCanvas.rect.width / 2f, areaCanvas.rect.width / 2f),
            Random.Range(-areaCanvas.rect.height / 2f, areaCanvas.rect.height / 2f)
        );

        prefabClone.GetComponent<RectTransform>().anchoredPosition = posAleatoria;

        prefabClone.SetActive(true);
        prefabClone.GetComponent<textPrefabScript>().Configurar(valor, areaCanvas); //Aqui é usado para colocar o texto do valor em cada texto
    }
}
