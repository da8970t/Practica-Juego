using UnityEngine;
using RPG;

[RequireComponent(typeof(BoxCollider2D))]
public class EncuentroEnemigo : MonoBehaviour
{
    [Header("Estadísticas para el combate")]
    [SerializeField] private string nombre = "Drakula Oscuro";
    [SerializeField] private int ataque = 20;
    [SerializeField] private int vida = 110;

    public string Nombre => nombre;
    public int Ataque => ataque;
    public int Vida => vida;

    private void Start()
    {
        // Si ya lo vencimos antes, no vuelve a aparecer en el mapa
        if (DatosCombate.JefeDerrotado)
        {
            gameObject.SetActive(false);
        }
    }
}