using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using BankManagementWpf.Models;
using BankManagementWpf.Services;

namespace BankManagementWpf;

/// <summary>
/// Головне вікно графічного інтерфейсу системи управління банківськими рахунками.
/// Забезпечує взаємодію користувача з рахунками, LINQ-пошук, експорт виписок у файл та перемикання тем оформлення.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Сервісний об'єкт банку, що керує рахунками та фінансовими операціями.
    /// </summary>
    private readonly Bank _bank;

    /// <summary>
    /// Узагальнений репозиторій для асинхронного збереження та завантаження рахунків у форматі JSON.
    /// </summary>
    private readonly IRepository<Account> _repository;

    /// <summary>
    /// Ініціалізує компоненти вікна, налаштовує JSON-репозиторій, банк та підписується на події.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        _repository = new JsonAccountRepository();
        _bank = new Bank("Universal Bank", "UNIVUA2X");

        // Підписка на події банку
        _bank.AccountOpened += (s, acc) => RefreshAccountsList();
        _bank.AccountClosed += (s, msg) => RefreshAccountsList();
        _bank.FundsTransferred += (s, msg) =>
            MessageBox.Show(msg, "Міжбанківський переказ", MessageBoxButton.OK, MessageBoxImage.Information);

        this.Title = "Bank System v2.0 — Система Управління Рахунками";
        Loaded += MainWindow_Loaded;
    }

    /// <summary>
    /// Обробник події завантаження вікна, який ініціює асинхронне зчитування збережених рахунків.
    /// </summary>
    /// <param name="sender">Джерело події.</param>
    /// <param name="e">Аргументи події маршрутизації.</param>
    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadDataAsync();
    }

    /// <summary>
    /// Асинхронно завантажує рахунки з JSON-файлу або створює тестові рахунки при першому запуску.
    /// </summary>
    /// <returns>Асинхронне завдання <see cref="Task"/>.</returns>
    private async Task LoadDataAsync()
    {
        var savedAccounts = await _repository.LoadAllAsync();

        if (savedAccounts.Count == 0)
        {
            var acc1 = new SavingsAccount("UA111222333", "Дмитро Красніков", 1000m, 5.0m);
            var acc2 = new SavingsAccount("UA444555666", "Леола Бершанська", 500m, 3.5m);

            SubscribeToAccountEvents(acc1);
            SubscribeToAccountEvents(acc2);

            _bank.OpenAccount(acc1);
            _bank.OpenAccount(acc2);
            await _repository.SaveAllAsync(_bank.Accounts);
        }
        else
        {
            foreach (var acc in savedAccounts)
            {
                SubscribeToAccountEvents(acc);
                _bank.OpenAccount(acc);
            }
        }

        RefreshAccountsList();
    }

    /// <summary>
    /// Підписується на подію <see cref="INotifiable.NotificationOccurred"/> вказаного рахунку для відображення сповіщень в UI.
    /// </summary>
    /// <param name="account">Банківський рахунок, на події якого здійснюється підписка.</param>
    private void SubscribeToAccountEvents(Account account)
    {
        account.NotificationOccurred += (sender, message) =>
            MessageBox.Show(message, "Сповіщення рахунку", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>
    /// Оновлює список рахунків у графічному інтерфейсі та перераховує загальний капітал банку.
    /// </summary>
    /// <param name="filteredList">Необов'язкова відфільтрована колекція рахунків для відображення.</param>
    private void RefreshAccountsList(IEnumerable<Account>? filteredList = null)
    {
        var listToShow = filteredList?.ToList() ?? _bank.Accounts;

        AccountsListBox.ItemsSource = null;
        AccountsListBox.ItemsSource = listToShow;

        TotalCapitalText.Text = $" | Капітал банку: {_bank.TotalBankCapital:F2} UAH";

        if (listToShow.Count > 0)
        {
            AccountsListBox.SelectedIndex = 0;
        }
        else
        {
            AccountDetailsTitleText.Text = "Оберіть або створіть рахунок";
            BalanceText.Text = "Баланс: 0.00 UAH";
            TransactionsListBox.ItemsSource = null;
        }
    }

    /// <summary>
    /// Фільтрує список рахунків за ПІБ власника або номером рахунку за допомогою LINQ при зміні тексту пошуку.
    /// </summary>
    /// <param name="sender">Поле пошуку <see cref="TextBox"/>.</param>
    /// <param name="e">Аргументи події зміни тексту.</param>
    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        string query = SearchTextBox.Text.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(query))
        {
            RefreshAccountsList();
        }
        else
        {
            var filtered = _bank.Accounts
                .Where(a => a.OwnerName.ToLower().Contains(query) || a.AccountNumber.ToLower().Contains(query));

            RefreshAccountsList(filtered);
        }
    }

    /// <summary>
    /// Перевіряє коректність введеної грошової суми в реальному часі та керує доступністю кнопок операцій.
    /// </summary>
    /// <param name="sender">Поле введення суми <see cref="TextBox"/>.</param>
    /// <param name="e">Аргументи події зміни тексту.</param>
    private void AmountTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        bool isValidAmount = decimal.TryParse(AmountTextBox.Text, out decimal amount) && amount > 0;

        DepositButton.IsEnabled = isValidAmount;
        WithdrawButton.IsEnabled = isValidAmount;
        TransferButton.IsEnabled = isValidAmount;

        if (string.IsNullOrWhiteSpace(AmountTextBox.Text))
        {
            ValidationHintText.Text = "Введіть додатне число для активації кнопок";
            ValidationHintText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E67E22"));
        }
        else if (!isValidAmount)
        {
            ValidationHintText.Text = "❌ Некоректна сума! Введіть число більше 0";
            ValidationHintText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C"));
        }
        else
        {
            ValidationHintText.Text = "✅ Сума коректна";
            ValidationHintText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60"));
        }
    }

    /// <summary>
    /// Обробник зміни вибраного рахунку у списку для оновлення панелі деталей та історії транзакцій.
    /// </summary>
    /// <param name="sender">Список рахунків <see cref="ListBox"/>.</param>
    /// <param name="e">Аргументи події зміни вибору.</param>
    private void AccountsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateSelectedAccountDetails();
    }

    /// <summary>
    /// Оновлює відображення балансу, заголовка та списку транзакцій для поточного вибраного рахунку.
    /// </summary>
    private void UpdateSelectedAccountDetails()
    {
        if (AccountsListBox.SelectedItem is Account selectedAccount)
        {
            AccountDetailsTitleText.Text = $"{selectedAccount.OwnerName} ({selectedAccount.AccountNumber})";
            BalanceText.Text = $"Баланс: {selectedAccount.Balance:F2} UAH";

            TransactionsListBox.ItemsSource = null;
            TransactionsListBox.ItemsSource = selectedAccount.GetTransactionHistory();
        }
        TotalCapitalText.Text = $" | Капітал банку: {_bank.TotalBankCapital:F2} UAH";
    }

    /// <summary>
    /// Виконує поповнення вибраного рахунку та асинхронно зберігає оновлений стан у JSON-сховище.
    /// </summary>
    /// <param name="sender">Кнопка поповнення.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void DepositButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (AccountsListBox.SelectedItem is Account selectedAccount && decimal.TryParse(AmountTextBox.Text, out decimal amount))
            {
                string desc = string.IsNullOrWhiteSpace(TargetOrDescriptionTextBox.Text) ? "Поповнення через UI" : TargetOrDescriptionTextBox.Text;

                if (selectedAccount.Deposit(amount, desc))
                {
                    await _repository.SaveAllAsync(_bank.Accounts);
                    UpdateSelectedAccountDetails();
                    AmountTextBox.Clear();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Виконує зняття коштів із вибраного рахунку та асинхронно зберігає зміни у JSON-сховище.
    /// </summary>
    /// <param name="sender">Кнопка зняття коштів.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void WithdrawButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (AccountsListBox.SelectedItem is Account selectedAccount && decimal.TryParse(AmountTextBox.Text, out decimal amount))
            {
                string desc = string.IsNullOrWhiteSpace(TargetOrDescriptionTextBox.Text) ? "Зняття через UI" : TargetOrDescriptionTextBox.Text;

                if (selectedAccount.Withdraw(amount, desc))
                {
                    await _repository.SaveAllAsync(_bank.Accounts);
                    UpdateSelectedAccountDetails();
                    AmountTextBox.Clear();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Здійснює переказ коштів із поточного вибраного рахунку на рахунок отримувача за вказаним номером.
    /// </summary>
    /// <param name="sender">Кнопка переказу коштів.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void TransferButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (AccountsListBox.SelectedItem is Account sourceAccount && decimal.TryParse(AmountTextBox.Text, out decimal amount))
            {
                string targetAccNum = TargetOrDescriptionTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(targetAccNum))
                {
                    MessageBox.Show("Вкажіть номер рахунку отримувача!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = _bank.TransferFunds(sourceAccount.AccountNumber, targetAccNum, amount);
                if (result.IsSuccess)
                {
                    await _repository.SaveAllAsync(_bank.Accounts);
                    UpdateSelectedAccountDetails();
                    AmountTextBox.Clear();
                    TargetOrDescriptionTextBox.Clear();
                }
                else
                {
                    MessageBox.Show(result.Message, "Помилка переказу", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка переказу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Створює новий ощадний рахунок на основі введених у формі даних та зберігає його у репозиторій.
    /// </summary>
    /// <param name="sender">Кнопка створення рахунку.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void CreateAccountButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string owner = NewOwnerTextBox.Text.Trim();
            string accNumber = NewAccNumberTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(accNumber))
            {
                MessageBox.Show("Заповніть ПІБ власника та номер рахунку!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(NewInitialBalanceTextBox.Text, out decimal initialBalance) || initialBalance < 0)
            {
                MessageBox.Show("Стартовий баланс має бути невід'ємним числом!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newAccount = new SavingsAccount(accNumber, owner, initialBalance, 4.5m);
            SubscribeToAccountEvents(newAccount);

            var result = _bank.OpenAccount(newAccount);
            if (result.IsSuccess)
            {
                await _repository.SaveAllAsync(_bank.Accounts);
                AccountsListBox.SelectedItem = newAccount;

                NewOwnerTextBox.Clear();
                NewAccNumberTextBox.Clear();
                NewInitialBalanceTextBox.Text = "500";
                MessageBox.Show(result.Message, "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(result.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка створення рахунку: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Закриває та видаляє поточний вибраний рахунок після підтвердження користувачем та зберігає зміни у JSON-сховище.
    /// </summary>
    /// <param name="sender">Кнопка видалення рахунку.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void DeleteAccountButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (AccountsListBox.SelectedItem is not Account selectedAccount)
            {
                MessageBox.Show("Спочатку оберіть рахунок зі списку!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Ви дійсно хочете закрити та видалити рахунок {selectedAccount.AccountNumber} ({selectedAccount.OwnerName})?",
                "Підтвердження видалення",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            var result = _bank.CloseAccount(selectedAccount.AccountNumber);
            if (result.IsSuccess)
            {
                await _repository.SaveAllAsync(_bank.Accounts);
                MessageBox.Show(result.Message, "Рахунок закрито", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(result.Message, "Неможливо видалити рахунок", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка видалення рахунку: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Експортує історію транзакцій вибраного рахунку у файл формату CSV або TXT через діалог збереження файлу.
    /// </summary>
    /// <param name="sender">Кнопка експорту виписки.</param>
    /// <param name="e">Аргументи події натискання.</param>
    private async void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (AccountsListBox.SelectedItem is not Account selectedAccount)
            {
                MessageBox.Show("Спочатку оберіть рахунок зі списку!", "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new SaveFileDialog
            {
                FileName = $"Statement_{selectedAccount.AccountNumber}_{DateTime.Now:yyyyMMdd}",
                DefaultExt = ".csv",
                Filter = "CSV таблиця (*.csv)|*.csv|Текстовий файл (*.txt)|*.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                var lines = new List<string>
                {
                    $"Виписка за рахунком: {selectedAccount.AccountNumber} | Власник: {selectedAccount.OwnerName}",
                    $"Поточний баланс: {selectedAccount.Balance:F2} UAH",
                    "Дата та час;Тип операції;Сума;Опис;Статус"
                };

                foreach (var t in selectedAccount.GetTransactionHistory())
                {
                    lines.Add($"{t.Timestamp:yyyy-MM-dd HH:mm};{t.Type};{t.Amount};{t.Description};{(t.IsSuccessful ? "Успішно" : "Помилка")}");
                }

                await File.WriteAllLinesAsync(dialog.FileName, lines, Encoding.UTF8);
                MessageBox.Show("Виписку успішно збережено!", "Експорт завершено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Помилка експорту: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Перемикає колірну палітру інтерфейсу між світлою та темною темами оформлення.
    /// </summary>
    /// <param name="sender">Прапорець вибору теми <see cref="CheckBox"/>.</param>
    /// <param name="e">Аргументи події зміни стану.</param>
    private void ThemeCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        bool isDark = DarkThemeCheckBox.IsChecked == true;

        var windowBg = (Color)ColorConverter.ConvertFromString(isDark ? "#1E1E2E" : "#F4F6F9");
        var cardBg = (Color)ColorConverter.ConvertFromString(isDark ? "#2A2A3C" : "#FFFFFF");
        var textColor = (Color)ColorConverter.ConvertFromString(isDark ? "#ECF0F1" : "#2C3E50");
        var subTextColor = (Color)ColorConverter.ConvertFromString(isDark ? "#BDC3C7" : "#34495E");

        RootWindow.Background = new SolidColorBrush(windowBg);
        LeftCardBorder.Background = new SolidColorBrush(cardBg);
        RightCardBorder.Background = new SolidColorBrush(cardBg);

        var textBrush = new SolidColorBrush(textColor);
        var subTextBrush = new SolidColorBrush(subTextColor);

        HeaderTitleText.Foreground = textBrush;
        DarkThemeCheckBox.Foreground = textBrush;
        AccountsLabel.Foreground = textBrush;
        OperationsLabel.Foreground = textBrush;
        NewAccountLabel.Foreground = textBrush;
        AccountDetailsTitleText.Foreground = textBrush;

        SearchLabel.Foreground = subTextBrush;
        AmountLabel.Foreground = subTextBrush;
        DescLabel.Foreground = subTextBrush;
        NewOwnerLabel.Foreground = subTextBrush;
        NewNumberLabel.Foreground = subTextBrush;
        NewBalanceLabel.Foreground = subTextBrush;
        HistoryLabel.Foreground = subTextBrush;
    }
}