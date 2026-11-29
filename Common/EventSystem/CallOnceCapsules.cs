using System;
using UnityEngine;

public class CallOnceCapsule : ActionCapsule
{
	[HideInCallstack]
	public override void Trigger()
	{
		IsValid = false;
		_callback();
	}

	public CallOnceCapsule(Action callback) : base(callback) {}
	public CallOnceCapsule(Action callback, IEventRegister observed) : base(callback, observed) {}
}

public class CallOnceCapsule<T> : ActionCapsule<T>
{
	[HideInCallstack]
	public override void Trigger(T t)
	{
		IsValid = false;
		_callback(t);
	}

	public CallOnceCapsule(Action<T> callback, IEventRegister<T> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action callback, IEventRegister<T> observed) : base(callback, observed) {}
}

public class CallOnceCapsule<T, K> : ActionCapsule<T, K>
{
	[HideInCallstack]
	public override void Trigger(T t, K k)
	{
		IsValid = false;
		_callback(t, k);
	}

	public CallOnceCapsule(Action<T, K> callback, IEventRegister<T, K> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<T> callback, IEventRegister<T, K> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<K> callback, IEventRegister<T, K> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action callback, IEventRegister<T, K> observed) : base(callback, observed) {}
}

public class CallOnceCapsule<T, K, L> : ActionCapsule<T, K, L>
{
	[HideInCallstack]
	public override void Trigger(T t, K k, L l)
	{
		IsValid = false;
		_callback(t, k, l);
	}

	public CallOnceCapsule(Action<T, K, L> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<T> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<K> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<L> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<T, K> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<T, L> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action<K, L> callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
	public CallOnceCapsule(Action callback, IEventRegister<T, K, L> observed) : base(callback, observed) {}
}