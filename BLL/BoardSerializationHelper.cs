namespace BLL;

public static class BoardSerializationHelper
{
    public static ECellState[] Flatten(ECellState[,] board)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);
        ECellState[] flat = new ECellState[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            flat[y * width + x] = board[x, y];
        return flat;
    }

    public static ECellState[,] Reconstruct(ECellState[] flat, int width, int height)
    {
        var board = new ECellState[width, height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            board[x, y] = flat[y * width + x];
        return board;
    }
}