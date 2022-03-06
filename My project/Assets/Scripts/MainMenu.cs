using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string sceneName;

    // Start is called before the first frame update
    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
