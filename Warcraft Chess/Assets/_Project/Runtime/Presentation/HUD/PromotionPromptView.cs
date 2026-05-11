using System; // provides action delegates for notifying other systems when a promotion option is selected
using UnityEngine; // provides monobehaviour, serializefield, and gameobject support
using UnityEngine.UI; // provides button support for ui interaction
using WarcraftChess.Runtime.Core; // imports piecetype so the prompt can return a selected promotion piece type

namespace WarcraftChess.Runtime.Presentation // keeps hud/prompt classes inside the presentation layer
{
    public sealed class PromotionPromptView : MonoBehaviour // controls the promotion choice popup shown when a pawn reaches the final rank
    {
        [SerializeField] private GameObject panelRoot; // references the root object of the promotion panel so it can be shown or hidden
        [SerializeField] private Button queenButton; // references the button used to choose queen promotion
        [SerializeField] private Button rookButton; // references the button used to choose rook promotion
        [SerializeField] private Button bishopButton; // references the button used to choose bishop promotion
        [SerializeField] private Button knightButton; // references the button used to choose knight promotion

        private Action<PieceType> onPromotionSelected; // stores the callback invoked when the player chooses a promotion piece

        private void Awake() // runs when the component is loaded and wires button click events
        {
            if (queenButton != null) // checks whether the queen button was assigned in the inspector
            {
                queenButton.onClick.AddListener(ChooseQueen); // registers the queen selection handler
            }

            if (rookButton != null) // checks whether the rook button was assigned in the inspector
            {
                rookButton.onClick.AddListener(ChooseRook); // registers the rook selection handler
            }

            if (bishopButton != null) // checks whether the bishop button was assigned in the inspector
            {
                bishopButton.onClick.AddListener(ChooseBishop); // registers the bishop selection handler
            }

            if (knightButton != null) // checks whether the knight button was assigned in the inspector
            {
                knightButton.onClick.AddListener(ChooseKnight); // registers the knight selection handler
            }

            Hide(); // starts the prompt hidden so it only appears when promotion is required
        }

        public void Show(Action<PieceType> selectionCallback) // displays the prompt and stores the callback for the eventual player choice
        {
            onPromotionSelected = selectionCallback; // stores the callback supplied by the input/controller system

            if (panelRoot != null) // checks whether the panel root is assigned
            {
                panelRoot.SetActive(true); // shows the promotion panel on screen
            }
        }

        public void Hide() // hides the prompt and clears the pending selection callback
        {
            if (panelRoot != null) // checks whether the panel root is assigned
            {
                panelRoot.SetActive(false); // hides the promotion panel from the player
            }

            onPromotionSelected = null; // clears the callback so stale promotion choices cannot execute later
        }

        private void ChooseQueen() // handles the queen button click
        {
            SelectPromotion(PieceType.Queen); // submits queen as the selected promotion type
        }

        private void ChooseRook() // handles the rook button click
        {
            SelectPromotion(PieceType.Rook); // submits rook as the selected promotion type
        }

        private void ChooseBishop() // handles the bishop button click
        {
            SelectPromotion(PieceType.Bishop); // submits bishop as the selected promotion type
        }

        private void ChooseKnight() // handles the knight button click
        {
            SelectPromotion(PieceType.Knight); // submits knight as the selected promotion type
        }

        private void SelectPromotion(PieceType selectedPieceType) // finalizes the promotion choice and notifies the caller
        {
            Action<PieceType> callback = onPromotionSelected; // copies the callback before hiding so it remains safe to invoke
            Hide(); // hides the prompt immediately after a choice is made
            callback?.Invoke(selectedPieceType); // invokes the callback if one exists and passes the selected promotion type
        }
    }
}