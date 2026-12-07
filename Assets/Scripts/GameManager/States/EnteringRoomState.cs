using System.Collections;
using UnityEngine;


// During the room's start transition.
class EnteringRoomState : GameState
{
	public override void EnterState()
	{
		manager.CenterPlayers();
		manager.FreezeInput(true);
		manager.StartCoroutine(RoomTransition());
	}


	public override void ExitState()
	{
		manager.FreezeInput(false);
	}


	private IEnumerator RoomTransition()
	{
		if (manager.roomSwitchOverlay)
		{
			yield return manager.StartCoroutine(manager.roomSwitchOverlay.FadeIn());
		}
		manager.ChangeState(GameStateId.WavePhase);
	}
}
