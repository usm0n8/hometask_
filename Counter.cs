using System;

namespace hometask;

public class Counter
{
    int value;
    public Counter(int num)
    {
        value = num;
    }
    public void Up()
    {
        value++;
    }
    public void Decrement()
    {
        if(value == 0)
        {
            return;
        }
        value--;
    }
    public void Reset()
    {
        value = 0;
    }
    public void PrintValue()
    {
        System.Console.WriteLine(value);
    }
}
