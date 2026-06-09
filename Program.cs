using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

using var rsa = RSA.Create(2048);

// Load your existing private key
rsa.ImportFromPem(File.ReadAllText("private.pem"));

var rsaKey = new RsaSecurityKey(rsa)
{
    KeyId = Guid.NewGuid().ToString("N")
};

var parameters = rsa.ExportParameters(false);

string Base64Url(byte[] input)
{
    return Base64UrlEncoder.Encode(input);
}

var jwk = new
{
    keys = new[]
    {
        new
        {
            kty = "RSA",
            use = "sig",
            alg = "RS384",
            kid = rsaKey.KeyId,
            n = Base64Url(parameters.Modulus),
            e = Base64Url(parameters.Exponent)
        }
    }
};

var json = JsonSerializer.Serialize(jwk,
    new JsonSerializerOptions
    {
        WriteIndented = true
    });

File.WriteAllText("jwks.json", json);

Console.WriteLine("jwks.json generated successfully!");
Console.WriteLine(rsaKey.KeyId);