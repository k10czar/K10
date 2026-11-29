using System;
using K10.EventSystem;
using UnityEngine;

public class ActionCapsule : ActionCapsuleBase, IEventTrigger
{
	protected readonly Action _callback;
	private readonly IEventRegister _observed;

	[HideInCallstack]
	public virtual void Trigger() => _callback();

	public override void Void()
	{
		if (IsValid) _observed?.Unregister(this);
		IsValid = false;
	}

	#region Constructors

	// [Obsolete("Use ActionCapsule(callback, observed) instead")]
	public ActionCapsule(Action callback) : base(callback)
	{
		_callback = callback;
		_observed = null;
	}

	public ActionCapsule(Action callback, IEventRegister observed) : base(callback)
	{
		_callback = callback;
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<object[]> callback, IEventRegister observed) : base(callback)
	{
		_callback = callback.Wrap();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	// Used only to unregister
	internal ActionCapsule(object callback, bool killOnly) : base(callback)
	{
		_callback = null;
		_observed = null;
		IsValid = false;
	}

	#endregion
}

public class ActionCapsule<T> : ActionCapsuleBase, IEventTrigger<T>
{
	protected readonly Action<T> _callback;
	private readonly IEventRegister<T> _observed;

	[HideInCallstack]
	public virtual void Trigger(T t) => _callback(t);

	public override void Void()
	{
		if (IsValid) _observed?.Unregister(this);
		IsValid = false;
	}

	#region Constructors

	// [Obsolete("Use ActionCapsule<T>(callback, observed) instead")]
	public ActionCapsule(Action<T> callback) : base(callback)
	{
		_callback = callback;
		_observed = null;
	}

	public ActionCapsule(Action<T> callback, IEventRegister<T> observed) : base(callback)
	{
		_callback = callback;
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action callback, IEventRegister<T> observed) : base(callback)
	{
		_callback = callback.Wrap<T>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<object[]> callback, IEventRegister<T> observed) : base(callback)
	{
		_callback = callback.Wrap<T>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	// Used only to unregister
	internal ActionCapsule(object callback, bool killOnly) : base(callback)
	{
		_callback = null;
		_observed = null;
		IsValid = false;
	}

	#endregion
}

public class ActionCapsule<T,K> : ActionCapsuleBase, IEventTrigger<T,K>
{
	protected readonly Action<T,K> _callback;
	private readonly IEventRegister<T,K> _observed;

	[HideInCallstack]
	public virtual void Trigger(T t, K k) => _callback(t, k);

	public override void Void()
	{
		if (IsValid) _observed?.Unregister(this);
		IsValid = false;
	}

	#region Constructors

	// [Obsolete("Use ActionCapsule<T,K>(callback, observed) instead")]
	public ActionCapsule(Action<T,K> callback) : base(callback)
	{
		_callback = callback;
		_observed = null;
	}

	public ActionCapsule(Action<T,K> callback, IEventRegister<T,K> observed) : base(callback)
	{
		_callback = callback;
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<T> callback, IEventRegister<T,K> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<K> callback, IEventRegister<T,K> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action callback, IEventRegister<T,K> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<object[]> callback, IEventRegister<T,K> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	// Used only to unregister
	internal ActionCapsule(object callback, bool killOnly) : base(callback)
	{
		_callback = null;
		_observed = null;
		IsValid = false;
	}

	#endregion
}

public class ActionCapsule<T,K,L> : ActionCapsuleBase, IEventTrigger<T,K,L>
{
	protected readonly Action<T,K,L> _callback;
	private readonly IEventRegister<T,K,L> _observed;

	[HideInCallstack]
	public virtual void Trigger(T t, K k, L l) => _callback(t, k, l);

	public override void Void()
	{
		if (IsValid) _observed?.Unregister(this);
		IsValid = false;
	}

	#region Constructors

	// [Obsolete("Use ActionCapsule<T,K>(callback, observed) instead")]
	public ActionCapsule(Action<T,K,L> callback) : base(callback)
	{
		_callback = callback;
		_observed = null;
	}

	public ActionCapsule(Action<T,K,L> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback;
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<T> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<K> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<L> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<T,K> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<T,L> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<K,L> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	public ActionCapsule(Action<object[]> callback, IEventRegister<T,K,L> observed) : base(callback)
	{
		_callback = callback.Wrap<T,K,L>();
		_observed = observed;

		if (IsValid) observed.Register(this);
	}

	// Used only to unregister
	internal ActionCapsule(object callback, bool killOnly) : base(callback)
	{
		_callback = null;
		_observed = null;
		IsValid = false;
	}

	#endregion
}