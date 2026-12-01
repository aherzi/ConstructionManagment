using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace ConstructionAppClient
{

internal static class PhotoUpload
{
    public const int MaxBytes = 10 * 1024 * 1024;

    public static string GetHash(byte[] photo)
    {
        using (var sha = System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(photo)).Replace("-", "");
    }

    public static string GetExtension(byte[] photo)
    {
        if (photo == null || photo.Length == 0)
            throw new ArgumentException("Select a photo before submitting.");
        if (photo.Length > MaxBytes)
            throw new ArgumentException("The photo must be no larger than 10 MB.");
        if (photo.Length >= 3 && photo[0] == 0xff && photo[1] == 0xd8 && photo[2] == 0xff) return ".jpg";
        if (photo.Length >= 8 && photo.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (photo.Length >= 6 && (System.Text.Encoding.ASCII.GetString(photo, 0, 6) == "GIF87a" || System.Text.Encoding.ASCII.GetString(photo, 0, 6) == "GIF89a")) return ".gif";
        if (photo.Length >= 2 && photo[0] == 'B' && photo[1] == 'M') return ".bmp";
        throw new ArgumentException("Choose a JPEG, PNG, GIF, or BMP image.");
    }
}


}

