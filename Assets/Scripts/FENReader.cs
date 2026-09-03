using UnityEngine;

public class FENReader : MonoBehaviour
{
    public ChessPiece.PieceTypes PieceType;
    public bool IsWhite = true;
    public string FEN;
    public Vector2Int CellPosition;
    public ChessBoard Board;

    [ContextMenu("Place Piece")]
    public void PlaceSinglePiece()
    {
        Board.PlacePiece(CellPosition, PieceType, IsWhite);
    }

    [ContextMenu("Read Fen")]

    public void ReadFEN()
    {
        if (!IsValidFEN())
        {
            Debug.Log("invalid FEN");
            return;
        }

        Board.ClearBoard();

        int x = 0;
        int y = 0;

        int index = 0;


        for (index = 0; index < FEN.Length; index++)
        {
            char c = FEN[index];

            if (char.IsDigit(c))
            {
                x += c - '0';
                continue;
            }

            if (c == '/')
            {
                x = 0;
                y++;

                continue;
            }

            if (c == ' ')
            {
                break;
            }

            bool isWhite = false;
            ChessPiece.PieceTypes pt = ChessPiece.LetterToPiece(c.ToString(),out isWhite);
          //  Debug.Log(x + "," + y);
            Board.PlacePiece(new Vector2Int(x,Board.GridSize - 1 - y), pt, isWhite);

            x++;
        }


        index += 1;

        if (!DecideMove(FEN[index]))
        {
            Debug.Log("no move order info");
        }

        index += 2;

         Debug.Log(FEN[index]);



        bool DecideMove(char c)
        {
            if (c == 'w')
            {
                GameLogic.Instance.IsWhitesTurn = true;
                Board.CurrentChessPosition.IsWhitesTurn = true;
                return true;
            }
            else if (c == 'b')
            {
                GameLogic.Instance.IsWhitesTurn = false;
                Board.CurrentChessPosition.IsWhitesTurn = false;
                return true;
            }

            return false;

        }

        bool exit = false;
        Board.ForfeitCastle();

        while (index < FEN.Length && !exit)
        {
           // Debug.Log(FEN[index]);



            switch (FEN[index])
            {
                case 'K':
                    Board.WhiteKingCastle = true;
                    break;
                case 'Q':
                    Board.WhiteQueenCastle = true;
                    break;
                case 'k':
                    Board.BlackKingCastle = true;
                    break;
                case 'q':
                    Board.BlackQueenCastle = true;
                    break;
                case ' ':
                    exit = true;
                    break;
                default:


                    break;
            }




            index++;
        }






        Board.ResizeBoard();



    }
    public bool IsValidFEN()
    {
        int x = 0;
        int y = 1;


        for (int i = 0; i < FEN.Length; i++)
        {
            if (y > Board.GridSize)
            {
                 Debug.Log("tooBig");

                return false;
            }


            char c = FEN[i];
          

            if (char.IsDigit(c))
            {
                x += c - '0';

           //     Debug.Log(i + "," + c + "," + x + ",");


                continue;
            }

      
            if (c == '/')
            {
                if(x != Board.GridSize)
                {
                    Debug.Log("X row too small");
                    return false;
                }
                x = 0;
                y++;

                continue;
            }

            x++;

         //   Debug.Log(i + "," + c + "," + x + ",");

        }

        if (y < Board.GridSize)
        {
            Debug.Log("tooSmall");

            return false;
        }

        return true;

    }



}
