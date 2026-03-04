using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows;

namespace GWschedule
{
    public class AlarmService
    {
        private List<string> _notifiedItems = new List<string>();

        public void CheckAndNotify(Dictionary<DateTime, List<TodoItem>> scheduleData)
        {
            DateTime now = DateTime.Now;
            string currentTime = now.ToString("HH:mm");
            DateTime today = now.Date;

            if (scheduleData.ContainsKey(today))
            {
                foreach (var item in scheduleData[today].ToList())
                {
                    if (item.Time != "--:--" && !item.IsDone && item.IsAlarmOn && item.Time == currentTime)
                    {
                        string alarmId = $"{today:yyyyMMdd}_{item.Time}_{item.Title}";
                        if (!_notifiedItems.Contains(alarmId))
                        {
                            _notifiedItems.Add(alarmId);
                            PlaySound();
                            MessageBox.Show($"[알람] {item.Time} 일정이 있습니다!\n내용: {item.Title}", "일정 알림");
                        }
                    }
                }
            }
        }

        private void PlaySound()
        {
            try 
            {
                // 리소스 파일이 있는지 확인하고 있으면 재생, 없으면 기본 비프음
                var resourceUri = new Uri("pack://application:,,,/alarm.wav", UriKind.RelativeOrAbsolute);
                var info = Application.GetResourceStream(resourceUri);
                if (info != null) 
                {
                    using (var s = info.Stream) { new SoundPlayer(s).Play(); }
                } 
                else { SystemSounds.Beep.Play(); }
            } 
            catch 
            { 
                // 어떤 에러가 나도 프로그램이 꺼지지 않게 기본음 재생
                SystemSounds.Beep.Play(); 
            }
        }
    }
}