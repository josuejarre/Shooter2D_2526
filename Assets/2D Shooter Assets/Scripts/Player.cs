using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    //Vidas player
    [SerializeField]
    private int _MAX_LIFES = 3;
    private int _currentLifes = 3;
    [SerializeField]
    private GameObject _playerExplosionPrefab;
    [SerializeField]
    private GameObject _playerShield;
    [SerializeField]
    private GameObject _thrusterObject;
    [SerializeField]
    private GameObject _playerSuperPowerUp;
    [SerializeField]
    private GameObject[] _fireEngineDamage;



    private PlayerInput _playerInput;
    private InputAction _aMove,_aShoot, _aGodMode;

    //private/ público
    //int float bool string
    [SerializeField]
    private float _speed = 5.0f;

    //SHOOT
    [SerializeField]
    private GameObject _laserPrefab, _tripleShootPrefab;

    [SerializeField]
    private float _fireRate = 0.25f;
    private float _fireCooldown = 0.0f;

    //POWER UPS
    //Triple shoot
    [SerializeField]
    private bool _canTripleShoot = false;

    //Boost
 
    [SerializeField]
    private float boostSpeed = 1.5f; //el speed que pasan desde el editor
    private float extraSpeed = 1.0f; // si =1 -> misma velocidad, si >1 incrementa velocidad.

    //Shields
    private bool _isShieldEnabled = false;

    //Super Power Up
    private bool _isSuperPowerUpEnabled = false;

    //CORRUTINAS
    private Coroutine _tripleShootCoroutine,_speedBoostCoroutine, _shieldCoroutine, _superPowerUpCoroutine;


    //SOUNDS
    private AudioSource _audioSource;

    //randomDamage
    private int randomDamage;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        UpdateReferenceInput();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        
        _currentLifes = _MAX_LIFES; //vidas por defecto

       
        UIManager.uiManager.UpdateLifes(_currentLifes);

        

        _playerShield.SetActive(false);

        _playerSuperPowerUp.SetActive(false);

        _audioSource = GetComponent<AudioSource>();

        _thrusterObject.SetActive(false);
        
        randomDamage = Random.Range(0, 2);


    }

    public void UpdateReferenceInput()
    {
        // Vuelve a buscar la acción "Movement" en el mapa que esté activo AHORA MISMO
        _aMove = _playerInput.actions["Movement"];
        _aShoot = _playerInput.actions["Shoot"];
        _aGodMode = _playerInput.actions["GodMode"];
    }

    // Update is called once per frame
    void Update()
    {
         
        Movement();

        Shoot();

        //TRUCOS
        GodMode();
        
        
    }


    private void Movement()
    {
        //Activar desactivar thruster
        if (_aMove.IsPressed() && !_thrusterObject.activeSelf)
        {
            _thrusterObject.SetActive(true);
            

        }
        else if(!_aMove.IsPressed() && _thrusterObject.activeSelf)
        {
            _thrusterObject.SetActive(false);
            
        }

        Vector2 moveVector = _aMove.ReadValue<Vector2>();

 
        transform.Translate(Vector3.up * _speed * extraSpeed * moveVector.y * Time.deltaTime);
        transform.Translate(Vector3.right * _speed * extraSpeed * moveVector.x * Time.deltaTime);


        CheckBounds();


    }


    private void CheckBounds()
    {
        

        //VERIFICAR LOS LÍMITES. IF

        //si x > 8 no puede avanzar mas

        //IF
        //ELSE
        //ELSE IF

        /// <   > == != <= >=
        //si x < -8 no puede avanzar mas


        if (transform.position.x > 8.5f)
        {
            transform.position = new Vector3(-8.5f, transform.position.y, 0);
        }
        else if (transform.position.x < -8.5f)
        {
            transform.position = new Vector3(8.5f, transform.position.y, 0);
        }
        //
        // para la Y

        if (transform.position.y > 4.0f)
        {
            transform.position = new Vector3(transform.position.x, 4.0f, 0);


        }
        else if (transform.position.y < -4.0f)
        {
            transform.position = new Vector3(transform.position.x, -4.0f, 0);
        }

    }



    private void Shoot()
    {
       


        // &&  ||
        if (_aShoot.WasPressedThisFrame() && Time.time > _fireCooldown)
        {
                

            if (_canTripleShoot)
            {
                //izq
                //Instantiate(_laserPrefab, transform.position + new Vector3(-0.6f, 0f, 0f), Quaternion.identity);
                //Der
                //Instantiate(_laserPrefab, transform.position + new Vector3(0.6f, 0f, 0f), Quaternion.identity);

                Instantiate(_tripleShootPrefab, transform.position, Quaternion.identity);

            }
            else
            {
                Instantiate(_laserPrefab, transform.position + new Vector3(0f, 1.1f, 0f), Quaternion.identity);
            }
           
            //se mete si se ha pulsado el SPACE
           

            
            _fireCooldown = Time.time + _fireRate;

            _audioSource.Play();
            

        }

        

    }




    private void GodMode()
    {
        // _canTripleShoot = true;

        //1. verificar si el usuario ha presionado la tecla
        if (_aGodMode.WasPressedThisFrame())
        {
            //2. cambiar el valor del bool
            _canTripleShoot = !_canTripleShoot;

            
        }

    }



    // GESTIÓN DE DAÑO

    public void DamagePlayer(int _damage)
    {
        if (_isShieldEnabled)
        {
            //no obtengo daño + escudo desactivado
            Debug.Log("Apago escudos por daño");

            DisableShieldPowerUp();
            StopCoroutine(ShieldPowerDownRoutine(5.0f));


        }
        else
        {
            //DAÑO

            // HAGO TODO LO DE QUITAR 1 VIDA AL PLAYER

            _currentLifes = _currentLifes - _damage;

            //actualizo interfaz UI
            UIManager.uiManager.UpdateLifes(_currentLifes);

            //si tengo 0 -> Muerto
            //si tengo más -> Dañado
            if (_currentLifes <= 0)
            {
                //PLAYER DEATH
                PlayerDeath();
            }
            else
            {
                //Just Damage


                //randomDamage {0,1}
                
  
                if (!_fireEngineDamage[0].activeSelf && !_fireEngineDamage[1].activeSelf)
                {
                    _fireEngineDamage[randomDamage].SetActive(true);
                }
                else if(!_fireEngineDamage[0].activeSelf && _fireEngineDamage[1].activeSelf)
                {   
                    _fireEngineDamage[0].SetActive(true);

                }else if(_fireEngineDamage[0].activeSelf && !_fireEngineDamage[1].activeSelf)
                {
                    _fireEngineDamage[1].SetActive(true);
                }
                



            }


        }

        


    }

    private void PlayerDeath()
    {
        Debug.Log("HAS MUERTO");
        Instantiate(_playerExplosionPrefab, transform.position, Quaternion.identity);
        //GameManager.gameManager.SaveScore()

        GameManager.gameManager.FinishGame();
        
        
        Destroy(this.gameObject);

    
    }



    //POWER UPS

    //TRIPLE SHOOT
    public IEnumerator TripleShootPowerDownRoutine(float _waitTime)
    {

        yield return new WaitForSeconds(_waitTime);
        DisableTripleShootPowerUp();
    }



    public void EnableTripleShootPowerUp(float _waitTime)
    {
        _canTripleShoot = true;

        if(_tripleShootCoroutine != null)
        {
            StopCoroutine(_tripleShootCoroutine);
        }

        _tripleShootCoroutine = StartCoroutine(TripleShootPowerDownRoutine(_waitTime));
    }

    public void DisableTripleShootPowerUp()
    {
        _canTripleShoot = false;
    }
    //***************************************************************

    // SPEED BOOST

    private IEnumerator SpeedBoostPowerDownRoutine(float _waitTime)
    {
        yield return new WaitForSeconds(_waitTime);
        DisableSpeedBoostPowerUp();
    }

    public void EnableSpeedBoostPowerUp(float _waitTime)
    {
        
        extraSpeed = boostSpeed;

        if(_speedBoostCoroutine != null)
        {
            StopCoroutine(_speedBoostCoroutine);
            
        }

        _speedBoostCoroutine= StartCoroutine(SpeedBoostPowerDownRoutine(_waitTime));
    }

    public void DisableSpeedBoostPowerUp()
    {
       
        extraSpeed =1.0f;
    }


    //******************************************************
    //SHIELD

    private IEnumerator ShieldPowerDownRoutine(float _waitTime)
    {
        yield return new WaitForSeconds(_waitTime);
        DisableShieldPowerUp();
    }

    public void EnableShieldPowerUp(float _waitTime)
    {
        _isShieldEnabled = true;
        _playerShield.SetActive(true);

        if(_shieldCoroutine != null)
        {
            StopCoroutine(_shieldCoroutine);
        }

        _shieldCoroutine= StartCoroutine(ShieldPowerDownRoutine(_waitTime));
    }
    public void DisableShieldPowerUp()
    {
        _isShieldEnabled = false;
        _playerShield.SetActive(false);
    }

    //Life

    public void LifePowerUp()
    {
        Debug.Log("hasta aqui entra en vida");
        if (_currentLifes<=2)
        {
            _currentLifes = _currentLifes+1;
            UIManager.uiManager.UpdateLifes(_currentLifes);
            Debug.Log("como tiene menos de tres vida aqui entra y suma vidas, ahora tiene: "+_currentLifes);

            if (_fireEngineDamage[0].activeSelf && _fireEngineDamage[1].activeSelf)
            {
                _fireEngineDamage[randomDamage].SetActive(false);
            }
            else if (_fireEngineDamage[0].activeSelf && !_fireEngineDamage[1].activeSelf)
            {
                _fireEngineDamage[0].SetActive(false);

            }
            else if (!_fireEngineDamage[0].activeSelf && _fireEngineDamage[1].activeSelf)
            {
                _fireEngineDamage[1].SetActive(false);
            }
        }
    }

    public int GetLifes()
    {
        return _currentLifes;
    }

    //el power up activa la nave que empieza a dar vueltas
    //hasta que no reciba un golpe por otra nave o aasteroide
    //que la destruira seguira dando vueltas
    //lo que hara es que lo desactiva y muestra una explosion
    //y cuando coja de nuev el power up se reactivara.

    public void EnableSuperPowerUp()
    {
        _isSuperPowerUpEnabled = true;
        _playerSuperPowerUp.SetActive(true);

    }
    public void DisableSuperPowerUp()
    {
        Debug.Log("se supone que ha entrado en disable power up");
        _isSuperPowerUpEnabled = false;
        _playerSuperPowerUp.SetActive(false);
    }
    
}



