using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewBehaviourScript : MonoBehaviour
{
    void OnGUI()
    {
        GUILayout.Label("当前场景: " + Application.loadedLevelName);
        if (GUILayout.Button("点击进入场景"))
        {
            SceneManager.LoadScene("Scene002");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
