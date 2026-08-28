using UnityEngine;

public class FENGenerator : MonoBehaviour
{
    public string FEN = "";
    public ChessBoard GController;
    [ContextMenu("FenGen")]
    public void GenerateFEN()
    {
        string output = "";
        int runLength = 0;

        for (int i = GController.GridSize - 1; i >= 0; i--)
        {
            runLength = 0;

            for (int j = 0; j < GController.GridSize; j++)
            {
                int index = j * GController.GridSize + i;
                
                if (GController.TryGetPieceAtIndex(index, out ChessPiece p))
                {

                    if (runLength != 0)
                    {
                        output += runLength;
                    }

                    output += p.PieceToLetter();
                    runLength = 0;
                }
                else
                {

                //    output += 0;
                    runLength++;
                }

                if (j == GController.GridSize - 1)
                {
                    if (runLength != 0)
                    {
                        output += runLength;
                    }
                }

            }

            if (i != 0)
            {
                output += "/";
            }
        }

        output += " w";


    

       //output += " KQkq";


        output += " -";

        output += " -";



        output += " 1";

        output += " 0";






        FEN = output;

    }




  
}
