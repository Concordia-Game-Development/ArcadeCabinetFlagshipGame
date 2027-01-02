using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class PlayerMovement : MonoBehaviour
{

  //publicly available to other classes
  /*
  public InputSystem_Actions InputActions
{
  get {
    return InputActions;
  }
  //private 
  set {
    InputActions = value;
  }
}
  */
  public InputSystem_Actions InputActions { get; private set; }

  //player object
  private Player _player;

  private Rigidbody2D _playerRigidbody;

  // Direction can be get from other files but only set in this file
  public Vector2Int Direction { private set; get; }

  //direction of movement
  private Vector2 _movementInput;

  //so the stop and go isn't as jarring, smoothed out movement
  private Vector2 _smoothedMovementInput;
  //keeps track of velocity of the change
  private Vector2 _movementInputSmoothVelocity;
  //how fast the player will go from one velocity to another (acceleration?)
  [SerializeField] private float acceleration = 0.1f;

  //speed of the player
  [SerializeField] private float speed = 5f;


  //for the waiting thing
  private float _playerSpeed;
  private Coroutine _WaitBeforeMove;
 


  //called when the scene is first initialized
  private void Awake()
  {
    _player = GetComponent<Player>();
    //gets the rigidbody from the player
    _playerRigidbody = GetComponent<Rigidbody2D>();

    InputActions = GameInput.Instance.InputActions;

    Direction = new Vector2Int(1, 0);
    _playerSpeed = 0;
    

  }

  //happens every frame (relies on computer)
  private void Update()
  {
    //smooths the movement over a period of time
    _smoothedMovementInput = Vector2.SmoothDamp(_smoothedMovementInput, _movementInput, ref _movementInputSmoothVelocity, acceleration);
    //this moves the player according to whatever input is given
    _playerRigidbody.linearVelocity = _smoothedMovementInput * _playerSpeed;
  }


  //Deals with all player movements (does the movement action)
  //This is called only if the player presses or stops pressing a movement key
  private void MovePlayer(InputAction.CallbackContext context)
  {

      _movementInput = context.ReadValue<Vector2>();

      //if the movement direction isn't 0 update the direction
      if(Vector2Int.RoundToInt(_movementInput) != Vector2Int.zero)
      {

        // get the new direction
        Vector2Int newDirection = Vector2Int.RoundToInt(_movementInput);

        if (newDirection != Direction && _WaitBeforeMove != null)
        {
          StopCoroutine(_WaitBeforeMove);
          _WaitBeforeMove = null;
        }

        Direction = newDirection;
        //if you attempt to move, start the coroutine
        //start a new coroutine only if there isn't already one running
        //this coroutine does the quick direction change thing
        if(_WaitBeforeMove == null)
        {
          _WaitBeforeMove = StartCoroutine(WaitBeforeMove());
        }

      }
      else
      //if you're NOT moving
      {
        if(_WaitBeforeMove != null)
          {
          StopCoroutine(_WaitBeforeMove);
          _WaitBeforeMove = null;
         }
        _playerSpeed = 0;
      }
  }

// waits before actually letting the player move. This is so it can switch directions without immediately running in that direction
  private IEnumerator WaitBeforeMove()
  {
    Vector2 maxStopSpeed = new Vector2(0.05f, 0.05f);
    //make sure player is NOT MOVING (or moving very little)
    if(Mathf.Abs(_playerRigidbody.linearVelocity.x) < maxStopSpeed.x && Mathf.Abs(_playerRigidbody.linearVelocity.y) < maxStopSpeed.y)
    {
      Vector2Int _savedDirection = Direction;
     //wait a bit,this is the buffer time the player can use to only change directions, not move
      yield return new WaitForSeconds(0.10f);

     //if you're still looking in the same direction as when you first started moving, move, otherwise it is considered a "flick" and you should only change look direction, not move
      if (_savedDirection == Direction)
      {
        _playerSpeed = speed;
      }
      else
      {
        _playerSpeed = 0;
      }   
     }
     _WaitBeforeMove = null;
  }


  //----------------------FOR THE INPUT SYSTEM---------------------//
  #region input stuff

  //runs when player becomes enabled 
  private void OnEnable()
  {
    InputActions.Player.Enable();
    InputActions.Player.Move.performed += MovePlayer;
    InputActions.Player.Move.canceled += MovePlayer;
  }
  //runs when player becomes disabled (death?)
  private void OnDisable()
  {
    InputActions.Player.Disable();
    InputActions.Player.Move.performed -= MovePlayer;
    InputActions.Player.Move.canceled -= MovePlayer;
  }


  #endregion input stuff


}
