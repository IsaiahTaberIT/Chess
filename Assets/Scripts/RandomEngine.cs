using System.Collections.Generic;
using UnityEngine;
using static ChessBoard;
using static ChessPiece;

public class RandomEngine : ChessEngine
{
    public override ChessMove GetMove(ChessPosition position)
    {
        List<ChessMove> moves = new List<ChessMove>();

        position.GetAllLegalMovesForColor(position.IsWhitesTurn, ref moves);

        //   Debug.Log("random?" + moves.Count);

        if (moves.Count == 0)
        {
            return null;

        }

        ChessMove move = moves[UnityEngine.Random.Range(0, moves.Count)];
        
        return move;


    }

}
