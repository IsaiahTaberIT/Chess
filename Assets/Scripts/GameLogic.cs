using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ChessBoard;
using static ChessPiece;
using Unity.VisualScripting;
public class GameLogic : MonoBehaviour
{
    private ChessMove EngineMove;
    public bool _isProcessing = false;

    public bool Play = false;
    public bool EngineIsWhite = true;
    public GameMode Mode;
    public SimpleTreeEngine Engine1 = new SimpleTreeEngine();
    public RandomEngine Engine2 = new RandomEngine();
    public SimpleTreeEngine Engine3 = new SimpleTreeEngine();
    public int Depth = 2;

    public ChessBoard _Board;
    public Logic.Timer MoveDelay = new(1,0,true);

    [ContextMenu("Test")]
    public void Test()
    {
        Engine3.MyMoveTree = null;
        Engine3.MyMoveTree = new();
       // Engine3.MyMoveTree.GenerateAndEvalLeaves(ChessBoard.Instance.CurrentChessPosition, IsWhitesTurn, Depth,Eva);
    }



    private void Update()
    {
        if (!Play)
        {

            return;
        }

        if (Mode == GameMode.Engine)
        {
            if ((EngineIsWhite == IsWhitesTurn))
            {
               
                //ChessMove engineMove = Engine3.GetMove(Board.CurrentChessPosition);

                if (EngineMove != null )
                {
                  // Debug.Log("Before: " + Engine3.Eval(Board.CurrentChessPosition));
                   Board.AttemptMove(EngineMove);
                  // Debug.Log("After: " + Engine3.Eval(Board.CurrentChessPosition));
                    EngineMove = null;
                }
                else if(!_isProcessing)
                {
                    _ = TriggerAsyncOperation(Board.CurrentChessPosition);        
                    // Debug.Log((engineMove == null)+ "tree");
                }

                //   IsWhiteTurn = !IsWhiteTurn;
            }

           
        }


      



        MoveDelay.Step();

        if(Mode == GameMode.EngineSelfPlay && MoveDelay.IsFinished )
        {

            if (IsWhitesTurn != Board.CurrentChessPosition.IsWhitesTurn)
            {
                Debug.Log("REeeeee");
            }

            if (!_isProcessing)
            {
                // Start the async operation without blocking the Update loop
               


                if (IsWhitesTurn)
                {
                    _ = TriggerAsyncOperation(Board.CurrentChessPosition);                   // Debug.Log((engineMove == null)+ "tree");
                }
                else
                {

                    _ = TriggerAsyncOperation(Board.CurrentChessPosition);                 // Debug.Log((engineMove == null) + "Naive");

                }


            }



          

            MoveDelay.Reset();

            if (EngineMove != null)
            {
               //Debug.Log("Before: " + Engine3.MyMoveTree.NodeEval);
                Board.AttemptMove(EngineMove);
                Debug.Log("After: " + Engine3.MyMoveTree.NodeEval);
                EngineMove = null;
            }
            else
            {

            }
        }





    }



    private async Task TriggerAsyncOperation(ChessPosition p)
    {
        _isProcessing = true;
        Debug.Log("Triggered");
        // Fetch your value asynchronously
        EngineMove = await Engine1.GetMove(p); ;

        // The value is ready! Use it right here on Unity's main thread

        Debug.Log("Finished");

        _isProcessing = false;
    }



    public bool IsWhitesTurn = true;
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
        EngineSelfPlay = 2,
        BoardEdit = 3,
    }


    [ContextMenu("Get Engine Eval")]

    public void GetEngineEval()
    {
        Debug.Log(Engine1.MyMoveTree.NodeEval);

        Debug.Log(Engine3.Eval(Board.CurrentChessPosition));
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

        Board.CurrentChessPosition.GetAllLegalMovesForColor(IsWhitesTurn, ref moves);

        for (int i = 0; i < moves.Count; i++)
        {
           // Debug.Log(moves[i].Position + " , " + moves[i].IsWhite);
        }

        if (moves.Count == 0)
        {
            NoLegalMoves = true;
        }

        if (ChessPosition.IsKingInCheck(Board.CurrentChessPosition, IsWhitesTurn))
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
        IsWhitesTurn = !IsWhitesTurn;
        Board.CurrentChessPosition.IsWhitesTurn = IsWhitesTurn;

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
