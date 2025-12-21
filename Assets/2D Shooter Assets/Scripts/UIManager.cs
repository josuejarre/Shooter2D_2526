using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private Sprite[] _livesImages;

    [SerializeField]
    private Image _currentLifeImage;



    [SerializeField]
    private TextMeshProUGUI _scoreText;

    [SerializeField]
    private TextMeshProUGUI _highScoreText;

    [SerializeField]
    private GameObject _mainMenu;

    [SerializeField]
    private GameObject _pausePanel;



    //SINGLETON
    public static UIManager uiManager { get; private set; }
    //SINGLETON

    private void Awake()
    {
        if (uiManager != null && uiManager != this)
        {
            Destroy(this);
        }
        else
        {
            uiManager = this;
        }
    }


    private void Start()
    {
        ToggleMainMenu(true);
        ActiveDeactivePausePanel(false);
        UpdateScore(0);
    }



    public void UpdateLifes(int _currentLifes)
    {
        

        if(_currentLifes < 0)
        {
            _currentLifeImage.sprite = _livesImages[0];
        }
        else if( _currentLifes > _livesImages.Length)
        {
            _currentLifeImage.sprite = _livesImages[_livesImages.Length-1];
        }
        else
        {
            _currentLifeImage.sprite = _livesImages[_currentLifes];
        }
 

    }

    public void UpdateScore(int newPoints)
    {
       
        //modifico texto
        _scoreText.text =  newPoints.ToString();
        if (PlayerPrefs.GetInt("HighScore") != null)
            _highScoreText.text = "High Score: " + PlayerPrefs.GetInt("HighScore").ToString();
    }

    public void ToggleMainMenu(bool enable)
    {
        _mainMenu.SetActive(enable);
    }


    public void LoadScene (int nextScene)
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(nextScene);
    }

    public void ActiveDeactivePausePanel(bool enable)
    {
        _pausePanel.SetActive(enable);
    }


    
}
