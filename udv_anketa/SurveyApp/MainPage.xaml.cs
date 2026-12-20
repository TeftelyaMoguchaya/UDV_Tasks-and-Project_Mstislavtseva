using System;
using Microsoft.Maui.Controls;

namespace SurveyApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnShowResultClicked(object sender, EventArgs e)
    {
        ResultLabel.IsVisible = true;

        // Проверка двух обязательных полей.
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            ResultLabel.Text = "Введите имя.";
            return;
        }

        if (!int.TryParse(AgeEntry.Text, out int age) || age < 1 || age > 120)
        {
            ResultLabel.Text = "Введите корректный возраст от 1 до 120.";
            return;
        }

        string season = SeasonPicker.SelectedItem?.ToString() ?? "Не выбрано";

        string rest = HomeRadio.IsChecked ? HomeRadio.Value.ToString() :
                      ParkRadio.IsChecked ? ParkRadio.Value.ToString() :
                      TravelRadio.IsChecked ? TravelRadio.Value.ToString() :
                      "Не выбрано";

        string hobbies = "";
        if (MusicCheck.IsChecked) hobbies += "Музыка ";
        if (MovieCheck.IsChecked) hobbies += "Фильмы";
        if (hobbies == "") hobbies = "Не выбраны";

        string comment = CommentSwitch.IsToggled &&
                         !string.IsNullOrWhiteSpace(CommentEditor.Text)
                         ? CommentEditor.Text : "Нет";

        // Вывод всех ответов анкеты одного человека.
        ResultLabel.Text =
            $"Имя: {NameEntry.Text}\n" +
            $"Возраст: {age}\n" +
            $"Любимое время года: {season}\n" +
            $"Место отдыха: {rest}\n" +
            $"Увлечения: {hobbies}\n" +
            $"Дата: {SurveyDate.Date:dd.MM.yyyy}\n" +
            $"Свободных часов в день: {HoursStepper.Value:0}\n" +
            $"Добавить комментарий: {(CommentSwitch.IsToggled ? "Да" : "Нет")}\n" +
            $"Комментарий: {comment}";
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        // Возврат всех элементов в исходное состояние.
        NameEntry.Text = "";
        AgeEntry.Text = "";
        SeasonPicker.SelectedIndex = -1;
        HomeRadio.IsChecked = true;
        ParkRadio.IsChecked = false;
        TravelRadio.IsChecked = false;
        MusicCheck.IsChecked = false;
        MovieCheck.IsChecked = false;
        SurveyDate.Date = new DateTime(2026, 12, 20);
        HoursStepper.Value = 2;
        CommentSwitch.IsToggled = false;
        CommentEditor.Text = "";
        ResultLabel.Text = "";
        ResultLabel.IsVisible = false;
    }
}
