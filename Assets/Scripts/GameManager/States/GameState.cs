using UnityEngine;


// Base class for game states.
public abstract class GameState
{
	protected GameManager manager
	{
		get
		{
			return GameManager.Loop;
		}
	}


	#region State Methods
	public virtual void EnterState() { }

	public virtual void ExitState() { }

	public virtual void FrameUpdate() { }
	#endregion
}
