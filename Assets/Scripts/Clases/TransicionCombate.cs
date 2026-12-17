using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionCombate : MonoBehaviour
{
    [SerializeField] private CanvasGroup fundido;
    [SerializeField] private string escenaCombate = "Combate";
    [SerializeField] private int parpadeos = 3;
    [SerializeField] private float duracionFundido = 0.6f;

    private void Start()
    {
        fundido.alpha = 0f;
    }

    public void IniciarCombate()
    {
        StartCoroutine(SecuenciaTransicion());
    }

    private IEnumerator SecuenciaTransicion()
    {
        // 1. Parpadeos rápidos
        for (int i = 0; i < parpadeos; i++)
        {
            fundido.alpha = 1f;
            yield return new WaitForSeconds(0.08f);
            fundido.alpha = 0f;
            yield return new WaitForSeconds(0.08f);
        }

        // 2. Fundido progresivo a negro
        float tiempo = 0f;
        while (tiempo < duracionFundido)
        {
            tiempo += Time.deltaTime;
            fundido.alpha = tiempo / duracionFundido;
            yield return null;
        }

        // 3. Cargar la escena de combate
        SceneManager.LoadScene(escenaCombate);
    }
}