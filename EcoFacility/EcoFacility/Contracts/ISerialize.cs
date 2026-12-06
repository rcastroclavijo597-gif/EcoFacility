namespace EcoFacility.Contracts
{
    public interface ISerialize<T>
    {
        static abstract T Deserialize(string textCsv);
        static abstract string Serialize(T obj);
    }
}
