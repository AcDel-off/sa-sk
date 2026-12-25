using System.Collections.Generic;
using UnityEngine;

public class PlotSystem : MonoBehaviour
{
    private List<GameObject> _hintObjects = new();

    public void ShowHint(int hintIndex)
    {
        CheckHinObjectState();
        _hintObjects[hintIndex].SetActive(true);
    }

    public void RemoveHint(int hintIndex)
    {
        CheckHinObjectState();
        _hintObjects[hintIndex].SetActive(false);
    }

    private void CheckHinObjectState()
    {
        if (_hintObjects.Count == 0)
        {
            _hintObjects = FindAnyObjectByType<GameScreenUI>().GetHintObjects();
        }
    }
}
