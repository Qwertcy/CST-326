using System.Collections.Generic; // provides dictionary support for tracking rendered piece objects by runtime piece id
using UnityEngine; // provides monobehaviour, transforms, primitive creation, and material coloring
using WarcraftChess.Runtime.Core; // imports gamestate, boardcoord, pieceid, and piece state used for rendering from simulation
using WarcraftChess.Runtime.Rules; // imports move command type usage context through rules-driven highlight generation

namespace WarcraftChess.Runtime.Presentation // defines the namespace for board and piece visualization systems
{
    public sealed class BoardRenderer : MonoBehaviour // renders a logical gamestate as simple board tiles and placeholder piece objects
    {
        [SerializeField] private BoardViewConfig boardViewConfig = new BoardViewConfig(); // stores configurable board and piece rendering settings
        [SerializeField] private Transform tileRoot; // optional parent transform used to organize generated board tiles in the hierarchy
        [SerializeField] private Transform pieceRoot; // optional parent transform used to organize generated piece placeholders in the hierarchy
        [SerializeField] private Transform highlightRoot; // optional parent transform used to organize generated highlight markers in the hierarchy

        [SerializeField] private PiecePrefabRegistry piecePrefabRegistry = new PiecePrefabRegistry(); // stores prefab references used to render piece visuals instead of primitive placeholders

        private readonly List<GameObject> highlightObjects = new List<GameObject>(); // tracks active highlight objects so they can be cleared when selection changes

        private readonly Dictionary<PieceId, PieceView> pieceViews = new Dictionary<PieceId, PieceView>(); // tracks currently rendered piece views by runtime piece id for later refresh and sync
        private bool boardBuilt; // prevents rebuilding duplicate board tiles if render is called multiple times

        public void Render(GameState gameState) // renders the current logical board and pieces from the provided runtime match state
        {
            ClearHighlights(); // clears selection and move highlights whenever the board is fully redrawn

            if (!boardBuilt) // builds the board only once because tiles are static presentation objects
            {
                EnsureRootsExist(); // creates fallback hierarchy roots if none were assigned in the inspector
                BuildBoardTiles(); // generates the full 8x8 board tile grid in world space
                boardBuilt = true; // marks board construction complete so later renders only refresh pieces
            }

            ClearPieceViews(); // removes any existing rendered piece placeholders before drawing the current state fresh
            BuildPieceViews(gameState); // generates placeholder piece visuals from the latest runtime match state
        }

        public Vector3 BoardToWorld(BoardCoord boardCoord) // converts a logical board coordinate into a world-space position centered on the board
        {
            float halfBoardSize = 3.5f * boardViewConfig.TileSize; // computes half the visual board width so coordinates can be centered around world origin
            float worldX = (boardCoord.X * boardViewConfig.TileSize) - halfBoardSize; // converts logical x into centered world-space x position
            float worldZ = (boardCoord.Y * boardViewConfig.TileSize) - halfBoardSize; // converts logical y into centered world-space z position
            float worldY = boardViewConfig.PieceHeight; // places pieces slightly above the board surface for visibility

            return new Vector3(worldX, worldY, worldZ); // returns the final world-space position for the logical board square
        }

        private void EnsureRootsExist() // creates hierarchy parent objects when optional roots were not assigned in the inspector
        {
            if (tileRoot == null) // checks whether a board-tile parent has been assigned already
            {
                GameObject tileRootObject = new GameObject("Tiles"); // creates a fallback container object for generated board tiles
                tileRootObject.transform.SetParent(transform, false); // parents the tile container under this renderer object for organization
                tileRoot = tileRootObject.transform; // stores the generated tile root for later use
            }

            if (pieceRoot == null) // checks whether a piece parent has been assigned already
            {
                GameObject pieceRootObject = new GameObject("Pieces"); // creates a fallback container object for generated piece placeholders
                pieceRootObject.transform.SetParent(transform, false); // parents the piece container under this renderer object for organization
                pieceRoot = pieceRootObject.transform; // stores the generated piece root for later use
            }

            if (highlightRoot == null) // checks whether a highlight parent has been assigned already
            {
                GameObject highlightRootObject = new GameObject("Highlights"); // creates a fallback container object for generated highlight markers
                highlightRootObject.transform.SetParent(transform, false); // parents the highlight container under this renderer object for organization
                highlightRoot = highlightRootObject.transform; // stores the generated highlight root for later use
            }
        }

        private void BuildBoardTiles() // generates all 64 visual board squares using primitive cubes
        {
            for (int x = 0; x < 8; x++) // iterates across the board files from left to right
            {
                for (int y = 0; y < 8; y++) // iterates across the board ranks from bottom to top
                {
                    BoardCoord coord = new BoardCoord(x, y); // constructs the logical board coordinate for this tile
                    GameObject tileObject = GameObject.CreatePrimitive(PrimitiveType.Cube); // creates a cube primitive to act as a simple board square
                    tileObject.name = $"Tile_{x}_{y}"; // names the tile clearly for hierarchy readability and debugging
                    tileObject.transform.SetParent(tileRoot, false); // parents the tile under the tile root for scene organization

                    Vector3 tilePosition = BoardToWorld(coord); // converts the logical coordinate into a centered world-space position
                    tilePosition.y = 0.0f; // keeps the board tile itself at ground level rather than piece height
                    tileObject.transform.position = tilePosition; // places the tile at the correct board-square world position

                    tileObject.transform.localScale = new Vector3(boardViewConfig.TileSize, 0.1f, boardViewConfig.TileSize); // sizes the tile to the configured board square size with a thin board-like thickness

                    Renderer rendererComponent = tileObject.GetComponent<Renderer>(); // retrieves the tile renderer so its color can be set
                    if (rendererComponent != null) // ensures the tile has a renderer before changing material color
                    {
                        bool isLightTile = (x + y) % 2 == 0; // determines whether this square should use the light or dark alternating board color
                        rendererComponent.material.color = isLightTile ? boardViewConfig.LightTileColor : boardViewConfig.DarkTileColor; // applies alternating board colors
                    }
                }
            }
        }

        private void BuildPieceViews(GameState gameState) // generates visual objects for every live piece in the provided runtime match state
        {
            foreach (PieceState pieceState in gameState.Pieces.Values) // iterates through every runtime piece in the simulation state
            {
                if (!pieceState.IsAlive) // skips captured or dead pieces because they should not be shown on the board
                    continue; // continues to the next runtime piece

                GameObject pieceObject = CreatePieceObject(pieceState); // creates either an assigned prefab instance or a primitive fallback piece
                pieceObject.transform.SetParent(pieceRoot, false); // parents the generated piece under the piece root for scene organization
                pieceObject.transform.position = GetPieceWorldPosition(pieceState.Position); // places the visual object on the correct square from logical board coordinates

                PieceView pieceView = pieceObject.GetComponent<PieceView>(); // checks whether the prefab already has a piece view component
                if (pieceView == null) // determines whether the piece view must be added at runtime
                {
                    pieceView = pieceObject.AddComponent<PieceView>(); // attaches the piece view component so the object carries runtime identity metadata
                }

                EnsurePieceHasCollider(pieceObject); // ensures the visual piece can be clicked by physics raycasts

                Color pieceColor = pieceState.Owner == PlayerId.White ? boardViewConfig.WhitePieceColor : boardViewConfig.BlackPieceColor; // selects fallback color based on owning player
                pieceView.Initialize(pieceState.Id, pieceState.Type, pieceState.Owner, pieceState.Position, pieceColor); // initializes the view with runtime identity and visual appearance

                pieceViews[pieceState.Id] = pieceView; // stores the generated view in the lookup dictionary for future refresh and sync operations
            }
        }

        private GameObject CreatePieceObject(PieceState pieceState) // creates the visual object for a piece using an assigned prefab or a cylinder fallback
        {
            GameObject prefab = piecePrefabRegistry.GetPrefab(pieceState.Owner, pieceState.Type); // asks the registry for a prefab matching owner and piece type

            if (prefab != null) // checks whether a visual prefab has been assigned for this piece
            {
                GameObject pieceObject = Instantiate(prefab); // creates an instance of the assigned prefab
                pieceObject.transform.localScale = Vector3.one * boardViewConfig.PrefabPieceScale; // applies uniform scaling to imported prefab pieces
                return pieceObject; // returns the prefab instance for placement and initialization
            }

            GameObject fallbackObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // creates a primitive cylinder if no prefab is assigned
            fallbackObject.transform.localScale = new Vector3(0.6f, 0.5f, 0.6f); // gives the fallback a compact piece-like size that fits on a single tile
            return fallbackObject; // returns the fallback piece object
        }

        private Vector3 GetPieceWorldPosition(BoardCoord boardCoord) // converts a logical piece coordinate into a world-space position for rendered pieces
        {
            Vector3 position = BoardToWorld(boardCoord); // converts the board coordinate into the centered world-space board position
            position.y = boardViewConfig.PieceHeight + boardViewConfig.PrefabPieceYOffset; // applies vertical offset so imported prefabs sit above the tile surface
            return position; // returns the adjusted world-space position for the piece visual
        }

        private void EnsurePieceHasCollider(GameObject pieceObject) // ensures a spawned visual piece can be clicked with physics raycasts
        {
            Collider existingCollider = pieceObject.GetComponentInChildren<Collider>(); // checks whether the prefab or its children already have a collider
            if (existingCollider != null) // determines whether collision support already exists
                return; // exits because no runtime collider needs to be added

            CapsuleCollider capsuleCollider = pieceObject.AddComponent<CapsuleCollider>(); // adds a simple capsule collider to make the piece selectable
            capsuleCollider.radius = 0.35f; // sets a reasonable click radius around the piece
            capsuleCollider.height = 1.0f; // sets a reasonable click height for the piece
            capsuleCollider.center = new Vector3(0.0f, 0.5f, 0.0f); // positions the collider so it covers a typical upright chess piece
        }

        private void ClearPieceViews() // destroys all currently rendered piece placeholders so the latest state can be drawn fresh
        {
            foreach (PieceView pieceView in pieceViews.Values) // iterates through every tracked rendered piece placeholder
            {
                if (pieceView != null) // ensures the view still exists before destroying its gameobject
                {
                    Destroy(pieceView.gameObject); // removes the old visual object so stale piece positions do not remain on screen
                }
            }

            pieceViews.Clear(); // clears the runtime piece-view lookup after all old visual objects are removed
        }

        public BoardCoord WorldToBoard(Vector3 worldPos) // converts a world-space point on the board surface into the nearest logical board coordinate
        {
            float halfBoardSize = 3.5f * boardViewConfig.TileSize; // computes half the visual board width so centered world coordinates can be shifted back into board-space
            int x = Mathf.RoundToInt((worldPos.x + halfBoardSize) / boardViewConfig.TileSize); // converts centered world x back into a zero-based board file index
            int y = Mathf.RoundToInt((worldPos.z + halfBoardSize) / boardViewConfig.TileSize); // converts centered world z back into a zero-based board rank index

            return new BoardCoord(x, y); // returns the reconstructed logical board coordinate nearest to the clicked world position
        }

        public void ShowMoveHighlights(GameState gameState, PieceState selectedPiece, List<MoveCommand> legalMoves) // displays selected-square and legal-destination highlights for a selected piece
        {
            ClearHighlights(); // removes any previous highlights before drawing a fresh selection state

            CreateHighlight(selectedPiece.Position, boardViewConfig.SelectedHighlightColor, 0.95f); // draws a selected-square highlight under the selected piece

            foreach (MoveCommand move in legalMoves) // iterates through each legal move generated by the backend rules engine
            {
                bool isCapture = gameState.Board.IsOccupied(move.To); // checks whether the destination square currently contains a piece

                if (!isCapture && selectedPiece.Type == PieceType.Pawn && move.From.X != move.To.X) // detects en passant-style diagonal pawn capture onto an empty square
                {
                    isCapture = true; // treats empty diagonal pawn captures as capture highlights for visual clarity
                }

                Color highlightColor = isCapture ? boardViewConfig.CaptureHighlightColor : boardViewConfig.MoveHighlightColor; // chooses capture color for occupied targets and move color for empty targets
                CreateHighlight(move.To, highlightColor, 0.72f); // draws the destination highlight marker at the move target square
            }
        }

        public void ClearHighlights() // removes all currently active board highlight markers
        {
            foreach (GameObject highlightObject in highlightObjects) // iterates through every active highlight object
            {
                if (highlightObject != null) // ensures the highlight object still exists before destroying it
                {
                    Destroy(highlightObject); // removes the highlight object from the scene
                }
            }

            highlightObjects.Clear(); // clears the tracking list so stale references are not retained
        }

        private void CreateHighlight(BoardCoord coord, Color color, float scaleMultiplier) // creates a flat visual marker on a board square
        {
            GameObject highlightObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // creates a thin cylinder marker to appear like a circular board highlight
            highlightObject.name = $"Highlight_{coord.X}_{coord.Y}"; // gives the highlight a readable name in the hierarchy
            highlightObject.transform.SetParent(highlightRoot, false); // parents the marker under the highlight root for organization

            Vector3 position = BoardToWorld(coord); // converts the logical board coordinate into world-space position
            position.y = boardViewConfig.HighlightHeight; // places the highlight slightly above the board tile surface
            highlightObject.transform.position = position; // applies the final world-space position to the marker

            float highlightScale = boardViewConfig.TileSize * scaleMultiplier; // computes marker width relative to the configured tile size
            highlightObject.transform.localScale = new Vector3(highlightScale, 0.025f, highlightScale); // makes the cylinder very flat so it looks like a disk on the square

            Collider colliderComponent = highlightObject.GetComponent<Collider>(); // retrieves the generated collider from the primitive
            if (colliderComponent != null) // ensures a collider exists before disabling it
            {
                colliderComponent.enabled = false; // disables highlight collider so highlights do not block raycasts to tiles or pieces
            }

            Renderer rendererComponent = highlightObject.GetComponent<Renderer>(); // retrieves the marker renderer so color can be applied
            if (rendererComponent != null) // ensures the marker has a renderer before applying material settings
            {
                rendererComponent.material.color = color; // applies the configured highlight color to the marker
            }

            highlightObjects.Add(highlightObject); // tracks the marker so it can be cleared later
        }
    }
}