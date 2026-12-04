try
{
    //get the forest
    var forestFile = Path.Combine(AppContext.BaseDirectory, "Files", "Forest.txt");
    using StreamReader forestReader = new StreamReader(forestFile);
    var forest = forestReader.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
    //clear the console
    Console.Clear();

    //show the output of the file
    displayForest(forest);

    //create the forest grid
    int rows = forest.Length;
    int cols = forest[0].Length;

    var forestGrid = new char[rows, cols];
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            forestGrid[r, c] = forest[r][c];
        }
    }

    //show how many squares we found
    Console.WriteLine($"Total number of squares we found in the forest:  {findSquares(forestGrid)}");
    Console.WriteLine($"Total including tilted squares:  {findSquares(forestGrid) + findOtherSquares(forestGrid)}");
}
catch(Exception ex)
{
    Console.WriteLine($"An error occurred:  {ex.Message}");
}

void displayForest(string[] forest)
{
    Console.WriteLine("Your current forest input");
    foreach(string row in forest)
    {
        foreach(char plot in row)
        {
            Console.Write(plot);
        }
        Console.WriteLine();
    }
}
///Finds the squares based on where the # marks are
/// Starting from the left, once you encounter a # you then need to see where the next one is in the row
/// If you find one in the row, you then need to loop down the column until you find the next # for the left bottom corner
/// finally, in the bottom column of the "square", look in the spot for the right bottom corner, which should be in the same column as the
/// right top corner.
/// If you have all of those, then you have a square there fella.
/// Add it to your total count and move on to the next column in the row.
/// Once you get through that row, go to the next row and do the process all over again until you hit the last row (there shouldn't be any more
/// squares after that).
int findSquares(char[,] forestGrid)
{
    int squares = 0;   //this will be our count of how many squares we find in the forest
    int rows = forestGrid.GetLength(0);
    int cols = forestGrid.GetLength(1);

    List<(int Row, int Col)> corners = new List<(int Row, int Col)>(); //this is where we will save the coordinates of our corners when we find them.

    for (int r = 0; r < rows; r++)
    {
        corners.Clear();  //reset the corners each time we get a new row
        for (int c = 0; c < cols; c++)
        {
            if(forestGrid[r,c] != '#') continue;  //skip because we only care about the #, which is our trees.
            //here we have our "left corner, so we need to hang on to it for now as the first item in our corners list
            corners.Add((r,c));
            //find the right top corner
            for(int rightCol = c + 1; rightCol < forestGrid.GetLength(1); rightCol++)
            {
                if(forestGrid[r, rightCol] != '#') continue;
                //we have found the next possible tree for the square
                int width = rightCol - c;
                //now, use the value of width to see if there is a tree for the bottom left corner
                //use width to find the bottom row
                int bottomRow = r + width;
                //jump out if bottomRow is greater than r
                if(bottomRow >= rows) continue;
                if(forestGrid[bottomRow, c] != '#') continue;
                else
                {
                    //we have found a tree at the correct width, so let's save this coordinate
                    corners.Add((bottomRow, c));
                }

                //now, let's see if the rightCol has a tree for the bottom right corner
                if(forestGrid[bottomRow, rightCol] != '#') continue; //no tree
                else
                {
                    //save the corners
                    corners.Add((r, rightCol));
                    corners.Add((bottomRow, rightCol));
                }
                squares++;
            }
            
        }
        
    }
    return squares;
}

int findOtherSquares(char[,] forestGrid)
{
    int squares = 0;
    int rows = forestGrid.GetLength(0);
    int cols = forestGrid.GetLength(1);

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if(forestGrid[r,c] != '#') continue;
            //now look for the next corner so we can figure out how to find the other corners
            for (int cRow = r + 1; cRow < rows; cRow++)
            {
                for (int cCol = 0; cCol < cols; cCol++)
                {
                    if(forestGrid[cRow, cCol] != '#') continue; //no tree
                    //we get here, there's a tree
                    //determine how many rows and cols we went to find this corner
                    int rowChange = cRow - r;
                    int colChange = cCol - c;
                    if (colChange == 0) continue;
                    //now, from A, check to see if there is a tree perpenticular from B.
                    int candidateRow = r + colChange;
                    int candidateCol = c - rowChange;
                    //make sure the coordinates for this next corner is in the grid
                    if (candidateRow < 0 || candidateRow >= rows || candidateCol < 0 || candidateCol >= cols) continue;
                    if (forestGrid[candidateRow, candidateCol] != '#') continue;

                    //now look the last corner
                    int dRow = cRow + colChange;
                    int dCol = cCol - rowChange;
                    //make sure we're still in the grid
                    if (dRow < 0 || dRow >= rows || dCol < 0 || dCol >= cols) continue;
                    if (forestGrid[dRow, dCol] == '#') squares++;
                }
            }
        }
    }

    return squares / 2; // Each tilted square is found from two downward sides.
}
