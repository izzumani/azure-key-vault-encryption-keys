// We first need to add the package
// dotnet add package Azure.Security.KeyVault.Keys , dotnet add package Azure.Identity
// Then use an existing client application object access to the key vault via RBAC

// We will make use of the same Application Object concept

using System.Text;
using Azure.Identity;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Keys.Cryptography;

string clientId="<your-client-id>";
string tenantId="<your-tenant-id>";
string clientSecret="<your-client-secret>";
string keyVaultURI="https://<your-key-vault-name>.vault.azure.net/";
string keyName="appkey";

// We need to use the KeyClient to get a key first

ClientSecretCredential clientSecretCredential=new ClientSecretCredential(tenantId, clientId,clientSecret);

KeyClient keyClient=new KeyClient(new Uri(keyVaultURI),clientSecretCredential);

var key=keyClient.GetKey(keyName);
Console.WriteLine($"Got a handle to the key {key.Value.Name}");

// Next we need to use the CryptographyClient class to perform cryptographic operations

string toEncrypt="This is a string we want to encrypt";
var cryptoClient = keyClient.GetCryptographyClient(key.Value.Name, key.Value.Properties.Version);

byte[] plainText = Encoding.UTF8.GetBytes(toEncrypt);

EncryptResult encryptResult = cryptoClient.Encrypt(EncryptionAlgorithm.RsaOaep, plainText);

Console.WriteLine($"Encrypted text {Convert.ToBase64String(encryptResult.Ciphertext)}");

// If you want to decrypt the text

byte[] ciperToBytes = encryptResult.Ciphertext;
var decryptedText=cryptoClient.Decrypt(EncryptionAlgorithm.RsaOaep,encryptResult.Ciphertext);

Console.WriteLine(Encoding.UTF8.GetString(decryptedText.Plaintext));



