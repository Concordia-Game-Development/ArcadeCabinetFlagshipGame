using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttacks : MonoBehaviour
{

  public InputSystem_Actions InputActions { get; private set; }

  private Player _player;

  private Dictionary<string, object> attackOptions;
  [SerializeField] private float generalCooldown = 1.6f;
  [SerializeField] private float primaryCooldown = 1.6f;
  [SerializeField] private float secondaryCooldown = 3f;

    private bool _canAttack;
    private bool _canAttackPrimary;
    private bool _canAttackSecondary;

    private float _haste;

    private bool _primaryAttackPressed;
    private bool _secondaryAttackPressed;

  private void Awake()
  {
    InputActions = GameInput.Instance.InputActions;

    _player = GetComponent<Player>();

    attackOptions = new Dictionary<string, object>();

    //getting the whole player/enemy 
    attackOptions["attacker"] = _player;
    attackOptions["attackerTransform"] = _player.transform;

    _haste = _player.GetCharacter().GetClassStats().GetBaseValue(StatType.Haste);

    _canAttack = true;
    _canAttackPrimary = true;
    _canAttackSecondary = true;

    _primaryAttackPressed = false;
  }

  private void Update()
  {
    if (_primaryAttackPressed)
    {
      OnPrimaryAttack(default);
    }
    if (_secondaryAttackPressed)
    {
      OnSecondaryAttack(default);
    }
  }

  //Primary Attack! projectile
  private void OnPrimaryAttack(InputAction.CallbackContext context)
  {
    if (context.started)
    {
      
      UpdateAttackDirection();
      _primaryAttackPressed = true;
    }
    else if(
      context.canceled    )
    {
      _primaryAttackPressed = false;
      return;
    }
     //check if the general cooldown is up
        if(!_canAttack)
        {
            //if cooldown not done, print wait and do nothing
            Debug.Log("wait, general cooldown");
            return;
        }
        //check if primary is up
        if(!_canAttackPrimary)
        {
            Debug.Log("wait primary cooldown");
            return;
        }

  
    
     //prevent another attack
        _canAttack = false;
        _canAttackPrimary = false;

    
   
        UpdateAttackPosition();
        //start the cooldowns
        StartCoroutine(ResetGeneralCooldown());
        StartCoroutine(ResetPrimaryCooldown());

    _player.GetCharacter().PrimaryAttack(attackOptions);
  }

  //Secondary Attack! wide sweep
  private void OnSecondaryAttack(InputAction.CallbackContext context)
  {
     if (context.started)
    {
    UpdateAttackDirection();
      _secondaryAttackPressed = true;
    }
    else if(
      context.canceled    )
    {
      _secondaryAttackPressed = false;
      return;
    }
 //check if the general cooldown is up
        if(!_canAttack)
        {
            //if cooldown not done, print wait and do nothing
            Debug.Log("wait, general cooldown");
            return;
        }
        //check if secondary is up
        if(!_canAttackSecondary)
        {
            Debug.Log("wait secondary cooldown");
            return;
        }

    UpdateAttackPosition();

    //prevent another attack
        _canAttack = false;
        _canAttackSecondary = false;
        //start the cooldowns
        StartCoroutine(ResetGeneralCooldown());
        StartCoroutine(ResetSecondaryCooldown());
    _player.GetCharacter().SecondaryAttack(attackOptions);
  }

  //runs when player becomes enabled 
  private void OnEnable()
  {
    InputActions.Player.Enable();
    InputActions.Player.AttackPrimary.performed += OnPrimaryAttack;
    InputActions.Player.AttackPrimary.started += OnPrimaryAttack;
    InputActions.Player.AttackPrimary.canceled += OnPrimaryAttack;
    InputActions.Player.AttackSecondary.performed += OnSecondaryAttack;
    InputActions.Player.AttackSecondary.started += OnSecondaryAttack;
    InputActions.Player.AttackSecondary.canceled += OnSecondaryAttack;
  }
  //runs when player becomes disabled (death?)
  private void OnDisable()
  {
    InputActions.Player.Disable();
    InputActions.Player.AttackPrimary.performed -= OnPrimaryAttack;
    InputActions.Player.AttackPrimary.started -= OnPrimaryAttack;
    InputActions.Player.AttackPrimary.canceled -= OnPrimaryAttack;
    InputActions.Player.AttackSecondary.performed -= OnSecondaryAttack;
    InputActions.Player.AttackSecondary.started -= OnSecondaryAttack;
    InputActions.Player.AttackSecondary.canceled -= OnSecondaryAttack;
  }

  private void UpdateAttackPosition()
  {
    attackOptions["position"] = new Vector2(_player.transform.position.x, _player.transform.position.y)
    ;
  }
    private void UpdateAttackDirection()
  {
     //getting the last direction the player has faced
    attackOptions["direction"] = _player.GetComponent<PlayerMovement>().Direction;
  }

//COOLDOWNS------VVVVV


    private IEnumerator ResetGeneralCooldown()
    {
        yield return new WaitForSeconds(generalCooldown * _haste);
        _canAttack = true;
        Debug.Log("CAN ATTACK");
    }

     private IEnumerator ResetPrimaryCooldown()
    {
      Debug.Log(_haste);
        yield return new WaitForSeconds(primaryCooldown * _haste);
        _canAttackPrimary = true;
    }

     private IEnumerator ResetSecondaryCooldown()
    {
        yield return new WaitForSeconds(secondaryCooldown * _haste);
        _canAttackSecondary = true;
    }

}
