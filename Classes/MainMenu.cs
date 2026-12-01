using System;
using System.Threading;
using System.Security.Cryptography;
using Spectre.Console;
using Spectre.Console.Rendering;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace GymWorkoutManager.Classes
{
    public class MainMenu
    {
        public WorkoutLogMenu workoutmenu; // Vart alla pass sparas och kan hanteras
        public Datastore<Workout> WorkoutStore = new("workouts.json"); // Lagrar passen i Jsonfil
        public SpectreFunktion spectreFunktion = new SpectreFunktion(); // Kopplar spectre klassen
        public SpectreLogos spectreLogos = new SpectreLogos(); // Spectre bilder
        private Workout? CurrentWorkout { get; set; } // passet som pågår just nu
        public Logger logger = new Logger(); //kopplar logger
        public Datastore<Member> MemberStore = new("members.json"); // Sparar medlemmar i Jsonfil
        private Member? CurrentMember { get; set; } // Medlemmen som är inloggad (null = ingen)

        //----------------------------------------------------------------------------------------------
        // 1. HUVUDMENY
        //----------------------------------------------------------------------------------------------

        // Metod för att visa menyn
        public void ShowMainMenu()
        {
            workoutmenu = new(WorkoutStore);

            Console.WriteLine(SpectreLogos.LogoStart());
            Console.WriteLine("Press ENTER to start");
            Console.ReadLine();
            Console.Clear();

            spectreFunktion.ShowLoadingBar();

            WorkoutStore.LoadFromJson();
            MemberStore.LoadFromJson(); // Hämtar medlemmar från Json fil

            Console.Clear();

            // Startmeny: man måste logga in eller registrera sig först
            bool loggedIn = StartMenu();

            if (!loggedIn)
            {
                return; // Användaren valde Exit
            }

            bool menuKeepRunning = true;

            while (menuKeepRunning)
            {
                try
                {
                    Console.WriteLine(SpectreLogos.MenuLogo());

                    string choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("Welcome to RepRange")
                            .AddChoices("New Workout", "WorkoutLog", "Exit"));

                    Console.Clear();

                    switch (choice)
                    {
                        case "New Workout":

                            bool exitProgram = NewWorkoutMenu();

                            if (exitProgram)
                            {
                                menuKeepRunning = false;
                            }

                            break;

                        case "WorkoutLog":

                            // Skickar med e-posten så att bara den inloggades pass visas
                            workoutmenu.workoutLogMenu(CurrentMember?.Email ?? string.Empty);

                            break;

                        case "Exit":

                            menuKeepRunning = false;

                            break;
                    }
                }
                catch (Exception ex)
                {
                    CurrentWorkout = null;   // släng ett halvfärdigt pass
                    Console.Clear();
                    AnsiConsole.MarkupLine($"[red]Something went wrong: {Markup.Escape(ex.Message)}[/]");
                    logger.LogError(ex.Message);
                    CleanConsole();
                }

            }

            WorkoutStore.SaveToJson(); // Sparas till Json fil

            Console.WriteLine("You chose to end the program.");
        }

        //----------------------------------------------------------------------------------------------
        // 2. NEW WORKOUT
        //----------------------------------------------------------------------------------------------

        private bool NewWorkoutMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.NewWorkOutLogo());

                string choiceNewWork = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Add an exercise")
                        .AddChoices(
                            "Strength training",
                            "Cardio",
                            "Back",
                            "Exit"));

                switch (choiceNewWork)
                {
                    case "Strength training":

                        Console.Clear();

                        // Passet kopplas till den inloggade medlemmen via e-posten
                        CurrentWorkout = new Workout { MemberEmail = CurrentMember?.Email ?? string.Empty };

                        bool exitFromStrengthTrainig = StrengthTrainingMenu();

                        if (exitFromStrengthTrainig)
                        {
                            return true;
                        }

                        EndWorkoutStrength();

                        break;

                    case "Cardio":

                        Console.Clear();

                        // Passet kopplas till den inloggade medlemmen via e-posten
                        CurrentWorkout = new Workout { MemberEmail = CurrentMember?.Email ?? string.Empty };

                        bool exitFromCardio = CardioMenu();

                        if (exitFromCardio)
                        {
                            return true;
                        }

                        EndWorkoutCardio();

                        break;

                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // 3. STRENGTH TRAINING
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingMenuLogo());

                string choiceMuscleGroup = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose a muscle group")
                        .AddChoices(
                            "Chest",
                            "Back Muscles",
                            "Shoulders",
                            "Biceps",
                            "Triceps",
                            "Abs",
                            "Legs",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroup)
                {
                    case "Chest":

                        Console.Clear();

                        bool exitFromStrengthTrainigChest =
                            StrengthTrainingChestMenu();

                        if (exitFromStrengthTrainigChest)
                        {
                            return true;
                        }

                        break;

                    case "Back Muscles":

                        Console.Clear();

                        bool exitFromStrengthTrainigBackMuscles =
                            StrengthTrainingBackMusclesMenu();

                        if (exitFromStrengthTrainigBackMuscles)
                        {
                            return true;
                        }

                        break;

                    case "Shoulders":

                        Console.Clear();

                        bool exitFromStrengthTrainigShoulders =
                            StrengthTrainingShouldersMenu();

                        if (exitFromStrengthTrainigShoulders)
                        {
                            return true;
                        }

                        break;

                    case "Biceps":

                        Console.Clear();

                        bool exitFromStrengthTrainigBiceps =
                            StrengthTrainingBicepsMenu();

                        if (exitFromStrengthTrainigBiceps)
                        {
                            return true;
                        }

                        break;

                    case "Triceps":

                        Console.Clear();

                        bool exitFromStrengthTrainigTriceps =
                            StrengthTrainingTricepsMenu();

                        if (exitFromStrengthTrainigTriceps)
                        {
                            return true;
                        }

                        break;

                    case "Abs":

                        Console.Clear();

                        bool exitFromStrengthTrainigAbs =
                            StrengthTrainingAbsMenu();

                        if (exitFromStrengthTrainigAbs)
                        {
                            return true;
                        }

                        break;

                    case "Legs":

                        Console.Clear();

                        bool exitFromStrengthTrainigLegs =
                            StrengthTrainingLegsMenu();

                        if (exitFromStrengthTrainigLegs)
                        {
                            return true;
                        }

                        break;

                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // BRÖST
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingChestMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingChestMenuLogo());

                string choiceMuscleGroupChest = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Bench Press",
                            "Pec Deck",
                            "Dumbbell Press",
                            "Chest Press",
                            "Push-Ups",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupChest)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupChest);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // RYGG
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingBackMusclesMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingBackMusclesMenuLogo());

                string choiceMuscleGroupBackMuscles = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Lat Pulldown",
                            "Pull-Up",
                            "Barbell Row",
                            "Deadlift",
                            "Cable Row",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupBackMuscles)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupBackMuscles);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // AXLAR
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingShouldersMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingShouldersMenuLogo());

                string choiceMuscleGroupShoulders = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Lateral raise",
                            "Shoulder press",
                            "Upright Row",
                            "Face Pull",
                            "Military press",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupShoulders)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupShoulders);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // BICEPS
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingBicepsMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingBicepsMenuLogo());

                string choiceMuscleGroupBiceps = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Dumbbell curl",
                            "Cable curl",
                            "Barbell curl",
                            "Preacher curl",
                            "Spider curl",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupBiceps)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupBiceps);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // TRICEPS
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingTricepsMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingTricepsMenuLogo());

                string choiceMuscleGroupTriceps = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Tricep pushdown",
                            "Tricep extension",
                            "Overhead press",
                            "Skull crusher",
                            "Dips",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupTriceps)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupTriceps);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // MAGE
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingAbsMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingAbsMenuLogo());

                string choiceMuscleGroupAbs = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Crunch",
                            "Cable crunch",
                            "Leg raise",
                            "Sit ups",
                            "Plank",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupAbs)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupAbs);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // BEN
        //----------------------------------------------------------------------------------------------

        private bool StrengthTrainingLegsMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.StrengthTrainingLegsMenuLogo());

                string choiceMuscleGroupLegs = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Leg press",
                            "Squats",
                            "Leg extension",
                            "Leg curl",
                            "RDL",
                            "Back",
                            "Exit"));

                switch (choiceMuscleGroupLegs)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterStrengthWorkout(choiceMuscleGroupLegs);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // FRÅGAR EFTER VIKT OCH REPS
        //----------------------------------------------------------------------------------------------

        private void RegisterStrengthWorkout(string workoutType)
        {
            Console.Clear();

            AnsiConsole.MarkupLine($"[bold yellow]{workoutType}[/]");
            Console.WriteLine();

            double weight =
                AnsiConsole.Ask<double>("Enter weight in kg:");

            int reps =
                AnsiConsole.Ask<int>("Enter number of reps:");

            Workout? workout = CurrentWorkout;

            if (workout == null)
                return;

            Exercise? exercise =
                workout.Exercises.FirstOrDefault(
                    existingExercise => existingExercise.Name == workoutType);

            if (exercise == null)
            {
                exercise = new Exercise
                {
                    Name = workoutType
                };

                workout.Exercises.Add(exercise);
            }

            exercise.Sets.Add(
                new WorkSet
                {
                    Weight = weight,
                    RepCount = reps
                });

            Console.WriteLine();

            AnsiConsole.MarkupLine(
                "[green]Workout successfully registered![/]");

            Console.ReadKey();
        }

        //----------------------------------------------------------------------------------------------
        // 4. CARDIO
        //----------------------------------------------------------------------------------------------

        private bool CardioMenu()
        {
            while (true)
            {
                Console.WriteLine(SpectreLogos.CardioMenuLogo());

                string cardioExercise = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Choose an exercise")
                        .AddChoices(
                            "Running",
                            "Cycling",
                            "Rowing",
                            "Swimming",
                            "Back",
                            "Exit"));

                switch (cardioExercise)
                {
                    case "Back":

                        Console.Clear();

                        return false;

                    case "Exit":

                        return true;

                    default:

                        RegisterCardioWorkout(cardioExercise);

                        break;
                }
            }
        }

        //----------------------------------------------------------------------------------------------
        // FRÅGAR EFTER DISTANS OCH TID
        //----------------------------------------------------------------------------------------------

        private void RegisterCardioWorkout(string workoutType)
        {
            Console.Clear();

            AnsiConsole.MarkupLine($"[bold yellow]{workoutType}[/]");
            Console.WriteLine();

            double km =
                AnsiConsole.Ask<double>("Enter distance in km:");

            double time =
                AnsiConsole.Ask<double>("Enter time in minutes:");

            Workout? workout = CurrentWorkout;

            if (workout == null)
                return;

            Exercise? exercise =
                workout.Exercises.FirstOrDefault(
                    existingExercise => existingExercise.Name == workoutType);

            if (exercise == null)
            {
                exercise = new Exercise
                {
                    Name = workoutType
                };

                workout.Exercises.Add(exercise);
            }

            exercise.Sets.Add(
                new WorkSet
                {
                    Time = time,
                    Km = km
                });

            Console.WriteLine();

            AnsiConsole.MarkupLine(
                "[green]Workout successfully registered![/]");

            Console.ReadKey();
        }

        //----------------------------------------------------------------------------------------------
        // 5. HJÄLPMETOD
        //----------------------------------------------------------------------------------------------

        private void CleanConsole()
        {
            Console.WriteLine("Press ENTER to return to the menu");
            Console.ReadLine();
            Console.Clear();
        }

        //----------------------------------------------------------------------------------------------
        // AVSLUTA OCH SPARA STYRKETRÄNING
        //----------------------------------------------------------------------------------------------

        private void EndWorkoutStrength()
        {
            if (CurrentWorkout != null)
            {
                AnsiConsole.MarkupLine(
                    $"[bold]Pass: {CurrentWorkout.WorkoutDate}[/]");

                foreach (Exercise exercise in CurrentWorkout.Exercises)
                {
                    AnsiConsole.MarkupLine(
                        $"[yellow]{exercise.Name}[/]");

                    foreach (WorkSet set in exercise.Sets)
                    {
                        AnsiConsole.MarkupLine(
                            $"   {set.Weight} kg x {set.RepCount}");
                    }
                }

                if (CurrentWorkout.Exercises.Count > 0)
                {
                    string workoutName =
                        AnsiConsole.Ask<string>(
                            "Enter a name for your workout:");

                    CurrentWorkout.Name = workoutName;

                    WorkoutStore.AddItem(CurrentWorkout);

                    // Spara workouten
                    WorkoutStore.SaveToJson();

                    // Visa progressbar
                    spectreFunktion.ShowSaveProgress();
                }

                CleanConsole();
            }

            CurrentWorkout = null;
        }

        //----------------------------------------------------------------------------------------------
        // AVSLUTA OCH SPARA CARDIO
        //----------------------------------------------------------------------------------------------

        private void EndWorkoutCardio()
        {
            if (CurrentWorkout != null)
            {
                AnsiConsole.MarkupLine(
                    $"[bold]Pass: {CurrentWorkout.WorkoutDate}[/]");

                foreach (Exercise exercise in CurrentWorkout.Exercises)
                {
                    AnsiConsole.MarkupLine(
                        $"[yellow]{exercise.Name}[/]");

                    foreach (WorkSet set in exercise.Sets)
                    {
                        AnsiConsole.MarkupLine(
                            $"   {set.Km} Km x {set.Time} Minutes");
                    }
                }

                if (CurrentWorkout.Exercises.Count > 0)
                {
                    string workoutName =
                        AnsiConsole.Ask<string>(
                            "Enter a name for your workout:");

                    CurrentWorkout.Name = workoutName;

                    WorkoutStore.AddItem(CurrentWorkout);

                    // Spara workouten
                    WorkoutStore.SaveToJson();

                    // Visa progressbar
                    spectreFunktion.ShowSaveProgress();
                }

                CleanConsole();
            }

            CurrentWorkout = null;
        }

        //----------------------------------------------------------------------------------------------
        // 6. STARTMENY, REGISTRERA OCH LOGGA IN
        //----------------------------------------------------------------------------------------------

        // true = inloggad, false = användaren valde Exit
        private bool StartMenu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine(SpectreLogos.MenuLogo()); // Loggan visas även i startmenyn

                string choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Welcome to RepRange")
                        .AddChoices("Log in", "Register", "Exit"));

                switch (choice)
                {
                    case "Register":
                        if (RegisterMember())
                        {
                            return true;
                        }
                        break;

                    case "Log in":
                        if (LogIn())
                        {
                            return true;
                        }
                        break;

                    case "Exit":
                        return false;
                }
            }
        }

        // Frågar efter uppgifter tills de är giltiga. Returnerar true om medlemmen registrerades
        private bool RegisterMember()
        {
            MemberValidator validator = new MemberValidator();
            Member member;
            ValidationResult result;

            do
            {
                Console.Clear();

                member = new Member();

                member.FirstName = AnsiConsole.Ask<string>("Enter first name:");
                member.LastName = AnsiConsole.Ask<string>("Enter last name:");
                member.Email = AnsiConsole.Ask<string>("Enter email:");
                member.PhoneNumber = AnsiConsole.Ask<string>("Enter phone number:");
                member.Age = AnsiConsole.Ask<int>("Enter age:");
                member.SocialSecurity = AnsiConsole.Ask<string>("Enter social security number (YYMMDD-NNNN):");

                result = validator.Validate(member);

                if (!result.IsValid)
                {
                    Console.WriteLine();

                    foreach (var error in result.Errors)
                    {
                        AnsiConsole.MarkupLine($"[red] • {Markup.Escape(error.ErrorMessage)}[/]");
                    }

                    Console.WriteLine();
                    Console.WriteLine("Press any key to try again...");
                    Console.ReadKey();
                }

            } while (!result.IsValid);

            // E-posten används för att logga in, så den måste vara unik
            bool emailTaken = MemberStore.GetAll()
                .Any(existing => existing.Email.Equals(member.Email, StringComparison.OrdinalIgnoreCase));

            if (emailTaken)
            {
                AnsiConsole.MarkupLine("[red]That email is already registered.[/]");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return false;
            }

            MemberStore.AddItem(member);
            MemberStore.SaveToJson();

            CurrentMember = member; // Registrerad medlem är också inloggad

            return true;
        }

        // Hittar medlemmen via e-post. Returnerar true om inloggningen lyckades
        private bool LogIn()
        {
            Console.Clear();

            string email = AnsiConsole.Ask<string>("Enter your email:");

            Member? foundMember = MemberStore.GetAll()
                .FirstOrDefault(member => member.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (foundMember == null)
            {
                AnsiConsole.MarkupLine("[red]No member found with that email.[/]");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return false;
            }

            CurrentMember = foundMember;

            return true;
        }
    }
}