using UnityEngine;
using UnityEngine.UI;

public class Gdeglaz : MonoBehaviour
{
    public Image asgore;
    public Sprite sas;
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Mover>())
        {
            asgore.sprite = sas;
        }
    }
}
