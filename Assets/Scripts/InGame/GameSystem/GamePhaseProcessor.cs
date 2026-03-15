using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePhaseProcessor : MonoBehaviour
{
    public static GamePhase Ready = new GamePhase(() => Debug.Log("Ready"));
    public static GamePhase Playing = new GamePhase(() => Debug.Log("Playing"));
    public static GamePhase Finish = new GamePhase(() => Debug.Log("Finish"));
    public static GamePhaseProcessor instance;

    private GamePhase currentPhase = Ready;
    public GamePhase CurrentPhase => currentPhase;

    private void Awake()
    {
        instance = this;
    }

    public void AddAction(GamePhase phase, Action action)
    {
        phase.AddAction(action);
        if (phase == currentPhase)
        {
            action();
        }
    }

    public void ChangeMode(GamePhase gamePhase)
    {
        currentPhase = gamePhase;
        gamePhase.DoAction();
    }
}

public class GamePhase
{
    private Action action;

    public GamePhase(Action action)
    {
        this.action = action;
    }

    public void AddAction(Action action)
    {
        this.action += action; 
    }

    public void DoAction()
    {
        action();
    }
}
