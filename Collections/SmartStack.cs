using System.Collections;

namespace Collections;

public class SmartStack<T> : IEnumerable<T>
{
    private T[] _array;
    private int _elemCount;

    public SmartStack()
    {
        _array = new T[4];
    }

    public SmartStack(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                "Ёмкость не может быть отрицательной."
            );

        _array = new T[capacity];
    }

    public SmartStack(IEnumerable<T> collection)
    {
        if (collection == null)
            throw new ArgumentNullException(nameof(collection));

        var enumerable = collection as T[] ?? collection.ToArray();

        _array = new T[enumerable.Length == 0 ? 4 : enumerable.Length];

        foreach (var item in enumerable)
        {
            _array[_elemCount++] = item;
        }
    }

    public int Count => _elemCount;

    public int Capacity => _array.Length;

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _elemCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    "Индекс выходит за границы стека."
                );
            }
            return _array[_elemCount - 1 - index];
        }
    }

    public void Push(T item)
    {
        if (_elemCount == _array.Length)
        {
            Grow();
        }
        _array[_elemCount++] = item;
    }

    public void PushRange(IEnumerable<T> collection)
    {
        if (collection == null)
            throw new ArgumentNullException(nameof(collection));

        var enumerable = collection as T[] ?? collection.ToArray();
        foreach (var item in enumerable)
        {
            if (_elemCount == _array.Length)
            {
                Grow();
            }
            _array[_elemCount++] = item;
        }
    }

    public T Pop()
    {
        if (_elemCount == 0)
            throw new InvalidOperationException("Стек пуст.");

        _elemCount--;
        var item = _array[_elemCount];
        _array[_elemCount] = default(T)!;

        return item;
    }

    public T Peek()
    {
        if (_elemCount == 0)
            throw new InvalidOperationException("Стек пуст.");

        return _array[_elemCount - 1];
    }

    public bool Contains(T item)
    {
        var comparer = EqualityComparer<T>.Default;
        for (var i = 0; i < _elemCount; i++)
        {
            if (comparer.Equals(item, _array[i]))
                return true;
        }
        return false;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _elemCount - 1; i >= 0; i--)
        {
            yield return _array[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void Grow()
    {
        var newSize = _array.Length == 0 ? 4 : _array.Length * 2;
        var newArray = new T[newSize];

        Array.Copy(_array, newArray, _elemCount);

        _array = newArray;
    }
}
