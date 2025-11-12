using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Piece : MonoBehaviour
{
    [SerializeField] private int x, y;
    [SerializeField] private bool bomb, check, flag;
    private int bombasCerca;

    private void Start()
    {
        flag = false;
        check = false;
    }

    public int getBombasCerca()
    {
        return bombasCerca;
    }

    public void setBombasCerca(int b)
    {
        bombasCerca = b;
    }
    public void setY(int y)
    {
        this.y = y;
    }

    public void setX(int x)
    {
        this.x = x;
    }

    public void setBomb(bool b)
    {
        this.bomb = b;
    }

    public bool isBomb()
    {
        return bomb;
    }

    public int getX()
    {
        return x;
    }

    public int getY()
    {
        return y;
    }

    public void setCheck(bool c) { 
        this.check = c;
    }

    public void setFlag(bool f)
    {
        this.flag = f;
    }

    public bool isCheck()
    {
        return check;
    }

    public bool isFlag()
    {
        return flag;
    }

    public void DrawBombs()
    {
        if(!isCheck())
        {
            setCheck(true);
            if (isBomb())
            {
                GetComponent<SpriteRenderer>().material.color = Color.red;
                //añade el sprite de la bomba
                transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("mina2");
                GameManager.instance.endMenu.SetActive(true);
                //desactiva texto victoria
                GameManager.instance.endMenu.transform.GetChild(0).gameObject.SetActive(false);
                GameManager.instance.endMenu.transform.GetChild(1).gameObject.SetActive(true);
                GameManager.instance.endgame = true;

            }
            else
            {//CAMBIAR COLOR CASILLA
                GetComponent<SpriteRenderer>().material.color = Color.darkGray;
                transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("");
                bombasCerca = Generator.gen.getBombsAround(x, y);
                if (bombasCerca > 0)
                {
                    transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = bombasCerca.ToString();
                }
                else
                {
                    Generator.gen.CheckPiceAround(x, y);
                }
                
                if(Generator.gen.ComprobarFinJuego())
                {
                    GameManager.instance.endMenu.SetActive(true);
                    //activa texto victoria
                    GameManager.instance.endMenu.transform.GetChild(0).gameObject.SetActive(true);
                    GameManager.instance.endMenu.transform.GetChild(1).gameObject.SetActive(false);
                    GameManager.instance.endgame = true;
                }
            }
        }
        
    }

    public void PintarBandera()
    {
        if (!check)
        {
            //transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("bandera");
            if (flag)
            {
                transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("");
                flag = false;
                Generator.gen.bombasRestantes++;
            }
            else
            {
                transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("bandera");
                flag = true;
                Generator.gen.bombasRestantes--;
            }
        }

    }

    public void BorrarBandera()
    {
        transform.GetChild(0).GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("");
    }

    private void OnMouseDown()
    {
        if (!GameManager.instance.endgame)
        {
            if (!flag)
            {
                DrawBombs();
            }
        }
        
    }


}
    

