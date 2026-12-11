using System;
using UnityEngine;

[Serializable]
public class FloatState : INumericValueState<float>, ICustomDisposableKill
{
	[SerializeField] private float _value;

	private EventSlot<float> _onChange;

	public float Value
	{
		get => _value;
		set => Setter(value);
	}

	public float Get() => _value;

	public virtual void Setter(float value)
	{
		var diff = _value - value;
		if (diff is < MathAdapter.EP2 and > MathAdapter.NEG_EP2)
			return;

		_value = value;
		_onChange?.Trigger(value);
	}

	public void Increment(float increment)
	{
		if (increment is < MathAdapter.EP2 and > MathAdapter.NEG_EP2)
			return;

		Setter(_value + increment);
	}

	public void Kill()
	{
		_onChange?.Kill();
		_onChange = null;
	}

	public void Recycle() => _onChange?.Clear();

	public IEventRegister<float> OnChange => Lazy.Request(ref _onChange);

	public FloatState() : this(0) {}
	public FloatState(float initialValue) => _value = initialValue;

	public override string ToString() => $"FS({_value})";
}