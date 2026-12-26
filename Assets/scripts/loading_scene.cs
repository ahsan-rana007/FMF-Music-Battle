using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loading_scene : MonoBehaviour
{
    void Start() => Invoke("delay_load" , 0.2f); 
	
    void delay_load() => SceneManager.LoadScene(1);
}
