 using UnityEngine;
 using UnityEngine.UI;
 using TMPro;
 using UnityEngine.SceneManagement;
 using System.Collections;

public class BombaComportamiento : MonoBehaviour
{
    public GameObject gameOverText; 
    public TMP_Text gameOverTMP;
    public TMP_Text timerText;
    AudioSource miAudio; 
    bool explotando = false;
    public AudioClip sonidoPaso;
    
    public Transform[] jugadores; // todos los jugadores
    private int jugadorActual = 0;

    public float tiempoCambio = 2f;
    public float tiempoExplosion = 8f;

    void Start()
    {   miAudio = GetComponent<AudioSource>();
        StartCoroutine(CambiarJugador());
        StartCoroutine(Explosion());
    }

    void Update()
{
    tiempoExplosion -= Time.deltaTime;

    timerText.text = "Explosion in: " + Mathf.Ceil(tiempoExplosion);

    if (tiempoExplosion <= 0)
    {
        tiempoExplosion = 0;
    }
}

    IEnumerator CambiarJugador()
    {
        while (true)
        {
            if (!explotando)
            {
                transform.position = jugadores[jugadorActual].position + new Vector3(0, 1, 0);

                jugadorActual = (jugadorActual + 1) % jugadores.Length;

                // sonido al pasar
                AudioSource.PlayClipAtPoint(sonidoPaso, transform.position);

                // crece la bomba
                transform.localScale *= 1.1f;
            }

            yield return new WaitForSeconds(tiempoCambio);
        }
    }

        IEnumerator Explosion()
    {
        while (tiempoExplosion > 0)
    {
        yield return null;
    }

        explotando = true;
        gameOverTMP.color = new Color(1, 0, 0, 1);
        Debug.Log("GAME OVER ACTIVADO");
        
        Debug.Log("Explosión 💥");

        miAudio.Play();

        GetComponent<Renderer>().material.color = Color.red;

        // efecto visual de explosión
        transform.localScale *= 3f;

        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        //Destroy(gameObject);
    }
}
