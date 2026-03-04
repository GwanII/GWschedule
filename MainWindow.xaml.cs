using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;

namespace GWschedule
{
    public partial class MainWindow : Window
    {
        private Dictionary<DateTime, List<TodoItem>> _scheduleData;
        private AlarmService _alarmService = new AlarmService();
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                // 1. 데이터 불러오기
                _scheduleData = StorageService.Load();

                // 2. 이벤트 연결 (조각 파일들이 메인에게 요청하는 작업들)
                CalendarControl.OnDaySelected += (selectedDate) =>
                {
                    DetailControl.ShowDay(selectedDate, _scheduleData);
                    CalendarControl.Visibility = Visibility.Collapsed;
                    DetailControl.Visibility = Visibility.Visible;
                };

                DetailControl.OnBackClicked += () =>
                {
                    DetailControl.Visibility = Visibility.Collapsed;
                    CalendarControl.Visibility = Visibility.Visible;
                    CalendarControl.UpdateCalendar(_scheduleData); // 달력 다시 그리기
                };

                DetailControl.OnDataUpdated += () =>
                {
                    StorageService.Save(_scheduleData); // 파일 저장
                    CalendarControl.UpdateCalendar(_scheduleData); // 달력 미리보기 갱신
                };

                // 3. 초기 달력 그리기
                CalendarControl.UpdateCalendar(_scheduleData);

                // 4. 시계 및 알람 타이머 (1초 간격)
                _timer = new DispatcherTimer();
                _timer.Interval = TimeSpan.FromSeconds(1);
                _timer.Tick += (s, e) =>
                {
                    // DetailControl 안에 있는 시계 텍스트 업데이트
                    DetailControl.DigitalClockText.Text = DateTime.Now.ToString("HH:mm:ss");
                    _alarmService.CheckAndNotify(_scheduleData);
                };
                _timer.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine("초기화 에러: " + ex.Message);
            }
        }
    }
}