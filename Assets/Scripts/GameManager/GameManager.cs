using System;
using System.Collections.Generic;
using Unity.Tutorials.Editor.Paragraphs;
using Unity.VisualScripting;
using UnityEngine;

// The game manager.
public class GameManager : MonoBehaviour
{
    #region Singleton Behavior
    // The GameLoop instance serving as a singleton.
    public static GameManager Loop
    {
        get
        {
            return _instance;
        }
    }

    private static GameManager _instance;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            InitStateMachine();
        }
    }
    #endregion


    // The "state machine" part of the GameLoop class.
    #region GameState
    private GameState _gameState = null;


    public void ChangeState(GameStateId newId)
    {
        GameState newState = GetState(newId);

        if (newState == null || newState == _gameState)
        {
            return;
        }

        Debug.Log(newState, this);

        _gameState.ExitState();
        _gameState = newState;
        newState.EnterState();
    }


    #region State references
    const GameStateId DefaultStateId = GameStateId.Null;

    // Holds references to each GameState.
    private Dictionary<GameStateId, GameState> _statesDict = new Dictionary<GameStateId, GameState>();


    // Instantiates every game state.
    private void InitStateMachine()
    {
        _statesDict.Add(GameStateId.Null, new NullState());
        _statesDict.Add(GameStateId.EnteringRoom, new EnteringRoomState());
        _statesDict.Add(GameStateId.WavePhase, new WavePhaseState());
        _statesDict.Add(GameStateId.ExitingRoom, new ExitingRoomState());

        _gameState = GetState(DefaultStateId);
        _gameState.EnterState();
    }


    private GameState GetState(GameStateId stateId) // Returns the GameState with indicated stateId.
    {
        return _statesDict.GetValueOrDefault(stateId);
    }
    #endregion


    #region Built-in Methods
    void Update()
    {
        _gameState.FrameUpdate();
    }

    void FixedUpdate()
    {

    }
    #endregion
    #endregion


    // The "manager" part of the GameLoop class.
    #region GameManager
    public RoomSpawner roomSpawner = null;
    public RoomSwitchOverlay roomSwitchOverlay = null;


    #region Players
    // TODO : Players references.
    public int playerCount = 1; // The number of players in game.
    public void CenterPlayers()
    {

    }
    #endregion


    #region Input
    public void FreezeInput(bool doFreeze = true)
    {

    }
    #endregion
    #endregion
}
