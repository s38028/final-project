public static class GameLogic
{

    public const int UnanimousMode = 1;
    public const int MajorityMode = 2;
    public const int ConfirmedMode = 3;
    public const int SingleVoteEvent = 0;
    public const int DoubleVoteEvent = 1;
    public const int ConfirmationEvent = 2;

    const int PublisherIndex = 1;
    const int LawyerIndex = 2;
    const int EventTypeCount = 3;
    const int BrokenRulesReputationCost = 1;


    public static int CountVotes(bool[,] votes, int topicIndex)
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

    public static bool CanBePublished(bool[,] votes, bool[] confirmed, int topicIndex, int publicationMode)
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

    public static bool HasContentToPublish(bool[,] votes, bool[] confirmed, int publicationMode)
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

    public static bool IsLegallySafe(bool[,] votes, bool[] confirmed, int publicationMode)
    {
        for (int topicIndex = 0; topicIndex < votes.GetLength(1); topicIndex++)
        {
            bool isPublished = CanBePublished(votes, confirmed, topicIndex, publicationMode);
            bool isSafe = confirmed[topicIndex] || votes[LawyerIndex, topicIndex];

            if (isPublished && !isSafe)
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsBudgetBalanced(bool[,] votes, bool[] confirmed, int publicationMode)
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

    public static void ToggleVote(bool[,] votes, int editorIndex, int topicIndex)
    {
        votes[editorIndex, topicIndex] = !votes[editorIndex, topicIndex];
    }

    public static (int editorIndex, int topicIndex)[] ChangeTwoRandomVotes(bool[,] votes)
    {
        var firstPosition = GetRandomVotePosition(votes);
        var secondPosition = GetRandomVotePosition(votes);

        while (firstPosition.editorIndex == secondPosition.editorIndex)
        {
            secondPosition = GetRandomVotePosition(votes);
        }

        ToggleVote(votes, firstPosition.editorIndex, firstPosition.topicIndex);
        ToggleVote(votes, secondPosition.editorIndex, secondPosition.topicIndex);

        return new[] { firstPosition, secondPosition };
    }

    public static int ChangeRandomConfirmation(bool[] confirmed)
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

    public static (int eventType, (int editorIndex, int topicIndex)[] changedVotes,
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

    public static int GetReputationLoss(
    bool hasContent, bool isLegallySafe, bool isBudgetBalanced)
    {
        if (!hasContent || !isLegallySafe || !isBudgetBalanced)
        {
            return BrokenRulesReputationCost;
        }

        return 0;
    }
}
