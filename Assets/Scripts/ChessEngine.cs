using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static ChessBoard;
using static ChessPiece;

[System.Serializable]
public class ChessEngine
{

    [System.Serializable]
    public class MoveTree
    {
        public bool Evaluated = false;
        public bool IsLeaf => (Children.Count == 0);
        public float NodeEval;
        public List<MoveTree> Children = new List<MoveTree>();
        public ChessPosition Position;
        public ChessMove Move;
        private void Generate(bool isWhitesTurn, int Depth)
        {
            Generate(Position, isWhitesTurn, Depth);
        }

        public void Generate(ChessPosition position, bool isWhitesTurn, int Depth)
        {

            if (Position == null)
            {
                this.Position = position;
            }

            List<ChessMove> moves = new List<ChessMove>();

            position.GetAllLegalMovesForColor(isWhitesTurn, ref moves);

            for (int i = 0; i < moves.Count; i++)
            {
                ChessPosition potential = position.Clone();
                ChessPiece.PlayMoveAtPosition(potential, moves[i]);

                potential.IsWhitesTurn = !isWhitesTurn;

                Children.Add(new() {Position = potential, Move = moves[i]});

                if (Depth > 1)
                {
                    Children[i].Generate(!isWhitesTurn,Depth - 1);
                }
            }
        }

        public void EvalTree(Func<ChessPosition, float> EvalFunction)
        {

            if (IsLeaf)
            {
                NodeEval = EvalFunction(Position);
                Evaluated = true;
            }
            else
            {
                NodeEval = MiniMax(Position.IsWhitesTurn, EvalFunction);
                Evaluated = true;
            }




        }


        public float MiniMax(bool Max, Func<ChessPosition, float> EvalFunction)
        {

            Func<float, float, bool> Compare = (Best, Potential) => (Max) ? Best < Potential : Best > Potential;

            float Best = (Max) ? float.MinValue : float.MaxValue;


            for (int i = 0; i < Children.Count; i++)
            {
                if (!Children[i].Evaluated)
                {
                    Children[i].EvalTree(EvalFunction);
                }

                if (Compare(Best, Children[i].NodeEval))
                {
                    Best = Children[i].NodeEval;
                }
            }

            return Best;


        }
    




    }




    public virtual float Eval(ChessPosition position)
    {
        return 0;
    }

    public virtual Task<ChessMove> GetMove(ChessPosition position)
    {
        return null;
    }

    public float GetPieceValue(PieceTypes t)
    {
        switch (t)
        {
            case PieceTypes.Pawn:
                return 1;
            case PieceTypes.Knight:
                return 3;

            case PieceTypes.Bishop:
                return 3.25f;

            case PieceTypes.Rook:
                return 5;

            case PieceTypes.Queen:
                return 9;

            case PieceTypes.King:
                return 0;
                default : return 0;

        }
    }



}
