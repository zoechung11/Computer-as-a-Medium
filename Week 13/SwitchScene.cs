using UnityEngine;
using UnityEngine.SceneManagement;
public class SwtichScene : MonoBehaviour
{
public string sceneName;
public GameObject HeavenPlayer;
public GameObject DeadDiologue;
void Start()
    {

    }
// Update is called once per frame
void Update()
{
}
public void SwtichScenes()
{
SceneManager.LoadScene(sceneName);
HeavenPlayer.SetActive(true);
DeadDiologue.SetActive(true);
}
}
