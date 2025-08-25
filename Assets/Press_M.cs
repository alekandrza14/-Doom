using UnityEngine;
using UnityEngine.UI;

public class Press_M : MonoBehaviour
{
    public Sprite[] sp;
    int tir;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            GetComponent<RawImage>().texture = sp[tir].texture;
            tir++;
        }
    }
}
