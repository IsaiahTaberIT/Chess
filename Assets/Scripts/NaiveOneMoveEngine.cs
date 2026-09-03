using UnityEngine;
using System.Collections.Generic;
using static ChessBoard;
using static ChessPiece;

[System.Serializable]
public class NaiveOneMoveEngine : ChessEngine
{
    [Header("Weights")]

    public float Activity = 0.5f;
    public float PawnDistance = 10f;





    public override float Eval(ChessBoard.ChessPosition position)
    {
        float runningEval = 0;

        List<ChessMove> blackmoves = new List<ChessMove>();
        List<ChessMove> whitemoves = new List<ChessMove>();

        position.GetAllLegalMovesBoth(ref whitemoves, ref blackmoves);

        for (int i = 0; i < position.SquareLookup.Length; i++)
        {
            if (position.SquareLookup[i] == null)
            {
                continue;
            }

            ChessPieceData data = (ChessPieceData)position.SquareLookup[i];

            runningEval += (data.IsWhite) ? GetPieceValue(data.PieceType) : -GetPieceValue(data.PieceType);

            float PawnScore = 0;

            if (data.PieceType == PieceTypes.Pawn)
            {
                if (data.IsWhite)
                {
                    PawnScore += (float)data.CellPosition.y / (float)position.Size;
                }
                else
                {
                    PawnScore -= ((float)position.Size - (float)data.CellPosition.y)/ (float)position.Size;

                }
            }

        
            PawnScore *= PawnDistance;

            runningEval += PawnScore;

            if (whitemoves.Count == 0)
            {
              if(  ChessPosition.IsKingInCheck(position, true))
                {
                    return float.MinValue;
                }
                else
                {
                    return 0;
                }

            }

            if (blackmoves.Count == 0)
            {
                if (ChessPosition.IsKingInCheck(position, false))
                {
                    return float.MaxValue;
                }
                else
                {
                    return 0;
                }

            }





            runningEval += (Mathf.Sqrt(whitemoves.Count) - Mathf.Sqrt(blackmoves.Count)) * Activity;












        }



        return runningEval;

    }

    public override ChessMove GetMove(ChessPosition position)
    {
        List<ChessMove> moves = new List<ChessMove>();

        float BestEval = 0;

        List<int> EquivalentMoves = new List<int>();

        position.GetAllLegalMovesForColor(position.IsWhitesTurn,ref moves);

        if (moves.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < moves.Count; i++)
        {
            ChessPosition potential = position.Clone();

            ChessPiece.PlayMoveAtPosition(potential, moves[i]);

            float potentialEval = Eval(potential);
          //  Debug.Log(position.IsWhitesTurn);
           // Debug.Log("Move Eval" + potentialEval);
           // Debug.Log(i);

            if (i == 0)
            {
                BestEval = potentialEval;
                EquivalentMoves.Add(i);
                continue;
            }

            if (position.IsWhitesTurn)
            {

                if (BestEval < potentialEval)
                {
                  //  Debug.Log("isBetter White");

                    EquivalentMoves.Clear();
                    BestEval = potentialEval;
                    EquivalentMoves.Add(i);
                    continue;

                }
            }
            else 
            {
                if (BestEval > potentialEval)
                {
                   // Debug.Log("isBetter Black");

                    EquivalentMoves.Clear();
                    BestEval = potentialEval;
                    EquivalentMoves.Add(i);

                    continue;
                }
            }

            if (BestEval == potentialEval)
            {
                EquivalentMoves.Add(i);
            }



        }


        int outputIndex = UnityEngine.Random.Range(0, EquivalentMoves.Count);
      //  Debug.Log(outputIndex);
        ChessMove output = moves[EquivalentMoves[outputIndex]];

        return output;

        
    }


}
