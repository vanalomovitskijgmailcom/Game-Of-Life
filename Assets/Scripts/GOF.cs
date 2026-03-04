using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using TMPro;
public class GOF : MonoBehaviour
{
    public int width;
    public int height;
    public float size;
    public GameObject line;
    public bool isPaused = true;
    public GameObject cell;
    public GameObject Canvas;
    public GameObject[,] cells;      
    public bool[,] isLive;
    public bool[] s = new bool[9];
    public bool[] b = new bool[9];
    public TextMeshProUGUI te;
    public void Draw(Vector2 position, GameObject[,] cells)
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                float y = i * size;
                float x = j * size;
                if (i == 0)
                {
                    GameObject a = Instantiate(line, position + new Vector2(x, 0), Quaternion.identity);
                    a.transform.localScale = new Vector2(a.transform.localScale.x, (-height ) * size);
                }
                if (j == 0)
                {
                    GameObject a = Instantiate(line, position + new Vector2(0, y), Quaternion.identity);
                    a.transform.Rotate(0, 0, -90);
                    a.transform.localScale = new Vector2(a.transform.localScale.x, (-width) * size);
                }
                cells[j, i] = Instantiate(cell, position + new Vector2(x + 0.5f * size, y + 0.5f * size), Quaternion.identity, Canvas.transform);
                cells[j, i].GetComponent<Cell>().i = i;
                cells[j, i].GetComponent<Cell>().j = j;

            }
        }
    }
    public void Change(Vector2 position, GameObject[,] cells)
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {

                if (isLive[j, i])
                {
                    cells[j, i].GetComponent<SpriteRenderer>().color = Color.black;
                }
                else
                {
                    cells[j, i].GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
        }
    }
    void Start()
    {
        cells = new GameObject[width, height];
        isLive = new bool[width, height];
        s[2] = true;
        s[3] = true;
        b[3] = true;
        Draw(gameObject.transform.position, cells);
    }
    public void Step()
    {
        isPaused = !isPaused;
        
    }
    public void Randomize()
    {
        for (int j = 0; j < s.Length; j++) {
            int a1 = Random.Range(0, 4);
            int b1 = Random.Range(0, 4);
            if (a1 <3)
            {
                s[j] = false;
            }
            else
            {
                s[j] = true;
            }
            if (b1<3)
            {
                b[j] = false;
            }
            else
            {
                b[j] = true;
            }
        }
        string a = "";
        string c = "";
        for(int i = 0; i < s.Length; i++)
        {
            if (s[i])
            {
                a += i;
            }
            if (b[i])
            {
                c += i;
            }
        }
        te.text= a+"/"+c;
    }
    public void Simulate()
    {
        Debug.Log($"width={width}, height={height}, " +
          $"isLive.GetLength(0)={isLive.GetLength(0)}, isLive.GetLength(1)={isLive.GetLength(1)}, " +
          $"s.Length={s.Length}");
        bool[,] nextState = new bool[width, height]; 
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                int count = 0;
                for (int di = -1; di <=1; di++)
                {
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        if (di == 0 && dj == 0) continue;
                        int ni = (i + di + height) % height; 
                        int nj = (j + dj + width) % width; 

                        if (isLive[nj, ni]) count++;
                    }
                }
                if (count < 0 || count >= s.Length)
                    Debug.LogError($"count={count} вне допустимого диапазона [0,{s.Length - 1}] для j={j}, i={i}");
                else
                    if (isLive[j, i])
                        nextState[j, i] = s[count];
                    else
                        nextState[j, i] = b[count];
            }
        }
        isLive = nextState; 
    }
    float timer = 0.15f;
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            if (!isPaused) { Simulate(); }
            Change(transform.position, cells);
            timer = 0.15f;
        }
        
        
    }

}
