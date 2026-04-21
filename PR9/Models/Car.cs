namespace PR9.Models;

using System;

public class Car
{
    private Engine engine = new Engine();

    public string Model { get; set; } = "";

    public void Start()
    {
        if (string.IsNullOrWhiteSpace(Model))
            throw new ArgumentException("Марка авто порожня");

        engine.Start();
    }
}