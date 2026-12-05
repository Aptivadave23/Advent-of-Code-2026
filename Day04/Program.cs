try
{
    // get the barcodes
    Console.Clear();
    var barcodeFile = Path.Combine(AppContext.BaseDirectory, "Files", "barcodes.txt");
    using StreamReader barcodeReader = new StreamReader(barcodeFile);
    var barcodes = barcodeReader.ReadToEnd().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

    Console.WriteLine($"Number of instructions for many barcodes:  {totalInstructions(barcodes)}");
    Console.WriteLine($"Number of instructions on a single barcode: {totalInstructions(singleBarcode(barcodes))}");
   
}
catch(Exception ex)
{
    Console.WriteLine($"An exception has occurred:  {ex.Message}");
}

int totalInstructions(string[] barcodes)
{
    int instructionCount = 0;

    foreach (var barcode in barcodes)
    {
        int numberofBoxes = 1;
        char[] boxes = new char[numberofBoxes];

        for (int i = 0; i < barcode.Length; i++)
        {
            char color = barcode[i];
            int box = i % numberofBoxes;

            //Console.WriteLine($"Position {i}: {color}, box {box}");

            // Check whether the current color differs from what is already in the box.
            // For now, ignore the ?.
            if (color != '?')
            {
                // Check the boxes for conflicts
                if(boxes[box] == '\0')
                {
                    // empty box, so save the color here
                    boxes[box] = color;
                }
                else if (boxes[box] != color)
                {
                    // this is where we have a conflict, we need to update how many boxes we need
                    numberofBoxes++;
                    boxes = new char[numberofBoxes];
                    i = -1;
                }
            }
        }
        instructionCount += numberofBoxes;
    }

    return instructionCount;
}

string[] singleBarcode(string[] barCodes)
{
    var barcode = new string[1];
    string single = "";
    foreach (var b in barCodes)
    {
        single += b;
    }
    barcode[0] = single;
    return barcode;
}