namespace Library;

public interface ICompuertaLogica
{
    List<Valor> Inputs { get; set; }
    void AddInput(bool value);
    bool Evaluar();
}