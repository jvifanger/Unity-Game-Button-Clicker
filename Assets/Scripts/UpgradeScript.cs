using System.Collections.Generic;
using UnityEngine;

public enum Upgrades //Lista de enum para todos os upgrades
    {
        clickerUpgrade1,
        clickerUpgrade2,
        autoClicker1,
        autoClicker2,
        criticalClick,
        goldButton,
        speedBoost
    }

[System.Serializable]
public class Upgrade //Classe para poder colocar os valores de cada botão pelo unity inspector
{
    public Upgrades upgrade;
    public int custo;
}
    

public class UpgradeScript : MonoBehaviour
{

    private HashSet<Upgrades> upgradesComprados = new HashSet<Upgrades>(); //Criando a lista para os upgrades comprados
    public IReadOnlyCollection<Upgrades> upgradesCompradosReadOnly => upgradesComprados;//Criando uma lista de apenas leitura para o script de clicker poder verificar quais upgrades foram comprados
    public List<Upgrade> upgradesDisponiveis;// Lista dos valores de cada upgrade

    //Codigo para registrar os botões no script
    public GameObject botãoUpgrade1;
    public GameObject botãoUpgrade2;
    public GameObject botãoUpgrade3;
    public GameObject botãoUpgrade4;
    public GameObject botãoUpgrade5;
    public GameObject botãoUpgrade6;
    public GameObject botãoUpgrade7;

    public ClickerScript clickerScript;


    //Função de compra da cada upgrade
    public void BuyUpgrade(Upgrades upgrade)// função que verificar se o player tem os pontos necessario para o upgrade desejado, e se tiver é adicionado a lista dos upgrades comprados
    {
        Upgrade teste = upgradesDisponiveis.Find(u => u.upgrade == upgrade);
        if (clickerScript.pontos >= teste.custo && !upgradesComprados.Contains(upgrade))
        {
            clickerScript.pontos -= teste.custo;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
            upgradesComprados.Add(upgrade);
        }
    }

    //Aqui é o codigo para cada botão ter o seu respectivo upgrade
    public void buyClickerUpgrade1()
    {
        BuyUpgrade(Upgrades.clickerUpgrade1);
    }
    public void buyClickerUpgrade2()
    {
        BuyUpgrade(Upgrades.clickerUpgrade2);
    }
    public void buyAutoClicker1()
    {
        BuyUpgrade(Upgrades.autoClicker1);
        clickerScript.ativarAutoClick();
    }
    public void buyAutoCLicker2()
    {
        BuyUpgrade(Upgrades.autoClicker2);
    }
    public void buyCriticalClicker()
    {
        BuyUpgrade(Upgrades.criticalClick);
    }
    public void buyGoldButton()
    {
        BuyUpgrade(Upgrades.goldButton);
    }
    public void buySpeedBoost()    
    {
        BuyUpgrade(Upgrades.speedBoost);
    }

    void Update()
    {
        //Comando para verificar se o player tem os pontos necessarios para comprar upgrade e aparecer na tela o botão, se comprado mesmo com os pontos necessario não vai aparecer mais
        if (clickerScript.pontos >= 50 && !upgradesComprados.Contains(Upgrades.clickerUpgrade1))
        {
            botãoUpgrade1.SetActive(true);
        }
        else
        {
            botãoUpgrade1.SetActive(false);
        }

        if (clickerScript.pontos >= 300 && !upgradesComprados.Contains(Upgrades.clickerUpgrade2) && upgradesComprados.Contains(Upgrades.clickerUpgrade1))
        {
            botãoUpgrade2.SetActive(true);
        }
        else
        {
            botãoUpgrade2.SetActive(false);
        }

        if (clickerScript.pontos >= 100 && !upgradesComprados.Contains(Upgrades.autoClicker1))
        {
            botãoUpgrade3.SetActive(true);
        }
        else
        {
            botãoUpgrade3.SetActive(false);
        }

        if (clickerScript.pontos >= 500 && !upgradesComprados.Contains(Upgrades.autoClicker2) && upgradesComprados.Contains(Upgrades.autoClicker1))
        {
            botãoUpgrade4.SetActive(true);
        }
        else
        {
            botãoUpgrade4.SetActive(false);
        }

        if (clickerScript.pontos >= 600 && !upgradesComprados.Contains(Upgrades.criticalClick))
        {
            botãoUpgrade5.SetActive(true);
        }
        else
        {
            botãoUpgrade5.SetActive(false);
        }

        if (clickerScript.pontos >= 1000 && !upgradesComprados.Contains(Upgrades.goldButton) && upgradesComprados.Contains(Upgrades.criticalClick))
        {
            botãoUpgrade6.SetActive(true);
        }
        else
        {
            botãoUpgrade6.SetActive(false);
        }

        if (clickerScript.pontos >= 1000 && !upgradesComprados.Contains(Upgrades.speedBoost) && upgradesComprados.Contains(Upgrades.autoClicker1))
        {
            botãoUpgrade7.SetActive(true);
        }
        else
        {
            botãoUpgrade7.SetActive(false);
        }

    }
}
