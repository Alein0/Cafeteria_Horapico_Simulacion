using UnityEngine;
using System.Collections.Generic;


public class CafeteriaSimulator : MonoBehaviour
{
    [Header("Tiempo")]
    public float minutoDuration = 1f;
    private float tiempo;
    private int minuto;

    [Header("Prefabs")]
    public GameObject clientPrefab;

    [Header("Sistema")]
    public int lleganClientes = 3;
    public int clienteAtendido = 1;

    private List<ClientData> clientes = new List<ClientData>();


    void Start()
    {
        Initialize();
        DrawView();
    }

    void Update()
    {
        tiempo += Time.deltaTime;

        if (tiempo >= minutoDuration)
        {
            tiempo = 0;
            Simulate();
            DrawView();
        }

        UpdateClientes();
    }

    void Initialize()
    {
        minuto = 0;
    }

    void Simulate()
    {
        minuto++;

        // Atender clientes
        int atendido = 0;

        foreach (ClientData client in clientes)
        {
            if (!client.atendido && atendido < clienteAtendido)
            {
                client.atendido = true;
                client.timer = 1f; // tiempo antes de desaparecer

                // cambiar color
                client.obj.GetComponent<SpriteRenderer>().color = Color.green;
                atendido++;
            }
        }

        Debug.Log("Minuto: " + minuto + " | Clientes en cafeteria: " + clientes.Count);
    }

    void UpdateClientes()
    {
        for (int i = clientes.Count - 1; i >= 0; i--)
        {
            ClientData client = clientes[i];

            if (client.atendido)
            {
                client.timer -= Time.deltaTime;

                if (client.timer <= 0)
                {
                    Destroy(client.obj);
                    clientes.RemoveAt(i);
                }
            }
        }
    }

    void DrawView()
    {
        // Llegan nuevos clientes
        for (int i = 0; i < lleganClientes; i++)
        {
            GameObject obj = Instantiate(clientPrefab,
                new Vector2(Random.Range(-8f, 8f), Random.Range(-4f, 4f)),
                Quaternion.identity);

            clientes.Add(new ClientData(obj));
        }
    }
}

public class ClientData
{
    public GameObject obj;
    public bool atendido = false;
    public float timer = 0;

    public ClientData(GameObject o)
    {
        obj = o;
    }
}
