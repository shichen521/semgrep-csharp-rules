using System.Runtime.Serialization.Formatters.Binary;
using System.Web.UI;

public class SerializerFactory
{
    public object CreateFormatter()
    {
        // ruleid: csharp-binaryformatter-deserialization
        return new BinaryFormatter();
    }

    public object CreateLosFormatter()
    {
        // ruleid: csharp-binaryformatter-deserialization
        return new LosFormatter();
    }

    public object CreateSafeJson()
    {
        // ok: csharp-binaryformatter-deserialization
        return new System.Text.Json.JsonSerializerOptions();
    }
}
