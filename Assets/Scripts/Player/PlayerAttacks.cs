using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttacks : MonoBehaviour
{

  public InputSystem_Actions InputActions { get; private set; }

  private Player _player;

  private Dictionary<string, object> attackOptions;
  [SerializeField] private float generalCooldown;
  [SerializeField] private float primaryCooldown;
  [SerializeField] private float secondaryCooldown;

    private bool _canAttack;
    private bool _canAttackPrimary;
    private bool _canAttackSecondary;

    private float _haste;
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
  }

  //Primary Attack! projectile
  private void OnPrimaryAttack(InputAction.CallbackContext context)
  {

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

    UpdateAttackOptions();
    
     //prevent another attack
        _canAttack = false;
        _canAttackPrimary = false;

        //start the cooldowns
        StartCoroutine(ResetGeneralCooldown());
        StartCoroutine(ResetPrimaryCooldown());

    _player.GetCharacter().PrimaryAttack(attackOptions);
  }

  //Secondary Attack! wide sweep
  private void OnSecondaryAttack(InputAction.CallbackContext context)
  {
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

    UpdateAttackOptions();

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
    InputActions.Player.AttackSecondary.performed += OnSecondaryAttack;
  }
  //runs when player becomes disabled (death?)
  private void OnDisable()
  {
    InputActions.Player.Disable();
    InputActions.Player.AttackPrimary.performed -= OnPrimaryAttack;
    InputActions.Player.AttackSecondary.performed -= OnSecondaryAttack;
  }

  private void UpdateAttackOptions()
  {

    attackOptions["position"] = new Vector2(_player.transform.position.x, _player.transform.position.y)
    ;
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
