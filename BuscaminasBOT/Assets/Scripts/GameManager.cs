using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject startMenu;
    [SerializeField] public GameObject endMenu;
    [SerializeField] public GameObject mensajeError;
    [SerializeField] public GameObject panelMinas;

    public static GameManager instance;
    public bool endgame;

    private void Awake()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        startMenu.SetActive(true);
        endMenu.SetActive(false);
        mensajeError.SetActive(false);
        panelMinas.SetActive(false);
        endgame = false;
    }

    public void GameStart()
    {
        bool alturaErronea = true;
        bool anchoErronea = true;
        bool bombasErronea = true;

        int altura = int.Parse(StartMenu.instance.height.text);
        if (altura > 0 && altura < 21)
        {
            Generator.gen.setHeight(altura);
            alturaErronea = false;
        }

        int ancho = int.Parse(StartMenu.instance.width.text);
        if(ancho > 0 && ancho < 21)
        {
            Generator.gen.setWidth(ancho);
            anchoErronea = false;
        }

        int bombas = int.Parse(StartMenu.instance.bombs.text);
        if(bombas > 0 && bombas < (altura * ancho) ){
            Generator.gen.setBombsNumber(bombas);
            bombasErronea = false;
        }

        if(alturaErronea || anchoErronea || bombasErronea)
        {
            mensajeError.SetActive(true);
        } else
        {
            Generator.gen.Generate();

            startMenu.SetActive(false);
            panelMinas.SetActive(true);
        }
    }

    public void cerrarVentanaError()
    {
        mensajeError.SetActive(false);
    }

    public void RestartGame()
    {
        Start();
        StartMenu.instance.Restart();
        Generator.gen.restartMap();
        endgame = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
