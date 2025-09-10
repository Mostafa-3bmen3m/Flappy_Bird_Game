using UnityEngine;

public class UIManger : MonoBehaviour
{
    public bool gameStarted;

    public GameObject startScreen;
    public GameObject endScreen;
    public GameObject bird;

    private void Start()
    {
        startScreen.SetActive(true);
        endScreen.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            gameStarted = true;
            startScreen.SetActive(false);
            bird.SetActive(true);
        }

        if (endScreen.activeSelf && Input.GetMouseButtonDown(0))
        {
            LoadScene();
        }
    }

    private void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("FlappyBird");
    }
}
