using System.Collections;
using UnityEngine;


class ExitingRoomState : GameState
{
	public override void EnterState()
	{
		manager.StartCoroutine(RoomTransition());
	}


	private IEnumerator RoomTransition()
	{
		if (!manager.roomSpawner)
		{
			yield break;
		}

		manager.FreezeInput(true);

		if (manager.roomSwitchOverlay)
		{
			yield return manager.StartCoroutine(manager.roomSwitchOverlay.FadeOut());
		}

		manager.roomSpawner.SwitchRoom();
	}
}