using System.Security.Cryptography;

using var rsa = RSA.Create(2048);

var privateKey = rsa.ExportRSAPrivateKeyPem();
var publicKey = rsa.ExportRSAPublicKeyPem();

File.WriteAllText("private.pem", privateKey);
File.WriteAllText("public.pem", publicKey);

Console.WriteLine("RSA keys generated successfully!");