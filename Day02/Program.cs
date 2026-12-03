using System.CodeDom.Compiler;

try
{
    var comboFile = Path.Combine(AppContext.BaseDirectory, "Files", "Directions.txt");
    using StreamReader comboReader = new StreamReader(comboFile);
    var results = comboReader.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries); 
    string instructionSet = results[0].ToString();
    string path = "roygbv";  
    
    Console.WriteLine($"Total steps for original instructions:  {distanceFinder(instructionSet, path).ToString()}");
    Console.WriteLine($"Total steps on optimized instructions:  {distanceFinder(optimizedInstructions(instructionSet, path), path)}");
}


catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}


int distanceFinder(string instructionSet, string path)
{
    int currentSpot = 0;
    int totalSteps = 0;
     foreach(char i in instructionSet)
    {
       int targetPosition = path.IndexOf(i);
       int distance = targetPosition - currentSpot;

       if(distance <= 0) distance += 6;
       totalSteps+= distance;
       currentSpot = targetPosition; 
    }

    return totalSteps;
}

string optimizedInstructions(string instructionSet, string path)
{
    Console.WriteLine(instructionSet);

    string optimizedOrder = path[0] + new string(path[1..].Reverse().ToArray());

    string optimized = new string(
        instructionSet
            .OrderBy(character => optimizedOrder.IndexOf(character))
            .ToArray());

    Console.WriteLine($"Optimized: {optimized}");
    return optimized;
}