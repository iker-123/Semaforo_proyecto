using UnityEngine;
using System.Collections;

public class Modo_Auto : MonoBehaviour
{
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    //Corrutina

    private IEnumerator CorrutinaRotarAutomatico()

    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        flag = false;
        RotarAutomatico();
    }
    // Función que llama a la corrutina 
    public void RotarAutomatico()
    {

        //compruebo el flag 
        if (flag == false)
        {
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());

        }
        //cambio el flag para evitar entradas repetidas


    }
    public void DetenerCorrutinas()
    {
        //Detiene todas las corrutinas que están activas en la escena 
        StopAllCoroutines();

    }
    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina que le he especificado,en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Buena Practica
        miCorrutina = null;
    }

    public void CambiarRojo()
    {
        BloquesColores[0].SetActive(true);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);

    }
    public void CambiarAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);

    }
    public void CambiarVerde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);

    }

}
