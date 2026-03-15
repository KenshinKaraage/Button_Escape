using System.Text;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class IDGenerator
{
    private static readonly int ID_LENGTH = 16;
    private static readonly string ID_CHARACTERS = "0123456789abcdefghijklmnopqrstuvwxyz";

    public string Generate()
    {
        StringBuilder stringBuilder = new StringBuilder(ID_LENGTH);
        var random = new System.Random();

        for (int i = 0; i < ID_LENGTH; i++)
        {
            stringBuilder.Append(ID_CHARACTERS[random.Next(ID_CHARACTERS.Length)]);
        }

        return stringBuilder.ToString();
    }
}
