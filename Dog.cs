using System;

namespace hometask;

public class Dog
{
    string? name { get; set; }
    string? breed { get; set; }
    int age { get; set; }
    public Dog(string Name, string Brade, int Age)
    {
        this.name = Name;
        breed = Brade;
        this.age = Age;
    }
}
