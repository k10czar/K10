using System;
using K10.EventSystem;

public interface IEvent : IEventRegister, IEventTrigger { }
public interface IEvent<T> : IEventRegister<T>, IEventTrigger<T> { }
public interface IEvent<T, K> : IEventRegister<T, K>, IEventTrigger<T, K> { }
public interface IEvent<T, K, L> : IEventRegister<T, K, L>, IEventTrigger<T, K, L> { }

public interface IEventRegister
{
	void Register(IEventTrigger listener);
	bool Unregister(IEventTrigger listener);

	IFilteredActionCapsule RegisterFiltered(Action<object[]> act) => throw new NotSupportedException();
	IFilteredActionCapsule RegisterFiltered(Action act) => throw new NotSupportedException();

	ActionCapsule Register(Action act) => new(act, this);
	CallOnceCapsule RegisterOnce(Action act) => new(act, this);
	void Unregister(Action act) => Unregister(new ActionCapsule(act, true));
}

public interface IEventRegister<T> : IEventRegister
{
	void Register(IEventTrigger<T> listener);
	bool Unregister(IEventTrigger<T> listener);

	ActionCapsule<T> Register(Action<T> act) => new(act, this);
	CallOnceCapsule<T> RegisterOnce(Action<T> act) => new(act, this);
	void Unregister(Action<T> act) => Unregister(new ActionCapsule<T>(act, true));
}

public interface IEventRegister<T, K> : IEventRegister<T>
{
	void Register(IEventTrigger<T, K> listener);
	bool Unregister(IEventTrigger<T, K> listener);

	ActionCapsule<T, K> Register(Action<T, K> act) => new(act, this);
	CallOnceCapsule<T, K> RegisterOnce(Action<T, K> act) => new(act, this);
	void Unregister(Action<T, K> act) => Unregister(new ActionCapsule<T, K>(act, true));
}

public interface IEventRegister<T, K, J> : IEventRegister<T, K>
{
	void Register(IEventTrigger<T, K, J> listener);
	bool Unregister(IEventTrigger<T, K, J> listener);

	ActionCapsule<T, K, J> Register(Action<T, K, J> act) => new(act, this);
	CallOnceCapsule<T, K, J> RegisterOnce(Action<T, K, J> act) => new(act, this);
	void Unregister(Action<T, K, J> act) => Unregister(new ActionCapsule<T, K, J>(act, true));
}

public static class EventExtensions
{
	public static void TriggerIfValid(this IEventTrigger trigger)
	{
		if( trigger != null && trigger.IsValid ) trigger.Trigger();
	}
}

public interface IVoidable
{
	bool IsValid { get; }
	void Void();
}

public interface IValidatedObject
{
	bool IsValid { get; }
}

public interface IEventTrigger : IValidatedObject, ITriggerable { }
public interface IEventTrigger<T> : IValidatedObject, ITriggerable<T> { }
public interface IEventTrigger<T, K> : IValidatedObject, ITriggerable<T,K> { }
public interface IEventTrigger<T, K, J> : IValidatedObject, ITriggerable<T,K,J> { }
public interface IEventTrigger<T, K, J, L> : IValidatedObject, ITriggerable<T,K,J,L> { }

public interface ITriggerable
{
	void Trigger();
}

public interface ITriggerable<T>
{
	void Trigger(T t);
}

public interface ITriggerable<T,K>
{
	void Trigger(T t, K k);
}

public interface ITriggerable<T,K,J>
{
	void Trigger(T t, K k, J j);
}

public interface ITriggerable<T,K,J,L>
{
	void Trigger(T t, K k, J j, L l);
}