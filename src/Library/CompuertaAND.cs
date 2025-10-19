namespace Library;

public class CompuertaAND : ICompuertaLogica
{
    public List<Valor> Inputs { get; set; } = new List<Valor>();

    public void AddInput(bool value)
    {
        Inputs.Add(new Valor(value));
    }

    public bool Evaluar()
    {
        foreach (var input in Inputs)
        {
            if (!input.ValorBool) 
                return false;
        }
        return true;
    }
}