using UnityEngine;
using TMPro;
using System.Collections;
using System;
using Unity.VisualScripting;

public class ClickerScript : MonoBehaviour
{

    public int pontos = 0; //Pontos do jogador

    //Todas as variaveis de upgrade para verificar se estão ativas ou não
    public bool upgrade1 = false;
    public bool upgrade2 = false;
    public bool upgrade3 = false;
    public bool upgrade4 = false;
    public bool upgrade5 = false;
    public bool upgrade6 = false;
    //---------------------------------------------------------------------
    public TMP_Text textoPontos; // Comando para conseguir alterar o texto da pontuação
    public float chance = 0f; //Variavel para o contador de chance do upgrade 3

    public void AdicionarPontos()
    {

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

        if (upgrade4) //Upgrade 4 - Ganha 5 pontos por click
        {
            pontos = pontos + 5;
        }
        else if (upgrade1) //Upgrade 2 - Ganha 2 pontos por click
        {
            pontos = pontos + 2;
        }
        else //Se nenhum dos upgrades estivem comprados o player ganha apenas 1 ponto por click
        {
            pontos++;
        }        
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
