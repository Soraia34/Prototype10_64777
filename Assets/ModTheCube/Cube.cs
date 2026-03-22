using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    
    void Start()
    {
        //Posição e escala aleatórias
        transform.position = new Vector3(Random.Range(-3f, 3f), Random.Range(1f, 3f), 0);
        transform.localScale = Vector3.one * Random.Range(0.5f, 2.0f);
        
        //Cores aleatórias
        Renderer.material.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f, 0.4f, 0.4f);
    }
    
    void Update()
    {

        //Rotação
        transform.Rotate(50.0f * Time.deltaTime, 20.0f * Time.deltaTime, 0f);
        //Muda a cor ao longo do tempo
        float lerp = Mathf.PingPong(Time.time, 1.0f);
        Renderer.material.color = Color.Lerp(Color.green, Color.red, lerp);
    }
}
