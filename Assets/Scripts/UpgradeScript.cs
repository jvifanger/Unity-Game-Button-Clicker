using UnityEngine;

public class UpgradeScript : MonoBehaviour
{
    //Codigo para registrar os botões no script
    public GameObject botãoUpgrade1;
    public GameObject botãoUpgrade2;
    public GameObject botãoUpgrade3;
    public GameObject botãoUpgrade4;
    public GameObject botãoUpgrade5;
    public GameObject botãoUpgrade6;
    public GameObject botãoUpgrade7;

    //Variavel privada para identificar qual dos upgrades foram comprados
    private bool upgrade1Bought = false;
    private bool upgrade2Bought = false;
    private bool upgrade3Bought = false;
    private bool upgrade4Bought = false;
    private bool upgrade5Bought = false;
    private bool upgrade6Bought = false;
    private bool upgrade7Bought = false;

    public ClickerScript clickerScript;


    //Função de compra da cada upgrade
    public void Upgrade1()
    {
        if (clickerScript.pontos >= 50 && upgrade1Bought == false)
        {
            upgrade1Bought = true;
            clickerScript.pontos = clickerScript.pontos - 50;
            clickerScript.upgrade1 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade2()
    {
        if (clickerScript.pontos >= 100 && upgrade2Bought == false)
        {
            upgrade2Bought = true;
            clickerScript.pontos = clickerScript.pontos - 100;
            clickerScript.ativarAutoClick();
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade3()
    {
        if (clickerScript.pontos >= 1000 && upgrade3Bought == false)
        {
            upgrade3Bought = true;
            clickerScript.pontos = clickerScript.pontos - 1000;
            clickerScript.upgrade3 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade4()
    {
        if (clickerScript.pontos >= 300 && upgrade4Bought == false)
        {
            upgrade4Bought = true;
            clickerScript.pontos = clickerScript.pontos - 300;
            clickerScript.upgrade4 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade5()
    {
        if (clickerScript.pontos >= 500 && upgrade5Bought == false)
        {
            upgrade5Bought = true;
            clickerScript.pontos = clickerScript.pontos - 500;
            clickerScript.upgrade5 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade6()
    {
        if (clickerScript.pontos >= 1000 && upgrade6Bought == false)
        {
            upgrade6Bought = true;
            clickerScript.pontos = clickerScript.pontos - 1000;
            clickerScript.upgrade6 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    public void Upgrade7()
    {
        if (clickerScript.pontos >= 600 && upgrade7Bought == false)
        {
            upgrade7Bought = true;
            clickerScript.pontos = clickerScript.pontos - 600;
            clickerScript.upgrade7 = true;
            clickerScript.textoPontos.text = "Pontos: " + clickerScript.pontos;
        }
    }

    void Update()
    {
        //Comando para verificar se o player tem os pontos necessarios para comprar upgrade e aparecer na tela o botão, se comprado mesmo com os pontos necessario não vai aparecer mais
        if (clickerScript.pontos >= 50 && upgrade1Bought == false)
        {
            botãoUpgrade1.SetActive(true);
        }
        else
        {
            botãoUpgrade1.SetActive(false);
        }

        if (clickerScript.pontos >= 100 && upgrade2Bought == false)
        {
            botãoUpgrade2.SetActive(true);
        }
        else
        {
            botãoUpgrade2.SetActive(false);
        }

        if (clickerScript.pontos >= 1000 && upgrade3Bought == false && upgrade7Bought == true)
        {
            botãoUpgrade3.SetActive(true);
        }
        else
        {
            botãoUpgrade3.SetActive(false);
        }

        if (clickerScript.pontos >= 300 && upgrade4Bought == false && upgrade1Bought == true)
        {
            botãoUpgrade4.SetActive(true);
        }
        else
        {
            botãoUpgrade4.SetActive(false);
        }

        if (clickerScript.pontos >= 500 && upgrade5Bought == false && upgrade2Bought == true)
        {
            botãoUpgrade5.SetActive(true);
        }
        else
        {
            botãoUpgrade5.SetActive(false);
        }

        if (clickerScript.pontos >= 1000 && upgrade6Bought == false && upgrade2Bought == true)
        {
            botãoUpgrade6.SetActive(true);
        }
        else
        {
            botãoUpgrade6.SetActive(false);
        }
        
        if (clickerScript.pontos >= 600 && upgrade7Bought == false){
            botãoUpgrade7.SetActive(true);
        }
        else
        {
            botãoUpgrade7.SetActive(false);
        }
    }
}
