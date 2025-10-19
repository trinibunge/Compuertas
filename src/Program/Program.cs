using System;
using System.Collections.Generic;

namespace Program;

public class Valor
{
    public bool Estado { get; set; }
    public Valor(bool estado) => Estado = estado;
}

public abstract class CompuertaLogica
{
    public List<Valor> Inputs { get; set; } = new List<Valor>();
    public abstract bool Evaluar();
}

public class CompuertaAND : CompuertaLogica
{
    public override bool Evaluar()
    {
        foreach (var input in Inputs)
        {
            if (!input.Estado)
                return false;
        }
        return true;
    }
}

public class CompuertaOR : CompuertaLogica
{
    public override bool Evaluar()
    {
        foreach (var input in Inputs)
        {
            if (input.Estado)
                return true;
        }
        return false;
    }
}

public class CompuertaNOT : CompuertaLogica
{
    public override bool Evaluar()
    {
        if (Inputs.Count != 1)
            throw new InvalidOperationException("Compuerta NOT requiere exactamente una entrada.");
        return !Inputs[0].Estado;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // AND: true y true
        var and = new CompuertaAND();
        and.Inputs.Add(new Valor(true));
        and.Inputs.Add(new Valor(true));
        Console.WriteLine($"AND(true, true): {and.Evaluar()}"); // true

        // OR: false y true
        var or = new CompuertaOR();
        or.Inputs.Add(new Valor(false));
        or.Inputs.Add(new Valor(true));
        Console.WriteLine($"OR(false, true): {or.Evaluar()}"); // true

        // NOT: false
        var not = new CompuertaNOT();
        not.Inputs.Add(new Valor(false));
        Console.WriteLine($"NOT(false): {not.Evaluar()}"); // true
        
        var and2 = new CompuertaAND();
        and2.Inputs.Add(new Valor(true));
        and2.Inputs.Add(new Valor(not.Evaluar()));
        Console.WriteLine($"AND(true, NOT(false)): {and2.Evaluar()}"); 
    }
}