using System;

namespace CodeBase.Infrastructure
{
    public class Option<T>
    {
        public T Value => _value.Equals(null) ? throw new ArgumentException($"{nameof(Value)} is none") : _value;
        public bool IsNone { get; }
        private T _value;
        
        private Option(T value = default)
        {
            _value = value;
            IsNone = _value.Equals(null);
        }

        public static Option<T> From(T value) => new (value);
        public static Option<T> None() => new();
    }
}