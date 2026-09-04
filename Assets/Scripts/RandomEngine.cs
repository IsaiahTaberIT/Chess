using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using static ChessBoard;
using static ChessPiece;
using static UnityEditor.Rendering.CameraUI;

public class RandomEngine : ChessEngine
{
    public override Task<ChessMove> GetMove(ChessPosition position)
    {
        List<ChessMove> moves = new List<ChessMove>();

        position.GetAllLegalMovesForColor(position.IsWhitesTurn, ref moves);

        //   Debug.Log("random?" + moves.Count);

        if (moves.Count == 0)
        {
            return null;

        }

        ChessMove move = moves[UnityEngine.Random.Range(0, moves.Count)];

        return Task.FromResult(move);


    }

}
