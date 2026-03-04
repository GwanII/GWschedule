using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GWschedule
{
    public partial class DetailView : UserControl
    {
        public event Action OnBackClicked;
        public event Action OnDataUpdated;

        private Dictionary<DateTime, List<TodoItem>> _scheduleData;
        private DateTime _selectedDate;

        public static TodoItem CopiedTodoItem = null; // 🟢 프로그램이 켜져 있는 동안 복사한 일정을 기억할 비밀 메모장

        public DetailView()
        {
            InitializeComponent();
            InitializeTimeCombos();
        }

        private void InitializeTimeCombos()
        {
            HourCombo.Items.Clear(); MinuteCombo.Items.Clear();
            HourCombo.Items.Add("--");
            for (int i = 0; i < 24; i++) HourCombo.Items.Add(i.ToString("D2"));
            MinuteCombo.Items.Add("--");
            for (int i = 0; i < 60; i += 10) MinuteCombo.Items.Add(i.ToString("D2"));
            HourCombo.SelectedIndex = 0; MinuteCombo.SelectedIndex = 0;
        }

        public void ShowDay(DateTime date, Dictionary<DateTime, List<TodoItem>> data)
        {
            _selectedDate = date;
            _scheduleData = data;
            SelectedDateText.Text = date.ToString("yyyy년 MM월 dd일");
            RefreshTodoList();
        }

        private void RefreshTodoList()
        {
            TodoList.Items.Clear();
            if (_scheduleData != null && _scheduleData.ContainsKey(_selectedDate))
                foreach (var item in _scheduleData[_selectedDate]) TodoList.Items.Add(item);
        }

        // 데이터가 변경될 때마다 화면을 갱신하고 MainWindow에 저장하라고 알림
        private void NotifyDataChanged()
        {
            RefreshTodoList();
            OnDataUpdated?.Invoke();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TodoInput.Text))
            {
                if (!_scheduleData.ContainsKey(_selectedDate)) _scheduleData[_selectedDate] = new List<TodoItem>();

                string h = HourCombo.Text; string m = MinuteCombo.Text;
                string fTime = "--:--";

                if (h != "--" && m != "--" && !string.IsNullOrEmpty(h) && !string.IsNullOrEmpty(m))
                {
                    if (h.Length == 1) h = "0" + h;
                    if (m.Length == 1) m = "0" + m;
                    fTime = $"{h}:{m}";
                }

                _scheduleData[_selectedDate].Add(new TodoItem { Title = TodoInput.Text, Time = fTime, Number = _scheduleData[_selectedDate].Count + 1 });
                _scheduleData[_selectedDate] = _scheduleData[_selectedDate].OrderBy(x => x.Time == "--:--" ? "99:99" : x.Time).ToList();

                for (int i = 0; i < _scheduleData[_selectedDate].Count; i++) _scheduleData[_selectedDate][i].Number = i + 1;

                TodoInput.Clear();
                NotifyDataChanged();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // 🟢 Button 대신 FrameworkElement를 사용하면 버튼과 우클릭 메뉴 양쪽에서 모두 작동합니다!
            if (sender is FrameworkElement element && element.Tag is TodoItem item)
            {
                TodoInput.Text = item.Title;
                if (item.Time != "--:--")
                {
                    string[] t = item.Time.Split(':');
                    HourCombo.Text = t[0]; MinuteCombo.Text = t[1];
                }
                _scheduleData[_selectedDate].Remove(item);
                NotifyDataChanged();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            System.Media.SystemSounds.Asterisk.Play();
            // 🟢 여기도 FrameworkElement로 변경!
            if (sender is FrameworkElement element && element.Tag is TodoItem item)
            {
                if (MessageBox.Show("삭제하시겠습니까?", "삭제", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _scheduleData[_selectedDate].Remove(item);
                    for (int i = 0; i < _scheduleData[_selectedDate].Count; i++) _scheduleData[_selectedDate][i].Number = i + 1;
                    NotifyDataChanged();
                }
            }
        }

        private void AlarmToggle_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is TodoItem item)
            {
                item.IsAlarmOn = !item.IsAlarmOn;
                NotifyDataChanged();
            }
        }

        private void CopyMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is TodoItem item)
            {
                // 윈도우 클립보드에도 텍스트로 저장 (메모장 같은 곳에 쓸 수 있도록)
                Clipboard.SetText($"[{item.Time}] {item.Title}");

                // 프로그램 내부 메모장(CopiedTodoItem)에 일정의 정보 통째로 복사
                CopiedTodoItem = new TodoItem
                {
                    Title = item.Title,
                    Time = item.Time,
                    IsDone = false, // 다른 날에 붙여넣을 땐 '완료 안 됨' 상태로 복사
                    IsAlarmOn = item.IsAlarmOn
                };

                MessageBox.Show($"'{item.Title}' 일정이 복사되었습니다.\n다른 날짜로 가서 [붙여넣기] 버튼을 눌러보세요!", "복사 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void PasteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // 복사해둔 일정이 없으면 경고창 띄우기
            if (CopiedTodoItem == null)
            {
                MessageBox.Show("복사된 일정이 없습니다.\n먼저 일정을 우클릭하여 '복사하기'를 눌러주세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 현재 날짜에 리스트가 없으면 새로 생성
            if (!_scheduleData.ContainsKey(_selectedDate))
                _scheduleData[_selectedDate] = new List<TodoItem>();

            // 복사해둔 일정을 바탕으로 완벽하게 똑같은 '새 일정' 생성
            TodoItem newItem = new TodoItem
            {
                Title = CopiedTodoItem.Title,
                Time = CopiedTodoItem.Time,
                IsDone = false,
                IsAlarmOn = CopiedTodoItem.IsAlarmOn,
                Number = _scheduleData[_selectedDate].Count + 1
            };

            // 리스트에 추가하고 시간순 정렬
            _scheduleData[_selectedDate].Add(newItem);
            _scheduleData[_selectedDate] = _scheduleData[_selectedDate].OrderBy(x => x.Time == "--:--" ? "99:99" : x.Time).ToList();

            // 번호 다시 매기기
            for (int i = 0; i < _scheduleData[_selectedDate].Count; i++)
                _scheduleData[_selectedDate][i].Number = i + 1;

            // 화면 갱신 및 파일 저장 알림
            NotifyDataChanged();
        }

        private void DeleteAllDayItems_Click(object sender, RoutedEventArgs e)
        {
            // 1. 이 날짜에 지울 데이터가 있는지 확인 (_selectedDate 사용)
            if (!_scheduleData.ContainsKey(_selectedDate) || _scheduleData[_selectedDate].Count == 0)
            {
                MessageBox.Show("삭제할 일정이 없습니다.", "알림", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 2. 진짜 지울 건지 한 번 더 확인! (안전제일)
            MessageBoxResult result = MessageBox.Show(
                "이 날짜의 모든 일정을 정말로 삭제하시겠습니까?",
                "전체 삭제",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // 3. 해당 날짜의 리스트를 깔끔하게 비워줍니다.
                _scheduleData[_selectedDate].Clear();

                // 4. 리스트 화면 다시 그리기 및 파일 저장 알림 (회원님의 맞춤형 함수 호출!)
                NotifyDataChanged();

                MessageBox.Show("모든 일정이 삭제되었습니다.", "삭제 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e) => NotifyDataChanged();
        private void BackToCalendar_Click(object sender, RoutedEventArgs e) => OnBackClicked?.Invoke();
    }
}