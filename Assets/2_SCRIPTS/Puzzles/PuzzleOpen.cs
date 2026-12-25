using UnityEngine;
using UnityEngine.Events;

public class PuzzleOpen : MonoBehaviour, IInteractable
{
    private enum PuzzlesName { ReactionPuzzle, SubsequencePuzzle, WordlyPuzzle }

    [Header("Puzzle Window")]
    /*[SerializeField]*/ private GameObject _puzzleWindow;
    [SerializeField] private PuzzlesName puzzleWindow = PuzzlesName.ReactionPuzzle;
    [SerializeField] private string _interactionText = "Открыть";
    [Header("Mechanic")]
    [SerializeField] private UnityEvent _onPuzzleSolved; //список действий при выполнении головоломки

    public string GetDescription()
    {
        return _interactionText;
    }

    public void Interact()
    {
        GameScreenUI gameScreen = GameObject.FindFirstObjectByType<GameScreenUI>();
        _puzzleWindow = gameScreen.GetPuzzleWindow(((int)puzzleWindow));

        _puzzleWindow.GetComponent<IPuzzle>().SetEvents(_onPuzzleSolved);
        _puzzleWindow.SetActive(true);
    }
}
