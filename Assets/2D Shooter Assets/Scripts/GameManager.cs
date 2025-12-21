using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private bool _multiPlayer = false;
    private bool _gameOver = true;

    private PlayerInput _playerInput;
    private InputAction _aStart, _aPause;

    [SerializeField]
    private GameObject _playerPrefab;
    //para clonar el prefab y luego destruirlo
    private GameObject player1;
    private GameObject player2;
    [SerializeField]
    private Vector3 _playerStart = new Vector3(0.0f, -4.0f, 0.0f);



    private int _score = 0;



    //SINGLETON
    public static GameManager gameManager { get; private set; }

    //SINGLETON



    private void Awake()
    {
        if(gameManager != null && gameManager != this)
        {
            Destroy(this);
        }
        else
        {
            gameManager = this;
        }
 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _aStart = _playerInput.actions["StartButton"];
        _aPause = _playerInput.actions["Pause"];
        Debug.Log("el scenemanager devuelve" + SceneManager.GetActiveScene().name);
    }

    // Update is called once per frame
    void Update()
    {
        if (_aStart.WasPressedThisFrame() && _gameOver)
        {
            Debug.Log("VAMOS A EMPEZAR");
            CreateGame();
        }

        CheckPause();
    }


    public void CreateGame()
    {
        //0. GAME OVER A FALSO
        _gameOver = false;

        //RESETEAR EL ESTADO DEL JUEGO - score a 0 y mostrar el high Score
        RestartGame();

        //1. Instanciamos player
        if (_multiPlayer == false)
        {
            player1=Instantiate(_playerPrefab, _playerStart, Quaternion.identity);
        }
        else
        {
            player1=Instantiate(_playerPrefab, new Vector3(-4.0f, -4.0f, 0.0f), Quaternion.identity);
            player2 = Instantiate(_playerPrefab, new Vector3(4.0f, -4.0f, 0.0f), Quaternion.identity);
            player2.GetComponent<Renderer>().material.color= Color.red;
            //player2.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player2");
            player2.GetComponent<PlayerInput>().SwitchCurrentActionMap("Player2");
            player2.GetComponent<Player>().UpdateReferenceInput();


        }
            //2. Generamos enemigos + powerUps en Spawn Manager
            SpawnManager.spawnManager.StartSpawning();

        //3. [OPT] Mostramos UI del player

        //4. Quitar menú principal
        UIManager.uiManager.ToggleMainMenu(false);

    }

   


    public void FinishGame()
    {
        //0. GameOver a true
        _gameOver = true;
        //1. Paramos Spawner Enemigos + Power Ups
        SpawnManager.spawnManager.StopSpawning();
        //2.Guardamos la puntucion si es mayor
        SaveHighScoreScore(_score);
        //3. Mostramos Menú principal
        UIManager.uiManager.ToggleMainMenu(true);

        //4. [OPT] Quitar UI del player (pero solo las vidas)

        //destruimos el jugador dos para crearlo de nuevo si es multiplayer
        Destroy(player2);
        Destroy(player1);

        foreach (var enemy in GameObject.FindGameObjectsWithTag("Enemy")) Destroy(enemy);
        foreach (var asteroid in GameObject.FindGameObjectsWithTag("Asteroid")) Destroy(asteroid);
        foreach (var powerup in GameObject.FindGameObjectsWithTag("PowerUp")) Destroy(powerup);
    }


   

    public int getScore()
    {
        return _score;
    }

    public void setScore(int _newScore)
    {
        _score = _newScore;
    }

    public void UpdateScore(int _newScore)
    {
        _score += _newScore;

        //Modifico UI
        UIManager.uiManager.UpdateScore(_score);
    }

    public void RestartGame()
    {
        _score = 0;
        UIManager.uiManager.UpdateScore(_score);

        //mostramos high score
    }

    public void SaveHighScoreScore (int score)
    {
        Debug.Log("vamos a guardar la puntuacion. esta es: "+_score+"y en high scoore tenemos: " + PlayerPrefs.GetInt("HighScore"));
        if (PlayerPrefs.GetInt("HighScore") < score)
            PlayerPrefs.SetInt("HighScore", score);
    }

    //GETTER /SETTER GAME OVER
    public bool getGameOver()
    {
        return _gameOver;
    }

    public void setGameOver(bool _NewGameOver)
    {
        _gameOver = _NewGameOver;
    }

    //PAUSE
    private void CheckPause()
    {
        if (_aPause.WasPressedThisFrame())
        {
            Debug.Log("Hemos pulsado la tecla P");
            EnablePauseMenu();
        }

       
    }

    public void EnablePauseMenu()
    {
        //1.PARO EL JUEGO
        Time.timeScale = 0.0f;
        //2. MUESTO MENU PAUSA
        UIManager.uiManager.ActiveDeactivePausePanel(true);
    }

    public void DisablePauseMenu()
    {
        //1. ESCONDO PAUSA
        UIManager.uiManager.ActiveDeactivePausePanel(false);
        //2. REANUDO JUEGO
        Time.timeScale = 1.0f;
    }
}
