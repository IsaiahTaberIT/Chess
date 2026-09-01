using System;
using System.Collections.Generic;

using TMPro;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static ChessBoard;
using static ChessPiece;

public class ChessBoard : MonoBehaviour
{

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

    public ChessPiece[] SquareLookup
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
        public ChessPiece[] SquareLookup;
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

        public bool TryGetPieceAtIndex(int index, out ChessPiece p)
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
        public bool TryGetPieceAtCell(Vector2Int pos, out ChessPiece p)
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
                else
                {
                    if (isWhite == chPos.SquareLookup[i].IsWhite)
                    {
                        if (chPos.SquareLookup[i].PieceType == PieceTypes.King)
                        {
                            KingPos = chPos.SquareLookup[i].CellPosition;
                        }
                    }
                    else
                    {
                        chPos.SquareLookup[i].GetMovesAtPosition(chPos,true);
                        allmoves.AddRange(chPos.SquareLookup[i].Moves);

                    }

                }
            }

           // Debug.Log(allmoves.Count);
            foreach (ChessMove move in allmoves)
            {
              //  Debug.Log(move.Position);

                if (move.IsWhite == isWhite)
                {
                    continue;
                }

                if (move.Position == KingPos && move.Type != ChessMove.MoveTypes.MoveOnly && move.Type != ChessMove.MoveTypes.EnPassant)
                {
                  //  Debug.Log(move.IsWhite);
                    return true;
                }
            }


            return false;
        }
        public void RemovePiece(Vector2Int pos)
        {
            Debug.Log("remove");
            Debug.Log(SquareLookup[GetArrayPosition(pos)]);
            SquareLookup[GetArrayPosition(pos)] = null;
            Debug.Log(SquareLookup[GetArrayPosition(pos)]);


        }
        public void AddPiece(Vector2Int pos, ChessPiece p)
        {
          
                SquareLookup[GetArrayPosition(pos)] = p;
            
        }

        public bool IsSquareDefended(Vector2Int pos, bool isWhite)
        {

            
            ChessPiece p = null;
            Vector2Int dir = Vector2Int.right;

            for (int i = 0; i < 4; i++)
            {
                ChessPiece.RaycastDirectionForPieceAtPosition(this, pos, dir, out p,isWhite);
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
                if (p.PieceType == PieceTypes.Pawn && p.IsWhite != isWhite)
                {
                    return true;
                }
            }
            pawnCheckDir.x *= -1;

            if (TryGetPieceAtCell(pos + pawnCheckDir, out p))
            {
                if (p.PieceType == PieceTypes.Pawn && p.IsWhite != isWhite)
                {
                    return true;
                }
            }





            return false;
            





        }

        public bool CanPieceSeeSquare(Vector2Int pos,ChessPiece p, bool isWhite, params ChessPiece.PieceTypes[] types)
        {
            if (p== null)
            {
              //  Debug.Log("null");
                return false;
            }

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
        public void GetAllLegalMovesForColor( bool isWhite, ref List<ChessMove> legalMoves)
        {
            GetAllLegalMovesForColor(this, isWhite, ref legalMoves);
        }

        public static void GetAllLegalMovesForColor(ChessPosition chPos, bool isWhite, ref List<ChessMove> legalMoves)
        {
            for (int i = 0; i < chPos.SquareLookup.Length; i++)
            {
                if (chPos.SquareLookup[i] == null || chPos.SquareLookup[i].IsWhite != isWhite)
                {
                    continue;
                }
                else
                {
                    chPos.SquareLookup[i].GetMovesAtPosition(chPos);

                    for (int j = 0; j < chPos.SquareLookup[i].Moves.Count; j++)
                    {
                        if (chPos.SquareLookup[i].Moves[j].IsLegal)
                        {
                            legalMoves.Add(chPos.SquareLookup[i].Moves[j]);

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



        public ChessPosition Clone()
        {
            return new ChessPosition
            {
                SquareLookup = (ChessPiece[])this.SquareLookup?.Clone(),
                Size = this.Size,
                WhiteQueenCastle = this.WhiteQueenCastle,
                WhiteKingCastle = this.WhiteKingCastle,
                BlackQueenCastle = this.BlackQueenCastle,
                BlackKingCastle = this.BlackKingCastle,

            };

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

        UpdatePiecePosition(pos, p);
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

        


        SquareLookup[indexCurrent] = null;
        SquareLookup[GetArrayPosition(newPos)] = p;

        p.CellPosition = newPos;

    }


    public bool TryGetPieceAtIndex(int index, out ChessPiece p)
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
    public bool TryGetPieceAtCell(Vector2Int pos, out ChessPiece p)
    {
        int ptr = GetArrayPosition(pos);

        return TryGetPieceAtIndex(ptr, out p);

    }
    [ContextMenu("Clear")]
    public void ClearBoard()
    {
        for (int i = 0; i < SquareLookup.Length; i++)
        {
            if (SquareLookup[i] != null)
            {
                GameObject.DestroyImmediate(SquareLookup[i].gameObject);
            }
        }

        ResizeBoard();
    }

    [ContextMenu("Resize")]
    public void ResizeBoard()
    {
        SquareLookup = new ChessPiece[GridSize * GridSize];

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

            SquareLookup[pieceArrayIndex] = temp[i];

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
                if (TryGetPieceAtCell(cellPos, out ChessPiece p) && p.IsWhite == GL.IsWhiteTurn)
                {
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
            if (TryGetPieceAtCell(cellPos, out ChessPiece p) && p.IsWhite == GL.IsWhiteTurn)
            {
                SelectedPiece = p;
                p.SelectPiece();
            }
          
        }
    }
    public static ChessBoard Instance { get; private set; }

    public void Test3()
    {
        Debug.Log("moved");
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
