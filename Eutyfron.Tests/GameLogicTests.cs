using Xunit;

public class GameLogicTests
{

    [Theory]
    [InlineData(true, true, true, true, 4)]
    [InlineData(true, false, true, true, 3)]
    [InlineData(true, false, true, false, 2)]
    [InlineData(false, false, true, false, 1)]
    [InlineData(false, false, false, false, 0)]
    public void CountVotes_ReturnsCorrectNumberOfVotes(
    bool editor1, bool editor2, bool editor3,
    bool editor4, int expected)
    {
        bool[,] votes =
        {
        { editor1 },
        { editor2 },
        { editor3 },
        { editor4 }
    };

        int result = GameLogic.CountVotes(votes, 0);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(GameLogic.UnanimousMode, 4, false, true)]
    [InlineData(GameLogic.UnanimousMode, 3, true, false)]
    [InlineData(GameLogic.MajorityMode, 3, false, true)]
    [InlineData(GameLogic.MajorityMode, 2, true, false)]
    [InlineData(GameLogic.ConfirmedMode, 0, true, true)]
    [InlineData(GameLogic.ConfirmedMode, 4, false, false)]
    public void CanBePublished_ReturnsCorrectDecision(
    int publicationMode, int voteCount,
    bool isConfirmed, bool expected)
    {
        bool[,] votes = new bool[4, 1];

        for (int i = 0; i < voteCount; i++)
        {
            votes[i, 0] = true;
        }

        bool[] confirmed = { isConfirmed };

        bool result = GameLogic.CanBePublished(
            votes, confirmed, 0, publicationMode);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void HasContentToPublish_ReturnsCorrectResult(
    bool firstTopic, bool secondTopic, bool expected)
    {
        bool[,] votes = new bool[4, 2];
        bool[] confirmed = { firstTopic, secondTopic };

        bool result = GameLogic.HasContentToPublish(
            votes, confirmed, GameLogic.ConfirmedMode);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void IsLegallySafe_ReturnsCorrectResult(
        bool isConfirmed, bool lawyerAgrees, bool expected)
    {
        bool[,] votes =
        {
        { true },
        { true },
        { lawyerAgrees },
        { true }
    };

        bool[] confirmed = { isConfirmed };

        bool result = GameLogic.IsLegallySafe(
            votes, confirmed, GameLogic.MajorityMode);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void IsBudgetBalanced_ReturnsCorrectResult(
    bool isConfirmed, bool publisherAgrees, bool expected)
    {
        bool[,] votes =
        {
        { false },
        { publisherAgrees },
        { false },
        { false }
    };

        bool[] confirmed = { isConfirmed };

        bool result = GameLogic.IsBudgetBalanced(
            votes, confirmed, GameLogic.ConfirmedMode);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void IsLegallySafe_ChecksAllPublishedTopics(
    bool secondTopicConfirmed, bool expected)
    {
        bool[,] votes =
        {
        { true, true },
        { true, true },
        { true, false },
        { true, true }
    };

        bool[] confirmed = { true, secondTopicConfirmed };

        bool result = GameLogic.IsLegallySafe(
            votes, confirmed, GameLogic.MajorityMode);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsLegallySafe_IgnoresUnpublishedTopics()
    {
        bool[,] votes =
        {
        { true, true },
        { true, false },
        { true, false },
        { true, false }
    };

        bool[] confirmed = { true, false };

        bool result = GameLogic.IsLegallySafe(
            votes, confirmed, GameLogic.MajorityMode);

        Assert.True(result);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void IsBudgetBalanced_ChecksAllPublishedTopics(
    bool publisherAgrees, bool expected)
    {
        bool[,] votes =
        {
        { true, true },
        { false, publisherAgrees },
        { true, true },
        { true, true }
    };

        bool[] confirmed = { true, true };

        bool result = GameLogic.IsBudgetBalanced(
            votes, confirmed, GameLogic.ConfirmedMode);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsLegallySafe_ReturnsTrueWhenNothingIsPublished()
    {
        bool[,] votes = new bool[4, 2];
        bool[] confirmed = { false, false };

        bool result = GameLogic.IsLegallySafe(
            votes, confirmed, GameLogic.MajorityMode);

        Assert.True(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ChangeRandomConfirmation_PreservesLastConfirmedTopic(
    int confirmedTopicIndex)
    {
        bool[] confirmed = new bool[4];
        confirmed[confirmedTopicIndex] = true;

        int changedTopicIndex = GameLogic.ChangeRandomConfirmation(confirmed);

        Assert.True(confirmed[confirmedTopicIndex]);
        Assert.NotEqual(confirmedTopicIndex, changedTopicIndex);
        Assert.True(confirmed[changedTopicIndex]);
    }

    [Fact]
    public void ChangeTwoRandomVotes_ChangesVotesOfDifferentEditors()
    {
        bool[,] votes = new bool[4, 4];

        var changedVotes = GameLogic.ChangeTwoRandomVotes(votes);

        Assert.Equal(2, changedVotes.Length);
        Assert.NotEqual(
            changedVotes[0].editorIndex,
            changedVotes[1].editorIndex);
    }
    [Theory]
    [InlineData(true, true, true, 0)]
    [InlineData(true, true, false, 1)]
    [InlineData(true, false, true, 1)]
    [InlineData(false, true, true, 1)]
    [InlineData(true, false, false, 1)]
    [InlineData(false, true, false, 1)]
    [InlineData(false, false, true, 1)]
    [InlineData(false, false, false, 1)]
    public void GetReputationLoss_ReturnsCorrectPenalty(
        bool hasContent, bool isLegallySafe,
        bool isBudgetBalanced, int expected)
    {
        int result = GameLogic.GetReputationLoss(
            hasContent, isLegallySafe, isBudgetBalanced);

        Assert.Equal(expected, result);
    }

}