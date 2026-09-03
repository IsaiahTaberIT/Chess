using UnityEngine;
using System.Collections.Generic;
using static ChessBoard;
using static ChessPiece;
using JetBrains.Annotations;


public class DebugVisualizer : MonoBehaviour
{
    public ChessBoard Board;
    public ChessPosition pos;
    public List<ChessPieceData> Data;
   [Range(0,32)] public int PieceIndex;
    public float Radius;
    public Color StartColor = Color.mediumBlue;
    public Color Target = Color.coral;
    public Color TargetIllegal = Color.blanchedAlmond;

    public string MoveCount = "";
    public string PieceType = "";

    [ContextMenu("init")]


    public void Init()
    {
        pos = Board.CurrentChessPosition;
    }


    private void OnDrawGizmos()
    {
        Data.Clear();

        for (int i = 0; i < pos.SquareLookup.Length; i++)
        {
            if (pos.SquareLookup[i] != null)
            {
                Data.Add((ChessPieceData)pos.SquareLookup[i]);
            }
        }


        List<ChessMove> moves = new List<ChessMove>();




        if (!Data.IsValueInRange(PieceIndex))
        {
            return;
        }

        PieceType = Data[PieceIndex].PieceType.ToString();


        GetMovesAtPosition(pos, Data[PieceIndex], moves);

        MoveCount = moves.Count.ToString();


        for (int i = 0; i < moves.Count; i++)
        {


            
            if (moves[i].IsLegal)
            {
                Gizmos.color = StartColor;
                Gizmos.DrawSphere(Board.GetCenterOfSquareCell(moves[i].StartPositon), Radius);

                Gizmos.color = Target;
                Gizmos.DrawSphere(Board.GetCenterOfSquareCell(moves[i].TargetPosition), Radius);
            }
            else
            {
                Gizmos.color = TargetIllegal;
                Gizmos.DrawSphere(Board.GetCenterOfSquareCell(moves[i].TargetPosition), Radius);

            }




        }
    }





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
