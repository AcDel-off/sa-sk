using UnityEngine.Events;

public interface IPuzzle
{
    void GeneratePuzzle();
    void SetEvents(UnityEvent unityEvent);
}
