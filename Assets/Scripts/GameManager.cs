using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Vector3 posicionInicialJugador;
    public Vector3 ultimoCheckpoint;
    public bool checkpointActivado;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void EstablecerCheckpoint(Vector3 posicion)
    {
        ultimoCheckpoint = posicion;
        checkpointActivado = true;
    }

    public Vector3 ObtenerPosicionRespawn()
    {
        if (checkpointActivado)
        {
            return ultimoCheckpoint;
        }
        return posicionInicialJugador;
    }
}
