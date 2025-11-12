using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class AIController : MonoBehaviour
{
    // Declaración de variables (necesitarás algunas más)
    private float turnTime = 1f;

    private List<Piece> listaPiezasCheckConBomba;


    // El Bot comienza a Jugar. Este Código no hay que cambiarlo
    void Start()
    {
        listaPiezasCheckConBomba = new List<Piece>();
        StartCoroutine(Play());
    }


    System.Collections.IEnumerator Play()
    {
        yield return new WaitForSeconds(1f);

        while (!GameManager.instance.endgame)
        {
            bool actionDone = LogicPlay();
            if (!actionDone)
            {
                // Si no hay lógica aplicable, jugar aleatoriamente
                RandomPlay();
                Debug.Log("vuelta");
                
            }

            yield return new WaitForSeconds(turnTime);
        }
    }


    // Lógica general del bot

    bool LogicPlay()
    {
        bool action = false;

        // Buscamos todas las casilla comprobadas con bombas alrededor (check == true)
        listaPiezasCheckConBomba = Generator.gen.GetCasillasCheckedConBombas();

        List<Piece> listaPiezasNoChecked = new List<Piece>();
        foreach (Piece p in listaPiezasCheckConBomba)
        {
            //get piezas no checkeadas al rededor de la pieza
            listaPiezasNoChecked = Generator.gen.GetCasillasNoCheck(p);

            // REGLA 1: todas ocultas son minas: click_derecho (Flag) 
            //el numero de bombas cerca es igual a las casillas sin checkear?
            if (p.getBombasCerca() == listaPiezasNoChecked.Count())
            {
                //entonces pinta si no tiene bandera
                foreach (Piece c in listaPiezasNoChecked)
                {
                    if (!c.isFlag())
                    {
                        c.PintarBandera();
                        return true;
                    }
                }
            } else //hay casillas alrededor que estén marcadas?
            {
                // REGLA 2: todas ocultas son seguras: clic_izquierdo (Flag)
                int contadorBanderas = 0;
                //get piezas no checkeadas al rededor de la pieza
                listaPiezasNoChecked = Generator.gen.GetCasillasNoCheck(p);

                //una vuelta para ver si tiene todas las bombas
                foreach(Piece c in listaPiezasNoChecked)
                {
                    if (c.isFlag())
                    {
                        contadorBanderas++;
                    }
                }

                //Si ya están todas la bombas marcadas, desmarcamos las restantes
                if(contadorBanderas == p.getBombasCerca())
                {
                    foreach (Piece c in listaPiezasNoChecked)
                    {
                        if (!c.isFlag())
                        {
                            c.DrawBombs();
                            return true;
                        }
                    }
                }
                
            }
        }


        // Para cada casilla comprobada   

        


        


        return action;
    }

    void RandomPlay()
    {
        int h = Random.Range(0, Generator.gen.GetHeight());
        int w = Random.Range(0, Generator.gen.GetWidth());
        Piece pieza = Generator.gen.map[h][w].GetComponent<Piece>();
        while (pieza.isCheck())
        {
            h = Random.Range(0, Generator.gen.GetHeight());
            w = Random.Range(0, Generator.gen.GetWidth());
            pieza = Generator.gen.map[h][w].GetComponent<Piece>();
        }
        
        pieza.DrawBombs();
    }
}

