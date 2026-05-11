using System.Collections.Generic; // provides list support for cached legal moves
using UnityEngine; // provides monobehaviour, camera, raycasting, debug logging, and vector types
using UnityEngine.InputSystem; // provides the new input system mouse api
using WarcraftChess.Runtime.Core; // imports gamestate, movecommand, boardcoord, pieceid, and piecestate
using WarcraftChess.Runtime.Rules; // imports legal move generation, legality checking, and move execution systems

namespace WarcraftChess.Runtime.Presentation // defines namespace for presentation-layer input handling
{
    public sealed class BoardInputController : MonoBehaviour // converts local mouse clicks into selection and move commands
    {
        private GameState gameState; // stores the active simulation state that remains the source of truth
        private BoardRenderer boardRenderer; // stores the renderer used for highlights and visual refreshes

        private PieceId? selectedPiece; // stores the currently selected piece id when a piece is selected
        private BoardCoord? selectedCoord; // stores the selected piece's board coordinate when a piece is selected
        private List<MoveCommand> selectedLegalMoves = new List<MoveCommand>(); // stores legal moves for the selected piece so highlights and move checks stay aligned

        private GameHudController hudController; // stores the hud controller used to show selection, turn, and move feedback
        private PromotionPromptView promotionPromptView; // stores the promotion prompt used when a pawn reaches the final rank

        public void Initialize(GameState state, BoardRenderer renderer, GameHudController hud, PromotionPromptView promotionPrompt) // initializes the controller with active state, renderer, hud, and promotion prompt
        {
            gameState = state; // stores the active game state reference for input-driven commands
            boardRenderer = renderer; // stores the renderer reference for visual updates and coordinate conversion
            hudController = hud; // stores the hud controller reference for ui feedback
            promotionPromptView = promotionPrompt; // stores the promotion prompt reference for pawn promotion choices
        }

        private void Update() // runs every frame and checks for mouse input
        {
            if (Mouse.current == null) // ensures a mouse device exists before reading input
                return; // exits early if no mouse is available

            if (Mouse.current.rightButton.wasPressedThisFrame) // detects right-click using the new input system
            {
                ClearSelection(); // clears current selection and highlights when the player right-clicks
                return; // exits so right-click does not also process as a left-click action
            }

            if (Mouse.current.leftButton.wasPressedThisFrame) // detects left-click using the new input system
            {
                HandleLeftClick(); // processes the left-click as selection, selection switch, or move attempt
            }
        }

        private void HandleLeftClick() // resolves a left-click into either selecting a piece or attempting a move
        {
            if (gameState == null || boardRenderer == null) // ensures the controller has been initialized before processing clicks
                return; // exits defensively if required references are missing

            Camera mainCamera = Camera.main; // retrieves the scene's main camera for screen-to-world raycasting
            if (mainCamera == null) // checks whether a main camera exists in the scene
            {
                Debug.LogError("main camera not found"); // reports missing camera setup clearly
                return; // exits because raycasting cannot work without a camera
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue(); // reads the current mouse position from the new input system
            Ray ray = mainCamera.ScreenPointToRay(mousePosition); // creates a world ray from the screen click position

            if (!Physics.Raycast(ray, out RaycastHit hit)) // raycasts into the scene and checks whether anything was clicked
                return; // exits when the click does not hit a piece or board tile

            PieceView clickedPieceView = hit.collider.GetComponent<PieceView>(); // checks whether the clicked collider belongs to a rendered piece

            if (clickedPieceView != null) // handles clicks on occupied squares first
            {
                HandlePieceClick(clickedPieceView); // processes piece-click behavior depending on selection state and ownership
                return; // exits because the piece click has been handled
            }

            BoardCoord clickedCoord = boardRenderer.WorldToBoard(hit.point); // converts the clicked board tile world position into a logical board coordinate
            HandleBoardSquareClick(clickedCoord); // processes empty-square click behavior
        }

        private void HandlePieceClick(PieceView clickedPieceView) // handles click behavior when the player clicks a piece
        {
            if (!gameState.Pieces.TryGetValue(clickedPieceView.PieceId, out PieceState clickedPieceState)) // resolves the clicked view back to runtime piece state
                return; // exits if the runtime piece no longer exists

            if (!clickedPieceState.IsAlive) // prevents interaction with pieces that are dead in simulation state
                return; // exits because dead pieces should not be selectable or targetable as board pieces

            if (!selectedPiece.HasValue || !selectedCoord.HasValue) // checks whether no piece is currently selected
            {
                TrySelectPiece(clickedPieceView, clickedPieceState); // attempts to select this clicked piece
                return; // exits because no move can be attempted without a previous selection
            }

            if (selectedPiece.Value == clickedPieceView.PieceId) // checks whether the player clicked the currently selected piece again
            {
                ClearSelection(); // deselects the piece when clicked again
                return; // exits because deselection is complete
            }

            if (clickedPieceState.Owner == gameState.CurrentPlayer) // checks whether the clicked piece belongs to the active player
            {
                TrySelectPiece(clickedPieceView, clickedPieceState); // switches selection to the newly clicked friendly piece
                return; // exits because selection switching is complete
            }

            TryMoveSelectedPiece(clickedPieceView.BoardCoord); // treats enemy-piece click as a capture attempt onto that occupied square
        }

        private void HandleBoardSquareClick(BoardCoord clickedCoord) // handles click behavior when the player clicks an empty board square
        {
            if (!clickedCoord.IsInBounds()) // rejects clicks that convert outside the logical board
                return; // exits when the click is outside playable coordinates

            if (!selectedPiece.HasValue || !selectedCoord.HasValue) // checks whether no piece is selected
                return; // exits because empty-square clicks do nothing without a selected piece

            TryMoveSelectedPiece(clickedCoord); // attempts to move the selected piece to the clicked square
        }

        private void TrySelectPiece(PieceView pieceView, PieceState pieceState) // selects a piece if it belongs to the active player
        {
            if (pieceState.Owner != gameState.CurrentPlayer) // restricts direct selection to the player whose turn it is
                return; // exits silently because enemy pieces are not directly selectable during local chess movement

            selectedPiece = pieceView.PieceId; // stores the selected piece id for future move attempts
            selectedCoord = pieceState.Position; // stores the selected piece's current simulation coordinate as the move origin
            selectedLegalMoves = LegalMoveGenerator.GetLegalMovesForPiece(gameState, pieceView.PieceId); // asks the rules engine for this piece's fully legal moves

            boardRenderer.ShowMoveHighlights(gameState, pieceState, selectedLegalMoves); // displays selected-square and destination highlights
            if (hudController != null) // checks whether hud feedback is available
            {
                hudController.ShowSelectedPiece(pieceState, selectedLegalMoves.Count); // updates selected piece and legal move count display
                hudController.SetMessage($"selected {pieceState.Owner} {pieceState.Type}"); // updates latest message display
            }
        }

        private void TryMoveSelectedPiece(BoardCoord targetCoord) // attempts to execute a move from the selected piece to the target coordinate
        {
            if (!selectedPiece.HasValue || !selectedCoord.HasValue) // ensures a piece is selected before attempting a move
                return; // exits if there is no selected origin

            if (!TryFindMatchingSelectedMove(targetCoord, out MoveCommand matchingMove)) // searches for a generated legal move matching the clicked destination
            {
                Debug.Log($"illegal move: {selectedCoord.Value} -> {targetCoord}"); // logs illegal move attempt while preserving selection

                if (hudController != null) // checks whether hud feedback is available
                {
                    hudController.SetMessage($"illegal move: {selectedCoord.Value} to {targetCoord}"); // updates hud with illegal move feedback
                }

                return; // keeps selection and highlights active so the player can choose a valid square
            }

            if (DoesMoveRequirePromotion(matchingMove)) // checks whether this legal move reaches the final rank and needs a promotion choice
            {
                if (promotionPromptView == null) // checks whether the prompt is available before trying to ask for a promotion choice
                {
                    Debug.LogError("promotion prompt view not assigned"); // reports missing promotion prompt setup clearly
                    return; // exits because the move cannot be completed without a promotion choice
                }

                BoardCoord pendingTargetCoord = targetCoord; // stores the target coordinate for use after the player chooses a promotion type

                if (hudController != null) // checks whether hud feedback is available
                {
                    hudController.SetMessage("choose promotion piece"); // tells the player that a promotion choice is required
                }

                promotionPromptView.Show(selectedPromotionType => // opens the promotion prompt and waits for the player to choose a piece type
                {
                    MoveCommand promotionMove = new MoveCommand(matchingMove.PieceId, matchingMove.From, matchingMove.To, selectedPromotionType); // creates the final promotion move with the selected piece type
                    ExecuteSelectedMove(promotionMove, pendingTargetCoord); // executes the promotion move after the player has chosen the promotion type
                });

                return; // exits because move execution is now waiting for the promotion callback
            }

            ExecuteSelectedMove(matchingMove, targetCoord); // executes normal non-promotion moves immediately
        }

        private bool TryFindMatchingSelectedMove(BoardCoord targetCoord, out MoveCommand matchingMove) // searches cached legal moves for one matching the clicked destination
        {
            foreach (MoveCommand move in selectedLegalMoves) // iterates through every legal move generated for the selected piece
            {
                if (move.To == targetCoord) // checks whether this legal move targets the clicked square
                {
                    matchingMove = move; // outputs the matching generated move command
                    return true; // reports that a matching legal move was found
                }
            }

            matchingMove = default; // outputs a default value when no matching move exists
            return false; // reports that no matching legal move was found
        }

        private void ClearSelection() // clears selected piece state and removes selection highlights
        {
            selectedPiece = null; // clears the selected piece id
            selectedCoord = null; // clears the selected piece origin coordinate
            selectedLegalMoves.Clear(); // clears cached legal moves for the previous selection

            if (boardRenderer != null) // ensures a renderer exists before clearing visual highlights
            {
                boardRenderer.ClearHighlights(); // removes selected-square and legal-move highlights from the board
            }

            if (hudController != null) // checks whether hud feedback is available
            {
                hudController.ClearSelectionDisplay(); // resets selected-piece and legal-move ui text
                hudController.SetMessage("selection cleared"); // updates the hud status message
            }

            Debug.Log("selection cleared"); // logs deselection for debugging
        }

        private bool DoesMoveRequirePromotion(MoveCommand move) // determines whether a generated move needs a promotion piece choice before execution
        {
            if (!gameState.Pieces.TryGetValue(move.PieceId, out PieceState pieceState)) // tries to find the moving piece in the active game state
                return false; // returns false if the moving piece cannot be found

            if (pieceState.Type != PieceType.Pawn) // only pawns can promote in classical chess
                return false; // returns false for all non-pawn pieces

            int promotionRank = pieceState.Owner == PlayerId.White ? 7 : 0; // selects the final rank based on the pawn's owner
            return move.To.Y == promotionRank; // returns true when the pawn reaches the final rank
        }

        private void ExecuteSelectedMove(MoveCommand move, BoardCoord targetCoord) // executes a selected legal move and refreshes visuals and hud afterward
        {
            BoardCoord originCoord = selectedCoord.Value; // stores the selected origin before clearing selection so feedback can still use it

            PieceMoveExecutor.ExecuteMove(gameState, move); // applies the legal move to the simulation state
            boardRenderer.Render(gameState); // refreshes the board visuals from the updated simulation state

            if (hudController != null) // checks whether hud feedback is available
            {
                hudController.RefreshTurnDisplay(); // updates the current turn display after execution switches players
                hudController.SetMessage($"move executed: {originCoord} to {targetCoord}"); // writes move execution feedback to the hud
            }

            ClearSelection(); // clears selection and highlights after a successful move
        }
    }
}