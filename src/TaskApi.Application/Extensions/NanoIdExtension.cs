using NanoidDotNet;
using System.Threading.Tasks;

namespace TaskApi.Application.Extensions;

public static class NanoIdExtension
{
    private const string Alphabet = "123456789ABCDEFGHIJKLMNPQRSTUVWXYZabcdefghijklmnpqrstuvwxyz";
    private const string AlphabetUppercase = "123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static async Task<string> GenerateAsync(int size = 21)
    {
        return await Nanoid.GenerateAsync(Alphabet, size);
    }

    public static async Task<string> GenerateUppercaseAsync(int size = 21)
    {
        return await Nanoid.GenerateAsync(AlphabetUppercase, size);
    }
}