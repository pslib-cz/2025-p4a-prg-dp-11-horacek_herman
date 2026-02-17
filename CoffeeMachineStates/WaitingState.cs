namespace CoffeeMachineStates;

public class WaitingState : ICoffeeMachineState
{
    public void HandleButtonPress(CoffeeMachine machine)
    {
        Console.WriteLine("[Tlačítko] Otevírám nabídku nápojů...");
        // V reálné aplikaci by zde byla volba nápoje
        machine.StartGrinding();
    }

    public string GetStatus() => "Čekání (připraven)";
}
