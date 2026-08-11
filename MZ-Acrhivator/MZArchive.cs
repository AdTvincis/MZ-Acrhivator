using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using Konscious.Security.Cryptography;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

public class MZArchive
{
    private const string MagicBytes = "MZCX"; // Сигнатура архива
    private const int SaltSize = 32;

    // Генерация ключей через Argon2id (защита от видеокарт и ASIC)
    private static byte[] DeriveKeys(string password, byte[] salt, int length)
    {
        using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password)))
        {
            argon2.Salt = salt;
            argon2.DegreeOfParallelism = 8;
            argon2.MemorySize = 128 * 1024; // 128 MB RAM
            argon2.Iterations = 4;
            return argon2.GetBytes(length);
        }
    }
    public static void PackFolder(string sourceFolderPath, string archivePath, string password)
    {
        try
        {
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Create().GetBytes(salt);

            // Генерируем 64 байта (32 для AES, 32 для Serpent)
            byte[] allKeys = DeriveKeys(password, salt, 64);
            byte[] aesKey = new byte[32];
            byte[] serpentKey = new byte[32];
            Buffer.BlockCopy(allKeys, 0, aesKey, 0, 32);
            Buffer.BlockCopy(allKeys, 32, serpentKey, 0, 32);

            using (FileStream fsArchive = new FileStream(archivePath, FileMode.Create))
            {
                fsArchive.Write(Encoding.ASCII.GetBytes(MagicBytes), 0, 4);
                fsArchive.Write(salt, 0, SaltSize);

                // 1. Собираем все файлы в один массив байтов
                byte[] payload;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (BinaryWriter bw = new BinaryWriter(ms))
                    {
                        string[] files = Directory.GetFiles(sourceFolderPath, "*.*", SearchOption.AllDirectories);
                        bw.Write(files.Length); // Пишем кол-во файлов
                        foreach (string file in files)
                        {
                            string relPath = Path.GetRelativePath(sourceFolderPath, file);
                            byte[] fileData = File.ReadAllBytes(file);
                            bw.Write(relPath);
                            bw.Write(fileData.Length);
                            bw.Write(fileData);
                        }
                    }
                    payload = ms.ToArray();
                }

                // 2. СЛОЙ 1: AES-256 (Шифруем исходные данные)
                byte[] step1;
                using (Aes aes = Aes.Create())
                {
                    aes.Key = aesKey;
                    aes.GenerateIV();
                    fsArchive.Write(aes.IV, 0, 16); // Записываем IV первого слоя
                    using (var enc = aes.CreateEncryptor())
                        step1 = enc.TransformFinalBlock(payload, 0, payload.Length);
                }

                // 3. СЛОЙ 2: Serpent-GCM (Шифруем уже зашифрованный AES поток)
                var serpent = new GcmBlockCipher(new SerpentEngine());
                byte[] iv2 = new byte[12];
                RandomNumberGenerator.Create().GetBytes(iv2);
                fsArchive.Write(iv2, 0, 12); // Записываем IV второго слоя

                var parameters = new AeadParameters(new KeyParameter(serpentKey), 128, iv2);
                serpent.Init(true, parameters);
                byte[] finalData = new byte[serpent.GetOutputSize(step1.Length)];
                int len = serpent.ProcessBytes(step1, 0, step1.Length, finalData, 0);
                serpent.DoFinal(finalData, len);

                fsArchive.Write(finalData, 0, finalData.Length);
            }

            // Безопасная очистка памяти
            Array.Clear(allKeys, 0, allKeys.Length);
            Array.Clear(aesKey, 0, aesKey.Length);
            Array.Clear(serpentKey, 0, serpentKey.Length);
        }
        catch (Exception ex) { throw new Exception("Ошибка упаковки: " + ex.Message); }
    }

    public static void Unpack(string archivePath, string destPath, string password)
    {
        try
        {
            using (FileStream fs = new FileStream(archivePath, FileMode.Open))
            {
                // Проверка сигнатуры
                byte[] sig = new byte[4]; fs.Read(sig, 0, 4);
                if (Encoding.ASCII.GetString(sig) != MagicBytes) throw new Exception("Неверный формат MZ-файла!");

                // Чтение соли и генерация ключей
                byte[] salt = new byte[SaltSize]; fs.Read(salt, 0, SaltSize);
                byte[] allKeys = DeriveKeys(password, salt, 64);
                byte[] aesKey = new byte[32];
                byte[] serpentKey = new byte[32];
                Buffer.BlockCopy(allKeys, 0, aesKey, 0, 32);
                Buffer.BlockCopy(allKeys, 32, serpentKey, 0, 32);

                // Чтение IV
                byte[] aesIV = new byte[16]; fs.Read(aesIV, 0, 16);
                byte[] serpentIV = new byte[12]; fs.Read(serpentIV, 0, 12);

                // Чтение зашифрованных данных
                byte[] encryptedData = new byte[fs.Length - fs.Position];
                fs.Read(encryptedData, 0, encryptedData.Length);

                // 1. Дешифровка СЛОЙ 2 (Serpent)
                var serpent = new GcmBlockCipher(new SerpentEngine());
                var parameters = new AeadParameters(new KeyParameter(serpentKey), 128, serpentIV);
                serpent.Init(false, parameters);
                byte[] step1 = new byte[serpent.GetOutputSize(encryptedData.Length)];
                int len = serpent.ProcessBytes(encryptedData, 0, encryptedData.Length, step1, 0);
                serpent.DoFinal(step1, len);

                // 2. Дешифровка СЛОЙ 1 (AES)
                byte[] payload;
                using (Aes aes = Aes.Create())
                {
                    aes.Key = aesKey;
                    aes.IV = aesIV;
                    using (var dec = aes.CreateDecryptor())
                        payload = dec.TransformFinalBlock(step1, 0, step1.Length);
                }

                // 3. Восстановление файлов
                using (MemoryStream ms = new MemoryStream(payload))
                {
                    using (BinaryReader br = new BinaryReader(ms))
                    {
                        int fileCount = br.ReadInt32();
                        for (int i = 0; i < fileCount; i++)
                        {
                            string relPath = br.ReadString();
                            int fileLen = br.ReadInt32();
                            byte[] fileData = br.ReadBytes(fileLen);
                            string fullPath = Path.Combine(destPath, relPath);
                            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                            File.WriteAllBytes(fullPath, fileData);
                        }
                    }
                }
                Array.Clear(allKeys, 0, allKeys.Length);
            }
        }
        catch (Exception ex) { throw new Exception("Ошибка распаковки: " + ex.Message); }
    }
}