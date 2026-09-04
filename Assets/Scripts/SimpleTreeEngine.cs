using System;
using System.Collections.Generic;
using UnityEngine;
using static ChessBoard;
using static ChessPiece;
using System.Threading;
using System.Threading.Tasks;

[System.Serializable]
public class SimpleTreeEngine : ChessEngine
{
    public int Depth;
    [HideInInspector]
    public MoveTree MyMoveTree = new MoveTree();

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
                    PawnScore -= ((float)position.Size - (float)data.CellPosition.y) / (float)position.Size;

                }
            }


            PawnScore *= PawnDistance;

            runningEval += PawnScore;

            if (whitemoves.Count == 0)
            {
                if (ChessPosition.IsKingInCheck(position, true))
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



    public override async Task<ChessMove> GetMove(ChessPosition position)
    {
        MyMoveTree = new MoveTree();


        await Task.Run(() =>
        {
            // 2. Call your top-level complicated function here
            MyMoveTree.Generate(position, position.IsWhitesTurn, Depth);
        });


        await Task.Run(() =>
        {
            // 2. Call your top-level complicated function here
            MyMoveTree.EvalTree(Eval);
        });


    
        Func<float, float, bool> Compare = (Best, Potential) => (position.IsWhitesTurn) ? Best <= Potential : Best >= Potential;

        float best = (position.IsWhitesTurn) ? float.MinValue : float.MaxValue;
        ChessMove bestMove = null;

        for (int i = 0; i < MyMoveTree.Children.Count; i++)
        {
            if (Compare(best, MyMoveTree.Children[i].NodeEval))
            {
                bestMove = MyMoveTree.Children[i].Move;
                best = MyMoveTree.Children[i].NodeEval;
            }
          
        }

        return bestMove;

    }

}
