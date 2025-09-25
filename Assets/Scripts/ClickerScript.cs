using UnityEngine;
using TMPro;
using System.Collections;
using System;
using Unity.VisualScripting;
using System.Linq;

public class ClickerScript : MonoBehaviour
{

    public UpgradeScript upgradeScript;
    public prefabGenerator prefabGenerator;
    public int pontos = 0; //Pontos do jogador
    public int receberPontos = 1;
    //---------------------------------------------------------------------
    public TMP_Text textoPontos; // Comando para conseguir alterar o texto da pontuação
    public TMP_Text textoPontosGanhos;// Comando para criar o texto e mostrar quanto o player está ganhando por click
    public float chance = 0f; //Variavel para o contador de chance do upgrade 3
    public float criticalChance = 0f;//Valor para verificar a chance do acerto critico



    //Comando que calcula quantos pontos o player vai ganhar
    public void calculoDePontos()
    {
        if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.clickerUpgrade2))//Se o player tiver o upgrade 4 vai receber 5 pontos
        {

            receberPontos = 5;
            if (criticalChance <= 10f && upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.criticalClick))// E se tiver com o upgrade 7 de acerto critico ele vai receber 2x pontos pelo click
            {
                receberPontos = receberPontos * 2;
                Debug.Log("Acerto critico!");
            }

        }
        else if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.clickerUpgrade1))//Se o player tiver o upgrade 1 ele vai receber 2 pontos
        {
            receberPontos = 2;
            if (criticalChance <= 10f && upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.criticalClick))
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
    //------------------------------------------------------

    //E o comando que o player executa quando aperta o botão e que é responsavel para a execução do resto do codigo
    public void AdicionarPontos()
    {
        criticalChance = UnityEngine.Random.Range(1f, 100f);
        if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.goldButton)) //Upgrade 3 - 0,0001% de chance de ganhar 1000000 de pontos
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
        prefabGenerator.gerarTexto(receberPontos);//Vai executar o codigo do script de gerador de texto
        pontos = pontos + receberPontos;
        textoPontos.text = "Pontos: " + pontos;
    }

    public void ativarAutoClick()
    {
        if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.autoClicker1))
        {
            StartCoroutine(gerarPontos());
        }
    }


    IEnumerator gerarPontos() //Upgrade 2 - Player ganha 2 pontos por segundo
    {
        while (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.autoClicker1))
        {
            if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.autoClicker2)) //Upgrade 5 - Player começa a ganhar 5 pontos por segundo
            {
                pontos = pontos + 5;
                textoPontos.text = "Pontos: " + pontos;
            }
            else
            {
                pontos = pontos + 2;
                textoPontos.text = "Pontos: " + pontos;
            }

            if (upgradeScript.upgradesCompradosReadOnly.Contains(Upgrades.speedBoost)) //Upgrade 6 - Player começa a ganhar seus pontos em 0.5 segundos
            {
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }

        }
    }


    void Update()
    {

    }
}
