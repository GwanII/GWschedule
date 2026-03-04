using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GWschedule
{
    public partial class CalendarView : UserControl
    {
        private DateTime _currentMonth = new DateTime(2026, 3, 1);
        private Dictionary<DateTime, List<TodoItem>> _scheduleData;
        public static List<TodoItem> CopiedDayList = null; // 🟢 하루치 전체 일정을 기억할 메모장
        private DateTime _rightClickedDate; // 🟢 우클릭한 날짜가 언제인지 임시로 기억할 변수

        // 날짜가 클릭되었을 때 MainWindow에 알려주는 이벤트
        public event Action<DateTime> OnDaySelected;

        public CalendarView()
        {
            InitializeComponent();
        }

        public void UpdateCalendar(Dictionary<DateTime, List<TodoItem>> data)
        {
            _scheduleData = data;
            if (CalendarGrid == null) return;
            CalendarGrid.Children.Clear();
            MonthYearText.Text = _currentMonth.ToString("yyyy년 MM월");

            DateTime firstDay = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
            int startCol = (int)firstDay.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);

            for (int i = 0; i < startCol; i++)
                CalendarGrid.Children.Add(new Border { Background = Brushes.Transparent });

            Style btnStyle = TryFindResource("DateButtonStyle") as Style;

            for (int i = 1; i <= daysInMonth; i++)
            {
                DateTime date = new DateTime(_currentMonth.Year, _currentMonth.Month, i);
                var btn = new Button
                {
                    Tag = date,
                    Style = btnStyle,
                    Background = (date == DateTime.Today) ? new SolidColorBrush(Color.FromRgb(240, 248, 255)) : Brushes.White
                };

                var grid = new Grid();
                var txtDay = new TextBlock
                {
                    Text = i.ToString(),
                    FontSize = 13,
                    Margin = new Thickness(3, 2, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top
                };

                if (date == DateTime.Today)
                {
                    txtDay.FontWeight = FontWeights.ExtraBold;
                    txtDay.TextDecorations = TextDecorations.Underline;
                }

                if (date.DayOfWeek == DayOfWeek.Sunday) txtDay.Foreground = Brushes.Red;
                else if (date.DayOfWeek == DayOfWeek.Saturday) txtDay.Foreground = Brushes.Blue;
                else if (date == DateTime.Today) txtDay.Foreground = Brushes.Black;

                grid.Children.Add(txtDay);

                if (_scheduleData != null && _scheduleData.ContainsKey(date) && _scheduleData[date].Count > 0)
                {
                    var previewStack = new StackPanel { Margin = new Thickness(3, 18, 3, 2), VerticalAlignment = VerticalAlignment.Top };
                    var itemsToShow = _scheduleData[date].Take(5);
                    foreach (var item in itemsToShow)
                    {
                        previewStack.Children.Add(new TextBlock
                        {
                            Text = "· " + item.Title,
                            FontSize = 9,
                            Foreground = item.IsDone ? Brushes.LightGray : new SolidColorBrush(Color.FromRgb(150, 150, 150)),
                            TextTrimming = TextTrimming.CharacterEllipsis,
                            Margin = new Thickness(0, 0, 0, 1)
                        });
                    }
                    grid.Children.Add(previewStack);
                }

                btn.Content = grid;
                btn.Click += DayButton_Click;
                CalendarGrid.Children.Add(btn);
            }
        }

        private void DayButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DateTime date)
                OnDaySelected?.Invoke(date);
        }

        private void CalendarGrid_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 마우스가 클릭한 화면 안의 요소(글자, 빈공간 등)를 가져옵니다.
            DependencyObject dep = (DependencyObject)e.OriginalSource;

            // 위로 거슬러 올라가며 '달력 날짜 버튼(Button)'을 찾습니다.
            while (dep != null && !(dep is Button))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            // 날짜 버튼을 찾았고, 그 버튼의 Tag에 날짜(DateTime)가 있다면?
            if (dep is Button btn && btn.Tag is DateTime date)
            {
                _rightClickedDate = date;      // 1. 우클릭한 날짜를 프로그램이 기억합니다.
            }
        }

        private void CalendarCopyDay_Click(object sender, RoutedEventArgs e)
        {
            if (_scheduleData != null && _scheduleData.ContainsKey(_rightClickedDate) && _scheduleData[_rightClickedDate].Count > 0)
            {
                CopiedDayList = new List<TodoItem>(); // 메모장 펴기

                // 우클릭한 날짜의 일정을 하나하나 똑같이 베껴 적습니다.
                foreach (var item in _scheduleData[_rightClickedDate])
                {
                    CopiedDayList.Add(new TodoItem { Title = item.Title, Time = item.Time, IsDone = false, IsAlarmOn = item.IsAlarmOn });
                }

                MessageBox.Show($"[{_rightClickedDate:MM월 dd일}]의 모든 일정이 복사되었습니다!", "복사 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("이 날짜에는 복사할 일정이 없습니다.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CalendarPaste_Click(object sender, RoutedEventArgs e)
        {
            if (_scheduleData == null) return;

            // 이 날짜에 일정 리스트가 없으면 새로 만들어줍니다.
            if (!_scheduleData.ContainsKey(_rightClickedDate))
                _scheduleData[_rightClickedDate] = new List<TodoItem>();

            bool isPasted = false;

            // 복사해둔 하루치 일정이 있다면?
            if (CopiedDayList != null && CopiedDayList.Count > 0)
            {
                foreach (var item in CopiedDayList)
                {
                    _scheduleData[_rightClickedDate].Add(new TodoItem { Title = item.Title, Time = item.Time, IsDone = false, IsAlarmOn = item.IsAlarmOn });
                }
                isPasted = true;
            }

            if (isPasted)
            {
                // 시간을 기준으로 순서 예쁘게 정렬하기
                _scheduleData[_rightClickedDate] = _scheduleData[_rightClickedDate].OrderBy(x => x.Time == "--:--" ? "99:99" : x.Time).ToList();

                // 1. 달력 다시 그리기 (방금 붙여넣은 일정이 달력 미리보기에 뜨도록!)
                UpdateCalendar(_scheduleData);
                // 2. 오른쪽 리스트 화면도 갱신하라고 알려주기!
                OnDaySelected?.Invoke(_rightClickedDate);
            }
            else
            {
                MessageBox.Show("먼저 달력에서 일정을 복사해주세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ResetCalendar_Click(object sender, RoutedEventArgs e)
        {
            // 데이터가 이미 비어있는지 확인
            if (_scheduleData == null || _scheduleData.Count == 0)
            {
                MessageBox.Show("이미 캘린더에 일정이 없습니다.", "알림", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 앗, 실수로 눌렀을 수도 있으니 정말 삭제할 건지 한 번 더 물어보기!
            MessageBoxResult result = MessageBox.Show(
                "정말로 모든 일정을 초기화(전체 삭제)하시겠습니까?\n이 작업은 되돌릴 수 없습니다!",
                "캘린더 초기화",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // 1. 모든 데이터 싹 비우기
                _scheduleData.Clear();

                // 2. 달력 화면 다시 그려서 깨끗하게 만들기
                UpdateCalendar(_scheduleData);

                MessageBox.Show("모든 일정이 초기화되었습니다.\n(안전한 파일 저장을 위해 아무 날짜나 한 번 클릭해 주세요)",
                                "초기화 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void PrevMonth_Click(object sender, RoutedEventArgs e) { _currentMonth = _currentMonth.AddMonths(-1); UpdateCalendar(_scheduleData); }
        private void NextMonth_Click(object sender, RoutedEventArgs e) { _currentMonth = _currentMonth.AddMonths(1); UpdateCalendar(_scheduleData); }
    }
}