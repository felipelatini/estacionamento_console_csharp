using System.Security.Cryptography;

namespace EstacionamentoConsole_Framework
{
    public class Cryptography
    {
        // Vetor de bytes utilizados para a criptografia (Chave Externa).    
        private static readonly byte[] bIV = 
        { 0x50, 0x08, 0xF1, 0xDD, 0xDE, 0x3C, 0xF2, 0x18,
        0x44, 0x74, 0x19, 0x2C, 0x53, 0x49, 0xAB, 0xBC };

        // Representação de valor em base 64 (Chave Interna).  
        // O Valor representa a transformação para base64 de um conjunto de 32 caracteres (8 * 32 = 256bits).
        // A chave é: "Criptografias com Rijndael / AES"     
        readonly string base64Key = "pUjX0+PwSu6Sd0lR4m1/6n5F+K73h0Qq1L1GmW6c4bU=";

        // Criptografar texto usando chave base64
        public string Encrypt(string plainText)
        {
            byte[] key = Convert.FromBase64String(base64Key);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;

                // Gera IV aleatório
                aesAlg.GenerateIV();
                byte[] iv = aesAlg.IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, iv);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    // Primeiro escreve o IV no início
                    msEncrypt.Write(iv, 0, iv.Length);

                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }

                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        // Descriptografar texto usando chave base64
        public string Decrypt(string cipherTextBase64)
        {
            byte[] fullCipher = Convert.FromBase64String(cipherTextBase64);
            byte[] key = Convert.FromBase64String(base64Key);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;

                // Extrai IV (primeiros 16 bytes)
                byte[] iv = new byte[aesAlg.BlockSize / 8];
                byte[] cipher = new byte[fullCipher.Length - iv.Length];

                Array.Copy(fullCipher, iv, iv.Length);
                Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipher))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
    }
}
