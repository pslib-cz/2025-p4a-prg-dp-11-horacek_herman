namespace CoffeeMachineStates;

public class CoffeeMachine
{
    private ICoffeeMachineState _currentState;

    public CoffeeMachine()
    {
        // Initial state
        _currentState = new WaitingState();
    }

    public void SetState(ICoffeeMachineState state)
    {
        _currentState = state;
        Console.WriteLine($"[Stroj] Změna stavu na: {state.GetStatus()}");
    }

    public void PressButton()
    {
        _currentState.HandleButtonPress(this);
    }
    
    public void StartGrinding()
    {
        Console.WriteLine("[Stroj] Spouštím mletí...");
        SetState(new GrindingState());
    }

    public void StartPouring()
    {
        Console.WriteLine("[Stroj] Mletí dokončeno. Začínám nalévat kávu...");
        SetState(new PouringState());
    }

    public void Finish()
    {
        Console.WriteLine("[Stroj] Káva je hotová. Dobrou chuť!");
        SetState(new WaitingState());
    }
}
