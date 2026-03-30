using System;
using System.Collections.Generic;

public class DynamicContainer<T>
{
    private T[] data;
    private int size;
    private int capacity;

    public DynamicContainer(int initialCapacity = 4)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Capacity cannot be negative");

        capacity = initialCapacity;
        data = new T[capacity];
        size = 0;
    }

    public int Count => size;
    public int Capacity => capacity;

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Index out of range");
            return data[index];
        }
        set
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Index out of range");
            data[index] = value;
        }
    }

    private void Resize()
    {
        int newCapacity = capacity == 0 ? 4 : capacity * 2;
        T[] newData = new T[newCapacity];

        for (int i = 0; i < size; i++)
        {
            newData[i] = data[i];
        }

        data = newData;
        capacity = newCapacity;
    }

    public void Add(T item)
    {
        if (size >= capacity)
        {
            Resize();
        }
        data[size] = item;
        size++;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Index out of range");

        for (int i = index; i < size - 1; i++)
        {
            data[i] = data[i + 1];
        }

        size--;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Index out of range");

        if (size >= capacity)
        {
            Resize();
        }

        for (int i = size; i > index; i--)
        {
            data[i] = data[i - 1];
        }

        data[index] = item;
        size++;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание №4. Тестирование функциональности\n");

        var container = new DynamicContainer<int>();

        for (int i = 0; i < 1000; i++)
        {
            container.Add(i);
        }

        Console.WriteLine($"Количество элементов: {container.Count}");
        Console.WriteLine($"Ёмкость после добавления: {container.Capacity}");
        Console.WriteLine($"Элемент с индексом 0: {container[0]}");
        Console.WriteLine($"Элемент с индексом 500: {container[500]}");
        Console.WriteLine($"Элемент с индексом 999: {container[999]}");

        Console.WriteLine("\nЗадание №5. Проверка обработки ошибок\n");

        try
        {
            Console.WriteLine("Попытка доступа к индексу 1000...");
            var value = container[1000];
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Попытка вставки по индексу 1001...");
            container.Insert(1001, 999);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Попытка удаления по индексу -1...");
            container.RemoveAt(-1);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
        }

        Console.WriteLine("\nДемонстрация работы Insert и RemoveAt\n");

        var demoContainer = new DynamicContainer<string>();

        demoContainer.Add("Первый");
        demoContainer.Add("Второй");
        demoContainer.Add("Третий");

        Console.WriteLine("Исходный контейнер:");
        for (int i = 0; i < demoContainer.Count; i++)
        {
            Console.WriteLine($"  [{i}] {demoContainer[i]}");
        }

        demoContainer.Insert(1, "Вставленный");
        Console.WriteLine("\nПосле вставки на позицию 1:");
        for (int i = 0; i < demoContainer.Count; i++)
        {
            Console.WriteLine($"  [{i}] {demoContainer[i]}");
        }

        demoContainer.RemoveAt(2);
        Console.WriteLine("\nПосле удаления элемента с индексом 2:");
        for (int i = 0; i < demoContainer.Count; i++)
        {
            Console.WriteLine($"  [{i}] {demoContainer[i]}");
        }

        Console.WriteLine("\nДемонстрация автоматического расширения\n");

        var expandContainer = new DynamicContainer<int>(2);
        Console.WriteLine($"Начальная ёмкость: {expandContainer.Capacity}");

        for (int i = 1; i <= 5; i++)
        {
            expandContainer.Add(i);
            Console.WriteLine($"Добавлен элемент {i}, Count = {expandContainer.Count}, Capacity = {expandContainer.Capacity}");
        }
    }
}