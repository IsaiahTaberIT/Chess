using System;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static ChessBoard;
using static ChessPiece;
using static Unity.VisualScripting.Member;

public class ChessBoard : MonoBehaviour
{
    public bool PlayMoveButton = false;
    public ChessPiece[] SquareLookupUI;
    public Logic.Timer MoveTimer = new Logic.Timer(1, 0, false);


    [SerializeField] private Grid MyGrid;
    public float PieceMoveTime = 0.2f;
    [SerializeField]
    private int _GridSize;
    public int GridSize
    {
        get { return _GridSize; }
        set
        {
            CurrentChessPosition.Size = value;
            _GridSize = value;
        }

    }
    public GameObject GameBoard;
    public TextMeshProUGUI text;
    public ChessPiece SelectedPiece;
    //  public ChessPiece[] SquareLookup => CurrentChessPosition.SquareLookup;
    public List<ChessPiece> Pieces;

    public Vector2Int EnPassantSquare
    {
        get { return CurrentChessPosition.EnPassantSquare; }
        set { CurrentChessPosition.EnPassantSquare = value; }
    }

    public ChessPiece ChessPiecePrefab;

    public static Action OnBoardDimensionsChanged = () => { };
    public static Action OnPieceMoved = () => { };

    public string CellName = "";

    public ChessPieceData?[] SquareLookup
    {
        get { return CurrentChessPosition.SquareLookup; }
        set { CurrentChessPosition.SquareLookup = value; }
    }

    public bool WhiteQueenCastle
    {
        get { return CurrentChessPosition.WhiteQueenCastle; }
        set { CurrentChessPosition.WhiteQueenCastle = value; }
    }

    public bool WhiteKingCastle
    {
        get { return CurrentChessPosition.WhiteKingCastle; }
        set { CurrentChessPosition.WhiteKingCastle = value; }
    }

    public bool BlackQueenCastle
    {
        get { return CurrentChessPosition.BlackQueenCastle; }
        set { CurrentChessPosition.BlackQueenCastle = value; }
    }

    public bool BlackKingCastle
    {
        get { return CurrentChessPosition.BlackKingCastle; }
        set { CurrentChessPosition.BlackKingCastle = value; }
    }

    public ChessPosition CurrentChessPosition = new();

    [System.Serializable]
    public class ChessPosition
    {



        public bool WhiteQueenCastle = true;
        public bool WhiteKingCastle = true;
        public bool BlackQueenCastle = true;
        public bool BlackKingCastle = true;
        public bool IsWhitesTurn = true;
        public Vector2Int EnPassantSquare = Vector2Int.one * -1;



        public ChessPieceData?[] SquareLookup;
        public ChessPosition ShallowCopy => (ChessPosition)this.MemberwiseClone();

        public int Size;
        public bool InBounds(Vector2Int pos)
        {
            if (pos.x < 0 || pos.y < 0)
            {
                return false;
            }

            if (pos.x >= Size || pos.y >= Size)
            {
                return false;
            }

            return true;

        }
        public int GetArrayPosition(Vector2Int pos)
        {
            return pos.x * Size + pos.y;
        }

        public bool TryGetPieceAtIndex(int index, out ChessPieceData? p)
        {
            p = null;

            if (SquareLookup == null)
            {
                Debug.Log("Pieces is null");
                return false;
            }

            if (!SquareLookup.IsValueInRange(index))
            {
                return false;
            }

            p = SquareLookup[index];


            if (index >= SquareLookup.Length)
            {
                Debug.Log("OOB");
                return false;
            }

            if (p != null)
            {
                return true;
            }
            else
            {

                return false;
            }
        }
        public bool TryGetPieceAtCell(Vector2Int pos, out ChessPieceData? p)
        {
            int ptr = GetArrayPosition(pos);

            return TryGetPieceAtIndex(ptr, out p);

        }
        public bool CanCastleSide(bool iswhite, bool kingside)
        {
            if (!kingside && ((WhiteQueenCastle && iswhite) || (BlackQueenCastle && !iswhite)))
            {
                return true;
            }

            if (kingside && ((WhiteKingCastle && iswhite) || (BlackKingCastle && !iswhite)))
            {
                return true;
            }

            return false;
        }
        static public bool IsKingInCheck(ChessPosition chPos, bool isWhite)
        {
            List<ChessMove> allmoves = new List<ChessMove>();

            Vector2Int KingPos = Vector2Int.one * -1;

            for (int i = 0; i < chPos.SquareLookup.Length; i++)
            {

                if (chPos.SquareLookup[i] == null)
                {
                    continue;
                }

                ChessPieceData pieceData = (ChessPieceData)chPos.SquareLookup[i];


                if (isWhite == pieceData.IsWhite)
                {
                    if (pieceData.PieceType == PieceTypes.King)
                    {
                        KingPos = pieceData.CellPosition;
                    }
                }
        
            }

            if (chPos.IsSquareDefended(KingPos, isWhite))
            {
                return true;
            }

            
            


            return false;
        }
        public void RemovePiece(Vector2Int pos)
        {
            //   Debug.Log("remove");
            //  Debug.Log(SquareLookup[GetArrayPosition(pos)]);
            SquareLookup[GetArrayPosition(pos)] = null;
            //  Debug.Log(SquareLookup[GetArrayPosition(pos)]);


        }
        public void AddPiece(Vector2Int pos, ChessPieceData p)
        {
            p.CellPosition = pos;
            SquareLookup[GetArrayPosition(pos)] = p;

        }

        public bool IsSquareDefended(Vector2Int pos, bool isWhite)
        {
            ChessPieceData? p = null;
            Vector2Int dir = Vector2Int.right;

            for (int i = 0; i < 4; i++)
            {
                ChessPiece.RaycastDirectionForPieceAtPosition(this, pos, dir, out p, isWhite);
                if (CanPieceSeeSquare(pos, p, isWhite, PieceTypes.Queen, PieceTypes.Rook, PieceTypes.King))
                {
                    return true;
                }
                dir = dir.Rotate90();
            }

            dir = Vector2Int.one;

            for (int i = 0; i < 4; i++)
            {
                ChessPiece.RaycastDirectionForPieceAtPosition(this, pos, dir, out p, isWhite);
                if (CanPieceSeeSquare(pos, p, isWhite, PieceTypes.Queen, PieceTypes.Bishop, PieceTypes.King))
                {
                    return true;
                }
                dir = dir.Rotate90();
            }

            List<ChessMove> knightMoves = new List<ChessMove>();

            ChessPiece.GenerateKnightMovesAtPosition(this, pos, isWhite, ref knightMoves);


            for (int i = 0; i < knightMoves.Count; i++)
            {
                if (TryGetPieceAtCell(knightMoves[i], out p))
                {
                    if (CanPieceSeeSquare(pos, p, isWhite, PieceTypes.Knight))
                    {
                        return true;
                    }
                }

            }

            Vector2Int pawnCheckDir = Vector2Int.one;
            pawnCheckDir.y *= isWhite ? 1 : -1;

            if (TryGetPieceAtCell(pos + pawnCheckDir, out p))
            {


                if (((ChessPieceData)p).PieceType == PieceTypes.Pawn && ((ChessPieceData)p).IsWhite != isWhite)
                {
                    return true;
                }
            }
            pawnCheckDir.x *= -1;

            if (TryGetPieceAtCell(pos + pawnCheckDir, out p))
            {
                if (((ChessPieceData)p).PieceType == PieceTypes.Pawn && ((ChessPieceData)p).IsWhite != isWhite)
                {
                    return true;
                }
            }





            return false;






        }

        public bool CanPieceSeeSquare(Vector2Int pos, ChessPieceData? pieceData, bool isWhite, params ChessPiece.PieceTypes[] types)
        {
            if (pieceData == null)
            {
                //  Debug.Log("null");
                return false;
            }
            ChessPieceData p = (ChessPieceData)pieceData;

            for (int i = 0; i < types.Length; i++)
            {
                if (p.IsWhite == isWhite)
                {
                    return false;
                }


                if (p.PieceType == types[i])
                {
                    if (types[i] == PieceTypes.King)
                    {
                        if ((int)Logic.Chebyshev(pos, p.CellPosition) == 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }

                    return true;


                }
            }

            return false;

        }
        public void GetAllLegalMovesBoth(ref List<ChessMove> whiteMoves, ref List<ChessMove> blackMoves)
        {
            GetAllLegalMovesBoth(this, ref whiteMoves, ref blackMoves);

        }

        public static void GetAllLegalMovesBoth(ChessPosition chPos, ref List<ChessMove> whiteMoves, ref List<ChessMove> blackMoves)
        {
            List<ChessMove> moves = new List<ChessMove>();


            for (int i = 0; i < chPos.SquareLookup.Length; i++)
            {

                if (chPos.SquareLookup[i] == null)
                {
                    continue;
                }
                else
                {
                    moves.Clear();
                    ChessPiece.GetMovesAtPosition(chPos, (ChessPieceData)chPos.SquareLookup[i], moves);



                    for (int j = 0; j < moves.Count; j++)
                    {
                        if (!moves[j].IsLegal)
                        {
                            continue;

                        }


                        if (moves[j].IsWhite)
                        {
                            whiteMoves.Add(moves[j]);


                        }
                        else
                        {
                            blackMoves.Add(moves[j]);

                        }





                    }
                }
            }

        }

    public void GetAllLegalMovesForColor(bool isWhite, ref List<ChessMove> legalMoves)
        {
            ChessPosition.GetAllLegalMovesForColor(this, isWhite, ref legalMoves);
        }

        public static void GetAllLegalMovesForColor(ChessPosition chPos, bool isWhite, ref List<ChessMove> legalMoves)
        {
            List<ChessMove> moves = new List<ChessMove>();


            for (int i = 0; i < chPos.SquareLookup.Length; i++)
            {
                if (chPos.SquareLookup[i] == null || ((ChessPieceData)chPos.SquareLookup[i]).IsWhite != isWhite)
                {
                    continue;
                }
                else
                {
                    moves.Clear();
                    ChessPiece.GetMovesAtPosition(chPos, (ChessPieceData)chPos.SquareLookup[i], moves);





                    for (int j = 0; j < moves.Count; j++)
                    {
                        if (moves[j].IsLegal)
                        {
                            legalMoves.Add(moves[j]);

                        }
                    }
                }
            }
        }


        public bool EnPassantAvailable()
        {
            // Debug.Log("Avaiable");
            return InBounds(EnPassantSquare);

        }


        public void ForfeitCastle()
        {
            WhiteQueenCastle = false;
            WhiteKingCastle = false;
            BlackQueenCastle = false;
            BlackKingCastle = false;
        }


        public void ForfeitCastle(bool isWhite)
        {
            if (isWhite)
            {
                WhiteQueenCastle = false;
                WhiteKingCastle = false;
            }
            else
            {
                BlackQueenCastle = false;
                BlackKingCastle = false;
            }

        }


        public void ForfeitCastle(bool isWhite, Vector2Int pos)
        {

            if (isWhite)
            {
                if (pos.y == 0)
                {
                    if (pos.x > (float)Size / 2f)
                    {
                        WhiteKingCastle = false;
                    }
                    else
                    {
                        WhiteQueenCastle = false;

                    }
                }
            }
            else
            {
                if (pos.y == Size - 1)
                {
                    if (pos.x > (float)Size / 2f)
                    {
                        BlackKingCastle = false;
                    }
                    else
                    {
                        BlackQueenCastle = false;

                    }
                }
            }



        }


        public ChessPosition Clone()
        {
            return new ChessPosition
            {
                SquareLookup = (ChessPieceData?[])this.SquareLookup.Clone(),
                Size = this.Size,
                WhiteQueenCastle = this.WhiteQueenCastle,
                WhiteKingCastle = this.WhiteKingCastle,
                BlackQueenCastle = this.BlackQueenCastle,
                BlackKingCastle = this.BlackKingCastle,

            };

        }


    }

    [ContextMenu("PlayRandom")]

    public void PlayRandomMove()
    {
        List<ChessMove> moves = new List<ChessMove>();

        CurrentChessPosition.GetAllLegalMovesForColor(GameLogic.Instance.IsWhitesTurn, ref moves);

     //   Debug.Log("random?" + moves.Count);

        if (moves.Count == 0)
        {
         //   Debug.Log("GameIsOvber");
            return;
        }

       ChessMove move = moves[UnityEngine.Random.Range(0, moves.Count)];

        if (TryGetPieceAtCell(move.StartPositon,out ChessPiece p))
        {
            p.IsSelected = true;
            p.GetMovesAtPosition(CurrentChessPosition);
            AttemptMove(move.TargetPosition,p);

        }
        else
        {
            Debug.Log("NoPieceAtPosition");

        }



    }
 

    





    public bool CanCastleSide(bool iswhite,bool kingside)
    {
        if (!kingside && ((WhiteQueenCastle && iswhite) || (BlackQueenCastle && !iswhite)))
        {
            return true;
        }

        if (kingside && ((WhiteKingCastle && iswhite) || (BlackKingCastle && !iswhite)))
        {
            return true;
        }

        return false;

    }

    public void ForfeitCastle()
    {
            WhiteQueenCastle = false;
            WhiteKingCastle = false;
            BlackQueenCastle = false;
            BlackKingCastle = false;
    }


    public void ForfeitCastle(bool isWhite)
    {
        if (isWhite)
        {
            WhiteQueenCastle = false;
            WhiteKingCastle = false;
        }
        else
        {
            BlackQueenCastle = false;
            BlackKingCastle = false;
        }

    }


    public void ForfeitCastle(bool isWhite, Vector2Int pos)
    {
        
        if (isWhite)
        {
            if (pos.y == 0)
            {
                if (pos.x > (float)GridSize / 2f)
                {
                    WhiteKingCastle = false;
                }
                else
                {
                    WhiteQueenCastle = false;

                }
            }
        }
        else
        {
            if (pos.y == GridSize - 1)
            {
                if (pos.x > (float)GridSize / 2f)
                {
                    BlackKingCastle = false;
                }
                else
                {
                    BlackQueenCastle = false;

                }
            }
        }



    }

    public string GetSquareNameCell(Vector2Int pos)
    {
        string output = Logic.ToBase26(pos.x);

        output += pos.y + 1;

        return output;
    }

    
  public void PlacePiece(Vector2Int pos, ChessPiece.PieceTypes type, bool isWhite)
  {

      GameObject newPieceGameobject = GameObject.Instantiate(ChessPiecePrefab.gameObject, MyGrid.transform);
      ChessPiece p = newPieceGameobject.GetComponent<ChessPiece>();

      p.CellPosition = pos;
      p.PieceType = type;
      p.IsWhite = isWhite;
      newPieceGameobject.SetActive(true);

      CurrentChessPosition.AddPiece(pos, p.Data);
        SquareLookupUI[GetArrayPosition(pos)] = p;
    //  UpdatePiecePosition(pos, p);
      p.Init();

  }


  int GetArrayPosition(Vector2Int pos)
  {
      return pos.x * GridSize + pos.y ;
  }
    
  public void RemovePiece(Vector2Int pos)
  {

      Debug.Log("rem");
      if (TryGetPieceAtCell(pos, out ChessPiece oldp))
      {
          GameObject.Destroy(oldp.gameObject);
      }



  }


  public void UpdatePiecePosition(Vector2Int newPos, ChessPiece p, bool takeOnMove = true)
  {

      if (takeOnMove)
      {
          if (TryGetPieceAtCell(newPos, out ChessPiece oldp))
          {
              if (oldp.PieceType == PieceTypes.Rook)
              {
                  ForfeitCastle(oldp.IsWhite, newPos);
              }


              GameObject.Destroy(oldp.gameObject);


          }
      }


      int indexCurrent = GetArrayPosition(p.CellPosition);


      //  Debug.Log("Padate");


        CurrentChessPosition.SquareLookup[indexCurrent] = null;
        p.Data.CellPosition = newPos;



      //  Debug.Log((CurrentChessPosition.SquareLookup[GetArrayPosition(newPos)]).HasValue);
        CurrentChessPosition.SquareLookup[GetArrayPosition(newPos)] = p.Data;


      //  Debug.Log(((ChessPieceData)CurrentChessPosition.SquareLookup[GetArrayPosition(newPos)]).PieceType);


        SquareLookupUI[indexCurrent] = null;
        SquareLookupUI[GetArrayPosition(newPos)] = p;

        p.CellPosition = newPos;

  }

  


    public bool TryGetPieceAtIndex(int index, out ChessPiece p)
    {
        p = null;

        if (SquareLookupUI == null)
        {
            Debug.Log("Pieces is null");
            return false;
        }

        if (!SquareLookupUI.IsValueInRange(index))
        {
            return false;
        }

        p = SquareLookupUI[index];


        if (index >= SquareLookup.Length)
        {
            Debug.Log("OOB");
            return false;
        }

        if (p != null)
        {
            return true;
        }
        else
        {

            return false;
        }
    }
    public bool TryGetPieceAtCell(Vector2Int pos, out ChessPiece p)
    {
        int ptr = GetArrayPosition(pos);

        return TryGetPieceAtIndex(ptr, out p);

    }
    [ContextMenu("Clear")]
    public void ClearBoard()
    {
        SquareLookup = new ChessPieceData?[GridSize * GridSize];
        SquareLookupUI = new ChessPiece[GridSize * GridSize];

        ChessPiece[] pieces = GameObject.FindObjectsByType<ChessPiece>(FindObjectsSortMode.None);


        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] != null)
            {
                GameObject.DestroyImmediate(pieces[i].gameObject);
            }
        }

        ResizeBoard();
    }

    [ContextMenu("Resize")]
    public void ResizeBoard()
    {
        SquareLookup = new ChessPieceData?[GridSize * GridSize];
        SquareLookupUI = new ChessPiece[GridSize * GridSize];

        CurrentChessPosition.Size = GridSize;


        Debug.Log(GridSize);

        ChessPiece[] temp = FindObjectsByType<ChessPiece>(FindObjectsSortMode.None);

        MyGrid.cellSize = Vector3.one * (1f / ((float)GridSize));

        for (int i = 0; i < temp.Length; i++)
        {
           
            int pieceArrayIndex = GetArrayPosition(temp[i].CellPosition);

            if(pieceArrayIndex >= SquareLookup.Length)
            {
                GameObject.DestroyImmediate(temp[i].gameObject);
                continue;
                
            }

            SquareLookup[pieceArrayIndex] = temp[i].Data;
            SquareLookupUI[pieceArrayIndex] = temp[i];

            temp[i].Init();

        }

        OnBoardDimensionsChanged.Invoke();

    }
    private void OnValidate()
    {

     

        //ResizeBoard();
    }
    public void BoardDragged(PointerEventData eventData)
    {
        if(!SelectedPiece)
        {
            return;
        }

        if (SelectedPiece.IsSelected)
        {
            SelectedPiece.CancelAnimation();
            Vector3 newpos = Camera.main.ScreenToWorldPoint(eventData.position);
            newpos.z = 10;
            SelectedPiece.transform.position = newpos;
        }
    }
    public void BoardReleased(PointerEventData eventData)
    {
        Vector2Int cellPos = (Vector2Int)WorldToCell(Camera.main.ScreenToWorldPoint(eventData.position));
        if (SelectedPiece && SelectedPiece.IsSelected)
        {
            AttemptMove(cellPos);
        }
    }
    public void BoardClicked(PointerEventData eventData)
    {
       // Debug.Log("Clicked");

        if (GameLogic.Instance == null)
        {
            return;
        }

        GameLogic GL = GameLogic.Instance;


        Vector2Int cellPos = (Vector2Int)WorldToCell(Camera.main.ScreenToWorldPoint(eventData.position));

        if (SelectedPiece && SelectedPiece.IsSelected)
        {
            if (AttemptMove(cellPos))
            {
                

            }
            else
            {
                if (TryGetPieceAtCell(cellPos, out ChessPiece p) && p.IsWhite == GL.IsWhitesTurn)
                {
                    if (SelectedPiece != null)
                    {
                        SelectedPiece.DeSelectPiece();
                    }
                    SelectedPiece = p;
                    p.SelectPiece();
                }
            }




            if (SelectedPiece.CellPosition != cellPos)
            {
                SelectedPiece.DeSelectPiece();


            }




        }
        else
        {
            if (TryGetPieceAtCell(cellPos, out ChessPiece p) && p.IsWhite == GL.IsWhitesTurn)
            {
                SelectedPiece = p;
                p.SelectPiece();
            }
          
        }
    }
    public static ChessBoard Instance { get; private set; }

    public void Test3()
    {
      //  Debug.Log("moved");
    }
    public bool AttemptMove(Vector2Int pos, ChessPiece p)
    {
        p.SelectPiece();
        if (p.TryMove(pos))
        {
            OnPieceMoved.Invoke();
            return true;

        }
        return false;

    }
    public bool AttemptMove(Vector2Int pos)
    {
    

        if (SelectedPiece.TryMove(pos))
        {
            OnPieceMoved.Invoke();
            return true;

        }
        return false;

    }
    public bool AttemptMove(ChessMove move)
    {
        if (!TryGetPieceAtCell(move.StartPositon, out ChessPiece selected))
        {
            return false;
        }
        selected.SelectPiece();


        if (selected.TryMove(move))
        {
            OnPieceMoved.Invoke();
            return true;

        }
        return false;

    }


    private void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        OnPieceMoved += Test3;




        ResizeBoard(); 
    }

    private void OnDisable()
    {

        OnPieceMoved -= Test3;

    }




    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 

            return;
        }

        Instance = this;

        ResizeBoard();

        DontDestroyOnLoad(gameObject);
    }
    public Vector3Int WorldToCell(Vector3 pos) => MyGrid.WorldToCell(pos);
    public Vector2 GetCenterOfSquareCell(Vector2Int position)
    {
        return MyGrid.GetCellCenterWorld((Vector3Int)position);
    }
    public Vector2 GetCenterOfSquareWorld(Vector3 position)
    {
        Vector3Int CellPosition = MyGrid.WorldToCell(position);
        return MyGrid.GetCellCenterWorld(CellPosition);

    }
    public bool IsPositionInBounds(Vector3 position)
    {
        return IsCellInBounds(MyGrid.WorldToCell(position));
    }
    public bool IsCellInBounds(Vector2Int pos)
    {
        if (pos.x < 0 || pos.y < 0)
        {
            return false;
        }

        if (pos.x >= GridSize || pos.y >= GridSize)
        {
            return false;
        }

        return true;



    }

    public bool IsCellInBounds(Vector3Int pos)
    {
        if (pos.x < 0 || pos.y < 0)
        {
           return false;
        }

        if (pos.x >= GridSize || pos.y >= GridSize)
        {
            return false;
        }

        return true;



    }



    private void Update()
    {
        Vector3 MousePosScreen = Mouse.current.position.ReadValue();
        Vector3 MousePosWorld = Camera.main.ScreenToWorldPoint(MousePosScreen);
        Vector3Int MousePosCell= MyGrid.WorldToCell(MousePosWorld);
        CellName = GetSquareNameCell((Vector2Int)MousePosCell);
        MoveTimer.Step();

        if(PlayMoveButton == true && MoveTimer.Ratio == 1)
        {
          //  PlayMoveButton = false;

            MoveTimer.Reset();
            PlayRandomMove();
        }




    }


    private void OnDrawGizmos()
    {
        MyGrid.cellSize = Vector3.one * (1f / ((float)GridSize));

       

        MyGrid.gameObject.transform.localPosition = -Vector2.one /2f;

     //   MousePosScreen = Mouse.current.position.ReadValue();
      //  MousePosWorld = Camera.main.ScreenToWorldPoint(MousePosScreen);
      //  MousePosGrid = MyGrid.GetCellCenterWorld(MyGrid.WorldToCell(MousePosWorld));

  

       // Gizmos.color = Color1;
      //  Gizmos.DrawSphere(MousePosWorld, radius);
//
       // Gizmos.color = Color2;
       // Gizmos.DrawSphere(MousePosGrid, radius);

       // HighlightAll();
    }



}
