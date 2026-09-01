using UnityEngine;
using System.Collections.Generic;
using static ChessBoard;
using static ChessPiece;
public class GameLogic : MonoBehaviour
{
    public ChessBoard _Board;
    public bool IsWhiteTurn = true;

    public ChessBoard Board
    {
        get
        {
            if(_Board == null)
            {
                _Board = ChessBoard.Instance;
            }

            return _Board;
        }


        private set { _Board = value; }
    }

    public enum GameMode
    {
        SinglePlayer = 0,
        Engine = 1,
        BoardEdit = 2,
    }

    public static GameLogic Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }


  

    public bool IsGameOver()
    {
        bool NoLegalMoves = false;
        bool isInCheck = false;

        if (!Board)
        {
            return false;
        }

        List<ChessMove> moves = new List<ChessMove>();

        Board.CurrentChessPosition.GetAllLegalMovesForColor(IsWhiteTurn, ref moves);

        for (int i = 0; i < moves.Count; i++)
        {
           // Debug.Log(moves[i].Position + " , " + moves[i].IsWhite);
        }

        if (moves.Count == 0)
        {
            NoLegalMoves = true;
        }

        if (ChessPosition.IsKingInCheck(Board.CurrentChessPosition, IsWhiteTurn))
        {
            Debug.Log("Check");
            isInCheck = true;
        }


        if (NoLegalMoves)
        {
            if (isInCheck)
            {
                Debug.Log("CheckMate");
                return true;
              
            }



            Debug.Log("StaleMate");
            return true;


        }







        return false;
    }


    public void EvaluateWinState()
    {
        IsWhiteTurn = !IsWhiteTurn;

        if (IsGameOver())
        {
         //   Debug.Log("Checkmate");
        }
       
    }




    private void OnEnable()
    {
        Instance = this;
        ChessBoard.OnPieceMoved += EvaluateWinState;
    }

    private void OnDisable()
    {
        ChessBoard.OnPieceMoved -= EvaluateWinState;
    }







}
