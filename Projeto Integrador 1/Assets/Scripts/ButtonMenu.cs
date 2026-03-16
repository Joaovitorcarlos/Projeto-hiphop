using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Partida");//Redireciona para cena do jogo 
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
