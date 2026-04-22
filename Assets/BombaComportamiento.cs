using UnityEngine;
using System.Collections;

public class BombaComportamiento : MonoBehaviour
{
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
        yield return new WaitForSeconds(tiempoExplosion);

        explotando = true;
        
        Debug.Log("Explosión 💥");

        miAudio.Play();

        GetComponent<Renderer>().material.color = Color.red;

        // efecto visual de explosión
        transform.localScale *= 3f;

        yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);
    }
}
