namespace EcoFacility.Contracts
{
    public interface IFactory<T>
    {
        static abstract T Create();
        static abstract T Create(string textCsv);
    }
}
