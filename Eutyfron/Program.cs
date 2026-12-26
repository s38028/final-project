const int TotalDays = 5;
const int InitialReputation = 3;
const int ActionPointsPerDay = 2;

const int ChangeVoteCost = 1;
const int ChangePublicationModeCost = 2;

const int UnanimousMode = 1;
const int MajorityMode = 2;
const int ConfirmedMode = 3;

const int PublisherIndex = 1;
const int LawyerIndex = 2;

const int SingleVoteEvent = 0;
const int DoubleVoteEvent = 1;
const int ConfirmationEvent = 2;
const int EventTypeCount = 3;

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

static int CountVotes(bool[,] votes, int topicIndex)
{
    int count = 0;

    for (int editorIndex = 0; editorIndex < votes.GetLength(0); editorIndex++)
    {
        if (votes[editorIndex, topicIndex])
        {
            count++;
        }
    }

    return count;
}

static bool CanBePublished(bool[,] votes, bool[] confirmed, int topicIndex, int publicationMode)
{
    switch (publicationMode)
    {
        case UnanimousMode:
            return CountVotes(votes, topicIndex) == votes.GetLength(0);

        case MajorityMode:
            return CountVotes(votes, topicIndex) > votes.GetLength(0) / 2;

        case ConfirmedMode:
            return confirmed[topicIndex];

        default:
            return false;
    }
}

static bool HasContentToPublish(bool[,] votes, bool[] confirmed, int publicationMode)
{
    for (int topicIndex = 0; topicIndex < votes.GetLength(1); topicIndex++)
    {
        if (CanBePublished(votes, confirmed, topicIndex, publicationMode))
        {
            return true;
        }
    }

    return false;
}

static bool IsLegallySafe(bool[,] votes, bool[] confirmed, int publicationMode)
{
    for (int topicIndex = 0; topicIndex < votes.GetLength(1); topicIndex++)
    {
        if (CanBePublished(votes, confirmed, topicIndex, publicationMode))
        {
            if (!confirmed[topicIndex] && !votes[LawyerIndex, topicIndex])
            {
                return false;
            }
        }
    }

    return true;
}

static bool IsBudgetBalanced(bool[,] votes, bool[] confirmed, int publicationMode)
{
    for (int topicIndex = 0; topicIndex < votes.GetLength(1); topicIndex++)
    {
        if (CanBePublished(votes, confirmed, topicIndex, publicationMode)
            && votes[PublisherIndex, topicIndex])
        {
            return true;
        }
    }

    return false;
}

static (int editorIndex, int topicIndex) ChangeRandomVote(bool[,] votes)
{
    var position = GetRandomVotePosition(votes);

    ToggleVote(votes, position.editorIndex, position.topicIndex);

    return position;
}

static (int editorIndex, int topicIndex) GetRandomVotePosition(bool[,] votes)
{
    return (
        Random.Shared.Next(votes.GetLength(0)),
        Random.Shared.Next(votes.GetLength(1))
    );
}

static void ToggleVote(bool[,] votes, int editorIndex, int topicIndex)
{
    votes[editorIndex, topicIndex] = !votes[editorIndex, topicIndex];
}

static (int editorIndex, int topicIndex)[] ChangeTwoRandomVotes(bool[,] votes)
{
    var firstPosition = GetRandomVotePosition(votes);
    var secondPosition = GetRandomVotePosition(votes);

    while (firstPosition == secondPosition)
    {
        secondPosition = GetRandomVotePosition(votes);
    }

    ToggleVote(votes, firstPosition.editorIndex, firstPosition.topicIndex);
    ToggleVote(votes, secondPosition.editorIndex, secondPosition.topicIndex);

    return new[] { firstPosition, secondPosition };
}

static int CountConfirmedTopics(bool[] confirmed)
{
    int count = 0;

    foreach (bool status in confirmed)
    {
        if (status)
        {
            count++;
        }
    }

    return count;
}

static int ChangeRandomConfirmation(bool[] confirmed)
{
    int confirmedCount = CountConfirmedTopics(confirmed);
    int topicIndex = Random.Shared.Next(confirmed.Length);

    while (confirmedCount == 1 && confirmed[topicIndex])
    {
        topicIndex = Random.Shared.Next(confirmed.Length);
    }

    confirmed[topicIndex] = !confirmed[topicIndex];

    return topicIndex;
}

static (int eventType, (int editorIndex, int topicIndex)[] changedVotes,
    int changedTopicIndex) ApplyRandomEvent(bool[,] votes, bool[] confirmed)
{
    int eventType = Random.Shared.Next(EventTypeCount);

    switch (eventType)
    {
        case SingleVoteEvent:
            return (eventType, new[] { ChangeRandomVote(votes) }, -1);

        case DoubleVoteEvent:
            return (eventType, ChangeTwoRandomVotes(votes), -1);

        case ConfirmationEvent:
            return (eventType, Array.Empty<(int, int)>(),
                ChangeRandomConfirmation(confirmed));

        default:
            throw new InvalidOperationException("Unknown event type.");
    }
}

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