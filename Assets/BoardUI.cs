using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
[ExecuteAlways]
public class BoardUI : MonoBehaviour , IPointerUpHandler, IDragHandler , IPointerDownHandler
{
    public bool ShowIllegal;
    private ChessBoard _Board;

    public ChessBoard Board
    {
        get
        {
            if (_Board == null)
            {
                _Board = ChessBoard.Instance;
            }
            return _Board;
        }

    }
    public Color PieceColor;

    public Material PieceMaterialWhite;
    public Material PieceMaterialBlack;

    public Mesh mesh;
    public Material MoveMat;
    public Material CaptureMat;
    public Material IllegalMat;

    public Material BoardMaterial;

    public void ResizeBoard()
    {
        if (BoardMaterial != null)
        {
            BoardMaterial.SetFloat("_size", Board.GridSize);
        }
    }


    private void OnEnable()
    {
        ChessBoard.OnBoardDimensionsChanged += ResizeBoard;
    }

    private void OnDisable()
    {
        ChessBoard.OnBoardDimensionsChanged -= ResizeBoard;
    }





    void Update()
    {





        // HighlightSelectedSquare();

        if (mesh == null || MoveMat == null|| Board == null || Board.SelectedPiece == null || !Board.SelectedPiece.IsSelected)
        {
         //   Debug.Log("Check Failed");

            return;
        }

        for (int i = 0; i < Board.SelectedPiece.Moves.Count; i++)
        {
           


            Vector3 position = Board.GetCenterOfSquareCell(Board.SelectedPiece.Moves[i]);
           // Debug.Log(position);
            Quaternion rotation = Quaternion.identity;
            Vector3 scale = Board.GameBoard.transform.localScale / Board.GridSize;

            if (!Board.SelectedPiece.Moves[i].IsLegal)
            {
                if (ShowIllegal)
                {
                    Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, scale), IllegalMat, 0);

                }

                continue;

            }

            if (Board.SelectedPiece.Moves[i].IsCapture)
            {
                Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, scale), CaptureMat, 0);
                continue;
            }





            Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, scale), MoveMat, 0);

        }



    }











    private void OnValidate()
    {
        Color invert = Color.white - PieceColor;

        invert.a = 1;

        PieceMaterialWhite.SetColor("_FaceColor", PieceColor);
        PieceMaterialBlack.SetColor("_FaceColor", invert);


        PieceMaterialBlack.SetColor("_OutlineColor", PieceColor);

        PieceMaterialWhite.SetColor("_OutlineColor", invert);

    }

   

    public void OnPointerUp(PointerEventData eventData)
    {
        Board.BoardReleased(eventData);

    }


    public void OnDrag(PointerEventData eventData)
    {
        Board.BoardDragged(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Board.BoardClicked(eventData);
    }
}
