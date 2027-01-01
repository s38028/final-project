using static GameLogic;

const int TotalDays = 5;
const int InitialReputation = 3;
const int ActionPointsPerDay = 2;

const int ChangeVoteCost = 1;
const int ChangePublicationModeCost = 2;

const int ChangeVoteAction = 1;
const int ChangePublicationModeAction = 2;
const int EndDayAction = 3;

int reputation = InitialReputation;
int publicationMode = UnanimousMode;

string[] editors = { "Naczelny", "Wydawca", "Prawnik", "Reporter" };

string[] topics =
{
    "Afera w ratuszu",
    "Plotka o gwiazdach",
    "Raport o smogu",
    "Wyciek z banku"
};

bool[,] votes =
{
    { true, false, true, false },
    { true, true,  true, false },
    { true, false, true, true  },
    { true, true,  false, true }
};

bool[] confirmed = { true, false, true, false };


DisplayGameIntroduction(TotalDays);

for (int day = 1; day <= TotalDays && reputation > 0; day++)
{
    int actionPoints = ActionPointsPerDay;

    DisplayDayHeader(day, reputation, actionPoints);

    var eventResult = ApplyRandomEvent(votes, confirmed);

    DisplayRandomEvent(eventResult, votes, confirmed, editors, topics);

    HandlePlayerActions(votes, confirmed, editors, topics,
    ref publicationMode, actionPoints);

    ResolveDay(votes, confirmed, publicationMode, ref reputation);
}
DisplayGameEnding(reputation, publicationMode);


static void DisplayChangedVote(bool[,] votes, string[] editors,
    string[] topics, int editorIndex, int topicIndex)
{
    string decision = votes[editorIndex, topicIndex]
        ? "popiera"
        : "odrzuca";

    Console.WriteLine($"{editors[editorIndex]} teraz {decision} temat: {topics[topicIndex]}.");
}

static void DisplayChangedConfirmation(bool[] confirmed,
    string[] topics, int topicIndex)
{
    string status = confirmed[topicIndex]
        ? "został potwierdzony"
        : "utracił potwierdzenie";

    Console.WriteLine($"Temat „{topics[topicIndex]}” {status}.");
}

static void DisplayRandomEvent(
    (int eventType, (int editorIndex, int topicIndex)[] changedVotes,
    int changedTopicIndex) eventResult,
    bool[,] votes, bool[] confirmed, string[] editors, string[] topics)
{
    switch (eventResult.eventType)
    {
        case SingleVoteEvent:
            Console.WriteLine("Zmiana zdania redaktora!");
            break;

        case DoubleVoteEvent:
            Console.WriteLine("Podwójny kryzys!");
            break;

        case ConfirmationEvent:
            Console.WriteLine("Zmiana statusu potwierdzenia!");
            DisplayChangedConfirmation(confirmed, topics,
                eventResult.changedTopicIndex);
            return;
    }

    foreach (var position in eventResult.changedVotes)
    {
        DisplayChangedVote(votes, editors, topics,
            position.editorIndex, position.topicIndex);
    }
}

static void DisplayGameIntroduction(int totalDays)
{
    Console.WriteLine("=== KURIER PRAWDY ===");
    Console.WriteLine("Jesteś sekretarzem redakcji.");
    Console.WriteLine($"Twoim zadaniem jest zamknięcie {totalDays} wydań gazety bez utraty reputacji.");
}

static void DisplayDayHeader(int day, int reputation, int actionPoints)
{
    Console.WriteLine($"\n=== DZIEŃ {day} ===");
    Console.WriteLine($"Reputacja: {reputation}");
    Console.WriteLine($"Punkty akcji: {actionPoints}");
}

static int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out int choice)
            && choice >= min && choice <= max)
        {
            return choice;
        }

        Console.WriteLine($"Podaj liczbę od {min} do {max}.");
    }
}

static void DisplayActionMenu(int actionPoints)
{
    Console.WriteLine($"\nPunkty akcji: {actionPoints}");

    Console.WriteLine($"[{ChangeVoteAction}] Zmień głos redaktora ({ChangeVoteCost} pkt)");
    Console.WriteLine($"[{ChangePublicationModeAction}] Zmień politykę wydawniczą ({ChangePublicationModeCost} pkt)");
    Console.WriteLine($"[{EndDayAction}] Zakończ dzień");
}

static void HandlePlayerActions(bool[,] votes, bool[] confirmed,
    string[] editors, string[] topics, ref int publicationMode, int actionPoints)
{
    while (true)
    {
        Console.WriteLine($"\nAktualna polityka: {GetPublicationModeName(publicationMode)}");

        DisplayPublicationTable(votes, confirmed, editors, topics, publicationMode);

        DisplayRulesStatus(
            HasContentToPublish(votes, confirmed, publicationMode),
            IsLegallySafe(votes, confirmed, publicationMode),
            IsBudgetBalanced(votes, confirmed, publicationMode));

        DisplayActionMenu(actionPoints);

        int choice = ReadIntInRange("Wybierz akcję: ",
    ChangeVoteAction, EndDayAction);

        switch (choice)
        {
            case ChangeVoteAction:
                HandleVoteChange(votes, editors, topics, ref actionPoints);
                break;

            case ChangePublicationModeAction:
                HandlePublicationModeChange(ref publicationMode, ref actionPoints);
                break;

            case EndDayAction:
                return;
        }
    }
}

static string FormatBooleanResult(bool value)
{
    return value ? "TAK" : "NIE";
}

static void DisplayPublicationTable(bool[,] votes, bool[] confirmed,
    string[] editors, string[] topics, int publicationMode)
{
    const int TopicWidth = 24;
    const int ColumnWidth = 15;

    Console.Write($"\n{"Temat",-TopicWidth}");

    foreach (string editor in editors)
    {
        Console.Write($"{editor,-ColumnWidth}");
    }

    Console.WriteLine($"{"Potwierdzony",-ColumnWidth}Do druku");

    for (int topicIndex = 0; topicIndex < topics.Length; topicIndex++)
    {
        Console.Write($"{topics[topicIndex],-TopicWidth}");

        for (int editorIndex = 0; editorIndex < editors.Length; editorIndex++)
        {
            string vote = FormatBooleanResult(votes[editorIndex, topicIndex]);
            Console.Write($"{vote,-ColumnWidth}");
        }

        string confirmation = FormatBooleanResult(confirmed[topicIndex]);

        bool canBePublished = CanBePublished(votes, confirmed, topicIndex,
            publicationMode);

        string publication = FormatBooleanResult(canBePublished);

        Console.WriteLine($"{confirmation,-ColumnWidth}{publication}");
    }
}

static void DisplayRulesStatus(bool hasContent, bool isLegallySafe,
    bool isBudgetBalanced)
{
    Console.WriteLine("\n=== ZASADY WYDANIA ===");

    Console.WriteLine($"Zasada Okładki: {(hasContent ? "[OK]" : "[BŁĄD]")}");

    Console.WriteLine($"Zasada Bezpieczeństwa Prawnego: {(isLegallySafe ? "[OK]" : "[BŁĄD]")}");

    Console.WriteLine($"Zasada Budżetu: {(isBudgetBalanced ? "[OK]" : "[BŁĄD]")}");
}

static void DisplayOptions(string[] options)
{
    for (int i = 0; i < options.Length; i++)
    {
        Console.WriteLine($"[{i + 1}] {options[i]}");
    }
}

static void HandleVoteChange(bool[,] votes, string[] editors,
    string[] topics, ref int actionPoints)
{
    if (actionPoints < ChangeVoteCost)
    {
        Console.WriteLine("Nie masz wystarczającej liczby punktów akcji.");
        return;
    }

    DisplayOptions(editors);
    int editorIndex = ReadIntInRange("Wybierz redaktora: ", 1, editors.Length) - 1;

    DisplayOptions(topics);
    int topicIndex = ReadIntInRange("Wybierz temat: ", 1, topics.Length) - 1;

    ToggleVote(votes, editorIndex, topicIndex);

    actionPoints -= ChangeVoteCost;

    DisplayChangedVote(votes, editors, topics, editorIndex, topicIndex);
}

static void HandlePublicationModeChange(
    ref int publicationMode, ref int actionPoints)
{
    if (actionPoints < ChangePublicationModeCost)
    {
        Console.WriteLine("Nie masz wystarczającej liczby punktów akcji.");
        return;
    }

    for (int mode = UnanimousMode; mode <= ConfirmedMode; mode++)
    {
        Console.WriteLine($"[{mode}] {GetPublicationModeName(mode)}");
    }

    int selectedMode = ReadIntInRange("Wybierz politykę: ",
        UnanimousMode, ConfirmedMode);

    if (selectedMode == publicationMode)
    {
        Console.WriteLine("Ta polityka jest już aktywna.");
        return;
    }

    publicationMode = selectedMode;
    actionPoints -= ChangePublicationModeCost;

    Console.WriteLine($"Nowa polityka: {GetPublicationModeName(publicationMode)}");
}

static string GetPublicationModeName(int publicationMode)
{
    switch (publicationMode)
    {
        case UnanimousMode:
            return "Jednomyślność";

        case MajorityMode:
            return "Większość";

        case ConfirmedMode:
            return "Potwierdzone informacje";

        default:
            return "Nieznana polityka";
    }
}

static void ResolveDay(bool[,] votes, bool[] confirmed,
    int publicationMode, ref int reputation)
{
    bool hasContent = HasContentToPublish(votes, confirmed, publicationMode);
    bool isLegallySafe = IsLegallySafe(votes, confirmed, publicationMode);
    bool isBudgetBalanced = IsBudgetBalanced(votes, confirmed, publicationMode);

    int reputationLoss = GetReputationLoss(
        hasContent, isLegallySafe, isBudgetBalanced);

    reputation -= reputationLoss;

    DisplayDayResolution(hasContent, isLegallySafe,
        isBudgetBalanced, reputationLoss, reputation);
}

static void DisplayDayResolution(bool hasContent, bool isLegallySafe,
    bool isBudgetBalanced, int reputationLoss, int reputation)
{
    Console.WriteLine("\n=== ROZLICZENIE DNIA ===");

    DisplayRulesStatus(hasContent, isLegallySafe, isBudgetBalanced);

    Console.WriteLine($"Utrata reputacji: {reputationLoss}");
    Console.WriteLine($"Aktualna reputacja: {reputation}");
}

static void DisplayGameEnding(int reputation, int publicationMode)
{
    Console.WriteLine("\n=== KONIEC GRY ===");

    if (reputation == 0)
    {
        Console.WriteLine("Porażka! Gazeta straciła reputację i została zamknięta.");
        return;
    }

    Console.WriteLine("Zwycięstwo!");
    Console.WriteLine($"Końcowa reputacja: {reputation}");

    switch (publicationMode)
    {
        case UnanimousMode:
            Console.WriteLine("Kurier Prawdy stał się gazetą opartą na zgodzie całej redakcji.");
            break;

        case MajorityMode:
            Console.WriteLine("Kurier Prawdy stał się gazetą demokratyczną, szanującą głos większości.");
            break;

        case ConfirmedMode:
            Console.WriteLine("Kurier Prawdy zasłynął z publikowania wyłącznie potwierdzonych informacji.");
            break;
    }
}