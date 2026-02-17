namespace CoffeeMachineStates;

public interface ICoffeeMachineState
{
    void HandleButtonPress(CoffeeMachine machine);
    string GetStatus();
}
