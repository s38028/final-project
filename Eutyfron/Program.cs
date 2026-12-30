using static GameLogic;

const int TotalDays = 5;
const int InitialReputation = 3;
const int ActionPointsPerDay = 2;

const int ChangeVoteCost = 1;
const int ChangePublicationModeCost = 2;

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