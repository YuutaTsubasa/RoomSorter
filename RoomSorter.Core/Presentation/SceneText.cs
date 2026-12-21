namespace RoomSorter.Core.Presentation;

public static class SceneText
{
    public const string TITLE = "整理房間";
    public const string CLEARED = "整理完成！";
    public const string NEXT = "點一下，前往下一個房間";
    public const string BASKET = "暫存籃：還沒有箱子的東西先放這裡，箱子來了會自己飛過去";
    public const string DONE_MARK = "✓";
    private const string HEADER_FORMAT = "{0} · {1}";
    private const string REMAINING_FORMAT = "還剩 {0} 件";
    private const string FILL_FORMAT = "{0} / {1}";

    public static string Header(string levelName) => string.Format(HEADER_FORMAT, TITLE, levelName);

    public static string Remaining(int count) => string.Format(REMAINING_FORMAT, count);

    public static string Fill(int count, int capacity) => string.Format(FILL_FORMAT, count, capacity);
}
