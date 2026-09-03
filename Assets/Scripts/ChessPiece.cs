using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using static ChessBoard;
using static ChessPiece;
using static ChessPiece.ChessMove;
using static Logic;
using static UnityEngine.Audio.ProcessorInstance;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ChessPiece : MonoBehaviour 
{
    




    public TextMeshProUGUI NamePlateWhite;
    public TextMeshProUGUI NamePlateBlack;
    public bool IsSelected;
    public ChessPieceData Data = new() { PieceType = PieceTypes.Pawn};

    public PieceTypes PieceType
    {
        get { return Data.PieceType; }
        set { Data.PieceType = value; }
    }

    public bool HasMoved
    {
        get { return Data.HasMoved; }
        set { Data.HasMoved = value; }
    }

    public Vector2Int CellPosition
    {
        get { return Data.CellPosition; }
        set { Data.CellPosition = value; }
    }

    public bool IsWhite
    {
        get { return Data.IsWhite; }
        set { Data.IsWhite = value; }
    }








    [System.Serializable]

    public struct ChessPieceData
    {
        public PieceTypes PieceType;
        public Vector2Int CellPosition;
        public bool HasMoved;
        public bool IsWhite;

        public ChessPieceData(PieceTypes t)
        {
            PieceType = t;
            CellPosition = Vector2Int.one;
            HasMoved = false;
            IsWhite = true;
        }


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

    [System.Serializable]
    public class ChessMove
    {
        public Vector2Int StartPositon;
        public Vector2Int TargetPosition;
        public bool IsLegal = true;
        public MoveTypes Type;
        public bool IsCapture;
        public bool IsWhite;

        public bool AllowsCaptures => Type == MoveTypes.CaptureOnly || Type == MoveTypes.Standard || Type == MoveTypes.EnPassant;
        public void SetMovePosition(Vector2Int pos)
        {
            TargetPosition = pos;
        }

        public enum MoveTypes
        {
            Standard = 0,
            MoveOnly = 1,
            CaptureOnly = 2,
            EnPassant = 3,
            Castle = 4,
        }

        public ChessMove(ChessPiece p,Vector2Int target)
        {
            StartPositon = p.CellPosition;
            Type = MoveTypes.Standard;
            IsCapture = false;
            TargetPosition = target;
            IsWhite = p.IsWhite;
        }


        public ChessMove(Vector2Int start, Vector2Int target, bool iswhite)
        {
            StartPositon = start;
            Type = MoveTypes.Standard;
            IsCapture = false;
            TargetPosition = target;
            IsWhite = iswhite;
        }

        public ChessMove(Vector2Int start, Vector2Int target, bool capture, bool iswhite)
        {
            StartPositon = start;
            Type = MoveTypes.Standard;
            IsCapture = capture;
            TargetPosition = target;
            IsWhite = true;


        }


        public ChessMove(Vector2Int start, Vector2Int target, MoveTypes t, bool iswhite)
        {
            StartPositon = start;
            Type = t;
            IsCapture = false;
            TargetPosition = target;
            IsWhite = iswhite;

        }

        public ChessMove(Vector2Int start, Vector2Int target, MoveTypes t, bool capture, bool iswhite)
        {
            StartPositon = start;

            Type = t;
            IsCapture = capture;
            TargetPosition = target;
            IsWhite = iswhite;

        }

        public static implicit operator Vector2Int(ChessMove O) => O.TargetPosition;
    }
    public List<ChessMove> Moves = new();
    public Color MoveColor;

    Coroutine _AnimatePiece;

    static public bool CanTake(ChessPieceData piece, bool isWhite)
    {
        return !(isWhite == piece.IsWhite);
    }

    public bool CanTake(ChessPiece piece)
    {
        return !(this.IsWhite == piece.IsWhite);
    }
    public string PieceToLetter()
    {
        return PieceToLetter(this);
    }
    static public string PieceToLetter(ChessPiece piece)
    {
        string output = "";

        switch (piece.PieceType)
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

        if (piece.IsWhite)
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

    static public void UpdatePieceTypeAtPosition(ChessPosition chPos,ref ChessPieceData piece , PieceTypes type)
    {
       
     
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

        if (ChessBoard.Instance == null)
        {
            return;
        }

        //GetMoves(ChessBoard.Instance.CurrentChessPosition);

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

        Vector3 endPos = (Vector3)ChessBoard.Instance.GetCenterOfSquareCell(CellPosition);

        Vector3 startPos = ChessBoard.Instance.GetCenterOfSquareWorld(transform.position);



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

    static public void GenerateKnightMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        TryAddMove(new(Square, Square + Vector2Int.up * 2 + Vector2Int.left, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.up * 2 + Vector2Int.right, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down * 2 + Vector2Int.left, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down * 2 + Vector2Int.right, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.up + Vector2Int.left * 2, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.up + Vector2Int.right * 2, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down + Vector2Int.left * 2, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down + Vector2Int.right * 2, iswhite), chPos, moves);
    }

    static public void GenerateKingMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves, bool ignoreKingSafety)
    {

        TryAddMove(new(Square, Square + Vector2Int.up + Vector2Int.left, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.up + Vector2Int.right, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down + Vector2Int.left, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down + Vector2Int.right, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.left, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.right, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.up, iswhite), chPos, moves);
        TryAddMove(new(Square, Square + Vector2Int.down, iswhite), chPos, moves);


        if (ignoreKingSafety)
        {
            return;
        }

        

        if (chPos.CanCastleSide(iswhite, true) )
        {
            if (RaycastDirectionForPieceAtPosition(chPos, Square, Vector2Int.right, out ChessPieceData? pieceData, iswhite, true))
            {
                //  Debug.Log((iswhite) ? "White" : "Black");
                ChessPieceData p = (ChessPieceData)pieceData;


                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    TryAddMove(new (Square, Square + Vector2Int.right * 2,MoveTypes.Castle, iswhite), chPos, moves);

                }
            }
            else
            {
                TryAddMove(new(Square, Square + Vector2Int.right * 2, MoveTypes.Castle, iswhite) { IsLegal = false}, chPos, moves);

            }
        }

        
        

        if (chPos.CanCastleSide(iswhite, false))
        {
            if (RaycastDirectionForPieceAtPosition(chPos, Square, Vector2Int.left, out ChessPieceData? pieceData,iswhite,true))
            {
                //   Debug.Log((iswhite) ? "White" : "Black");
                ChessPieceData p = (ChessPieceData)pieceData;


                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    TryAddMove(new(Square, Square + Vector2Int.left * 2, MoveTypes.Castle, iswhite), chPos, moves);
                }
            }
            else
            {
                TryAddMove(new(Square, Square + Vector2Int.left * 2, MoveTypes.Castle, iswhite) { IsLegal = false }, chPos, moves);

            }
        }
        

    }

    static public void CastleAtPosition(ChessPieceData king, ChessMove move, ChessPosition chPos)
    {
        Vector2Int start = king.CellPosition;
        Vector2Int dir = move - start;
        //Debug.Log("Castle");

        dir.x = Math.Sign(dir.x);
        dir.y = 0;

        if (RaycastDirectionForPieceAtPosition(chPos, start, dir, out ChessPieceData? pieceData, king.IsWhite, false))
        {
            ChessPieceData rook = (ChessPieceData)pieceData;

            if (rook.PieceType == PieceTypes.Rook && !rook.HasMoved)
            {
                chPos.RemovePiece(rook.CellPosition);
                rook.HasMoved = true;
                chPos.AddPiece(start + dir, rook);
            }
        }
    }


    public void Castle(Vector2Int start, Vector2Int pos, ChessPosition chPos, ChessPiece king)
    {
        Vector2Int dir = pos - start;
        Debug.Log("Castle");

        dir.x = Math.Sign(dir.x);
        dir.y = 0;

        if (RaycastDirectionForPieceAtPosition(chPos, start,  dir, out ChessPieceData? pieceData,IsWhite,false))
        {
            ChessPieceData p = (ChessPieceData)pieceData;



            if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
            {
                ChessBoard.Instance.TryGetPieceAtCell(p.CellPosition, out ChessPiece obj);

                ChessBoard.Instance.UpdatePiecePosition(start + dir, obj,false);
                obj.HasMoved = true;


               

               
                obj.StartAnimation();


            }
        }
    }

    public static bool RaycastDirectionForPieceAtPosition(ChessPosition chPos ,Vector2Int start, Vector2Int dir, out ChessPieceData? p,bool isWhite, bool forbidAttacks = false)
    {
        //  Debug.Log(forbidAttacks + " forbidAttacks");

     //   Debug.Log((isWhite) ? "White" : "Black");
        Vector2Int possiblePos;
        int index = 0;
        p = null;
        while (index < 10000)
        {
            index++;

            possiblePos = start + dir * index;


            if (!chPos.InBounds(possiblePos))
            {
               // Debug.Log("OOB");

                break;
            }

            if (chPos.TryGetPieceAtCell(possiblePos, out p))
            {
                //Debug.Log("Found");

                return true;
            }

            if (forbidAttacks && chPos.IsSquareDefended(possiblePos, isWhite))
            {
               // Debug.Log("check");
                return false;
            }

        }

        return false;
    }


    public static void GenerateBishopMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        Vector2Int dir = Vector2Int.one;
        RaycastDirection(Square, dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
    }


    public static void GenerateRookMovesAtPosition(ChessPosition chPos,Vector2Int Square,bool iswhite, ref List<ChessMove> moves)
    {
        Vector2Int dir = Vector2Int.up;
        RaycastDirection(Square,dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
        dir = dir.Rotate90();
        RaycastDirection(Square, dir, chPos, iswhite, moves);
    }

    public static void RaycastDirection(Vector2Int start, Vector2Int dir, ChessPosition chPos, bool isWhite, List<ChessMove> moves)
    {
        Vector2Int possiblePos;
        int index = 0;

        while (index < 10000)
        {
            index++;

            possiblePos = start + dir * index;

            if (!chPos.InBounds(possiblePos))
            {
             //   Debug.Log("OOB");
                break;
            }

            if (chPos.TryGetPieceAtCell(possiblePos, out ChessPieceData? p))
            {
                if (CanTake((ChessPieceData)p, isWhite))
                {
                    moves.Add(new(start,possiblePos, isWhite) { IsCapture = true });

                }
                else
                {
                    moves.Add(new(start,possiblePos, isWhite) { IsLegal = false });
                   
                }

                break;

            }
            else
            {
                moves.Add(new(start,possiblePos, isWhite));
            }
        }
    }

    static public void GenerateQueenMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        GenerateBishopMovesAtPosition(chPos, Square, iswhite, ref moves);
        GenerateRookMovesAtPosition(chPos, Square, iswhite, ref moves);
    }

    static bool TryAddMove(ChessMove move, ChessPosition chPos, List<ChessMove> moves)
    {
        if (!chPos.InBounds(move))
        {
            return false;
        }

      



        if (chPos.TryGetPieceAtCell(move,out ChessPieceData? p))
        {
            if (move.Type == MoveTypes.MoveOnly)
            {
                move.IsLegal = false;
                moves.Add(move);
                return false;
            }

            if (move.IsWhite == ((ChessPieceData)p).IsWhite)
            {
                move.IsLegal = false;
                moves.Add(move);
                return false;
            }
            else
            {
                move.IsCapture = true;

                moves.Add(move);
                return true;

            }
        }
        else
        {
            if (move.Type == MoveTypes.CaptureOnly)
            {
                move.IsLegal = false;
                moves.Add(move);
                return false;
            }
            else
            {
                moves.Add(move);
            }
        }



        return true;

    }


    static public void GeneratePawnMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        Vector2Int moveDir = iswhite ? Vector2Int.up : Vector2Int.down;

        int doubleMoveYPos = iswhite ? 1 : chPos.Size - 2;



        if (TryAddMove(new ChessMove(Square, Square + moveDir, MoveTypes.MoveOnly, iswhite), chPos, moves) && Square.y == doubleMoveYPos)
        {
            TryAddMove(new ChessMove(Square, Square + moveDir * 2, MoveTypes.MoveOnly, iswhite), chPos, moves);

        }



        ChessPieceData? p = null;


        Vector2Int possibleCapture = Square + moveDir + Vector2Int.right;

        if (chPos.TryGetPieceAtCell(possibleCapture, out p))
        {
            TryAddMove(new ChessMove(Square, possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = (((ChessPieceData)p).IsWhite != iswhite) }, chPos, moves);
        }
        else
        {
            TryAddMove(new ChessMove(Square, possibleCapture, MoveTypes.EnPassant, true, iswhite) { IsLegal = (possibleCapture == chPos.EnPassantSquare) }, chPos, moves);

        }

        possibleCapture = Square + moveDir + Vector2Int.left;

        if (chPos.TryGetPieceAtCell(possibleCapture, out p))
        {
            TryAddMove(new ChessMove(Square, possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = (((ChessPieceData)p).IsWhite != iswhite) }, chPos, moves);

        }
        else
        {
            TryAddMove(new ChessMove(Square, possibleCapture, MoveTypes.EnPassant, true, iswhite) { IsLegal = (possibleCapture == chPos.EnPassantSquare) }, chPos, moves);
        }


    }

    public void GetMovesAtPosition(ChessPosition chPos, bool ignoreKingSafety = false)
    {
        Moves.Clear();

        GetMovesAtPosition(chPos,this.Data,Moves,ignoreKingSafety);
    }

    static public void GetMovesAtPosition(ChessPosition chPos, ChessPieceData pieceData, List<ChessMove> moves, bool ignoreKingSafety = false)
    {
     

        switch (pieceData.PieceType)
        {
            case PieceTypes.Pawn:
                GeneratePawnMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves);
                break;
            case PieceTypes.Knight:
                GenerateKnightMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves);
                break;
            case PieceTypes.Bishop:
                GenerateBishopMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves);
                break;
            case PieceTypes.Rook:
                GenerateRookMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves);

                break;
            case PieceTypes.Queen:
                GenerateQueenMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves);
                break;
            case PieceTypes.King:
                GenerateKingMovesAtPosition(chPos, pieceData.CellPosition, pieceData.IsWhite, ref moves, ignoreKingSafety);
                break;
            default:
                break;
        }

        if (!ignoreKingSafety)
        {
           PruneKingInDanger(chPos, pieceData,moves);

        }
    }


    void PruneOOB()
    {

        for (int i = 0; i < Moves.Count; i++)
        {
            if (!ChessBoard.Instance.IsCellInBounds(Moves[i]))
            {
                Moves.RemoveAt(i);
                i--;
            }
        }


       
    }

    static public void PruneKingInDanger(ChessPosition chPosCurrent, ChessPieceData pieceData, List<ChessMove> moves)
    {

        Vector2Int CurrentPos = pieceData.CellPosition;

        for (int i = 0; i < moves.Count; i++)
        {
            
         //   Debug.Log(moves[i].TargetPosition);
            ChessPosition ProposedPos = chPosCurrent.Clone();

            ProposedPos.RemovePiece(CurrentPos);
            ProposedPos.AddPiece(moves[i].TargetPosition, pieceData);

            //Debug.Break();

            if (ChessPosition.IsKingInCheck(ProposedPos, pieceData.IsWhite))
            {
                moves[i].IsLegal = false;

            }
          

        }
       
    }





    void FixTransform()
    {
      
        if (ChessBoard.Instance == null)
        {
            return;
        }

        transform.localScale = Vector3.one / ChessBoard.Instance.GridSize;
        transform.position = ChessBoard.Instance.GetCenterOfSquareCell(CellPosition);

    }


    public void Init()
    {
        UpdatePieceType();
        FixTransform();
    }

    private void OnEnable()
    {
        if (ChessBoard.Instance == null)
        {
        
        }

        ChessBoard.OnPieceMoved += UpdatePieceType;
        Init();

    }

    private void OnDisable()
    {
        ChessBoard.OnPieceMoved -= UpdatePieceType;

    }



    static void HandlePawns(ChessPosition chPos, ref ChessPieceData pieceData, Vector2Int PotentialMove, bool isWhite)
    {
        if (isWhite)
        {
            if (PotentialMove.y == chPos.Size - 1)
            {
                pieceData.PieceType = PieceTypes.Queen;
               // UpdatePieceTypeAtPosition(chPos, pieceData, PieceTypes.Queen);
            }
        }
        else
        {
            if (PotentialMove.y == 0)
            {
                pieceData.PieceType = PieceTypes.Queen;

                //UpdatePieceTypeAtPosition(chPos, pieceData.CellPosition, PieceTypes.Queen);
            }
        }

        if (PotentialMove == chPos.EnPassantSquare)
        {
            //  Debug.Log("EnPheasant");
            chPos.RemovePiece(PotentialMove + ((isWhite) ? Vector2Int.down : Vector2Int.up));
        }

        if (Vector2Int.Distance(pieceData.CellPosition, PotentialMove) > 1.9f)
        {
          //  Debug.Log("EnPheasantsqr+");

            chPos.EnPassantSquare = (pieceData.CellPosition + PotentialMove) / 2;
        }
        else
        {
            chPos.EnPassantSquare = Vector2Int.one * -1;

        }
    }





    static public void PlayMoveAtPosition(ChessPosition chPos,ChessMove move)
    {
        chPos.TryGetPieceAtCell(move.StartPositon, out ChessPieceData? p);

        if (p == null)
        {
            Debug.LogWarning("pieceDoesnotExist");
            return;
        }

        ChessPieceData piece = (ChessPieceData)p;


        if (piece.PieceType == PieceTypes.Pawn)
        {
            ChessPiece.HandlePawns(chPos,ref piece, move.TargetPosition, move.IsWhite);
        }
        else
        {
            chPos.EnPassantSquare = Vector2Int.one * -1;
        }

        if (piece.PieceType == PieceTypes.King)
        {
            if (Mathf.RoundToInt(Logic.Chebyshev(piece.CellPosition, move)) != 1)
            {
               // Debug.Log(Logic.Chebyshev(CellPosition, cell));
                CastleAtPosition(piece, move, chPos);
            }

            chPos.ForfeitCastle(piece.IsWhite);
        }

        if (piece.PieceType == PieceTypes.Rook && !piece.HasMoved)
        {
            chPos.ForfeitCastle(piece.IsWhite, piece.CellPosition);
        }

     //  chPos.Position(move, this);

        piece.HasMoved = true;
        chPos.AddPiece(move, piece);
        chPos.RemovePiece(move.StartPositon);

    }


    public bool TryMoveAtPosition(ChessPosition chPos, ChessMove move)
    {
        if (move.StartPositon == CellPosition)
        {
            // Debug.Log("same pos");
            if (_AnimatePiece == null)
            {
                //  Debug.Log("start");
                StartAnimation();
            }
            else
            {

                CancelAnimation();
                StartAnimation();
            }

            return false;
        }

        PlayMoveAtPosition(chPos, move);


        CancelAnimation();
        StartAnimation();
        return true;

    }



    public bool TryMove(Vector2Int cell)
    {
      //  Debug.Log("trying to move");

        if (cell == CellPosition)
        {
           // Debug.Log("same pos");
            if (_AnimatePiece == null)
            {
              //  Debug.Log("start");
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

            IsSelected = false;

         



            if (PieceType == PieceTypes.Pawn)
            {
                HandlePawns(ChessBoard.Instance.CurrentChessPosition,ref this.Data, cell,IsWhite);
            }
            else
            {
                ChessBoard.Instance.EnPassantSquare = Vector2Int.one * -1;
            }

            if (PieceType == PieceTypes.King)
            {
                if (Mathf.RoundToInt(Logic.Chebyshev(CellPosition, cell)) != 1)
                {
                    Debug.Log(Logic.Chebyshev(CellPosition, cell));

                    Castle(CellPosition,cell, ChessBoard.Instance.CurrentChessPosition, this);
                }

                ChessBoard.Instance.ForfeitCastle(IsWhite);
            }

            if (PieceType == PieceTypes.Rook && !HasMoved)
            {
                ChessBoard.Instance.ForfeitCastle(IsWhite, CellPosition);
            }

            ChessBoard.Instance.UpdatePiecePosition(cell, this);
           
            CancelAnimation();
            StartAnimation();

            HasMoved = true;

            return true;
        }

        CancelAnimation();
        StartAnimation();

        return false;
     }
    public void StartAnimation()
    {
     //   Debug.Log("moving", this);
        _AnimatePiece = StartCoroutine(AnimatePieceMovement(ChessBoard.Instance.PieceMoveTime, ChessBoard.Instance.PieceMoveTime * 50f));

    }

    public void DeSelectPiece()
    {
        IsSelected = false;
    }

    public void SelectPiece()
    {
        GetMovesAtPosition(ChessBoard.Instance.CurrentChessPosition);
        IsSelected = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
           // Held = false;

            if (ChessBoard.Instance == null)
            {
                return;
            }

            Vector2Int targetCell = (Vector2Int)ChessBoard.Instance.WorldToCell(transform.position);


            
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
                Gizmos.DrawSphere(ChessBoard.Instance.GetCenterOfSquareCell((movePos)), 0.1f);

            }
        }
       
    }


   
}
