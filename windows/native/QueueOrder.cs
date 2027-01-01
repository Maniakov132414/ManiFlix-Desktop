using System.Windows.Controls;

namespace ManiFlix;

public partial class Shell
{
    // The visible queue is also the schedule used by Next and both AutoMix decks.
    // Only rank the unplayed tail. New or explicitly moved tracks keep their slots.
    readonly Dictionary<string, int> shuffledRanks = [];
    Button? shuffleButton, repeatButton;

    void ShuffleUpcoming()
    {
        shuffledRanks.Clear();
        int first = cursor + 1;
        if (first < 0 || first >= queue.Count - 1) return;
        for (int i = first; i < queue.Count; i++) shuffledRanks.TryAdd(queue[i].Id, i);
        var before = queue[first].Id;
        for (int i = queue.Count - 1; i > first; i--)
        {
            int j = Random.Shared.Next(first, i + 1);
            (queue[i], queue[j]) = (queue[j], queue[i]);
        }
        // A shuffle of two tracks should never appear to do nothing.
        if (queue[first].Id == before && shuffledRanks.Count > 1)
        {
            int j = queue.FindIndex(first + 1, e => e.Id != before);
            (queue[first], queue[j]) = (queue[j], queue[first]);
        }
    }

    void ChangeShuffle()
    {
        CancelMix();
        prefs.Shuffle = !prefs.Shuffle;
        if (prefs.Shuffle) ShuffleUpcoming();
        else
        {
            var slots = Enumerable.Range(cursor + 1, queue.Count - cursor - 1)
                .Where(i => shuffledRanks.ContainsKey(queue[i].Id)).ToArray();
            var restored = slots.Select(i => queue[i]).OrderBy(e => shuffledRanks[e.Id]).ToList();
            for (int i = 0; i < slots.Length; i++) queue[slots[i]] = restored[i];
            shuffledRanks.Clear();
        }
        prefs.Save();
        if (tab == Tab.Playing) RefreshSide();
    }

    void ChangeRepeat()
    {
        CancelMix(); prefs.Repeat = !prefs.Repeat; prefs.Save();
        if (tab == Tab.Playing) RefreshSide();
    }
}
