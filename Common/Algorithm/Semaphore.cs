using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class Semaphore : IBoolStateObserver, ICustomDisposableKill
{
	#region Info

	private Dictionary<object, int> _locks;

	private EventSlot _blockEvent;
	private EventSlot _releaseEvent;
	private EventSlot<bool> _changeStateEvent;

	public bool Free => _locks == null || _locks.Count == 0;
	public bool IsLocked => _locks != null && _locks.Count > 0;
	public int BlockCount => _locks?.Count ?? 0;
	public bool Value => Free;

	public int GetBlockCount(object key)
	{
		if (_locks != null && _locks.TryGetValue(key, out var blockCount))
			return blockCount;

		return 0;
	}

	public bool HasBlocker(object key) => _locks != null && _locks.ContainsKey(key);

	#endregion

	#region Block / Relese Interface

	public void Toggle(object key)
	{
		if (HasBlocker(key)) Release(key);
		else Block(key);
	}

	public void Interact(object key, bool block)
	{
		if (block) Block(key);
		else Release(key);
	}

	public bool BlockRepeatable(object key) => Block(key, true);

	public bool Block(object key, bool increaseBlock = false)
	{
		if (key == null)
		{
			Debug.LogError($"Trying to block semaphore with null key!");
			return false;
		}

		var trigger = Free;

		var currentLocks = 0;
		var isNewKey = _locks == null || !_locks.TryGetValue(key, out currentLocks);

		if (isNewKey || increaseBlock)
		{
			if (isNewKey)
			{
				_locks ??= new Dictionary<object, int>();
				_locks.Add(key, 1);
			}
			else _locks[key] = currentLocks + 1;
		}

		if (trigger)
		{
			_blockEvent?.Trigger();
			_changeStateEvent?.Trigger(false);
		}

		return isNewKey;
	}

	public void Release(object key)
	{
		if (key == null)
		{
			Debug.LogError("Trying to release semaphore with null key!");
			return;
		}

		if (Free)
			return;

		if (_locks.TryGetValue(key, out var currentLocks))
		{
			currentLocks--;

			if (currentLocks == 0)
				_locks.Remove(key);
			else _locks[key] = currentLocks;
		}

		if (Free)
		{
			_releaseEvent?.Trigger();
			_changeStateEvent?.Trigger(true);
		}
	}

	#endregion

	#region Listeners

	public IEventRegister OnBlock => _blockEvent ??= new();
	public IEventRegister OnFalseState => _blockEvent ??= new();

	public IEventRegister OnRelease => _releaseEvent ??= new();
	public IEventRegister OnTrueState => _releaseEvent ??= new();

	public IEventRegister<bool> OnChange => _changeStateEvent ??= new();

	public void BlockOn(IBoolStateObserver source)
	{
		if (source == null)
			return;

		source.RegisterOnTrue(() => Block(source));
		source.RegisterOnFalse(() => Release(source));
	}

	public void ReleaseOn(IBoolStateObserver source)
	{
		if (source == null)
			return;

		source.RegisterOnTrue(() => Release(source));
		source.RegisterOnFalse(() => Block(source));
	}

	public (ActionCapsule, ActionCapsule) SyncWith(IBoolStateObserver source, bool blocksWhenFalse)
	{
		return blocksWhenFalse
			? (source.RegisterOnTrue(() => Release(source)), source.RegisterOnFalse(() => Block(source)))
			: (source.RegisterOnTrue(() => Block(source)), source.RegisterOnFalse(() => Release(source)));
	}

	public (ActionCapsule, ActionCapsule) SyncWith(object key, IEventRegister releaseEvent, IEventRegister blockEvent)
		=> (releaseEvent.Register(() => Release(key)), blockEvent.Register(() => Block(key)));

	#endregion

	#region Setup / Dispose

	public void ClearLocks()
	{
		var wasFree = Free;
		_locks?.Clear();

		if (wasFree) return;

		_releaseEvent?.Trigger();
		_changeStateEvent?.Trigger(true);
	}

	public void Clear()
	{
		_locks?.Clear();
		_blockEvent?.Clear();
		_releaseEvent?.Clear();
		_changeStateEvent?.Clear();
	}

	public void Kill()
	{
		_blockEvent?.Kill();
		_releaseEvent?.Kill();
		_changeStateEvent?.Kill();
		_locks?.Clear();
	}

	public Semaphore() {}
	public Semaphore(object startingBlock) => Block(startingBlock);

	private string KeyName(object obj)
	{
		if (obj == this) return "THIS";
		if (obj is string) return obj.ToStringOrNull();
		return obj.GetType().ToStringOrNull();
	}

	public override string ToString()
	{
		if (Free)
			return $"[FreeSemaphore({GetHashCode()})]";

		var elements = string.Join(",\n", _locks.Select(entry => $"{KeyName(entry.Key)}({entry.Value})"));

		return $"[BlockedSemaphore({GetHashCode()})::\n{elements}]";
	}

	#if UNITY_EDITOR
	public Dictionary<object, int> Locks => _locks;
	#endif

	#endregion
}