using UnityEngine; // provides unity types like color and serializefield

namespace WarcraftChess.Runtime.Presentation // defines the namespace for visual board rendering configuration
{
    [System.Serializable] // allows this config object to be edited in the unity inspector when embedded in a monobehaviour
    public sealed class BoardViewConfig // stores board rendering settings used by the board renderer
    {
        [SerializeField] private float tileSize = 1.0f; // controls the world-space size of each board square
        [SerializeField] private float pieceHeight = 0.5f; // controls how high piece placeholders sit above the board
        [SerializeField] private float highlightHeight = 0.08f; // controls how slightly above the board highlight markers are placed
        [SerializeField] private Color lightTileColor = new Color(0.9f, 0.9f, 0.9f); // sets the color used for light board squares
        [SerializeField] private Color darkTileColor = new Color(0.2f, 0.2f, 0.2f); // sets the color used for dark board squares
        [SerializeField] private Color whitePieceColor = new Color(0.95f, 0.95f, 0.95f); // sets the color used for white piece placeholders
        [SerializeField] private Color blackPieceColor = new Color(0.1f, 0.1f, 0.1f); // sets the color used for black piece placeholders
        [SerializeField] private Color moveHighlightColor = new Color(0.2f, 0.8f, 0.2f, 0.65f); // sets the color for legal non-capture destination highlights
        [SerializeField] private Color captureHighlightColor = new Color(0.9f, 0.15f, 0.15f, 0.75f); // sets the color for legal capture destination highlights
        [SerializeField] private Color selectedHighlightColor = new Color(1.0f, 0.85f, 0.1f, 0.75f); // sets the color for the currently selected piece square

        public float TileSize => tileSize; // exposes tile size as read-only data for renderer use
        public float PieceHeight => pieceHeight; // exposes piece height as read-only data for renderer use
        public float HighlightHeight => highlightHeight; // exposes highlight height as read-only data for renderer use
        public Color LightTileColor => lightTileColor; // exposes light tile color as read-only data for renderer use
        public Color DarkTileColor => darkTileColor; // exposes dark tile color as read-only data for renderer use
        public Color WhitePieceColor => whitePieceColor; // exposes white piece color as read-only data for renderer use
        public Color BlackPieceColor => blackPieceColor; // exposes black piece color as read-only data for renderer use
        public Color MoveHighlightColor => moveHighlightColor; // exposes legal move highlight color as read-only data for renderer use
        public Color CaptureHighlightColor => captureHighlightColor; // exposes capture highlight color as read-only data for renderer use
        public Color SelectedHighlightColor => selectedHighlightColor; // exposes selected square highlight color as read-only data for renderer use
    }
}