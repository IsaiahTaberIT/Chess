using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using static Logic;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.RuleTile.TilingRuleOutput;
using static ChessPiece.ChessMove;

public class ChessPiece : MonoBehaviour 
{
    public bool HasMoved = false;
    public bool IsSelected;

    public bool IsWhite = true;
    public TextMeshProUGUI NamePlateWhite;
    public TextMeshProUGUI NamePlateBlack;

    public PieceTypes PieceType = PieceTypes.Pawn;
    public Vector2Int CellPosition = Vector2Int.zero;

    private ChessBoard _GController; 

    public ChessBoard Board
    {
        get
        {
            if (_GController == null)
            {
                _GController = ChessBoard.Instance;
            }
            return _GController;
        }
      
    }

    [System.Serializable]
    public class ChessMove
    {
        public Vector2Int Position;
        public bool IsLegal = true;
        public MoveTypes Type;
        public bool IsCapture;
        public bool IsWhite;

        public bool AllowsCaptures => Type == MoveTypes.CaptureOnly || Type == MoveTypes.Standard || Type == MoveTypes.EnPassant;



        public void SetPosition(Vector2Int pos)
        {
            Position = pos;
        }

        public enum MoveTypes
        {
            Standard = 0,
            MoveOnly = 1,
            CaptureOnly = 2,
            EnPassant = 3,
            Castle = 4,
        }

        public ChessMove(Vector2Int pos, bool iswhite)
        {
            Type = MoveTypes.Standard;
            IsCapture = false;
            Position = pos;
            IsWhite = iswhite;
        }

        public ChessMove(Vector2Int pos, bool capture, bool iswhite)
        {
            Type = MoveTypes.Standard;
            IsCapture = capture;
            Position = pos;
            IsWhite = true;


        }


        public ChessMove(Vector2Int pos, MoveTypes t, bool iswhite)
        {
            Type = t;
            IsCapture = false;
            Position = pos;
            IsWhite = true;

        }

        public ChessMove(Vector2Int pos, MoveTypes t, bool capture, bool iswhite)
        {
            Type = t;
            IsCapture = capture;
            Position = pos;
            IsWhite = true;

        }


        public static implicit operator Vector2Int(ChessMove O) => O.Position;
    }


    

    public List<ChessMove> Moves = new();
    public Color MoveColor;

    Coroutine _AnimatePiece;



    public bool CanTake(ChessPiece piece)
    {
        return !(this.IsWhite == piece.IsWhite);
    }



    public string PieceToLetter()
    {
        string output = "";

        switch (PieceType)
        {
            case PieceTypes.Pawn:
                output = "p";
                break;
            case PieceTypes.Knight:
                output = "n";
                break;
            case PieceTypes.Bishop:
                output = "b";
                break;
            case PieceTypes.Rook:
                output = "r";
                break;
            case PieceTypes.Queen:
                output = "q";
                break;
            case PieceTypes.King:
                output = "k";
                break;

        }

        if (IsWhite)
        {
            output = output.ToUpper();

        }


        return output;


    }


    static public PieceTypes LetterToPiece(string letter, out bool isWhite)
    {
        PieceTypes type = PieceTypes.Pawn;

        string letterLower = letter.ToLower();

        switch (letterLower)
        {
            case "p":
                type = PieceTypes.Pawn;
                break;
            case "n":
                type = PieceTypes.Knight;
                break;
            case "b":
                type = PieceTypes.Bishop;
                break;
            case "r":
                type = PieceTypes.Rook;
                break;
            case "q":
                type = PieceTypes.Queen;

                break;
            case "k":
                type = PieceTypes.King;
                break;
        }

        isWhite = (letterLower != letter);

        return type;
    }


    public void UpdatePieceType()
    {

        if (this.IsWhite)
        {
            NamePlateWhite.gameObject.SetActive(true);
            NamePlateBlack.gameObject.SetActive(false);

        }
        else
        {
            NamePlateWhite.gameObject.SetActive(false);
            NamePlateBlack.gameObject.SetActive(true);

        }

       // Debug.Log(PieceToLetter().ToUpper());



        gameObject.name = PieceToLetter().ToUpper();

        NamePlateWhite.text = gameObject.name;
        NamePlateBlack.text = gameObject.name;

        GetMoves();

    }



    public void UpdatePieceType(PieceTypes p)
    {
        PieceType = p;

        UpdatePieceType();
    }



    System.Collections.IEnumerator AnimatePieceMovement(float time,float steps)
    {
        float MoveProgress = 0;

        float stepDelay = time / steps;

        Vector3 endPos = (Vector3)Board.GetCenterOfSquareCell(CellPosition);

        Vector3 startPos = Board.GetCenterOfSquareWorld(transform.position);



        while (MoveProgress < time) 
        {
            MoveProgress += stepDelay;

            transform.position = Vector3.zero;
            transform.position = Logic.LerpVector(startPos, endPos, MoveProgress / time);
            yield return new WaitForSeconds(stepDelay);
        }

        transform.position = endPos;

        yield break;

    }

    public void GenerateKightMoves()
    {
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up * 2 + Vector2Int.left, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up * 2 + Vector2Int.right, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down * 2 + Vector2Int.left, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down * 2 + Vector2Int.right, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up + Vector2Int.left * 2, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up + Vector2Int.right * 2, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down + Vector2Int.left * 2, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down + Vector2Int.right * 2, IsWhite));
    }

    public void GenerateKingMoves()
    {

        TryAddMove(new ChessMove(CellPosition + Vector2Int.up, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up + Vector2Int.right, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down + Vector2Int.right, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.up + Vector2Int.left, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.left, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.down + Vector2Int.left, IsWhite));
        TryAddMove(new ChessMove(CellPosition + Vector2Int.right, IsWhite));

        if (Board.CanCastleSide(IsWhite, true))
        {
            if (RaycastDirectionForPiece(Vector2Int.right, out ChessPiece p))
            {
                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    TryAddMove(new ChessMove(CellPosition + Vector2Int.right * 2, IsWhite));

                }
            }
        }

        if (Board.CanCastleSide(IsWhite, false))
        {
            if (RaycastDirectionForPiece(Vector2Int.left, out ChessPiece p))
            {
                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    TryAddMove(new ChessMove(CellPosition + Vector2Int.left * 2, IsWhite));

                }
            }
        }


    }


    public void Castle(Vector2Int start, Vector2Int pos, ChessPiece king)
    {
        Vector2Int dir = pos - start;

        dir.x = Math.Sign(dir.x);
        dir.y = 0;

        if (RaycastDirectionForPiece(start,  dir, out ChessPiece p))
        {
            if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
            {
                Board.UpdatePiecePosition(start + dir, p,false);
                p.HasMoved = true;
                p.StartAnimation();


               // Board.UpdatePiecePosition(start + dir * 2, king,false);
            }
        }
    }




    bool RaycastDirectionForPiece(Vector2Int dir, out ChessPiece p)
    {
        return RaycastDirectionForPiece(CellPosition, dir, out p);
    }

    bool RaycastDirectionForPiece(Vector2Int start, Vector2Int dir, out ChessPiece p)
    {
        Vector2Int possiblePos;
        int index = 0;
        p = null;
        while (index < 10000)
        {
            index++;

            possiblePos = start + dir * index;

            if (!Board.IsCellInBounds(possiblePos))
            {
                break;
            }

            if (Board.TryGetPieceAtCell(possiblePos, out p))
            {
                return true;
            }

        }


        return false;
    }



    void RaycastDirection(Vector2Int dir)
    {
        Vector2Int possiblePos;

        int index = 0;

        while (index < 10000)
        {
            index++;

            possiblePos = CellPosition + dir * index;

            if (!Board.IsCellInBounds(possiblePos))
            {
                break;
            }

            if (!TryAddMove(new ChessMove(possiblePos, IsWhite)))
            {
                break;
            }
                      
        }






    }


    public void GenerateBishopMoves()
    {
        Vector2Int dir = Vector2Int.one;
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);


    }

    public void GenerateRookMoves()
    {
        Vector2Int dir = Vector2Int.up;
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);
        dir = dir.Rotate90();
        RaycastDirection(dir);

    }

    public void GenerateQueenMoves()
    {
        GenerateRookMoves();
        GenerateBishopMoves();
    }


    public void GeneratePawnMoves()
    {
        if (IsWhite)
        {
            if (TryAddMove(new ChessMove(CellPosition + Vector2Int.up, MoveTypes.MoveOnly, IsWhite), 1) && CellPosition.y == 1)
            {
                TryAddMove(new ChessMove(CellPosition + Vector2Int.up * 2,MoveTypes.MoveOnly, IsWhite), 1);

            }
           
        }
        else
        {

            if (TryAddMove(new ChessMove(CellPosition + Vector2Int.down, MoveTypes.MoveOnly, IsWhite), 1) && CellPosition.y == Board.GridSize - 2)
            {
                TryAddMove(new ChessMove(CellPosition + Vector2Int.down * 2, MoveTypes.MoveOnly, IsWhite), 1);

            }

           
        }

       

        ChessPiece p = null;

        Vector2Int direction = IsWhite ? Vector2Int.up : Vector2Int.down;

        Vector2Int possibleCapture = CellPosition + direction + Vector2Int.right;

        if (Board.TryGetPieceAtCell(possibleCapture, out p))
        {
            if (p.IsWhite != IsWhite)
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite));
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite) { IsLegal = false });
            }
        }
        else
        {
            if (PieceType == PieceTypes.Pawn && Board.EnPassantAvailable())
            {
                if (possibleCapture == Board.EnPassantSquare)
                {
                    Moves.Add(new ChessMove(possibleCapture,MoveTypes.CaptureOnly,true, IsWhite));
                }
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite) { IsLegal = false });
            }
        }

        possibleCapture = CellPosition + direction + Vector2Int.left;

        if (Board.TryGetPieceAtCell(possibleCapture, out p))
        {
            if (p.IsWhite != IsWhite)
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite));
            }
        }
        else
        {
            if (PieceType == PieceTypes.Pawn && Board.EnPassantAvailable())
            {
                if (possibleCapture == Board.EnPassantSquare)
                {
                    Moves.Add(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite));
                }
                else
                {
                    TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite) { IsLegal = false });
                }
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, IsWhite) { IsLegal = false });
            }
        }


    }


    bool TryAddMove(ChessMove potentialMove, int captureBehavior = 0)
    {
        if (Board == null)
        {
            return false;
        }



        if (PieceType == PieceTypes.King)
        {
            if (!Board.IsSafeKingMove(potentialMove, IsWhite))
            {
                potentialMove.IsLegal = false;
            }
        }


        

        if (!Board.IsCellInBounds(potentialMove))
        {
            return false;
        }

        if (Board.TryGetPieceAtCell(potentialMove,out ChessPiece p))
        {
            if (!potentialMove.AllowsCaptures)
            {
                potentialMove.IsLegal = false;
            }

            if (CanTake(p))
            {
                potentialMove.IsCapture = true;
            }
            else
            {
                potentialMove.IsLegal = false;
            }

            Moves.Add(potentialMove);

           

            return false;   
        }
   
        if (potentialMove.Type == MoveTypes.CaptureOnly)
        {
            potentialMove.IsLegal = false;
        }

        Moves.Add(potentialMove);
        return true;
    }


    public void GetMoves()
    {
        if (!Board)
        {
            return;
        }

        Moves.Clear();

        switch (PieceType)
        {
            case PieceTypes.Pawn:

                GeneratePawnMoves();
                    break;
            case PieceTypes.Knight:
                GenerateKightMoves();
                PruneOOB();
                break;
            case PieceTypes.Bishop:
                GenerateBishopMoves();
                break;
            case PieceTypes.Rook:
                GenerateRookMoves();
                break;
            case PieceTypes.Queen:
                GenerateQueenMoves();
                break;
            case PieceTypes.King:
                GenerateKingMoves();
                PruneOOB();

                break;
            default:
                break;
        }



    }


    void PruneOOB()
    {

        for (int i = 0; i < Moves.Count; i++)
        {
            if (!Board.IsCellInBounds(Moves[i]))
            {
                Moves.RemoveAt(i);
                i--;
            }
        }


       
    }

    void PruneKingInDanger(Vector2Int Cell)
    {

    }




    public enum PieceTypes
    {
        Pawn = 0,
        Knight = 1,
        Bishop = 2,
        Rook = 3,
        Queen = 4,
        King = 5,
    }
    void FixTransform()
    {
        if (Board == null)
        {
            _GController = FindAnyObjectByType<ChessBoard>();
        }

        transform.localScale = Vector3.one / Board.GridSize;
        transform.position = Board.GetCenterOfSquareCell(CellPosition);

    }



    public void Init()
    {
        UpdatePieceType();
        FixTransform();
    }

    private void OnValidate()
    {
      //  Init();
      //  StartCoroutine(AnimatePieceMovement(GController.PieceMoveTime, GController.PieceMoveTime * 100f));


    }

   

    private void OnEnable()
    {
        if (Board == null)
        {
        
        }

        Init();

        //Debug.Log(LetterToPiece("K", out bool p));

        // Debug.Log((p) ? "White" : " Black");
    }


    void HandlePawns(Vector2Int cell)
    {
        if (IsWhite)
        {
            if (cell.y == Board.GridSize - 1)
            {
                UpdatePieceType(PieceTypes.Queen);
            }
        }
        else
        {
            if (cell.y == 0)
            {
                UpdatePieceType(PieceTypes.Queen);
            }
        }

        if (Vector2Int.Distance(CellPosition, cell) > 1.9f)
        {
            // Debug.Log("EnPheasantsqr+");

            Board.EnPassantSquare = (CellPosition + cell) / 2;
        }
        else
        {
            Board.EnPassantSquare = Vector2Int.one * -1;

        }

        if (cell == Board.EnPassantSquare)
        {
            //Debug.Log("EnPheasant");
            Board.RemovePiece(cell + ((IsWhite) ? Vector2Int.down : Vector2Int.up));
        }

    }




    public bool TryMove(Vector2Int cell)
    {
        Debug.Log("trying to move");

        if (cell == CellPosition)
        {
            Debug.Log("same pos");
            if (_AnimatePiece == null)
            {
                Debug.Log("start");
                StartAnimation();
            }
            else
            {

                CancelAnimation();
                StartAnimation();
            }


                return false;
        }

     

        foreach (ChessMove move in Moves)
        {
            if (cell != move)
            {
                continue;
            }

            if (!move.IsLegal)
            {
                continue;
            }


           // transform.position = Board.GetCenterOfSquareCell(cell);
            IsSelected = false;

            if (PieceType == PieceTypes.Pawn)
            {
                HandlePawns(cell);
            }
            else
            {
                Board.EnPassantSquare = Vector2Int.one * -1;

            }


            if (PieceType == PieceTypes.King)
            {
                if (Vector2Int.Distance(CellPosition, cell) > 1.9f)
                {
                    Castle(CellPosition,cell,this);
                }

                Board.ForfeitCastle(IsWhite);
            }

            if (PieceType == PieceTypes.Rook && !HasMoved)
            {
                Board.ForfeitCastle(IsWhite, CellPosition);
            }

            Board.UpdatePiecePosition(cell, this);
           
            CancelAnimation();
            StartAnimation();

            HasMoved = true;

            Board.RepopulateControlLookup();



            return true;
        }

        

        CancelAnimation();
        StartAnimation();

        return false;
     }

    public void StartAnimation()
    {
        Debug.Log("moving", this);
        _AnimatePiece = StartCoroutine(AnimatePieceMovement(Board.PieceMoveTime, Board.PieceMoveTime * 50f));

    }

    public void DeSelectPiece()
    {
        IsSelected = false;
    }

    public void SelectPiece()
    {
        GetMoves();
        IsSelected = true;
    }



    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
           // Held = false;

            if (Board == null)
            {
                return;
            }

            Vector2Int targetCell = (Vector2Int)Board.WorldToCell(transform.position);


            
            TryMove(targetCell);

          


        }

        Debug.Log(eventData.button);
        Debug.Log("Up");
    }
    public void CancelAnimation()
    {
        if (_AnimatePiece != null)
        {
            StopCoroutine(_AnimatePiece);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = MoveColor;

        if (IsSelected) {

            foreach (Vector2Int movePos in Moves)
            {
                Gizmos.DrawSphere(Board.GetCenterOfSquareCell((movePos)), 0.1f);

            }
        }
       
    }


   
}
