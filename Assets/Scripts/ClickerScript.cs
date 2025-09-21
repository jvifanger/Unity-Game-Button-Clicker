using UnityEngine;
using TMPro;
using System.Collections;
using System;
using Unity.VisualScripting;

public class ClickerScript : MonoBehaviour
{

    public int pontos = 0; //Pontos do jogador
    public int receberPontos = 1;

    //Todas as variaveis de upgrade para verificar se estão ativas ou não
    public bool upgrade1 = false;
    public bool upgrade2 = false;
    public bool upgrade3 = false;
    public bool upgrade4 = false;
    public bool upgrade5 = false;
    public bool upgrade6 = false;
    public bool upgrade7 = false;
    //---------------------------------------------------------------------
    public TMP_Text textoPontos; // Comando para conseguir alterar o texto da pontuação
    public float chance = 0f; //Variavel para o contador de chance do upgrade 3
    public float criticalChance = 0f;

    public void calculoDePontos()
    {
        if (upgrade4)//Se o player tiver o upgrade 4 vai receber 5 pontos
        {

            receberPontos = 5;
            if (criticalChance <= 10f && upgrade7 == true)// E se tiver com o upgrade 7 de acerto critico ele vai receber 2x pontos pelo click
            {
                receberPontos = receberPontos * 2;
                Debug.Log("Acerto critico!");
            }

        }
        else if (upgrade1)//Se o player tiver o upgrade 1 ele vai receber 2 pontos
        {
            receberPontos = 2;
            if (criticalChance <= 10f && upgrade7 == true)
            {
                receberPontos = receberPontos * 2;
                Debug.Log("Acerto critico!");
            }
        }
        else //Se nenhum dos dois der certo o player vai receber apenas 1 ponto por click
        {
            receberPontos = 1;
        }
    }

    public void AdicionarPontos()
    {
        criticalChance = UnityEngine.Random.Range(1f, 100f);
        if (upgrade3) //Upgrade 3 - 0,0001% de chance de ganhar 1000000 de pontos
        {
            chance = UnityEngine.Random.Range(1f, 1000000f);
            Debug.Log("Numero sorteado " + chance);
            if (chance <= 2)
            {
                pontos = pontos + 1000000;
                textoPontos.text = "Pontos: " + pontos;
            }
        }

        calculoDePontos();//Usando para calcular quantos pontos o player vai receber com o click
        pontos = pontos + receberPontos;
        textoPontos.text = "Pontos: " + pontos;
    }

    public void ativarAutoClick()
    {
        if (!upgrade2)
        {
            upgrade2 = true;
            StartCoroutine(gerarPontos());
        }
    }
    IEnumerator gerarPontos() //Upgrade 2 - Player ganha 2 pontos por segundo
    {
        while (upgrade2)
        {
            if (upgrade5) //Upgrade 5 - Player começa a ganhar 5 pontos por segundo
            {
                pontos = pontos + 5;
                textoPontos.text = "Pontos: " + pontos;
            }
            else
            {
                pontos = pontos + 2;
                textoPontos.text = "Pontos: " + pontos;
            }
            
            if (upgrade6) //Upgrade 6 - Player começa a ganhar seus pontos em 0.5 segundos
                {
                    yield return new WaitForSeconds(0.5f);
                } else
                { 
                    yield return new WaitForSeconds(1f);
                }
            
        }
     }

}
