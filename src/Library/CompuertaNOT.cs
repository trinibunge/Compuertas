// CompuertaNOT.cs
namespace Library;

public class CompuertaNOT : ICompuertaLogica
{
    public List<Valor> Inputs { get; set; } = new List<Valor>();

    public void AddInput(bool value)
    {
        if (Inputs.Count >= 1)
            throw new InvalidOperationException("Compuerta NOT solo acepta un input.");
        Inputs.Add(new Valor(value));
    }

    public bool Evaluar()
    {
        if (Inputs.Count != 1)
            throw new InvalidOperationException("Compuerta NOT requiere exactamente un input.");
        return !Inputs[0].ValorBool;
    }
}