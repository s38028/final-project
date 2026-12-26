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