namespace CoffeeMachineStates;

public class GrindingState : ICoffeeMachineState
{
    public void HandleButtonPress(CoffeeMachine machine)
    {
        Console.WriteLine("[Tlačítko] Proces mletí byl okamžitě ZRUŠEN uživatelem.");
        machine.SetState(new WaitingState());
    }

    public string GetStatus() => "Mletí kávy";
}
