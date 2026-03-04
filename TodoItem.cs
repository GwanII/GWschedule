using System;

namespace GWschedule
{
    public class TodoItem
    {
        public string Title { get; set; }
        public string Time { get; set; }
        public bool IsDone { get; set; }
        public bool IsAlarmOn { get; set; } = true;
        public int Number { get; set; }

        // [변경 전과 동일] 번호가 맨 앞으로 오는 형식: "1. [14:30] 제목"
        public string DisplayName => (string.IsNullOrEmpty(Time) || Time == "--:--") 
            ? $"{Number}. {Title}" 
            : $"{Number}. [{Time}] {Title}";

        public string AlarmIcon => IsAlarmOn ? "🔔" : "🔕";
    }
}