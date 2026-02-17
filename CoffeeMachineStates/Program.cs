using CoffeeMachineStates;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Simulace kávovaru se vzorem State ===");

var machine = new CoffeeMachine();

// 1. Scénář: Spuštění a zrušení
Console.WriteLine("\n--- SCÉNÁŘ 1: Spuštění a zrušení ---");
machine.PressButton(); // Čekání -> Mletí
machine.PressButton(); // Mletí -> Zrušeno (Zpět do Čekání)

// 2. Scénář: Plný cyklus a pokus o přerušení nalévání
Console.WriteLine("\n--- SCÉNÁŘ 2: Plný cyklus a bezpečnost ---");
machine.PressButton(); // Čekání -> Mletí
machine.StartPouring(); // Simulace dokončení mletí -> Nalévání
machine.PressButton(); // Nalévání -> Tlačítko neaktivní
machine.Finish();      // Simulace dokončení -> Čekání

Console.WriteLine("\n--- Hotovo ---");
