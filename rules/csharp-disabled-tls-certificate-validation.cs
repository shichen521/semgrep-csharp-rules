using System;
using System.Net;
using System.Net.Http;

public class CertValidation
{
    public void DisabledCallbacks()
    {
        // ruleid: csharp-disabled-tls-certificate-validation
        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;

        var handler = new HttpClientHandler();
        // ruleid: csharp-disabled-tls-certificate-validation
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

        // ruleid: csharp-disabled-tls-certificate-validation
        ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
    }

    public void OkCallbacks()
    {
        // ok: csharp-disabled-tls-certificate-validation
        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => errors == SslPolicyErrors.None;

        var handler = new HttpClientHandler();
        // ok: csharp-disabled-tls-certificate-validation
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => cert.Thumbprint == "AA11BB22";
    }
}
