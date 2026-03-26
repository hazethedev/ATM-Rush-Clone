using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    // Game states
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;

    public UnityAction<int> MoneyUpdatedEvent;
    public UnityAction<int> GemUpdatedEvent;

    public void RaiseGameStartedEvent()
    {
        GameStartedEvent?.Invoke();
    }

    public void RaiseLevelStartedEvent()
    {
        LevelStartedEvent?.Invoke();
    }

    public void RaiseLevelAccomplishedEvent()
    {
        LevelAccomplishedEvent?.Invoke();
    }

    public void RaiseLevelFailedEvent()
    {
        LevelFailedEvent?.Invoke();
    }

    public void RaiseMoneyUpdatedEvent(int updateAmount)
    {
        MoneyUpdatedEvent?.Invoke(updateAmount);
    }

    public void RaiseGemUpdatedEvent(int updatedAmount)
    {
        GemUpdatedEvent?.Invoke(updatedAmount);
    }
}