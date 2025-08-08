namespace SigmaRunner.Input
{
    public interface IInputReader
    {
        bool IsPressed { get; }
        float Horizontal { get; } // -1..1
    }
}