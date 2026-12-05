// Stores every possible state of the game loop.
public enum GameStateId
{
    Null, // No state.
    EnteringRoom, // During the room's start transition.
    WavePhase, // The combat phase.
    LevelComplete, // After the combat phase if a level has been completed. A stair or something (?) appears, leading to the next level (or to the win screen ig).
    ChestSpawn, // After the combat phase during a level. Summons the pan.
    ItemPickup, // The Pan is open, items are waiting to be picked.
    RoomComplete, // Items have been picked up, the exits appear.
    ExitingRoom, // During the room's end transition.
}