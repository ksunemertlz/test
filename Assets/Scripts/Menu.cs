using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void to1()
    {
        SceneManager.LoadScene(1);
    }
    public void to2()
    {
        SceneManager.LoadScene(2);
    }
    public void to3()
    {
        SceneManager.LoadScene(3);
    }
    public void to4()
    {
        SceneManager.LoadScene(4);
    }
}
