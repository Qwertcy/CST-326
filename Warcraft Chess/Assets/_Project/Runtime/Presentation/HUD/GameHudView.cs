using TMPro; // provides textmeshpro ui text components
using UnityEngine; // provides monobehaviour and serializefield support

namespace WarcraftChess.Runtime.Presentation // defines namespace for presentation-layer input handling

{
    public sealed class GameHudView : MonoBehaviour // displays local match information on the screen
    {
        [SerializeField] private TMP_Text currentTurnText; // references the ui text element that displays the active player and turn number
        [SerializeField] private TMP_Text selectedPieceText; // references the ui text element that displays the currently selected piece
        [SerializeField] private TMP_Text legalMoveCountText; // references the ui text element that displays how many legal moves the selected piece has
        [SerializeField] private TMP_Text lastMessageText; // references the ui text element that displays the latest user-facing status message

        public void SetCurrentTurn(string value) // updates the current-turn display text
        {
            if (currentTurnText == null) // checks whether the text reference was assigned in the inspector
                return; // exits safely if the reference is missing

            currentTurnText.text = value; // writes the supplied value into the current-turn ui element
        }

        public void SetSelectedPiece(string value) // updates the selected-piece display text
        {
            if (selectedPieceText == null) // checks whether the text reference was assigned in the inspector
                return; // exits safely if the reference is missing

            selectedPieceText.text = value; // writes the supplied value into the selected-piece ui element
        }

        public void SetLegalMoveCount(string value) // updates the legal-move-count display text
        {
            if (legalMoveCountText == null) // checks whether the text reference was assigned in the inspector
                return; // exits safely if the reference is missing

            legalMoveCountText.text = value; // writes the supplied value into the legal-move-count ui element
        }

        public void SetLastMessage(string value) // updates the latest-message display text
        {
            if (lastMessageText == null) // checks whether the text reference was assigned in the inspector
                return; // exits safely if the reference is missing

            lastMessageText.text = value; // writes the supplied value into the last-message ui element
        }
    }
}