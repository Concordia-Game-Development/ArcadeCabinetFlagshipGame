using UnityEngine;

public abstract class GameState
{
	protected GameManager manager;

	public GameState()
	{
		manager = GameManager.Loop;
	}


	#region State Methods
	public virtual void EnterState()
	{
		Debug.Log(this);
	}

	public virtual void ExitState() { }

	public virtual void FrameUpdate() { }
	#endregion
}
