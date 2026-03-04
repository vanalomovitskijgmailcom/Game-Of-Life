using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public int i, j;

    void Start()
    {
        
    }
    public void Flip() { GetComponentInParent<GOF>().isLive[j,i] =!GetComponentInParent<GOF>().isLive[j, i]; }
    void Update()
    {
    }
}
