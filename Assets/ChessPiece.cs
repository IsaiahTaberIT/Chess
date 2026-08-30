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
using static ChessBoard;

public class ChessPiece : MonoBehaviour 
{
    public bool HasMoved = false;
    public bool IsSelected;

    public bool IsWhite = true;
    public TextMeshProUGUI NamePlateWhite;
    public TextMeshProUGUI NamePlateBlack;

    public PieceTypes PieceType = PieceTypes.Pawn;
    public Vector2Int CellPosition = Vector2Int.zero;

 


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
            IsWhite = iswhite;

        }

        public ChessMove(Vector2Int pos, MoveTypes t, bool capture, bool iswhite)
        {
            Type = t;
            IsCapture = capture;
            Position = pos;
            IsWhite = iswhite;

        }


        public static implicit operator Vector2Int(ChessMove O) => O.Position;
    }


    

    public List<ChessMove> Moves = new();
    public Color MoveColor;

    Coroutine _AnimatePiece;

    static public bool CanTake(ChessPiece piece, bool isWhite)
    {
        return !(isWhite == piece.IsWhite);
    }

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

        if (ChessBoard.Instance == null)
        {
            return;
        }

        GetMoves(ChessBoard.Instance.CurrentChessPosition);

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


    static public void GenerateKightMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        ClassifyAndAddMove(chPos ,Square + Vector2Int.up * 2 + Vector2Int.left, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.up * 2 + Vector2Int.right, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down * 2 + Vector2Int.left, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down * 2 + Vector2Int.right, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.up + Vector2Int.left * 2, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.up + Vector2Int.right * 2, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down + Vector2Int.left * 2, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down + Vector2Int.right * 2, iswhite, moves);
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
    public static void ClassifyAndAddMove(ChessPosition chPos, Vector2Int square, bool isWhite, List<ChessMove> moves)
    {
        if (!chPos.InBounds(square))
        {
           // Debug.Log("OOB");
            return;
         
        }






        if (chPos.TryGetPieceAtCell(square, out ChessPiece p))
        {
            if (CanTake(p, isWhite))
            {
                moves.Add(new(square, isWhite) { IsCapture = true });

            }
            else
            {
                moves.Add(new(square, isWhite) { IsLegal = false });
            }
        }
        else
        {
            moves.Add(new(square, isWhite));
        }
    }




    static public void GenerateKingMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {

        ClassifyAndAddMove(chPos, Square + Vector2Int.up + Vector2Int.left, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.up + Vector2Int.right, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down + Vector2Int.left, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down + Vector2Int.right, iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.left , iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.right , iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.up,  iswhite, moves);
        ClassifyAndAddMove(chPos, Square + Vector2Int.down , iswhite, moves);

        if (chPos.CanCastleSide(iswhite, true))
        {
            if (RaycastDirectionForPieceAtPosition(chPos, Square, Vector2Int.right, out ChessPiece p))
            {
                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    ClassifyAndAddMove(chPos,Square + Vector2Int.right * 2, iswhite,moves);

                }
            }
        }

        if (chPos.CanCastleSide(iswhite, false))
        {
            if (RaycastDirectionForPieceAtPosition(chPos, Square, Vector2Int.left, out ChessPiece p))
            {
                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    ClassifyAndAddMove(chPos, Square + Vector2Int.left * 2, iswhite, moves);
                }
            }
        }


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

        if (ChessBoard.Instance.CanCastleSide(IsWhite, true))
        {
            if (RaycastDirectionForPiece(Vector2Int.right, out ChessPiece p))
            {
                if (p.PieceType == PieceTypes.Rook && !p.HasMoved)
                {
                    TryAddMove(new ChessMove(CellPosition + Vector2Int.right * 2, IsWhite));

                }
            }
        }

        if (ChessBoard.Instance.CanCastleSide(IsWhite, false))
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
                ChessBoard.Instance.UpdatePiecePosition(start + dir, p,false);
                p.HasMoved = true;
                p.StartAnimation();


               // ChessBoard.Instance.UpdatePiecePosition(start + dir * 2, king,false);
            }
        }
    }

    public static bool RaycastDirectionForPieceAtPosition(ChessPosition chPos ,Vector2Int start, Vector2Int dir, out ChessPiece p)
    {
        Vector2Int possiblePos;
        int index = 0;
        p = null;
        while (index < 10000)
        {
            index++;

            possiblePos = start + dir * index;

            if (!chPos.InBounds(possiblePos))
            {
                break;
            }

            if (chPos.TryGetPieceAtCell(possiblePos, out p))
            {
                return true;
            }

        }

        return false;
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

            if (!ChessBoard.Instance.IsCellInBounds(possiblePos))
            {
                break;
            }

            if (ChessBoard.Instance.TryGetPieceAtCell(possiblePos, out p))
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

            if (!ChessBoard.Instance.IsCellInBounds(possiblePos))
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

    public static void RaycastDirection(Vector2Int Start, Vector2Int dir, ChessPosition chPos, bool isWhite, List<ChessMove> moves)
    {
        Vector2Int possiblePos;
        int index = 0;
        



        while (index < 10000)
        {
            index++;

            possiblePos = Start + dir * index;

            if (!chPos.InBounds(possiblePos))
            {
             //   Debug.Log("OOB");
                break;
            }

            if (chPos.TryGetPieceAtCell(possiblePos, out ChessPiece p))
            {
                if (CanTake(p, isWhite))
                {
                    moves.Add(new(possiblePos, isWhite) { IsCapture = true });

                }
                else
                {
                    moves.Add(new(possiblePos, isWhite) { IsLegal = false });
                   
                }

                break;

            }
            else
            {
                moves.Add(new(possiblePos, isWhite));
            }













            /*



            if (!TryAddMove(new ChessMove(possiblePos, isWhite)))
            {
                break;
            }

            */

        }
    }




   static public void GenerateQueenMovesAtPosition(ChessPosition chPos, Vector2Int Square, bool iswhite, ref List<ChessMove> moves)
    {
        GenerateBishopMovesAtPosition(chPos, Square, iswhite, ref moves);
        GenerateRookMovesAtPosition(chPos, Square, iswhite, ref moves);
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


    static bool TryAddMove(ChessMove move, ChessPosition chPos, List<ChessMove> moves)
    {
        if (!chPos.InBounds(move))
        {
            return false;
        }

        if (chPos.TryGetPieceAtCell(move,out ChessPiece p))
        {
            if (move.Type == MoveTypes.MoveOnly)
            {
                move.IsLegal = false;
                moves.Add(move);
                return false;
            }

            if (move.IsWhite == p.IsWhite)
            {
                move.IsLegal = false;
                moves.Add(move);
                return false;
            }
            else
            {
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
        if (iswhite)
        {
            if (TryAddMove(new ChessMove(Square + Vector2Int.up, MoveTypes.MoveOnly, iswhite), chPos,moves) && Square.y == 1)
            {
                TryAddMove(new ChessMove(Square + Vector2Int.up * 2, MoveTypes.MoveOnly, iswhite), chPos, moves);

            }

        }
        else
        {

            if (TryAddMove(new ChessMove(Square + Vector2Int.down, MoveTypes.MoveOnly, iswhite), chPos, moves) && Square.y == chPos.Size - 2)
            {
                TryAddMove(new ChessMove(Square + Vector2Int.down * 2, MoveTypes.MoveOnly, iswhite), chPos, moves);

            }


        }
        ChessPiece p = null;

        Vector2Int direction = iswhite ? Vector2Int.up : Vector2Int.down;

        Vector2Int possibleCapture = Square + direction + Vector2Int.right;

        if (ChessBoard.Instance.TryGetPieceAtCell(possibleCapture, out p))
        {
            if (p.IsWhite != iswhite)
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite),chPos, moves);
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
            }
        }
        else
        {
            if ( ChessBoard.Instance.EnPassantAvailable())
            {
                if (possibleCapture == ChessBoard.Instance.EnPassantSquare)
                {
                    TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite), chPos, moves);
                }
                else
                {
                    TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
                }
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
            }
        }

        possibleCapture = Square + direction + Vector2Int.left;

        if (ChessBoard.Instance.TryGetPieceAtCell(possibleCapture, out p))
        {
            if (p.IsWhite != iswhite)
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite),chPos, moves);
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
            }
        }
        else
        {
            if (ChessBoard.Instance.EnPassantAvailable())
            {
                if (possibleCapture == ChessBoard.Instance.EnPassantSquare)
                {
                    TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite), chPos, moves);
                }
                else
                {
                    TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
                }
            }
            else
            {
                TryAddMove(new ChessMove(possibleCapture, MoveTypes.CaptureOnly, true, iswhite) { IsLegal = false }, chPos, moves);
            }
        }


    }

    public void GeneratePawnMoves()
    {
        if (IsWhite)
        {
            if (TryAddMove(new ChessMove(CellPosition + Vector2Int.up, MoveTypes.MoveOnly, IsWhite)) && CellPosition.y == 1)
            {
                TryAddMove(new ChessMove(CellPosition + Vector2Int.up * 2,MoveTypes.MoveOnly, IsWhite));

            }
           
        }
        else
        {

            if (TryAddMove(new ChessMove(CellPosition + Vector2Int.down, MoveTypes.MoveOnly, IsWhite)) && CellPosition.y == ChessBoard.Instance.GridSize - 2)
            {
                TryAddMove(new ChessMove(CellPosition + Vector2Int.down * 2, MoveTypes.MoveOnly, IsWhite));

            }

           
        }

       

        ChessPiece p = null;

        Vector2Int direction = IsWhite ? Vector2Int.up : Vector2Int.down;

        Vector2Int possibleCapture = CellPosition + direction + Vector2Int.right;

        if (ChessBoard.Instance.TryGetPieceAtCell(possibleCapture, out p))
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
            if (PieceType == PieceTypes.Pawn && ChessBoard.Instance.EnPassantAvailable())
            {
                if (possibleCapture == ChessBoard.Instance.EnPassantSquare)
                {
                    Moves.Add(new ChessMove(possibleCapture,MoveTypes.CaptureOnly,true, IsWhite));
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

        possibleCapture = CellPosition + direction + Vector2Int.left;

        if (ChessBoard.Instance.TryGetPieceAtCell(possibleCapture, out p))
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
            if (PieceType == PieceTypes.Pawn && ChessBoard.Instance.EnPassantAvailable())
            {
                if (possibleCapture == ChessBoard.Instance.EnPassantSquare)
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
  
       

    bool TryAddMove(ChessMove potentialMove)
    {
        if (ChessBoard.Instance == null)
        {
            return false;
        }

        if (PieceType == PieceTypes.King)
        {
            if (!ChessBoard.Instance.IsSafeKingMove(potentialMove, IsWhite))
            {
                potentialMove.IsLegal = false;
            }
        }


        

        if (!ChessBoard.Instance.IsCellInBounds(potentialMove))
        {
            return false;
        }

        if (ChessBoard.Instance.TryGetPieceAtCell(potentialMove,out ChessPiece p))
        {
            if (p.PieceType == PieceTypes.King && p.IsWhite != IsWhite)
            {
                potentialMove.IsLegal = true;
                potentialMove.IsCapture = true;

                Moves.Add(potentialMove);

                return true;
            }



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


    public void GetMoves(ChessPosition chPos, bool ignoreKingSafety = false)
    {
        if (!ChessBoard.Instance)
        {
            return;
        }

        Moves.Clear();

        switch (PieceType)
        {
            case PieceTypes.Pawn:

                //GeneratePawnMoves();
                GeneratePawnMovesAtPosition(chPos, CellPosition, IsWhite, ref Moves);

                break;
            case PieceTypes.Knight:
                //GenerateKightMoves();

                GenerateKightMovesAtPosition(chPos, CellPosition, IsWhite, ref Moves);
                break;
            case PieceTypes.Bishop:
                GenerateBishopMovesAtPosition(chPos, CellPosition, IsWhite, ref Moves);
                break;
            case PieceTypes.Rook:
                //GenerateRookMoves();

                GenerateRookMovesAtPosition(chPos,CellPosition,IsWhite,ref Moves);

                break;
            case PieceTypes.Queen:
                GenerateQueenMoves();
                break;
            case PieceTypes.King:
                GenerateKingMovesAtPosition(chPos, CellPosition, IsWhite, ref Moves);

            //    GenerateKingMoves();
                PruneOOB();

                break;
            default:
                break;
        }

        if (!ignoreKingSafety)
        {
            //Debug.Log("King Safety");
            PruneKingInDanger(chPos, IsWhite);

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

    void PruneKingInDanger(ChessPosition chPosCurrent, bool iswhite)
    {
        




        Vector2Int CurrentPos = CellPosition;

        for (int i = 0; i < Moves.Count; i++)
        {
            
            //Debug.Log(Moves[i].Position);
            ChessPosition ProposedPos = chPosCurrent.Clone();

            ProposedPos.RemovePiece(CurrentPos);
            CellPosition = Moves[i].Position;

            ProposedPos.AddPiece(Moves[i].Position,this );

            //Debug.Break();

            if (ChessPosition.IsKingInCheck(ProposedPos, iswhite))
            {
             //   Debug.Log("CHeck");

                Moves[i].IsLegal = false;

             //   Debug.Log(Moves[i].IsLegal);
            }
            else
            {
            //    Debug.Log("NOTCHeck");
            }

        }



      CellPosition = CurrentPos;

       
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

    private void OnValidate()
    {
      //  Init();
      //  StartCoroutine(AnimatePieceMovement(GController.PieceMoveTime, GController.PieceMoveTime * 100f));


    }

   

    private void OnEnable()
    {
        if (ChessBoard.Instance == null)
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
            if (cell.y == ChessBoard.Instance.GridSize - 1)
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

            ChessBoard.Instance.EnPassantSquare = (CellPosition + cell) / 2;
        }
        else
        {
            ChessBoard.Instance.EnPassantSquare = Vector2Int.one * -1;

        }

        if (cell == ChessBoard.Instance.EnPassantSquare)
        {
            //Debug.Log("EnPheasant");
            ChessBoard.Instance.RemovePiece(cell + ((IsWhite) ? Vector2Int.down : Vector2Int.up));
        }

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


           // transform.position = ChessBoard.Instance.GetCenterOfSquareCell(cell);
            IsSelected = false;

            if (PieceType == PieceTypes.Pawn)
            {
                HandlePawns(cell);
            }
            else
            {
                ChessBoard.Instance.EnPassantSquare = Vector2Int.one * -1;

            }


            if (PieceType == PieceTypes.King)
            {
                if (Vector2Int.Distance(CellPosition, cell) > 1.9f)
                {
                    Castle(CellPosition,cell,this);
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

           // ChessBoard.Instance.RepopulateControlLookup();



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
        GetMoves(ChessBoard.Instance.CurrentChessPosition);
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
