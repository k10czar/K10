using UnityEngine;
using System.Collections.Generic;
using System;
using K10.EventSystem;
using Rogue.Helpers;
using UnityEngine.Pool;

public class EventSlot : IEvent, ICustomDisposableKill
{
	private bool _killed;
	private List<IEventTrigger> _listeners;

	public bool IsValid => !_killed;
	public int EventsCount => _listeners?.Count ?? 0;
	public bool HasListeners => EventsCount > 0;

	[AggressiveHideCallstack]
	public void Trigger()
	{
		if (_killed)
		{
			#if UNITY_EDITOR
			Debug.LogError("Error: Cannot Trigger dead EventSlot");
			#endif
			return;
		}

		if (!HasListeners) return;

		var listenersCopy = ListPool<IEventTrigger>.Get();
		listenersCopy.AddRange(_listeners);

		var removedEntries = false;
		foreach (var listener in listenersCopy)
		{
			try
			{
				if (listener.IsValid) listener.Trigger();

				if (!listener.IsValid) // Trigger can invalidate listener
				{
					_listeners?.Remove(listener);
					removedEntries = true;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		if (removedEntries) TryReleaseListeners();
		ListPool<IEventTrigger>.Release(listenersCopy);
	}

	public void Kill()
	{
		_killed = true;
		Clear();
	}

	public void Clear()
	{
		if (_listeners == null) return;

		ListPool<IEventTrigger>.Release(_listeners);
		_listeners = null;
	}

	private void TryReleaseListeners()
	{
		if (_listeners is not { Count: 0 }) return;
		Clear();
	}

	#region Register / Unregister Interface

	public void Register(IEventTrigger listener)
	{
		if (_killed || listener == null) return;

		_listeners ??= ListPool<IEventTrigger>.Get();
		_listeners.Add(listener);
	}

	public bool Unregister(IEventTrigger listener)
	{
		if (_killed || _listeners == null) return false;

		var removed = _listeners.Remove(listener);
		if (removed) TryReleaseListeners();

		return removed;
	}

	public IFilteredActionCapsule RegisterFiltered(Action<object[]> act) => new FilteredActionCapsule(act, this);
	public ActionCapsule Register(Action act) => new(act, this);
	public CallOnceCapsule RegisterOnce(Action act) => new(act, this);
	public bool Unregister(Action act) => Unregister(new ActionCapsule(act, true));

	#endregion

	public override string ToString() => $"[EventSlot:{EventsCount}]";
}

public class EventSlot<T> : IEvent<T>, ICustomDisposableKill
{
	private bool _killed;
	private List<IEventTrigger<T>> _listeners;

	public bool IsValid => !_killed;
	public int EventsCount => _listeners?.Count ?? 0;
	public bool HasListeners => EventsCount > 0;

	[AggressiveHideCallstack]
	public void Trigger(T t)
	{
		if (_killed)
		{
			#if UNITY_EDITOR
			Debug.LogError($"Error: Cannot Trigger dead EventSlot<{typeof(T)}>");
			#endif
			return;
		}

		if (!HasListeners) return;

		var listenersCopy = ListPool<IEventTrigger<T>>.Get();
		listenersCopy.AddRange(_listeners);

		var removedEntries = false;
		foreach (var listener in listenersCopy)
		{
			try
			{
				if (listener.IsValid) listener.Trigger(t);

				if (!listener.IsValid) // Trigger can invalidate listener
				{
					_listeners?.Remove(listener);
					removedEntries = true;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		if (removedEntries) TryReleaseListeners();
		ListPool<IEventTrigger<T>>.Release(listenersCopy);
	}

	public void Kill()
	{
		_killed = true;
		Clear();
	}

	public void Clear()
	{
		if (_listeners == null) return;

		ListPool<IEventTrigger<T>>.Release(_listeners);
		_listeners = null;
	}

	private void TryReleaseListeners()
	{
		if (_listeners is not { Count: 0 }) return;
		Clear();
	}

	#region Register / Unregister Interface

	public void Register(IEventTrigger<T> listener)
	{
		if (_killed || listener == null) return;

		_listeners ??= ListPool<IEventTrigger<T>>.Get();
		_listeners.Add(listener);
	}

	public bool Unregister(IEventTrigger<T> listener)
	{
		if (_killed || _listeners == null) return false;

		var removed = _listeners.Remove(listener);
		if (removed) TryReleaseListeners();

		return removed;
	}

	public void Register(IEventTrigger listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public bool Unregister(IEventTrigger listener) => !_killed && Unregister(listener.Trigger);

	public ActionCapsule<T> Register(Action act) => new(act, this);
	public ActionCapsule<T> Register(Action<T> act) => new(act, this);
	public CallOnceCapsule<T> RegisterOnce(Action act) => new(act, this);
	public CallOnceCapsule<T> RegisterOnce(Action<T> act) => new(act, this);

	public IFilteredActionCapsule RegisterFiltered(Action<object[]> act) => new FilteredActionCapsule<T>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action act) => new FilteredActionCapsule<T>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T> act) => new FilteredActionCapsule<T>(act, this);

	public bool Unregister(Action act) => Unregister(new ActionCapsule<T>(act, true));
	public bool Unregister(Action<T> act) => Unregister(new ActionCapsule<T>(act, true));

	#endregion

	public override string ToString() => $"[EventSlot<{typeof(T)}>:{EventsCount}]";
}

public class EventSlot<T,K> : IEvent<T,K>, ICustomDisposableKill
{
	private bool _killed;
	private List<IEventTrigger<T,K>> _listeners;

	public bool IsValid => !_killed;
	public int EventsCount => _listeners?.Count ?? 0;
	public bool HasListeners => EventsCount > 0;

	[AggressiveHideCallstack]
	public void Trigger(T t, K k)
	{
		if (_killed)
		{
			#if UNITY_EDITOR
			Debug.LogError($"Error: Cannot Trigger dead EventSlot<{typeof(T)},{typeof(K)}>");
			#endif
			return;
		}

		if (!HasListeners) return;

		var listenersCopy = ListPool<IEventTrigger<T,K>>.Get();
		listenersCopy.AddRange(_listeners);

		var removedEntries = false;
		foreach (var listener in listenersCopy)
		{
			try
			{
				if (listener.IsValid) listener.Trigger(t, k);

				if (!listener.IsValid) // Trigger can invalidate listener
				{
					_listeners?.Remove(listener);
					removedEntries = true;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		if (removedEntries) TryReleaseListeners();
		ListPool<IEventTrigger<T,K>>.Release(listenersCopy);
	}

	public void Kill()
	{
		_killed = true;
		Clear();
	}

	public void Clear()
	{
		if (_listeners == null) return;

		ListPool<IEventTrigger<T,K>>.Release(_listeners);
		_listeners = null;
	}

	private void TryReleaseListeners()
	{
		if (_listeners is not { Count: 0 }) return;
		Clear();
	}

	#region Register / Unregister Interface

	public void Register(IEventTrigger<T,K> listener)
	{
		if (_killed || listener == null) return;

		_listeners ??= ListPool<IEventTrigger<T,K>>.Get();
		_listeners.Add(listener);
	}

	public bool Unregister(IEventTrigger<T,K> listener)
	{
		if (_killed || _listeners == null) return false;

		var removed = _listeners.Remove(listener);
		if (removed) TryReleaseListeners();

		return removed;
	}

	public void Register(IEventTrigger<T> listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public void Register(IEventTrigger listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public bool Unregister(IEventTrigger<T> listener) => !_killed && Unregister(listener.Trigger);
	public bool Unregister(IEventTrigger listener) => !_killed && Unregister(listener.Trigger);

	public ActionCapsule<T,K> Register(Action act) => new(act, this);
	public ActionCapsule<T,K> Register(Action<T> act) => new(act, this);
	public ActionCapsule<T,K> Register(Action<K> act) => new(act, this);
	public ActionCapsule<T,K> Register(Action<T,K> act) => new(act, this);
	public CallOnceCapsule<T,K> RegisterOnce(Action act) => new(act, this);
	public CallOnceCapsule<T,K> RegisterOnce(Action<T> act) => new(act, this);
	public CallOnceCapsule<T,K> RegisterOnce(Action<K> act) => new(act, this);
	public CallOnceCapsule<T,K> RegisterOnce(Action<T,K> act) => new(act, this);

	public IFilteredActionCapsule RegisterFiltered(Action<object[]> act) => new FilteredActionCapsule<T,K>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action act) => new FilteredActionCapsule<T,K>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T> act) => new FilteredActionCapsule<T,K>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<K> act) => new FilteredActionCapsule<T,K>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T,K> act) => new FilteredActionCapsule<T,K>(act, this);

	public bool Unregister(Action act) => Unregister(new ActionCapsule<T,K>(act, true));
	public bool Unregister(Action<T> act) => Unregister(new ActionCapsule<T,K>(act, true));
	public bool Unregister(Action<K> act) => Unregister(new ActionCapsule<T,K>(act, true));
	public bool Unregister(Action<T,K> act) => Unregister(new ActionCapsule<T,K>(act, true));

	#endregion

	public override string ToString() => $"[EventSlot<{typeof(T)},{typeof(K)}>:{EventsCount}]";
}

public class EventSlot<T, K, L> : IEvent<T, K, L>, ICustomDisposableKill
{
	private bool _killed;
	private List<IEventTrigger<T, K, L>> _listeners;

	public bool IsValid => !_killed;
	public int EventsCount => _listeners?.Count ?? 0;
	public bool HasListeners => EventsCount > 0;

	[AggressiveHideCallstack]
	public void Trigger(T t, K k, L l)
	{
		if (_killed)
		{
			#if UNITY_EDITOR
			Debug.LogError($"Error: Cannot Trigger dead EventSlot<{typeof(T)},{typeof(K)},{typeof(L)}>");
			#endif
			return;
		}

		if (!HasListeners) return;

		var listenersCopy = ListPool<IEventTrigger<T,K,L>>.Get();
		listenersCopy.AddRange(_listeners);

		var removedEntries = false;
		foreach (var listener in listenersCopy)
		{
			try
			{
				if (listener.IsValid) listener.Trigger(t, k, l);

				if (!listener.IsValid) // Trigger can invalidate listener
				{
					_listeners?.Remove(listener);
					removedEntries = true;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		if (removedEntries) TryReleaseListeners();
		ListPool<IEventTrigger<T,K,L>>.Release(listenersCopy);
	}

	public void Kill()
	{
		_killed = true;
		Clear();
	}

	public void Clear()
	{
		if (_listeners == null) return;

		ListPool<IEventTrigger<T,K,L>>.Release(_listeners);
		_listeners = null;
	}

	private void TryReleaseListeners()
	{
		if (_listeners is not { Count: 0 }) return;
		Clear();
	}

	#region Register / Unregister Interface

	public void Register(IEventTrigger<T, K, L> listener)
	{
		if (_killed || listener == null) return;

		_listeners ??= ListPool<IEventTrigger<T,K,L>>.Get();
		_listeners.Add(listener);
	}

	public bool Unregister(IEventTrigger<T, K, L> listener)
	{
		if (_killed || _listeners == null) return false;

		var removed = _listeners.Remove(listener);
		if (removed) TryReleaseListeners();

		return removed;
	}

	public void Register(IEventTrigger<T,K> listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public void Register(IEventTrigger<T> listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public void Register(IEventTrigger listener)
	{
		if (_killed || listener == null) return;
		Register(listener.Trigger);
	}

	public bool Unregister(IEventTrigger<T,K> listener) => !_killed && Unregister(listener.Trigger);
	public bool Unregister(IEventTrigger<T> listener) => !_killed && Unregister(listener.Trigger);
	public bool Unregister(IEventTrigger listener) => !_killed && Unregister(listener.Trigger);

	public ActionCapsule<T,K,L> Register(Action act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<T> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<K> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<L> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<T,K> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<T,L> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<K,L> act) => new(act, this);
	public ActionCapsule<T,K,L> Register(Action<T,K,L> act) => new(act, this);

	public CallOnceCapsule<T,K,L> RegisterOnce(Action act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<T> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<K> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<L> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<T,K> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<T,L> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<K,L> act) => new(act, this);
	public CallOnceCapsule<T,K,L> RegisterOnce(Action<T,K,L> act) => new(act, this);

	public IFilteredActionCapsule RegisterFiltered(Action<object[]> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<K> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<L> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T,K> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T,L> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<K,L> act) => new FilteredActionCapsule<T,K,L>(act, this);
	public IFilteredActionCapsule RegisterFiltered(Action<T,K,L> act) => new FilteredActionCapsule<T,K,L>(act, this);

	public bool Unregister(Action act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<T> act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<K> act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<L> act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<T,K> act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<T,L> act) => Unregister(new ActionCapsule<T,K,L>(act, true));
	public bool Unregister(Action<K,L> act) => Unregister(new ActionCapsule<T,K,L>(act, true));

	#endregion

	public override string ToString() => $"[EventSlot<{typeof(T)},{typeof(K)},{typeof(L)}>:{EventsCount}]";
}