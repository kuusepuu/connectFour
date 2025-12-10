namespace BLL;

public enum EPlayerType
{
    Human,
    AiEasy = 3,
    AiNormal = 5,
    AiHard = 7
}

public static class PlayerTypeExtensions
{
    public static int GetAiDepth(this EPlayerType type)
    {
        // Human has depth 0
        return type == EPlayerType.Human ? 0 : (int)type;
    }
}