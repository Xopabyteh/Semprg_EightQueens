// We can bother only storing half of the answers, because the other half are just mirror images. (mirror in y-axis)
// Calculate only half of rows for the first queen, then mirror the rest of the board to get the other half of the solutions.

const int columsCount = 8;
const int rowsCount = 8;
const int rowCountHalf = rowsCount / 2;

int[] columns = new int[columsCount]; // columns[c] = row index of queen in column c
List<int[]> solutions = new(92);

PlaceQueen(0);
MirrorRest();

Console.WriteLine($"Total solutions found: {solutions.Count}");

PrintSolution(solutions[0]);
PrintSolution(solutions[46]);


void PlaceQueen(int column)
{
	// If all queens are placed
	if (column == columsCount)
	{
		solutions.Add((int[])columns.Clone());
		return;
	}

	if (column == 0)
	{
		// Only place first queen in half of the rows
		for (int row = 0; row < rowCountHalf; row++)
		{
			columns[column] = row;
			if (IsNewQueenPlacedOk(column))
			{
				PlaceQueen(column + 1);
			}
		}
	} 
	else
	{
		for (int row = 0; row < rowsCount; row++)
		{
			columns[column] = row;

			if (IsNewQueenPlacedOk(column))
			{
				PlaceQueen(column + 1);
			}
		}
	}
}

void MirrorRest()
{
	int originalCount = solutions.Count;

	for (int i = 0; i < originalCount; i++)
	{
		int[] original = solutions[i];
		int[] mirrored = new int[rowsCount];
		for (int c = 0; c < columsCount; c++)
		{
			mirrored[c] = rowsCount - original[c] - 1;
		}
		solutions.Add(mirrored);
	}
}

// Always only check the board aginst the last placed queen
bool IsNewQueenPlacedOk(int newQueenCol)
{
	for (int columnI = 0; columnI < newQueenCol; columnI++)
	{
		// Same row
		if (columns[columnI] == columns[newQueenCol])
			return false;

		// Same diagonal
		if (Math.Abs(columns[columnI] - columns[newQueenCol]) == Math.Abs(columnI - newQueenCol))
			return false;
	}

	return true;
}

void PrintSolution(int[] solution)
{
	for (int r = 0; r < rowsCount; r++)
	{
		for (int c = 0; c < rowsCount; c++)
		{
			Console.Write(solution[c] == r ? " Q " : " . ");
		}
		Console.WriteLine();
	}
	Console.WriteLine();
}

