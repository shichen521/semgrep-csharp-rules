using System.Security.Cryptography;

public class HashFactory
{
    public HashAlgorithm WeakMd5()
    {
        // ruleid: csharp-weak-hash-algorithm
        return MD5.Create();
    }

    public HashAlgorithm WeakSha1()
    {
        // ruleid: csharp-weak-hash-algorithm
        return SHA1.Create();
    }

    public HashAlgorithm Strong()
    {
        // ok: csharp-weak-hash-algorithm
        return SHA256.Create();
    }
}
