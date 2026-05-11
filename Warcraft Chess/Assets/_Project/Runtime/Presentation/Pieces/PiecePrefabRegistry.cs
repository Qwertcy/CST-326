using UnityEngine; // provides gameobject and serializefield support for prefab assignment
using WarcraftChess.Runtime.Core; // imports playerid and piecetype used to select the correct visual prefab

namespace WarcraftChess.Runtime.Presentation // keeps visual prefab selection inside the presentation layer
{
    [System.Serializable] // allows this registry to be edited in the inspector when placed inside a monobehaviour
    public sealed class PiecePrefabRegistry // stores prefab references for each player and chess piece type
    {
        [Header("White Pieces")] // groups white prefab references in the inspector
        [SerializeField] private GameObject whitePawnPrefab; // stores the prefab used to render a white pawn
        [SerializeField] private GameObject whiteRookPrefab; // stores the prefab used to render a white rook
        [SerializeField] private GameObject whiteKnightPrefab; // stores the prefab used to render a white knight
        [SerializeField] private GameObject whiteBishopPrefab; // stores the prefab used to render a white bishop
        [SerializeField] private GameObject whiteQueenPrefab; // stores the prefab used to render a white queen
        [SerializeField] private GameObject whiteKingPrefab; // stores the prefab used to render a white king

        [Header("Black Pieces")] // groups black prefab references in the inspector
        [SerializeField] private GameObject blackPawnPrefab; // stores the prefab used to render a black pawn
        [SerializeField] private GameObject blackRookPrefab; // stores the prefab used to render a black rook
        [SerializeField] private GameObject blackKnightPrefab; // stores the prefab used to render a black knight
        [SerializeField] private GameObject blackBishopPrefab; // stores the prefab used to render a black bishop
        [SerializeField] private GameObject blackQueenPrefab; // stores the prefab used to render a black queen
        [SerializeField] private GameObject blackKingPrefab; // stores the prefab used to render a black king

        public GameObject GetPrefab(PlayerId owner, PieceType pieceType) // returns the prefab that matches the owner and base chess piece type
        {
            if (owner == PlayerId.White) // checks whether the requested visual belongs to white
            {
                return GetWhitePrefab(pieceType); // returns the white prefab for the requested piece type
            }

            return GetBlackPrefab(pieceType); // returns the black prefab for the requested piece type
        }

        private GameObject GetWhitePrefab(PieceType pieceType) // returns a white prefab based on base chess piece type
        {
            switch (pieceType) // selects the correct white prefab by piece type
            {
                case PieceType.Pawn: // handles pawn visual lookup
                    return whitePawnPrefab; // returns the assigned white pawn prefab

                case PieceType.Rook: // handles rook visual lookup
                    return whiteRookPrefab; // returns the assigned white rook prefab

                case PieceType.Knight: // handles knight visual lookup
                    return whiteKnightPrefab; // returns the assigned white knight prefab

                case PieceType.Bishop: // handles bishop visual lookup
                    return whiteBishopPrefab; // returns the assigned white bishop prefab

                case PieceType.Queen: // handles queen visual lookup
                    return whiteQueenPrefab; // returns the assigned white queen prefab

                case PieceType.King: // handles king visual lookup
                    return whiteKingPrefab; // returns the assigned white king prefab

                default: // handles unexpected piece types defensively
                    return null; // returns null so the renderer can fall back to a primitive placeholder
            }
        }

        private GameObject GetBlackPrefab(PieceType pieceType) // returns a black prefab based on base chess piece type
        {
            switch (pieceType) // selects the correct black prefab by piece type
            {
                case PieceType.Pawn: // handles pawn visual lookup
                    return blackPawnPrefab; // returns the assigned black pawn prefab

                case PieceType.Rook: // handles rook visual lookup
                    return blackRookPrefab; // returns the assigned black rook prefab

                case PieceType.Knight: // handles knight visual lookup
                    return blackKnightPrefab; // returns the assigned black knight prefab

                case PieceType.Bishop: // handles bishop visual lookup
                    return blackBishopPrefab; // returns the assigned black bishop prefab

                case PieceType.Queen: // handles queen visual lookup
                    return blackQueenPrefab; // returns the assigned black queen prefab

                case PieceType.King: // handles king visual lookup
                    return blackKingPrefab; // returns the assigned black king prefab

                default: // handles unexpected piece types defensively
                    return null; // returns null so the renderer can fall back to a primitive placeholder
            }
        }
    }
}