namespace AdventOfCode2026.Solutions.Day03;

using Coordinate = (int Row, int Col);

public class Day03Solver : BaseDaySolver
{
    public override int Day => 3;

    protected override string SolvePart1(string[] input, bool isExample)
    {
        var squares = 0;
        var trees = BuildTreesList(input);
        for (int i = 0; i < trees.Count(); i++)
        {
            for (int j = i + 1; j < trees.Count(); j++)
            {
                var topLeftTree = trees[i];
                var bottomRightTree = trees[j];

                if (topLeftTree.Row < bottomRightTree.Row &&
                    topLeftTree.Col < bottomRightTree.Col &&
                    IsTreeSquare(input, topLeftTree, bottomRightTree))
                {
                    squares++;
                }
            }
        }
        return squares.ToString();
    }

    protected override string SolvePart2(string[] input, bool isExample)
    {
        var squares = 0;
        var trees = BuildTreesList(input);
        for (int i = 0; i < trees.Count(); i++)
        {
            for (int j = i + 1; j < trees.Count(); j++)
            {
                var topLeftTree = trees[i];
                var bottomRightTree = trees[j];

                if (topLeftTree.Row <= bottomRightTree.Row && // Normal squares will have a straight line, hence <= to include them ...
                    topLeftTree.Col < bottomRightTree.Col &&  // ... but not for col, otherwise we would count both horizontal and vertical lines of squares.
                    IsRotatedTreeSquare(input, topLeftTree, bottomRightTree))
                {
                    squares++;
                }
            }
        }
        return squares.ToString();
    }

    private static IList<Coordinate> BuildTreesList(string[] grid)
    {
        var trees = new List<(int, int)>();
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == '#')
                {
                    trees.Add((i, j));
                }
            }
        }
        return trees;
    }

    private static bool IsTreeSquare(string[] grid, Coordinate topLeft, Coordinate bottomRight)
    {
        return (bottomRight.Row - topLeft.Row) == (bottomRight.Col - topLeft.Col) // Is it a square?
            && grid[topLeft.Row][topLeft.Col] == '#'                              // Is it a tree?
            && grid[topLeft.Row][bottomRight.Col] == '#'                          // ^
            && grid[bottomRight.Row][topLeft.Col] == '#'                          // ^
            && grid[bottomRight.Row][bottomRight.Col] == '#';                     // ^
    }

    private static bool IsRotatedTreeSquare(string[] grid, Coordinate topLeft, Coordinate bottomRight)
    {
        var deltaY = bottomRight.Row - topLeft.Row;
        var deltaX = bottomRight.Col - topLeft.Col;

        Coordinate topRight = (topLeft.Row + deltaX, topLeft.Col - deltaY);
        Coordinate bottomLeft = (bottomRight.Row + deltaX, bottomRight.Col - deltaY);

        if (!IsInGrid(grid, topRight) || !IsInGrid(grid, bottomLeft))
        {
            return false;
        }

        // Checking the diagionals by checking if the other two corners of the rotated square are trees.
        return grid[topRight.Row][topRight.Col] == '#' && grid[bottomLeft.Row][bottomLeft.Col] == '#';
    }

    private static bool IsInGrid(string[] grid, Coordinate coord) =>
        coord.Row >= 0 && coord.Row < grid.Length &&
        coord.Col >= 0 && coord.Col < grid[coord.Row].Length;
}
