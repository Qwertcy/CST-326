using WarcraftChess.Runtime.Core; // imports gamestate, playerid, pieceid, and piecestate types
using UnityEngine;

namespace WarcraftChess.Runtime.Presentation

{
    public sealed class GameHudController : MonoBehaviour // coordinates hud text updates from game state and input events
    {
        [SerializeField] private GameHudView hudView; // references the view component that owns the actual text fields

        private GameState gameState; // stores the active match state used to display turn and selection information

        public void Initialize(GameState state) // initializes the hud controller with the active runtime match state
        {
            gameState = state; // stores the active match state for later ui refreshes
            RefreshTurnDisplay(); // immediately displays the current player and turn number
            ClearSelectionDisplay(); // initializes selected-piece text to an empty-selection state
            SetMessage("local match initialized"); // shows a startup message in the hud
        }

        public void RefreshTurnDisplay() // refreshes turn-related hud text from the current game state
        {
            if (hudView == null || gameState == null) // checks whether required references are available
                return; // exits safely if the hud is not ready yet

            hudView.SetCurrentTurn($"Turn {gameState.TurnNumber} | {gameState.CurrentPlayer} to move"); // displays the current turn number and active player
        }

        public void ShowSelectedPiece(PieceState pieceState, int legalMoveCount) // displays selected piece information and legal move count
        {
            if (hudView == null || pieceState == null) // checks whether required references are available
                return; // exits safely if no valid piece is provided

            hudView.SetSelectedPiece($"Selected: {pieceState.Owner} {pieceState.Type} at {pieceState.Position}"); // displays readable selected-piece information
            hudView.SetLegalMoveCount($"Legal moves: {legalMoveCount}"); // displays how many legal moves the selected piece currently has
        }

        public void ClearSelectionDisplay() // clears selected-piece hud fields
        {
            if (hudView == null) // checks whether the hud view reference exists
                return; // exits safely if the hud view is not assigned

            hudView.SetSelectedPiece("Selected: none"); // displays that no piece is currently selected
            hudView.SetLegalMoveCount("Legal moves: 0"); // resets legal move count display
        }

        public void SetMessage(string message) // displays a user-facing status message
        {
            if (hudView == null) // checks whether the hud view reference exists
                return; // exits safely if the hud view is not assigned

            hudView.SetLastMessage(message); // writes the supplied message to the hud
        }
    }
}