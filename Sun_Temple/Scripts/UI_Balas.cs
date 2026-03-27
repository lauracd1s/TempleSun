using UnityEngine;
using TMPro;

public class UI_Balas : MonoBehaviour
{
    public TextMeshProUGUI texto;

    void Update()
    {
        texto.text = "Balas: " + Municion.balas;
    }
}