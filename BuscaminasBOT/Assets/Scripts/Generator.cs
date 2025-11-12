using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    //Declaracion devariables
    //en un juego multijugador, otro jugador puede cambiar nuestras variables privadas
    [SerializeField] private GameObject piece;
    [SerializeField] private GameObject bot;
    [SerializeField] private int width, height, bombsNumber;

    [SerializeField] public GameObject[][] map;

    [SerializeField] private Canvas canvas;

    //singleton
    public static Generator gen;

    public int bombasRestantes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (gen == null)
        {
            DontDestroyOnLoad(gameObject);
            gen = this;
        }
        else if (gen != this)
        {
            Destroy(gameObject);
        }
    }

    public void setWidth(int width)
    {
        this.width = width;
    }

    public void setHeight(int height)
    {
        this.height = height;
    }

    public void setBombsNumber(int bn)
    {
        this.bombsNumber = bn;
    }

    public void Generate()
    {
        bombasRestantes = bombsNumber;
        map = new GameObject[width][];

        canvas.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = bombasRestantes.ToString();

        for (int i = 0; i < map.Length; i++)
        {
            map[i] = new GameObject[height];
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                map[i][j] = Instantiate(piece, new Vector3(i, j, 0), Quaternion.identity);
                map[i][j].GetComponent<Piece>().setX(i);
                map[i][j].GetComponent<Piece>().setY(j);
            }
        }

        Camera.main.transform.position = new Vector3(((float)width/2) - 0.5f, ((float)height/2) -0.5f, -10);

        for (int i = 0;i < bombsNumber; i++)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            if (!map[x][y].GetComponent<Piece>().isBomb())
            {
                map[x][y].GetComponent<Piece>().setBomb(true);
                //map[Random.Range(0, width)][Random.Range(0, height)].GetComponent<SpriteRenderer>().color = Color.red;
            }
            else
            {
                i--;
            }

            //cambiamos elcolor de la casilla
            //map[Random.Range(0, width)][Random.Range(0, height)].GetComponent<SpriteRenderer>().color = Color.red; 
        } 
    }

    public int getBombsAround(int x, int y)
    {
        int cont = 0;

        //arriba-izquierda
        if(x > 0 && y < height -1 && map[x - 1][y + 1].GetComponent<Piece>().isBomb())
            cont++;
        //arriba
        if(y < height - 1 && map[x][y + 1].GetComponent <Piece>().isBomb())
            cont++;
        //arriba-derecha
        if(x < width -1 && y < height - 1 && map[x + 1][y + 1].GetComponent<Piece>().isBomb())
            cont++;
        //izquierda
        if (x > 0 && map[x - 1][y].GetComponent<Piece>().isBomb())
            cont++;
        //derecha
        if (x < width - 1 && map[x + 1][y].GetComponent<Piece>().isBomb())
            cont++;
        //abajo-izquierda
        if (x > 0 && y > 0 && map[x - 1][y - 1].GetComponent<Piece>().isBomb())
            cont++;
        //abajo
        if (y > 0 && map[x][y - 1].GetComponent<Piece>().isBomb())
            cont++;
        //abajo-dercha
        if(x < width - 1 && y > 0 && map[x + 1][y - 1].GetComponent<Piece>().isBomb())
            cont++;

        return cont;
    }

    public void CheckPiceAround(int x, int y)
    {
        //arriba-izquierda
        if (x > 0 && y < height - 1)
            map[x - 1][y + 1].GetComponent<Piece>().DrawBombs();
        //arriba
        if (y < height - 1)
            map[x][y + 1].GetComponent<Piece>().DrawBombs();
        //arriba-derecha
        if (x < width - 1 && y < height - 1)
            map[x + 1][y + 1].GetComponent<Piece>().DrawBombs();
        //izquierda
        if (x > 0 )
            map[x - 1][y].GetComponent<Piece>().DrawBombs();
        //derecha
        if (x < width - 1 )
            map[x + 1][y].GetComponent<Piece>().DrawBombs();
        //abajo-izquierda
        if (x > 0 && y > 0)
            map[x - 1][y - 1].GetComponent<Piece>().DrawBombs();
        //abajo
        if (y > 0 )
            map[x][y - 1].GetComponent<Piece>().DrawBombs();
        //abajo-dercha
        if (x < width - 1 && y > 0)
            map[x + 1][y - 1].GetComponent<Piece>().DrawBombs();

    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse.rightButton.wasPressedThisFrame)
        {
            Debug.Log("Click derecoh");
            if (!GameManager.instance.endgame)
            {
                Debug.Log("not endgame");
                Vector3 mousePosition = mouse.position.ReadValue();
                Ray ray = Camera.main.ScreenPointToRay(mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    Debug.Log("raycast");
                    Piece p = hit.transform.GetComponent<Piece>();
                    p.PintarBandera();
                    canvas.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = bombasRestantes.ToString();
                    //if (p.isFlag())
                    //{
                    //    p.BorrarBandera();
                    //    p.setFlag(false);
                    //    bombasRestantes++;
                    //    canvas.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = bombasRestantes.ToString();
                    //}
                    //else
                    //{
                    //    p.PintarBandera();
                    //    p.setFlag(true);
                    //    bombasRestantes--;
                    //    canvas.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>().text = bombasRestantes.ToString();
                    //}
                }
            }
        }
    }

    public bool ComprobarFinJuego()
    {
        bool finJuego = false;
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {
                if(!map[i][j].GetComponent<Piece>().isBomb())
                {
                    if(map[i][j].GetComponent<Piece>().isCheck())
                    {
                        finJuego = true;
                    } else
                    {
                        finJuego = false;
                        return finJuego;
                    }
                }
            } 
        }
        return finJuego;
    }

    public void restartMap()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Destroy(map[i][j]);
            }
        }
    }

    public int GetHeight()
    {
        return height;
    }

    public int GetWidth()
    {
        return width;
    }

    public void GenerarBot()
    {
        Instantiate(bot, new Vector3(0, 0, 0), Quaternion.identity);
    }

    public List<Piece> GetCasillasCheckedConBombas()
    {
        List<Piece> listaCasillasChecked = new List<Piece>();
        for (int i = 0; i< height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Piece pieza = map[i][j].GetComponent<Piece>();
                if (pieza.isCheck())
                {
                    if(getBombsAround(i,j) > 0)
                    listaCasillasChecked.Add(pieza);
                }
            }
        }

        return listaCasillasChecked;
    }

    public List<Piece> GetCasillasNoCheck(Piece p)
    {
        List<Piece> listaPiezas = new List<Piece>();
        int x = p.getX();
        int y = p.getY();


        //arriba-izquierda
        if (x > 0 && y < height - 1 && !map[x - 1][y + 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x - 1][y + 1].GetComponent<Piece>());
        //arriba
        if (y < height - 1 && !map[x][y + 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x][y + 1].GetComponent<Piece>());
        //arriba-derecha
        if (x < width - 1 && y < height - 1 && !map[x + 1][y + 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x + 1][y + 1].GetComponent<Piece>());
        //izquierda
        if (x > 0 && !map[x - 1][y].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x - 1][y].GetComponent<Piece>());
        //derecha
        if (x < width - 1 && !map[x + 1][y].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x + 1][y].GetComponent<Piece>());
        //abajo-izquierda
        if (x > 0 && y > 0 && !map[x - 1][y - 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x - 1][y - 1].GetComponent<Piece>());
        //abajo
        if (y > 0 && !map[x][y - 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x][y - 1].GetComponent<Piece>());
        //abajo-dercha
        if (x < width - 1 && y > 0 && !map[x + 1][y - 1].GetComponent<Piece>().isCheck())
            listaPiezas.Add(map[x + 1][y - 1].GetComponent<Piece>());

        return listaPiezas;
    }
}
