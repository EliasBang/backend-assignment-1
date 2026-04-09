using Spectre.Console;

namespace Assignment_1;

class Program
{
    static void Main(string[] args)
    {
        bool gameActive = true;
        bool settingsActive;
        var name = AnsiConsole.Ask<string>("Welcome. What is your [green]name[/]?");
        AnsiConsole.MarkupLine($"It's an honor to make your acquaintance, [blue]{name}[/].");
        mainMenu();

        void audioSettings()
        {
            AnsiConsole.MarkupLine("[red]Pranked[/] [blue]you[/]! The game doesn't have [green]audio[/]. Try [green]graphics[/] instead.");
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("\n[green]Audio[/]")
                .AddChoices("Return"));

            switch (choice)
            {
                case "Return":
                    break;
            }
        }

        void graphicSettings()
        {
            AnsiConsole.MarkupLine("[red]Oopsie-woopsie[/]! There are no [green]graphics[/] settings here. Better luck next time.");
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("\n[green]Graphics[/]")
                .AddChoices("Return"));

            switch (choice)
            {
                case "Return":
                    break;
            }
        }

        void settingsMenu()
        {
            while (settingsActive)
            {
                var setting = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("\n[blue]Settings[/]")
                    .AddChoices("Audio", "Graphics", "Return to Main Menu"));

                switch (setting)
                {
                    case "Audio":
                        audioSettings();
                        break;
                    case "Graphics":
                        graphicSettings();
                        break;
                    case "Return to Main Menu":
                        settingsActive = false;
                        break;
                }

            }
        }

        void startGame()
        {
            AnsiConsole.MarkupLine($"You open your eyes. It is currently dusk and you find yourself at the outskirts of a [green]forest[/].");
            AnsiConsole.MarkupLine($"You are [blue]cold[/], but luckily for you there's a [yellow]lighter[/] in your left trouser-pocket.\nThere's a large [green]bush[/] besides you.");
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("\nDo you wish to light the [green]bush[/] on [yellow]fire[/]?")
                .AddChoices("Yes, I'm cold.", "No! What did the bush ever do to me?", "I'll decide tomorrow.", "Return to Main Menu."));

            switch (choice)
            {
                case "Yes, I'm cold.":
                    AnsiConsole.MarkupLine($"\n[yellow]Congratulations, {name}![/] You lit the bush on fire, kept yourself warm for 2 minutes and won the game.");
                    break;
                case "No! What did the bush ever do to me?":
                    AnsiConsole.MarkupLine($"\n[yellow]Congratulations, {name}![/] You spared the innocent bush, kept your conscience clean and won the game.");
                    break;
                case "I'll decide tomorrow.":
                    AnsiConsole.MarkupLine($"\n[yellow]Congratulations, {name}![/] You kept your head cool and gave yourself time to process the situation. Nothing happened and you won the game.");
                    break;
                case "Return to Main Menu.":
                    break;
            }
        }

        void mainMenu()
        {
            while (gameActive)
            {
                var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"\n[red]The Adventures Of [/][blue]{name}[/]")
                    .AddChoices("Play", "Settings", "Exit Game"));

                AnsiConsole.MarkupLine($"You selected: [yellow]{choice}[/]");

                switch (choice)
                {
                    case "Play":
                        startGame();
                        break;

                    case "Settings":
                        settingsActive = true;
                        settingsMenu();
                        break;

                    case "Exit Game":
                        gameActive = false;
                        break;
                }
            }
        }
    }
}
