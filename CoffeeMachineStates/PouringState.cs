namespace CoffeeMachineStates;

public class PouringState : ICoffeeMachineState
{
    public void HandleButtonPress(CoffeeMachine machine)
    {
        Console.WriteLine("[Tlačítko] VAROVÁNÍ: Tlačítko je neaktivní během nalévání horké vody pro vaši bezpečnost.");
    }

    public string GetStatus() => "Nalévání horké vody";
}
