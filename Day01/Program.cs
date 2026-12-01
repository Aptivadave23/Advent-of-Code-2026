using System.Runtime.CompilerServices;

try
{
    var comboFile = Path.Combine(AppContext.BaseDirectory, "Files", "IDs.txt");
    using StreamReader comboReader = new StreamReader(comboFile);
    var results = comboReader.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries); 
    var sorted = sortedIDs(results);
    var idCounts = idInstances(sorted);

    var solution = idCounts[0].Item1 * idCounts[1].Item1 * idCounts[2].Item1;
    
    var leastCommon = 0;
    
    var last3IDs = idCounts.TakeLast(3).ToList();
    leastCommon = last3IDs[0].Item1 * last3IDs[1].Item1 * last3IDs[2].Item1;
    Console.WriteLine(leastCommon.ToString());
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}


int[] sortedIDs(string[] IDs)
{
    return IDs
        .Select(int.Parse)
        .OrderBy(number => number)
        .ToArray();
}

List<(int ID, int Count)> idInstances(int[] ids)
{
    return ids
        .GroupBy(id => id)
        .Select(group => (ID: group.Key, Count: group.Count()))
        .OrderByDescending(item => item.Count)
        .ToList();
}