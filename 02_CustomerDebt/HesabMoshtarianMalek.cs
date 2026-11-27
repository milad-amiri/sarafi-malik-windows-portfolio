
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace HesabMoshtarianMalek
{
    public static class MoneyUtil
    {
        public static string NormalizeDigits(string input)
        {
            if (String.IsNullOrWhiteSpace(input))
                return "";

            StringBuilder sb = new StringBuilder();

            foreach (char ch in input)
            {
                if (ch >= '۰' && ch <= '۹')
                    sb.Append((char)('0' + (ch - '۰')));
                else if (ch >= '٠' && ch <= '٩')
                    sb.Append((char)('0' + (ch - '٠')));
                else if (ch == '٫')
                    sb.Append('.');
                else if (ch == ',' || ch == '٬' || ch == '،' || ch == ' ' || ch == '\t')
                {
                    // thousands separators / whitespace are ignored
                }
                else
                    sb.Append(ch);
            }

            return sb.ToString();
        }

        public static bool TryParseMoney(string input, out decimal value)
        {
            value = 0m;
            string normalized = NormalizeDigits(input);

            if (String.IsNullOrWhiteSpace(normalized))
                return true;

            StringBuilder clean = new StringBuilder();
            bool decimalSeen = false;
            bool minusSeen = false;

            foreach (char ch in normalized)
            {
                if (ch >= '0' && ch <= '9')
                    clean.Append(ch);
                else if (ch == '.' && !decimalSeen)
                {
                    clean.Append('.');
                    decimalSeen = true;
                }
                else if (ch == '-' && !minusSeen && clean.Length == 0)
                {
                    clean.Append('-');
                    minusSeen = true;
                }
            }

            if (clean.Length == 0 || clean.ToString() == "-")
                return false;

            return decimal.TryParse(
                clean.ToString(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out value
            );
        }

        public static string FormatMoney(decimal amount)
        {
            return Decimal.Truncate(amount) == amount
                ? amount.ToString("N0")
                : amount.ToString("N2");
        }
    }

    public class PaymentRecord
    {
        public string ID { get; set; }
        public string Date { get; set; }
        public decimal Amount { get; set; }
        public string Details { get; set; }
        public bool IsVoided { get; set; }
        public string CreatedAt { get; set; }

        public PaymentRecord()
        {
            ID = Guid.NewGuid().ToString();
            Date = "";
            Amount = 0m;
            Details = "";
            IsVoided = false;
            CreatedAt = DateTime.Now.ToString("o");
        }
    }


    public class SarafiSourceEntry
    {
        public string ID { get; set; }
        public string ReceiptNo { get; set; }
        public string PersianDate { get; set; }
        public string HawalaNo { get; set; }

        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public string SenderEmail { get; set; }

        public string ReceiverName { get; set; }
        public string ReceiverPhone { get; set; }

        public string Destination { get; set; }
        public string Details { get; set; }

        public string ReceivedUSD { get; set; }
        public string PaidUSD { get; set; }
        public string FeeAUD { get; set; }

        public bool Settled { get; set; }

        public SarafiSourceEntry()
        {
            ID = "";
            ReceiptNo = "";
            PersianDate = "";
            HawalaNo = "";
            SenderName = "";
            SenderPhone = "";
            SenderEmail = "";
            ReceiverName = "";
            ReceiverPhone = "";
            Destination = "";
            Details = "";
            ReceivedUSD = "";
            PaidUSD = "";
            FeeAUD = "";
            Settled = false;
        }
    }

    public class SarafiSourceLedger
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public List<SarafiSourceEntry> Entries { get; set; }

        public SarafiSourceLedger()
        {
            ID = "";
            Name = "";
            Entries = new List<SarafiSourceEntry>();
        }
    }

    public class SarafiSourceData
    {
        public List<SarafiSourceLedger> Ledgers { get; set; }

        public SarafiSourceData()
        {
            Ledgers = new List<SarafiSourceLedger>();
        }
    }

    public class CustomerTransaction
    {
        public string ID { get; set; }

        // HawalaNo is kept for compatibility with old Program 2 records.
        // New linked debt records use SourceReceiptNo + SourceHawalaNo.
        public int HawalaNo { get; set; }

        public string SourceEntryID { get; set; }
        public string SourceReceiptNo { get; set; }
        public string SourceHawalaNo { get; set; }
        public string SourceLedgerName { get; set; }

        public string Date { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public string Details { get; set; }
        public bool IsVoided { get; set; }
        public string CreatedAt { get; set; }
        public List<PaymentRecord> Payments { get; set; }

        public CustomerTransaction()
        {
            ID = Guid.NewGuid().ToString();
            HawalaNo = 0;

            SourceEntryID = "";
            SourceReceiptNo = "";
            SourceHawalaNo = "";
            SourceLedgerName = "";

            Date = "";
            CustomerName = "";
            Phone = "";
            TotalAmount = 0m;
            Currency = "AUD";
            Details = "";
            IsVoided = false;
            CreatedAt = DateTime.Now.ToString("o");
            Payments = new List<PaymentRecord>();
        }

        public string DisplayHawala()
        {
            if (!String.IsNullOrWhiteSpace(SourceHawalaNo))
                return SourceHawalaNo;

            return HawalaNo > 0
                ? HawalaNo.ToString(CultureInfo.InvariantCulture)
                : "";
        }

        public string DisplayReceipt()
        {
            return SourceReceiptNo ?? "";
        }

        public bool IsLinkedToSarafi()
        {
            return !String.IsNullOrWhiteSpace(SourceReceiptNo) ||
                   !String.IsNullOrWhiteSpace(SourceEntryID);
        }

        public decimal PaidAmount()
        {
            decimal total = 0m;

            if (Payments != null)
            {
                foreach (PaymentRecord p in Payments)
                {
                    if (p != null && !p.IsVoided)
                        total += p.Amount;
                }
            }

            return total;
        }

        public decimal RemainingAmount()
        {
            decimal remaining = TotalAmount - PaidAmount();
            return remaining < 0m ? 0m : remaining;
        }

        public string Status()
        {
            if (IsVoided)
                return "باطل";

            return RemainingAmount() <= 0m ? "تصفیه" : "قرضدار";
        }
    }

    public class AppData
    {
        public int NextHawalaNumber { get; set; }
        public List<CustomerTransaction> Transactions { get; set; }

        public AppData()
        {
            NextHawalaNumber = 1001;
            Transactions = new List<CustomerTransaction>();
        }
    }


    public class SarafiTransactionPickerDialog : Form
    {
        private readonly List<SarafiSourceLedger> ledgers;
        private readonly HashSet<string> alreadyLinkedReceiptNos;

        private DataGridView grid;
        private TextBox searchBox;
        private Label statusLabel;

        public SarafiSourceEntry SelectedEntry { get; private set; }
        public string SelectedLedgerName { get; private set; }

        public SarafiTransactionPickerDialog(
            List<SarafiSourceLedger> ledgers,
            HashSet<string> alreadyLinkedReceiptNos)
        {
            this.ledgers =
                ledgers ?? new List<SarafiSourceLedger>();

            this.alreadyLinkedReceiptNos =
                alreadyLinkedReceiptNos ??
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Text = "انتخاب حواله از صرافی مالک";
            StartPosition = FormStartPosition.CenterParent;
            Width = 1150;
            Height = 720;
            MinimumSize = new Size(900, 560);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            BuildUi();
            LoadRows();
        }

        private void BuildUi()
        {
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 64;
            top.Padding = new Padding(12);
            top.BackColor = Color.FromArgb(232, 243, 244);
            Controls.Add(top);

            Label label = new Label();
            label.Text = "جستجو در حواله‌های برنامه اول:";
            label.AutoSize = true;
            label.Location = new Point(900, 20);
            top.Controls.Add(label);

            searchBox = new TextBox();
            searchBox.Width = 500;
            searchBox.Location = new Point(375, 16);
            searchBox.RightToLeft = RightToLeft.Yes;
            searchBox.TextChanged += delegate { ApplySearch(); };
            top.Controls.Add(searchBox);

            statusLabel = new Label();
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.DimGray;
            statusLabel.Location = new Point(20, 20);
            statusLabel.Text = "یک حواله را انتخاب کن.";
            top.Controls.Add(statusLabel);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 58;
            bottom.Padding = new Padding(12);
            bottom.BackColor = Color.White;
            Controls.Add(bottom);

            Button select = new Button();
            select.Text = "انتخاب این حواله";
            select.Width = 140;
            select.Height = 36;
            select.Location = new Point(960, 10);
            select.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            select.BackColor = Color.FromArgb(38, 166, 154);
            select.ForeColor = Color.White;
            select.FlatStyle = FlatStyle.Flat;
            select.FlatAppearance.BorderSize = 0;
            select.Click += delegate { ChooseSelected(); };
            bottom.Controls.Add(select);

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 95;
            cancel.Height = 36;
            cancel.Location = new Point(850, 10);
            cancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancel.DialogResult = DialogResult.Cancel;
            bottom.Controls.Add(cancel);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoGenerateColumns = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ScrollBars = ScrollBars.Both;
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 105, 112);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            AddColumn("Ledger", "صفحه / همکار", 130);
            AddColumn("ReceiptNo", "Receipt No", 190);
            AddColumn("HawalaNo", "حواله", 100);
            AddColumn("Date", "تاریخ", 110);
            AddColumn("Sender", "فرستنده", 160);
            AddColumn("Receiver", "گیرنده", 160);
            AddColumn("Destination", "مقصد", 120);
            AddColumn("Details", "تفصیلات", 260);
            AddColumn("LinkStatus", "وضعیت قرض", 115);

            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                    ChooseSelected();
            };

            Controls.Add(grid);
            grid.BringToFront();

            AcceptButton = select;
            CancelButton = cancel;
        }

        private void AddColumn(
            string name,
            string header,
            int width)
        {
            DataGridViewTextBoxColumn c =
                new DataGridViewTextBoxColumn();

            c.Name = name;
            c.HeaderText = header;
            c.Width = width;
            c.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            grid.Columns.Add(c);
        }

        private void LoadRows()
        {
            grid.Rows.Clear();

            foreach (SarafiSourceLedger ledger in ledgers)
            {
                if (ledger == null || ledger.Entries == null)
                    continue;

                foreach (SarafiSourceEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    int index = grid.Rows.Add();
                    DataGridViewRow row = grid.Rows[index];

                    row.Tag =
                        new object[]
                        {
                            ledger,
                            entry
                        };

                    row.Cells["Ledger"].Value =
                        ledger.Name ?? "";

                    row.Cells["ReceiptNo"].Value =
                        entry.ReceiptNo ?? "";

                    row.Cells["HawalaNo"].Value =
                        entry.HawalaNo ?? "";

                    row.Cells["Date"].Value =
                        entry.PersianDate ?? "";

                    row.Cells["Sender"].Value =
                        entry.SenderName ?? "";

                    row.Cells["Receiver"].Value =
                        entry.ReceiverName ?? "";

                    row.Cells["Destination"].Value =
                        entry.Destination ?? "";

                    row.Cells["Details"].Value =
                        entry.Details ?? "";

                    bool linked =
                        !String.IsNullOrWhiteSpace(entry.ReceiptNo) &&
                        alreadyLinkedReceiptNos.Contains(entry.ReceiptNo);

                    row.Cells["LinkStatus"].Value =
                        linked
                        ? "قبلاً اضافه شده"
                        : "آماده";

                    if (linked)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                        row.DefaultCellStyle.BackColor =
                            Color.FromArgb(242, 242, 242);
                    }
                }
            }

            statusLabel.Text =
                "تعداد حواله‌ها: " +
                grid.Rows.Count;
        }

        private void ApplySearch()
        {
            string needle =
                (searchBox.Text ?? "")
                .Trim()
                .ToLowerInvariant();

            grid.CurrentCell = null;

            foreach (DataGridViewRow row in grid.Rows)
            {
                string haystack =
                    Convert.ToString(row.Cells["Ledger"].Value) + " " +
                    Convert.ToString(row.Cells["ReceiptNo"].Value) + " " +
                    Convert.ToString(row.Cells["HawalaNo"].Value) + " " +
                    Convert.ToString(row.Cells["Sender"].Value) + " " +
                    Convert.ToString(row.Cells["Receiver"].Value) + " " +
                    Convert.ToString(row.Cells["Destination"].Value) + " " +
                    Convert.ToString(row.Cells["Details"].Value);

                row.Visible =
                    needle.Length == 0 ||
                    haystack
                        .ToLowerInvariant()
                        .Contains(needle);
            }
        }

        private void ChooseSelected()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "یک حواله را انتخاب کن.",
                    "انتخاب حواله",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            object[] payload =
                grid.SelectedRows[0].Tag as object[];

            if (payload == null || payload.Length != 2)
                return;

            SarafiSourceLedger ledger =
                payload[0] as SarafiSourceLedger;

            SarafiSourceEntry entry =
                payload[1] as SarafiSourceEntry;

            if (entry == null)
                return;

            if (!String.IsNullOrWhiteSpace(entry.ReceiptNo) &&
                alreadyLinkedReceiptNos.Contains(entry.ReceiptNo))
            {
                MessageBox.Show(
                    "این Receipt No قبلاً در دفتر قرض ثبت شده است.\n" +
                    "برای یک حواله اصلی، دو حساب قرض جدا ساخته نمی‌شود.",
                    "قبلاً ثبت شده",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            SelectedEntry = entry;
            SelectedLedgerName =
                ledger == null
                ? ""
                : ledger.Name ?? "";

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class TransactionDialog : Form
    {
        private TextBox txtDate;
        private TextBox txtCustomer;
        private TextBox txtPhone;
        private TextBox txtTotal;
        private TextBox txtInitialPayment;
        private ComboBox cmbCurrency;
        private TextBox txtDetails;
        private Label lblNumber;

        public string TransactionDate { get { return txtDate.Text.Trim(); } }
        public string CustomerName { get { return txtCustomer.Text.Trim(); } }
        public string Phone { get { return txtPhone.Text.Trim(); } }
        public string Currency { get { return Convert.ToString(cmbCurrency.SelectedItem); } }
        public string Details { get { return txtDetails.Text.Trim(); } }
        public decimal TotalAmount { get; private set; }
        public decimal InitialPayment { get; private set; }

        public TransactionDialog(CustomerTransaction existing, string displayHawala)
        {
            bool editMode = existing != null;

            Text = editMode ? "ویرایش معامله" : "معامله جدید";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(550, 480);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.Padding = new Padding(22);
            form.ColumnCount = 2;
            form.RowCount = 9;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            for (int i = 0; i < 8; i++)
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 7 ? 85F : 45F));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(form);

            lblNumber = new Label();
            lblNumber.Dock = DockStyle.Fill;
            lblNumber.TextAlign = ContentAlignment.MiddleRight;
            lblNumber.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNumber.ForeColor = Color.FromArgb(0, 103, 105);
            lblNumber.Text = editMode
                ? existing.DisplayHawala()
                : (displayHawala ?? "");
            form.Controls.Add(lblNumber, 0, 0);
            form.Controls.Add(MakeLabel("نمبر حواله:"), 1, 0);

            txtDate = MakeTextBox();
            txtDate.Text = editMode ? existing.Date : DateTime.Now.ToString("yyyy/MM/dd");
            form.Controls.Add(txtDate, 0, 1);
            form.Controls.Add(MakeLabel("تاریخ:"), 1, 1);

            txtCustomer = MakeTextBox();
            txtCustomer.Text = editMode ? existing.CustomerName : "";
            form.Controls.Add(txtCustomer, 0, 2);
            form.Controls.Add(MakeLabel("نام مشتری:"), 1, 2);

            txtPhone = MakeTextBox();
            txtPhone.Text = editMode ? existing.Phone : "";
            form.Controls.Add(txtPhone, 0, 3);
            form.Controls.Add(MakeLabel("شماره تلفن:"), 1, 3);

            FlowLayoutPanel amountPanel = new FlowLayoutPanel();
            amountPanel.Dock = DockStyle.Fill;
            amountPanel.FlowDirection = FlowDirection.LeftToRight;
            amountPanel.WrapContents = false;

            txtTotal = MakeTextBox();
            txtTotal.Width = 215;
            txtTotal.Text = editMode ? MoneyUtil.FormatMoney(existing.TotalAmount) : "";

            cmbCurrency = new ComboBox();
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Width = 110;
            cmbCurrency.Items.AddRange(new object[] { "USD", "AFN", "EUR", "AUD", "IRR", "PKR" });
            cmbCurrency.SelectedItem = editMode ? existing.Currency : "USD";
            if (cmbCurrency.SelectedIndex < 0) cmbCurrency.SelectedIndex = 0;

            amountPanel.Controls.Add(txtTotal);
            amountPanel.Controls.Add(cmbCurrency);

            form.Controls.Add(amountPanel, 0, 4);
            form.Controls.Add(MakeLabel("مبلغ کل:"), 1, 4);

            txtInitialPayment = MakeTextBox();
            txtInitialPayment.Text = "0";
            txtInitialPayment.Enabled = !editMode;
            form.Controls.Add(txtInitialPayment, 0, 5);
            form.Controls.Add(MakeLabel("پرداخت اولیه:"), 1, 5);

            Label note = new Label();
            note.Dock = DockStyle.Fill;
            note.TextAlign = ContentAlignment.MiddleRight;
            note.ForeColor = Color.DimGray;
            note.Text = editMode
                ? "برای تغییر پرداخت‌ها از «پرداخت جدید» یا «تاریخچه پرداخت‌ها» استفاده کن."
                : "اگر مشتری فعلاً چیزی پرداخت نکرده، 0 بگذار.";
            form.Controls.Add(note, 0, 6);
            form.SetColumnSpan(note, 2);

            txtDetails = new TextBox();
            txtDetails.Multiline = true;
            txtDetails.Dock = DockStyle.Fill;
            txtDetails.RightToLeft = RightToLeft.Yes;
            txtDetails.Text = editMode ? existing.Details : "";
            form.Controls.Add(txtDetails, 0, 7);
            form.Controls.Add(MakeLabel("تفصیلات:"), 1, 7);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;

            Button btnOk = new Button();
            btnOk.Text = editMode ? "ذخیره تغییرات" : "ثبت معامله";
            btnOk.Width = 125;
            btnOk.Height = 36;
            btnOk.BackColor = Color.FromArgb(38, 166, 154);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            Button btnCancel = new Button();
            btnCancel.Text = "انصراف";
            btnCancel.Width = 100;
            btnCancel.Height = 36;
            btnCancel.DialogResult = DialogResult.Cancel;

            buttons.Controls.Add(btnOk);
            buttons.Controls.Add(btnCancel);
            form.Controls.Add(buttons, 0, 8);
            form.SetColumnSpan(buttons, 2);

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Shown += delegate
            {
                txtCustomer.Focus();
                txtCustomer.SelectAll();
            };
        }

        private Label MakeLabel(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleRight;
            return l;
        }

        private TextBox MakeTextBox()
        {
            TextBox t = new TextBox();
            t.Dock = DockStyle.Fill;
            t.RightToLeft = RightToLeft.Yes;
            return t;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            decimal total;
            decimal initial;

            if (String.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("نام مشتری را بنویس.", "اطلاعات ناقص",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomer.Focus();
                return;
            }

            if (String.IsNullOrWhiteSpace(txtDate.Text))
            {
                MessageBox.Show("تاریخ را بنویس.", "اطلاعات ناقص",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDate.Focus();
                return;
            }

            if (!MoneyUtil.TryParseMoney(txtTotal.Text, out total) || total <= 0m)
            {
                MessageBox.Show(
                    "مبلغ کل باید بزرگ‌تر از صفر باشد.\nاعداد فارسی و انگلیسی هر دو قبول است.",
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtTotal.Focus();
                txtTotal.SelectAll();
                return;
            }

            if (!MoneyUtil.TryParseMoney(txtInitialPayment.Text, out initial) || initial < 0m)
            {
                MessageBox.Show("پرداخت اولیه نامعتبر است.",
                    "مبلغ نامعتبر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInitialPayment.Focus();
                txtInitialPayment.SelectAll();
                return;
            }

            if (initial > total)
            {
                MessageBox.Show("پرداخت اولیه نمی‌تواند از مبلغ کل بیشتر باشد.",
                    "مبلغ نامعتبر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInitialPayment.Focus();
                txtInitialPayment.SelectAll();
                return;
            }

            TotalAmount = total;
            InitialPayment = initial;
            DialogResult = DialogResult.OK;
            Close();
        }
    }


    public class LinkedDebtDialog : Form
    {
        private readonly SarafiSourceEntry source;

        private TextBox txtDate;
        private TextBox txtCustomer;
        private TextBox txtPhone;
        private TextBox txtTotal;
        private TextBox txtInitialPayment;
        private ComboBox cmbCurrency;
        private TextBox txtDetails;

        public string TransactionDate
        {
            get { return txtDate.Text.Trim(); }
        }

        public string CustomerName
        {
            get { return txtCustomer.Text.Trim(); }
        }

        public string Phone
        {
            get { return txtPhone.Text.Trim(); }
        }

        public string Currency
        {
            get { return Convert.ToString(cmbCurrency.SelectedItem); }
        }

        public string Details
        {
            get { return txtDetails.Text.Trim(); }
        }

        public decimal TotalAmount { get; private set; }
        public decimal InitialPayment { get; private set; }

        public LinkedDebtDialog(
            SarafiSourceEntry source,
            string ledgerName)
        {
            this.source = source;

            Text = "ثبت قرض از حواله صرافی مالک";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(620, 575);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.Padding = new Padding(22);
            form.ColumnCount = 2;
            form.RowCount = 11;
            form.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    72F
                )
            );
            form.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    28F
                )
            );

            for (int i = 0; i < 10; i++)
                form.RowStyles.Add(
                    new RowStyle(
                        SizeType.Absolute,
                        i == 9 ? 82F : 43F
                    )
                );

            form.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F
                )
            );

            Controls.Add(form);

            AddReadOnly(
                form,
                0,
                "Receipt No:",
                source == null
                ? ""
                : source.ReceiptNo
            );

            AddReadOnly(
                form,
                1,
                "حواله اصلی:",
                source == null
                ? ""
                : source.HawalaNo
            );

            AddReadOnly(
                form,
                2,
                "صفحه / همکار:",
                ledgerName
            );

            txtDate = AddEdit(
                form,
                3,
                "تاریخ:",
                source == null ||
                String.IsNullOrWhiteSpace(source.PersianDate)
                ? DateTime.Now.ToString("yyyy/MM/dd")
                : source.PersianDate
            );

            txtCustomer = AddEdit(
                form,
                4,
                "نام مشتری:",
                source == null
                ? ""
                : source.SenderName
            );

            txtPhone = AddEdit(
                form,
                5,
                "شماره تلفن:",
                source == null
                ? ""
                : source.SenderPhone
            );

            FlowLayoutPanel amountPanel =
                new FlowLayoutPanel();

            amountPanel.Dock = DockStyle.Fill;
            amountPanel.FlowDirection =
                FlowDirection.LeftToRight;
            amountPanel.WrapContents = false;

            txtTotal = new TextBox();
            txtTotal.Width = 230;
            txtTotal.RightToLeft =
                RightToLeft.No;

            cmbCurrency = new ComboBox();
            cmbCurrency.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbCurrency.Width = 105;
            cmbCurrency.Items.AddRange(
                new object[]
                {
                    "AUD",
                    "AFN",
                    "USD",
                    "EUR",
                    "IRR",
                    "PKR"
                }
            );
            cmbCurrency.SelectedItem = "AUD";

            amountPanel.Controls.Add(txtTotal);
            amountPanel.Controls.Add(cmbCurrency);

            form.Controls.Add(
                amountPanel,
                0,
                6
            );

            form.Controls.Add(
                MakeLabel("مبلغ کل معامله:"),
                1,
                6
            );

            txtInitialPayment = AddEdit(
                form,
                7,
                "پرداخت شده تا حالا:",
                "0"
            );

            Label note = new Label();
            note.Dock = DockStyle.Fill;
            note.TextAlign =
                ContentAlignment.MiddleRight;
            note.ForeColor = Color.DimGray;
            note.Text =
                "مثال: مبلغ کل 1000 AUD، مشتری 600 AUD داده → " +
                "مبلغ کل = 1000 و پرداخت شده = 600. برنامه باقی قرض را 400 حساب می‌کند.";
            form.Controls.Add(note, 0, 8);
            form.SetColumnSpan(note, 2);

            txtDetails = new TextBox();
            txtDetails.Multiline = true;
            txtDetails.Dock = DockStyle.Fill;
            txtDetails.RightToLeft =
                RightToLeft.Yes;
            txtDetails.Text =
                source == null
                ? ""
                : source.Details ?? "";

            form.Controls.Add(
                txtDetails,
                0,
                9
            );

            form.Controls.Add(
                MakeLabel("تفصیلات:"),
                1,
                9
            );

            FlowLayoutPanel buttons =
                new FlowLayoutPanel();

            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection =
                FlowDirection.RightToLeft;

            Button save = new Button();
            save.Text = "ثبت قرض";
            save.Width = 115;
            save.Height = 36;
            save.BackColor =
                Color.FromArgb(
                    38,
                    166,
                    154
                );
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += Save_Click;

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 95;
            cancel.Height = 36;
            cancel.DialogResult =
                DialogResult.Cancel;

            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);

            form.Controls.Add(buttons, 0, 10);
            form.SetColumnSpan(buttons, 2);

            AcceptButton = save;
            CancelButton = cancel;

            Shown += delegate
            {
                txtTotal.Focus();
                txtTotal.SelectAll();
            };
        }

        private Label MakeLabel(
            string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign =
                ContentAlignment.MiddleRight;
            return label;
        }

        private void AddReadOnly(
            TableLayoutPanel form,
            int row,
            string label,
            string value)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.ReadOnly = true;
            box.BackColor =
                Color.FromArgb(
                    245,
                    245,
                    245
                );
            box.Text = value ?? "";
            box.RightToLeft =
                RightToLeft.No;

            form.Controls.Add(
                box,
                0,
                row
            );

            form.Controls.Add(
                MakeLabel(label),
                1,
                row
            );
        }

        private TextBox AddEdit(
            TableLayoutPanel form,
            int row,
            string label,
            string value)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Text = value ?? "";
            box.RightToLeft =
                RightToLeft.Yes;

            form.Controls.Add(
                box,
                0,
                row
            );

            form.Controls.Add(
                MakeLabel(label),
                1,
                row
            );

            return box;
        }

        private void Save_Click(
            object sender,
            EventArgs e)
        {
            decimal total;
            decimal initial;

            if (String.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show(
                    "نام مشتری را بنویس.",
                    "اطلاعات ناقص",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (!MoneyUtil.TryParseMoney(
                    txtTotal.Text,
                    out total) ||
                total <= 0m)
            {
                MessageBox.Show(
                    "مبلغ کل باید بزرگ‌تر از صفر باشد.",
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtTotal.Focus();
                txtTotal.SelectAll();
                return;
            }

            if (!MoneyUtil.TryParseMoney(
                    txtInitialPayment.Text,
                    out initial) ||
                initial < 0m)
            {
                MessageBox.Show(
                    "مبلغ پرداخت‌شده نامعتبر است.",
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (initial > total)
            {
                MessageBox.Show(
                    "پرداخت‌شده نمی‌تواند از مبلغ کل بیشتر باشد.",
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            TotalAmount = total;
            InitialPayment = initial;

            DialogResult =
                DialogResult.OK;

            Close();
        }
    }

    public class PaymentDialog : Form
    {
        private TextBox txtDate;
        private TextBox txtAmount;
        private TextBox txtDetails;
        private readonly decimal remaining;
        private readonly string currency;

        public string PaymentDate { get { return txtDate.Text.Trim(); } }
        public string Details { get { return txtDetails.Text.Trim(); } }
        public decimal Amount { get; private set; }

        public PaymentDialog(CustomerTransaction transaction)
        {
            remaining = transaction.RemainingAmount();
            currency = transaction.Currency;

            Text = "پرداخت جدید - حواله " + transaction.DisplayHawala();
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(500, 310);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.Padding = new Padding(22);
            form.ColumnCount = 2;
            form.RowCount = 5;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(form);

            Label summary = new Label();
            summary.Text =
                "مشتری: " + transaction.CustomerName +
                "     |     باقی قرض: " +
                MoneyUtil.FormatMoney(remaining) + " " + currency;
            summary.Dock = DockStyle.Fill;
            summary.TextAlign = ContentAlignment.MiddleRight;
            summary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            summary.ForeColor = Color.FromArgb(0, 103, 105);
            form.Controls.Add(summary, 0, 0);
            form.SetColumnSpan(summary, 2);

            txtDate = new TextBox();
            txtDate.Dock = DockStyle.Fill;
            txtDate.RightToLeft = RightToLeft.Yes;
            txtDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            form.Controls.Add(txtDate, 0, 1);
            form.Controls.Add(MakeLabel("تاریخ پرداخت:"), 1, 1);

            txtAmount = new TextBox();
            txtAmount.Dock = DockStyle.Fill;
            txtAmount.RightToLeft = RightToLeft.Yes;
            form.Controls.Add(txtAmount, 0, 2);
            form.Controls.Add(MakeLabel("مبلغ:"), 1, 2);

            txtDetails = new TextBox();
            txtDetails.Multiline = true;
            txtDetails.Dock = DockStyle.Fill;
            txtDetails.RightToLeft = RightToLeft.Yes;
            form.Controls.Add(txtDetails, 0, 3);
            form.Controls.Add(MakeLabel("تفصیلات:"), 1, 3);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;

            Button btnOk = new Button();
            btnOk.Text = "ثبت پرداخت";
            btnOk.Width = 110;
            btnOk.Height = 36;
            btnOk.BackColor = Color.FromArgb(38, 166, 154);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            Button btnCancel = new Button();
            btnCancel.Text = "انصراف";
            btnCancel.Width = 95;
            btnCancel.Height = 36;
            btnCancel.DialogResult = DialogResult.Cancel;

            buttons.Controls.Add(btnOk);
            buttons.Controls.Add(btnCancel);
            form.Controls.Add(buttons, 0, 4);
            form.SetColumnSpan(buttons, 2);

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Shown += delegate { txtAmount.Focus(); };
        }

        private Label MakeLabel(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleRight;
            return l;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (String.IsNullOrWhiteSpace(txtDate.Text))
            {
                MessageBox.Show("تاریخ پرداخت را بنویس.", "اطلاعات ناقص",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!MoneyUtil.TryParseMoney(txtAmount.Text, out amount) || amount <= 0m)
            {
                MessageBox.Show(
                    "مبلغ پرداخت باید بزرگ‌تر از صفر باشد.\nاعداد فارسی و انگلیسی هر دو قبول است.",
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAmount.Focus();
                txtAmount.SelectAll();
                return;
            }

            if (amount > remaining)
            {
                MessageBox.Show(
                    "این مبلغ از باقی قرض بیشتر است.\nباقی قرض: " +
                    MoneyUtil.FormatMoney(remaining) + " " + currency,
                    "پرداخت بیشتر از قرض",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAmount.Focus();
                txtAmount.SelectAll();
                return;
            }

            Amount = amount;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class PaymentHistoryDialog : Form
    {
        private readonly CustomerTransaction transaction;
        private readonly Action dataChanged;
        private DataGridView grid;
        private Label summary;

        public PaymentHistoryDialog(CustomerTransaction transaction, Action dataChanged)
        {
            this.transaction = transaction;
            this.dataChanged = dataChanged;

            Text = "تاریخچه پرداخت‌ها - حواله " + transaction.DisplayHawala();
            StartPosition = FormStartPosition.CenterParent;
            Width = 790;
            Height = 490;
            MinimumSize = new Size(720, 430);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            BuildUi();
            Reload();
        }

        private void BuildUi()
        {
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 74;
            top.BackColor = Color.FromArgb(232, 246, 246);
            top.Padding = new Padding(12);
            Controls.Add(top);

            summary = new Label();
            summary.Dock = DockStyle.Top;
            summary.Height = 28;
            summary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            summary.TextAlign = ContentAlignment.MiddleRight;
            top.Controls.Add(summary);

            Button btnVoid = new Button();
            btnVoid.Text = "باطل کردن پرداخت";
            btnVoid.Width = 135;
            btnVoid.Height = 32;
            btnVoid.Location = new Point(18, 35);
            btnVoid.BackColor = Color.FromArgb(224, 100, 83);
            btnVoid.ForeColor = Color.White;
            btnVoid.FlatStyle = FlatStyle.Flat;
            btnVoid.FlatAppearance.BorderSize = 0;
            btnVoid.Click += delegate { VoidSelectedPayment(); };
            top.Controls.Add(btnVoid);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoGenerateColumns = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersHeight = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 115, 120);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            AddCol("RowNo", "ردیف", 60);
            AddCol("Date", "تاریخ", 120);
            AddCol("Amount", "مبلغ", 140);
            AddCol("Details", "تفصیلات", 300);
            AddCol("Status", "وضعیت", 105);

            grid.CellFormatting += Grid_CellFormatting;

            Controls.Add(grid);
            grid.BringToFront();
        }

        private void AddCol(string name, string header, int width)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = name;
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Columns.Add(c);
        }

        private void Reload()
        {
            grid.Rows.Clear();
            int no = 1;

            if (transaction.Payments != null)
            {
                foreach (PaymentRecord p in transaction.Payments)
                {
                    if (p == null) continue;

                    int idx = grid.Rows.Add();
                    DataGridViewRow row = grid.Rows[idx];
                    row.Tag = p;
                    row.Cells["RowNo"].Value = no.ToString();
                    row.Cells["Date"].Value = p.Date;
                    row.Cells["Amount"].Value =
                        MoneyUtil.FormatMoney(p.Amount) + " " + transaction.Currency;
                    row.Cells["Details"].Value = p.Details;
                    row.Cells["Status"].Value = p.IsVoided ? "باطل" : "فعال";
                    no++;
                }
            }

            summary.Text =
                "مشتری: " + transaction.CustomerName +
                "     |     پرداخت شده: " +
                MoneyUtil.FormatMoney(transaction.PaidAmount()) + " " + transaction.Currency +
                "     |     باقی: " +
                MoneyUtil.FormatMoney(transaction.RemainingAmount()) + " " + transaction.Currency;
        }

        private void VoidSelectedPayment()
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("یک پرداخت را انتخاب کن.", "انتخاب پرداخت",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PaymentRecord p = grid.SelectedRows[0].Tag as PaymentRecord;
            if (p == null) return;

            if (p.IsVoided)
            {
                MessageBox.Show("این پرداخت قبلاً باطل شده است.", "پرداخت باطل",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "این پرداخت باطل شود؟\nپرداخت حذف نمی‌شود و سابقه آن باقی می‌ماند.",
                "تأیید ابطال پرداخت",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (answer != DialogResult.Yes) return;

            p.IsVoided = true;

            if (dataChanged != null)
                dataChanged();

            Reload();
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            PaymentRecord p = grid.Rows[e.RowIndex].Tag as PaymentRecord;

            if (p != null && p.IsVoided)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(239, 239, 239);
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
            }
        }
    }

    public class MainForm : Form
    {
        private readonly string appDir;
        private readonly string dataDir;
        private readonly string backupDir;
        private readonly string exportDir;
        private readonly string dataFile;
        private readonly string sequenceFile;
        private readonly string issuedNumbersFile;
        private readonly string sarafiLinkFile;

        private string sarafiDataFile = "";

        private AppData appData;
        private HashSet<int> issuedNumbers;

        private DataGridView grid;
        private TextBox searchBox;
        private ComboBox statusFilter;

        private Label lblTransactions;
        private Label lblPaid;
        private Label lblDebt;
        private Label lblDebtors;
        private Label lblStatus;
        private Label lblConnection;

        private Timer autoSaveTimer;
        private Timer statusTimer;
        private bool dirty = false;
        private bool closing = false;

        public MainForm()
        {
            appDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            dataDir = Path.Combine(appDir, "Data");
            backupDir = Path.Combine(appDir, "Backups");
            exportDir = Path.Combine(appDir, "Exports");

            dataFile = Path.Combine(dataDir, "customer_debts.json");
            sequenceFile = Path.Combine(dataDir, "hawala_sequence.txt");
            issuedNumbersFile = Path.Combine(dataDir, "issued_hawala_numbers.txt");
            sarafiLinkFile = Path.Combine(dataDir, "sarafi_source_path.txt");

            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(backupDir);
            Directory.CreateDirectory(exportDir);

            ResolveSarafiDataFile();

            LoadIssuedNumbers();
            LoadData();
            RepairSequence();

            BuildUi();
            ReloadGrid();
            UpdateConnectionLabel();
            CreateDailyBackupIfNeeded();

            autoSaveTimer.Start();
        }

        private void BuildUi()
        {
            Text = "حساب مشتریان مالک";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1480;
            Height = 900;
            MinimumSize = new Size(1080, 690);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 248, 249);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            KeyDown += MainForm_KeyDown;
            FormClosing += MainForm_FormClosing;

            // Responsive header: no fixed X coordinates, so the title never overflows.
            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Top;
            header.Height = 74;
            header.Padding = new Padding(16, 6, 16, 6);
            header.ColumnCount = 2;
            header.RowCount = 1;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            header.BackColor = Color.FromArgb(10, 67, 77);
            Controls.Add(header);

            Label subtitle = new Label();
            subtitle.Text = "مدیریت قرض و پرداخت مشتریان - لینک مستقیم به برنامه صرافی مالک";
            subtitle.Dock = DockStyle.Fill;
            subtitle.TextAlign = ContentAlignment.MiddleRight;
            subtitle.ForeColor = Color.FromArgb(203, 235, 237);
            subtitle.Font = new Font("Segoe UI", 10F);
            header.Controls.Add(subtitle, 0, 0);

            Label title = new Label();
            title.Text = "حساب مشتریان مالک";
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleRight;
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            header.Controls.Add(title, 1, 0);

            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 60;
            toolbar.Padding = new Padding(10, 10, 10, 8);
            toolbar.FlowDirection = FlowDirection.RightToLeft;
            toolbar.WrapContents = false;
            toolbar.AutoScroll = true;
            toolbar.BackColor = Color.White;
            Controls.Add(toolbar);

            Button btnNew = MakeButton("＋ قرض از حواله", 125, Color.FromArgb(35, 158, 148), Color.White);
            Button btnEdit = MakeButton("ویرایش", 88, Color.FromArgb(44, 120, 158), Color.White);
            Button btnPayment = MakeButton("＋ پرداخت جدید", 120, Color.FromArgb(60, 139, 91), Color.White);
            Button btnHistory = MakeButton("تاریخچه پرداخت‌ها", 140, Color.FromArgb(82, 104, 142), Color.White);
            Button btnVoid = MakeButton("باطل کردن معامله", 135, Color.FromArgb(220, 95, 80), Color.White);
            Button btnDelete = MakeButton("حذف ردیف", 105, Color.FromArgb(170, 45, 45), Color.White);
            Button btnSave = MakeButton("ذخیره", 82, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));
            Button btnBackup = MakeButton("پشتیبان", 88, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));
            Button btnRestore = MakeButton("بازیابی", 88, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));
            Button btnExport = MakeButton("خروجی Excel", 112, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));
            Button btnFolder = MakeButton("فولدر برنامه", 108, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));
            Button btnConnect = MakeButton("اتصال به صرافی مالک", 145, Color.FromArgb(248, 250, 250), Color.FromArgb(30, 50, 55));

            btnNew.Click += delegate { NewTransaction(); };
            btnEdit.Click += delegate { EditSelectedTransaction(); };
            btnPayment.Click += delegate { AddPayment(); };
            btnHistory.Click += delegate { ShowPaymentHistory(); };
            btnVoid.Click += delegate { VoidTransaction(); };
            btnDelete.Click += delegate { DeleteSelectedTransaction(); };
            btnSave.Click += delegate { SaveData(false); };
            btnBackup.Click += delegate { CreateBackup(true); };
            btnRestore.Click += delegate { RestoreBackup(); };
            btnExport.Click += delegate { ExportCsv(); };
            btnFolder.Click += delegate { OpenProgramFolder(); };
            btnConnect.Click += delegate { ConnectToSarafiMalik(); };

            toolbar.Controls.Add(btnNew);
            toolbar.Controls.Add(btnEdit);
            toolbar.Controls.Add(btnPayment);
            toolbar.Controls.Add(btnHistory);
            toolbar.Controls.Add(btnVoid);
            toolbar.Controls.Add(btnDelete);
            toolbar.Controls.Add(btnSave);
            toolbar.Controls.Add(btnBackup);
            toolbar.Controls.Add(btnRestore);
            toolbar.Controls.Add(btnExport);
            toolbar.Controls.Add(btnFolder);
            toolbar.Controls.Add(btnConnect);

            TableLayoutPanel filterBar = new TableLayoutPanel();
            filterBar.Dock = DockStyle.Top;
            filterBar.Height = 58;
            filterBar.Padding = new Padding(10, 9, 10, 7);
            filterBar.ColumnCount = 6;
            filterBar.RowCount = 1;
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            filterBar.BackColor = Color.FromArgb(232, 243, 244);
            Controls.Add(filterBar);

            Label searchLabel = new Label();
            searchLabel.Text = "جستجو:";
            searchLabel.Dock = DockStyle.Fill;
            searchLabel.TextAlign = ContentAlignment.MiddleRight;
            filterBar.Controls.Add(searchLabel, 0, 0);

            searchBox = new TextBox();
            searchBox.Dock = DockStyle.Fill;
            searchBox.Margin = new Padding(4, 5, 8, 5);
            searchBox.RightToLeft = RightToLeft.Yes;
            searchBox.TextChanged += delegate { ApplyFilter(); };
            filterBar.Controls.Add(searchBox, 1, 0);

            Label statusLabel = new Label();
            statusLabel.Text = "وضعیت:";
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.TextAlign = ContentAlignment.MiddleRight;
            filterBar.Controls.Add(statusLabel, 2, 0);

            statusFilter = new ComboBox();
            statusFilter.Dock = DockStyle.Fill;
            statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilter.Margin = new Padding(4, 4, 8, 4);
            statusFilter.Items.AddRange(new object[]
            {
                "همه معاملات",
                "معاملات قرضدار",
                "معاملات تصفیه‌شده",
                "معاملات باطل‌شده"
            });
            statusFilter.SelectedIndex = 0;
            statusFilter.SelectedIndexChanged += delegate { ApplyFilter(); };
            filterBar.Controls.Add(statusFilter, 3, 0);

            Button btnClear = MakeButton(
                "پاک کردن فیلتر",
                110,
                Color.White,
                Color.FromArgb(30, 50, 55)
            );
            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 3, 6, 3);
            btnClear.Click += delegate
            {
                searchBox.Text = "";
                statusFilter.SelectedIndex = 0;
                searchBox.Focus();
            };
            filterBar.Controls.Add(btnClear, 4, 0);

            lblConnection = new Label();
            lblConnection.Text = "بررسی اتصال...";
            lblConnection.Dock = DockStyle.Fill;
            lblConnection.TextAlign = ContentAlignment.MiddleRight;
            lblConnection.ForeColor = Color.FromArgb(0, 100, 105);
            lblConnection.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            filterBar.Controls.Add(lblConnection, 5, 0);

            // Responsive summary cards: 4 equal-width columns, no overflow.
            TableLayoutPanel cards = new TableLayoutPanel();
            cards.Dock = DockStyle.Top;
            cards.Height = 92;
            cards.Padding = new Padding(10, 8, 10, 8);
            cards.ColumnCount = 4;
            cards.RowCount = 1;
            for (int i = 0; i < 4; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cards.BackColor = Color.FromArgb(244, 248, 249);
            Controls.Add(cards);

            lblTransactions = AddSummaryCard(cards, 0, "مجموع مبلغ معاملات");
            lblPaid = AddSummaryCard(cards, 1, "مجموع پرداخت شده");
            lblDebt = AddSummaryCard(cards, 2, "مجموع قرض باقی");
            lblDebtors = AddSummaryCard(cards, 3, "تعداد معاملات قرضدار");

            Panel legend = new Panel();
            legend.Dock = DockStyle.Bottom;
            legend.Height = 58;
            legend.BackColor = Color.White;
            legend.Padding = new Padding(12, 5, 12, 4);
            Controls.Add(legend);

            Label help = new Label();
            help.Dock = DockStyle.Top;
            help.Height = 26;
            help.TextAlign = ContentAlignment.MiddleRight;
            help.ForeColor = Color.FromArgb(75, 75, 75);
            help.Text =
                "این برنامه حواله جدید نمی‌سازد؛ قرض به Receipt No / حواله اصلی برنامه «صرافی مالک» وصل می‌شود.   |   قرضدار = پول باقی است   |   تصفیه = باقی صفر";
            legend.Controls.Add(help);

            lblStatus = new Label();
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 20;
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Text = "ذخیره خودکار فعال است";
            legend.Controls.Add(lblStatus);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 36;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 105, 112);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 234, 237);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 251);

            AddGridColumn("RowNo", "ردیف", 58);
            AddGridColumn("Date", "تاریخ", 110);
            AddGridColumn("SourceReceiptNo", "Receipt No اصلی", 190);
            AddGridColumn("HawalaNo", "حواله اصلی", 115);
            AddGridColumn("CustomerName", "نام مشتری", 160);
            AddGridColumn("Phone", "تلفن", 125);
            AddGridColumn("TotalAmount", "مبلغ کل", 125);
            AddGridColumn("PaidAmount", "پرداخت شده", 125);
            AddGridColumn("Remaining", "باقی قرض", 125);
            AddGridColumn("Currency", "ارز", 70);
            AddGridColumn("Status", "وضعیت", 100);
            AddGridColumn("Details", "تفصیلات", 310);

            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                    EditSelectedTransaction();
            };

            grid.CellFormatting += Grid_CellFormatting;

            Controls.Add(grid);
            grid.BringToFront();

            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 900;
            autoSaveTimer.Tick += delegate
            {
                if (dirty && !closing)
                    SaveData(true);
            };

            statusTimer = new Timer();
            statusTimer.Interval = 2300;
            statusTimer.Tick += delegate
            {
                statusTimer.Stop();
                lblStatus.Text = "ذخیره خودکار فعال است";
                lblStatus.ForeColor = Color.DimGray;
            };
        }

        private Button MakeButton(string text, int width, Color background, Color foreground)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = width;
            b.Height = 36;
            b.Margin = new Padding(5, 2, 5, 2);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(203, 216, 219);
            b.BackColor = background;
            b.ForeColor = foreground;
            b.Cursor = Cursors.Hand;
            return b;
        }

        private Label AddSummaryCard(TableLayoutPanel parent, int column, string title)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(6, 3, 6, 3);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 28;
            titleLabel.TextAlign = ContentAlignment.MiddleRight;
            titleLabel.ForeColor = Color.DimGray;
            titleLabel.Padding = new Padding(6, 4, 8, 0);
            card.Controls.Add(titleLabel);

            Label value = new Label();
            value.Text = "0";
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleRight;
            value.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            value.ForeColor = Color.FromArgb(10, 83, 90);
            value.AutoEllipsis = true;
            value.Padding = new Padding(6, 0, 8, 3);
            card.Controls.Add(value);
            value.BringToFront();

            parent.Controls.Add(card, column, 0);
            return value;
        }

        private void AddGridColumn(string name, string header, int width)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = name;
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;

            if (name == "CustomerName" || name == "Details")
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            else
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.Columns.Add(c);
        }

        private CustomerTransaction SelectedTransaction()
        {
            if (grid.SelectedRows.Count == 0)
                return null;

            return grid.SelectedRows[0].Tag as CustomerTransaction;
        }

        private int PreviewNextHawalaNumber()
        {
            int last = ReadSequence();
            int maxExisting = MaxExistingHawala();
            int candidate = Math.Max(1001, Math.Max(last + 1, maxExisting + 1));

            while (issuedNumbers.Contains(candidate) || TransactionNumberExists(candidate))
                candidate++;

            return candidate;
        }

        private int ReserveNextHawalaNumber()
        {
            int candidate = PreviewNextHawalaNumber();

            // Reserve first, before creating the transaction.
            // A crash can only skip a number; it can never reuse one.
            issuedNumbers.Add(candidate);
            WriteIssuedNumbers();
            WriteSequence(candidate);

            appData.NextHawalaNumber = candidate + 1;
            dirty = true;

            return candidate;
        }

        private bool TransactionNumberExists(int number)
        {
            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t != null && t.HawalaNo == number)
                    return true;
            }

            return false;
        }

        private int MaxExistingHawala()
        {
            int max = 1000;

            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t != null && t.HawalaNo > max)
                    max = t.HawalaNo;
            }

            return max;
        }

        private void LoadIssuedNumbers()
        {
            issuedNumbers = new HashSet<int>();

            if (!File.Exists(issuedNumbersFile))
                return;

            try
            {
                foreach (string line in File.ReadAllLines(issuedNumbersFile, Encoding.UTF8))
                {
                    int n;
                    if (Int32.TryParse(line.Trim(), out n) && n > 0)
                        issuedNumbers.Add(n);
                }
            }
            catch
            {
            }
        }

        private void WriteIssuedNumbers()
        {
            List<int> numbers = new List<int>(issuedNumbers);
            numbers.Sort();

            List<string> lines = new List<string>();

            foreach (int n in numbers)
                lines.Add(n.ToString(CultureInfo.InvariantCulture));

            File.WriteAllLines(
                issuedNumbersFile,
                lines.ToArray(),
                new UTF8Encoding(false)
            );
        }

        private int ReadSequence()
        {
            try
            {
                if (!File.Exists(sequenceFile))
                    return 1000;

                string text = File.ReadAllText(sequenceFile).Trim();

                int n;
                if (Int32.TryParse(text, out n) && n >= 1000)
                    return n;
            }
            catch
            {
            }

            return 1000;
        }

        private void WriteSequence(int number)
        {
            File.WriteAllText(
                sequenceFile,
                number.ToString(CultureInfo.InvariantCulture),
                new UTF8Encoding(false)
            );
        }

        private void RepairSequence()
        {
            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t != null && t.HawalaNo > 0)
                    issuedNumbers.Add(t.HawalaNo);
            }

            WriteIssuedNumbers();

            int max = MaxExistingHawala();
            int current = ReadSequence();

            if (max > current)
                WriteSequence(max);

            if (appData.NextHawalaNumber <= max)
                appData.NextHawalaNumber = max + 1;
        }

        private void NewTransaction()
        {
            SarafiSourceData sourceData =
                LoadSarafiSourceData(true);

            if (sourceData == null ||
                sourceData.Ledgers == null)
                return;

            HashSet<string> linked =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase
                );

            foreach (CustomerTransaction existing in appData.Transactions)
            {
                if (existing == null)
                    continue;

                if (!String.IsNullOrWhiteSpace(existing.SourceReceiptNo))
                    linked.Add(existing.SourceReceiptNo);
            }

            SarafiTransactionPickerDialog picker =
                new SarafiTransactionPickerDialog(
                    sourceData.Ledgers,
                    linked
                );

            if (picker.ShowDialog(this) != DialogResult.OK)
                return;

            SarafiSourceEntry source =
                picker.SelectedEntry;

            if (source == null)
                return;

            if (String.IsNullOrWhiteSpace(source.ReceiptNo))
            {
                MessageBox.Show(
                    "این حواله Receipt No ندارد؛ ابتدا برنامه اول را با نسخه نهایی باز و ذخیره کن.",
                    "Receipt No لازم است",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (linked.Contains(source.ReceiptNo))
            {
                MessageBox.Show(
                    "این Receipt No قبلاً در دفتر قرض ثبت شده است.",
                    "تکراری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            LinkedDebtDialog dlg =
                new LinkedDebtDialog(
                    source,
                    picker.SelectedLedgerName
                );

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            CustomerTransaction t =
                new CustomerTransaction();

            t.SourceEntryID =
                source.ID ?? "";

            t.SourceReceiptNo =
                source.ReceiptNo ?? "";

            t.SourceHawalaNo =
                source.HawalaNo ?? "";

            t.SourceLedgerName =
                picker.SelectedLedgerName ?? "";

            int legacyHawala;

            if (Int32.TryParse(
                    source.HawalaNo,
                    out legacyHawala) &&
                legacyHawala > 0)
            {
                t.HawalaNo = legacyHawala;
            }

            t.Date =
                dlg.TransactionDate;

            t.CustomerName =
                dlg.CustomerName;

            t.Phone =
                dlg.Phone;

            t.TotalAmount =
                dlg.TotalAmount;

            t.Currency =
                String.IsNullOrWhiteSpace(dlg.Currency)
                ? "AUD"
                : dlg.Currency;

            t.Details =
                dlg.Details;

            if (dlg.InitialPayment > 0m)
            {
                PaymentRecord p =
                    new PaymentRecord();

                p.Date =
                    dlg.TransactionDate;

                p.Amount =
                    dlg.InitialPayment;

                p.Details =
                    "پرداخت اولیه";

                t.Payments.Add(p);
            }

            appData.Transactions.Add(t);
            MarkDirty();

            if (!SaveData(true))
            {
                appData.Transactions.Remove(t);
                return;
            }

            ReloadGrid();
            SelectTransaction(t);

            ShowStatus(
                "✓ قرض به Receipt No " +
                t.SourceReceiptNo +
                " وصل شد"
            );
        }

        private void EditSelectedTransaction()
        {
            CustomerTransaction t = SelectedTransaction();

            if (t == null)
            {
                MessageBox.Show("یک معامله را انتخاب کن.", "انتخاب معامله",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (t.IsVoided)
            {
                MessageBox.Show(
                    "معامله باطل‌شده قابل ویرایش نیست؛ سابقه آن برای حسابداری محفوظ است.",
                    "معامله باطل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            TransactionDialog dlg = new TransactionDialog(t, t.DisplayHawala());

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            if (dlg.TotalAmount < t.PaidAmount())
            {
                MessageBox.Show(
                    "مبلغ کل نمی‌تواند از مجموع پرداخت‌های ثبت‌شده کمتر باشد.\n" +
                    "پرداخت شده: " + MoneyUtil.FormatMoney(t.PaidAmount()) + " " + t.Currency,
                    "مبلغ نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            t.Date = dlg.TransactionDate;
            t.CustomerName = dlg.CustomerName;
            t.Phone = dlg.Phone;
            t.TotalAmount = dlg.TotalAmount;
            t.Currency = dlg.Currency;
            t.Details = dlg.Details;

            MarkDirty();
            SaveData(true);
            ReloadGrid();
            SelectTransaction(t);
            ShowStatus("✓ معامله ویرایش شد");
        }

        private void AddPayment()
        {
            CustomerTransaction t = SelectedTransaction();

            if (t == null)
            {
                MessageBox.Show("یک معامله را انتخاب کن.", "انتخاب معامله",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (t.IsVoided)
            {
                MessageBox.Show(
                    "برای معامله باطل‌شده نمی‌توان پرداخت ثبت کرد.",
                    "معامله باطل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (t.RemainingAmount() <= 0m)
            {
                MessageBox.Show(
                    "این معامله کاملاً تصفیه شده است.",
                    "تصفیه شده",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            PaymentDialog dlg = new PaymentDialog(t);

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            PaymentRecord p = new PaymentRecord();
            p.Date = dlg.PaymentDate;
            p.Amount = dlg.Amount;
            p.Details = dlg.Details;
            t.Payments.Add(p);

            MarkDirty();
            SaveData(true);
            ReloadGrid();
            SelectTransaction(t);
            ShowStatus("✓ پرداخت ثبت شد");
        }

        private void ShowPaymentHistory()
        {
            CustomerTransaction t = SelectedTransaction();

            if (t == null)
            {
                MessageBox.Show("یک معامله را انتخاب کن.", "انتخاب معامله",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PaymentHistoryDialog dlg = new PaymentHistoryDialog(
                t,
                delegate
                {
                    MarkDirty();
                    SaveData(true);
                    ReloadGrid();
                    SelectTransaction(t);
                }
            );

            dlg.ShowDialog(this);

            ReloadGrid();
            SelectTransaction(t);
        }

        private void VoidTransaction()
        {
            CustomerTransaction t = SelectedTransaction();

            if (t == null)
            {
                MessageBox.Show("یک معامله را انتخاب کن.", "انتخاب معامله",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (t.IsVoided)
            {
                MessageBox.Show(
                    "این معامله قبلاً باطل شده است.",
                    "معامله باطل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult answer = MessageBox.Show(
                "حساب قرض مربوط به حواله " + t.DisplayHawala() + " باطل شود؟\n\n" +
                "«باطل» یعنی معامله لغو شده است. حذف نمی‌شود، نمبر حواله آن دوباره استفاده نمی‌شود، " +
                "و مبلغ آن در مجموع معاملات، پرداخت‌ها و قرض‌ها حساب نمی‌شود.",
                "تأیید ابطال معامله",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (answer != DialogResult.Yes)
                return;

            CreateBackup(false);

            t.IsVoided = true;
            MarkDirty();
            SaveData(true);
            ReloadGrid();
            SelectTransaction(t);
            ShowStatus("✓ معامله باطل شد و سابقه آن محفوظ ماند");
        }

        private void DeleteSelectedTransaction()
        {
            CustomerTransaction t =
                SelectedTransaction();

            if (t == null)
            {
                MessageBox.Show(
                    "یک ردیف را انتخاب کن.",
                    "حذف ردیف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            string receipt =
                String.IsNullOrWhiteSpace(t.SourceReceiptNo)
                ? "(بدون Receipt No اصلی)"
                : t.SourceReceiptNo;

            string paymentWarning =
                t.Payments != null &&
                t.Payments.Count > 0
                ? "\nاین ردیف " +
                  t.Payments.Count.ToString(
                      CultureInfo.InvariantCulture
                  ) +
                  " پرداخت ثبت‌شده هم دارد و همه آنها حذف می‌شوند."
                : "";

            DialogResult first =
                MessageBox.Show(
                    "این ردیف برای همیشه از دفتر قرض حذف شود؟\n\n" +
                    "Receipt No اصلی: " +
                    receipt +
                    "\nحواله اصلی: " +
                    t.DisplayHawala() +
                    "\nمشتری: " +
                    (t.CustomerName ?? "") +
                    paymentWarning +
                    "\n\nقبل از حذف، برنامه به صورت خودکار Backup می‌گیرد.",
                    "تأیید حذف کامل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

            if (first != DialogResult.Yes)
                return;

            DialogResult second =
                MessageBox.Show(
                    "آخرین تأیید:\n\n" +
                    "«باطل کردن» سابقه را نگه می‌دارد، اما «حذف ردیف» آن را از دفتر قرض پاک می‌کند.\n\n" +
                    "واقعاً حذف شود؟",
                    "حذف دائمی ردیف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Stop
                );

            if (second != DialogResult.Yes)
                return;

            // Make an internal backup immediately before deletion.
            CreateBackup(false);

            int oldIndex =
                appData.Transactions.IndexOf(t);

            if (oldIndex < 0)
                return;

            appData.Transactions.RemoveAt(oldIndex);
            MarkDirty();

            if (!SaveData(true))
            {
                // Roll back in memory if the new JSON could not be saved.
                if (oldIndex > appData.Transactions.Count)
                    oldIndex = appData.Transactions.Count;

                appData.Transactions.Insert(
                    oldIndex,
                    t
                );

                MarkDirty();
                ReloadGrid();

                MessageBox.Show(
                    "حذف ذخیره نشد؛ ردیف دوباره به برنامه برگردانده شد.",
                    "حذف انجام نشد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            ReloadGrid();

            ShowStatus(
                "✓ ردیف از دفتر قرض حذف شد"
            );

            // Program 2 does not own the original Receipt No.
            // Program 1 remains unchanged. If the deletion was correcting a
            // mistaken debt record, the same original transaction can later
            // be linked to Program 2 again.
        }

        private void SelectTransaction(CustomerTransaction t)
        {
            if (t == null) return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (Object.ReferenceEquals(row.Tag, t))
                {
                    row.Selected = true;
                    try { grid.FirstDisplayedScrollingRowIndex = row.Index; }
                    catch { }
                    break;
                }
            }
        }

        private void ReloadGrid()
        {
            if (grid == null) return;

            string search = searchBox == null
                ? ""
                : searchBox.Text.Trim().ToLowerInvariant();

            string filter = statusFilter == null || statusFilter.SelectedItem == null
                ? "همه معاملات"
                : Convert.ToString(statusFilter.SelectedItem);

            grid.Rows.Clear();
            int no = 1;

            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t == null) continue;
                if (!MatchesFilter(t, search, filter)) continue;

                int idx = grid.Rows.Add();
                DataGridViewRow row = grid.Rows[idx];
                row.Tag = t;

                row.Cells["RowNo"].Value = no.ToString();
                row.Cells["Date"].Value = t.Date;
                row.Cells["SourceReceiptNo"].Value = t.DisplayReceipt();
                row.Cells["HawalaNo"].Value = t.DisplayHawala();
                row.Cells["CustomerName"].Value = t.CustomerName;
                row.Cells["Phone"].Value = t.Phone;
                row.Cells["TotalAmount"].Value = MoneyUtil.FormatMoney(t.TotalAmount);
                row.Cells["PaidAmount"].Value = MoneyUtil.FormatMoney(t.PaidAmount());
                row.Cells["Remaining"].Value = MoneyUtil.FormatMoney(t.RemainingAmount());
                row.Cells["Currency"].Value = t.Currency;
                row.Cells["Status"].Value = t.Status();
                row.Cells["Details"].Value = t.Details;

                no++;
            }

            UpdateSummaryCards();
        }

        private bool MatchesFilter(CustomerTransaction t, string search, string filter)
        {
            if (search.Length > 0)
            {
                string haystack =
                    (t.SourceReceiptNo ?? "") + " " +
                    (t.SourceHawalaNo ?? "") + " " +
                    (t.SourceLedgerName ?? "") + " " +
                    t.DisplayHawala() + " " +
                    (t.Date ?? "") + " " +
                    (t.CustomerName ?? "") + " " +
                    (t.Phone ?? "") + " " +
                    (t.Details ?? "") + " " +
                    (t.Currency ?? "");

                if (!haystack.ToLowerInvariant().Contains(search))
                    return false;
            }

            if (filter == "معاملات قرضدار" && t.Status() != "قرضدار")
                return false;

            if (filter == "معاملات تصفیه‌شده" && t.Status() != "تصفیه")
                return false;

            if (filter == "معاملات باطل‌شده" && t.Status() != "باطل")
                return false;

            return true;
        }

        private void ApplyFilter()
        {
            ReloadGrid();
        }

        private Dictionary<string, decimal> TotalsByCurrency(int mode)
        {
            Dictionary<string, decimal> totals =
                new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (CustomerTransaction t in appData.Transactions)
            {
                // Voided transactions are intentionally excluded from financial totals.
                if (t == null || t.IsVoided) continue;

                string currency =
                    String.IsNullOrWhiteSpace(t.Currency) ? "AUD" : t.Currency;

                decimal value = 0m;

                if (mode == 0) value = t.TotalAmount;
                else if (mode == 1) value = t.PaidAmount();
                else if (mode == 2) value = t.RemainingAmount();

                if (!totals.ContainsKey(currency))
                    totals[currency] = 0m;

                totals[currency] += value;
            }

            return totals;
        }

        private string FormatCurrencyTotals(Dictionary<string, decimal> totals)
        {
            if (totals.Count == 0)
                return "0";

            List<string> keys = new List<string>(totals.Keys);
            keys.Sort();

            List<string> parts = new List<string>();

            foreach (string key in keys)
                parts.Add(key + " " + MoneyUtil.FormatMoney(totals[key]));

            return String.Join("  |  ", parts.ToArray());
        }

        private void UpdateSummaryCards()
        {
            lblTransactions.Text = FormatCurrencyTotals(TotalsByCurrency(0));
            lblPaid.Text = FormatCurrencyTotals(TotalsByCurrency(1));
            lblDebt.Text = FormatCurrencyTotals(TotalsByCurrency(2));

            int count = 0;

            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t != null && !t.IsVoided && t.Status() == "قرضدار")
                    count++;
            }

            lblDebtors.Text = count.ToString();
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            CustomerTransaction t = grid.Rows[e.RowIndex].Tag as CustomerTransaction;
            if (t == null) return;

            if (t.IsVoided)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(238, 238, 238);
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
            }
            else if (t.Status() == "تصفیه")
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(231, 246, 236);
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(28, 80, 50);
            }
            else
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 233);
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(93, 61, 24);
            }
        }

        private void MarkDirty()
        {
            dirty = true;
        }

        private void LoadData()
        {
            try
            {
                if (!File.Exists(dataFile))
                {
                    appData = new AppData();
                    return;
                }

                string json = File.ReadAllText(dataFile, Encoding.UTF8);

                if (String.IsNullOrWhiteSpace(json))
                {
                    appData = new AppData();
                    return;
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = Int32.MaxValue;
                appData = serializer.Deserialize<AppData>(json);

                if (appData == null)
                    appData = new AppData();

                if (appData.Transactions == null)
                    appData.Transactions = new List<CustomerTransaction>();

                foreach (CustomerTransaction t in appData.Transactions)
                {
                    if (t == null) continue;
                    if (t.Payments == null) t.Payments = new List<PaymentRecord>();
                    if (String.IsNullOrWhiteSpace(t.ID)) t.ID = Guid.NewGuid().ToString();

                    if (t.SourceEntryID == null) t.SourceEntryID = "";
                    if (t.SourceReceiptNo == null) t.SourceReceiptNo = "";
                    if (t.SourceHawalaNo == null) t.SourceHawalaNo = "";
                    if (t.SourceLedgerName == null) t.SourceLedgerName = "";

                    if (String.IsNullOrWhiteSpace(t.Currency)) t.Currency = "AUD";
                }

                ValidateLinkedDebtRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "اطلاعات برنامه خوانده نشد. فایل قبلی حذف نشده است.\n\n" + ex.Message,
                    "حساب مشتریان مالک",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                appData = new AppData();
            }
        }

        private void ValidateLinkedDebtRecords()
        {
            HashSet<string> linkedReceipts =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase
                );

            HashSet<int> legacyHawalas =
                new HashSet<int>();

            foreach (CustomerTransaction t in appData.Transactions)
            {
                if (t == null)
                    continue;

                if (t.IsLinkedToSarafi())
                {
                    if (String.IsNullOrWhiteSpace(t.SourceReceiptNo))
                    {
                        throw new Exception(
                            "یک حساب قرض به برنامه اول وصل است اما Receipt No اصلی ندارد."
                        );
                    }

                    if (!linkedReceipts.Add(t.SourceReceiptNo.Trim()))
                    {
                        throw new Exception(
                            "یک Receipt No اصلی دوبار در دفتر قرض ثبت شده است: " +
                            t.SourceReceiptNo +
                            "\nبرای امنیت، ذخیره متوقف شد."
                        );
                    }
                }
                else
                {
                    // Old records from the previous standalone debt program
                    // remain valid and are preserved for backward compatibility.
                    if (t.HawalaNo > 0)
                    {
                        if (!legacyHawalas.Add(t.HawalaNo))
                        {
                            throw new Exception(
                                "نمبر حواله قدیمی تکراری پیدا شد: " +
                                t.HawalaNo
                            );
                        }
                    }
                }
            }
        }

        private bool SaveData(bool silent)
        {
            try
            {
                ValidateLinkedDebtRecords();

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = Int32.MaxValue;

                string json = serializer.Serialize(appData);
                string tempFile = dataFile + ".tmp";

                File.WriteAllText(tempFile, json, new UTF8Encoding(false));

                if (File.Exists(dataFile))
                    File.Copy(tempFile, dataFile, true);
                else
                    File.Move(tempFile, dataFile);

                if (File.Exists(tempFile))
                    File.Delete(tempFile);

                dirty = false;

                if (!silent)
                    ShowStatus("✓ اطلاعات ذخیره شد");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "ذخیره انجام نشد.\n\n" + ex.Message,
                    "خطا در ذخیره",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }

        private string CreateBackupFile()
        {
            if (!SaveData(true))
                throw new Exception("ابتدا ذخیره اطلاعات ناموفق شد.");

            string name =
                "customer_debts_" +
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") +
                ".json";

            string destination = Path.Combine(backupDir, name);
            File.Copy(dataFile, destination, true);
            return destination;
        }

        private void CreateBackup(bool showMessage)
        {
            try
            {
                string destination = CreateBackupFile();

                if (showMessage)
                {
                    MessageBox.Show(
                        "پشتیبان ساخته شد:\n\n" + destination,
                        "پشتیبان",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                if (showMessage)
                {
                    MessageBox.Show(
                        "پشتیبان ساخته نشد.\n\n" + ex.Message,
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void CreateDailyBackupIfNeeded()
        {
            try
            {
                if (!File.Exists(dataFile))
                {
                    SaveData(true);
                    return;
                }

                string[] files =
                    Directory.GetFiles(backupDir, "customer_debts_*.json");

                DateTime latest = DateTime.MinValue;

                foreach (string file in files)
                {
                    DateTime t = File.GetLastWriteTime(file);
                    if (t > latest) latest = t;
                }

                if (latest.Date < DateTime.Today)
                    CreateBackup(false);
            }
            catch
            {
            }
        }

        private void RestoreBackup()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = backupDir;
            dlg.Filter = "Customer debt backup (*.json)|*.json|All files (*.*)|*.*";
            dlg.Title = "فایل پشتیبان را انتخاب کن";

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            DialogResult answer = MessageBox.Show(
                "اطلاعات فعلی با این پشتیبان جایگزین شود؟\n" +
                "قبل از بازیابی از وضعیت فعلی پشتیبان ساخته می‌شود.\n\n" +
                "نمبرهای حواله‌ای که قبلاً صادر شده‌اند دوباره استفاده نخواهند شد.",
                "بازیابی پشتیبان",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer != DialogResult.Yes)
                return;

            try
            {
                CreateBackupFile();

                string selectedJson = File.ReadAllText(dlg.FileName, Encoding.UTF8);

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = Int32.MaxValue;

                AppData restored = serializer.Deserialize<AppData>(selectedJson);

                if (restored == null || restored.Transactions == null)
                    throw new Exception("فایل پشتیبان معتبر نیست.");

                HashSet<string> linkedReceipts =
                    new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase
                    );

                foreach (CustomerTransaction t in restored.Transactions)
                {
                    if (t == null)
                        continue;

                    if (t.SourceEntryID == null) t.SourceEntryID = "";
                    if (t.SourceReceiptNo == null) t.SourceReceiptNo = "";
                    if (t.SourceHawalaNo == null) t.SourceHawalaNo = "";
                    if (t.SourceLedgerName == null) t.SourceLedgerName = "";
                    if (t.Payments == null) t.Payments = new List<PaymentRecord>();

                    if (t.IsLinkedToSarafi())
                    {
                        if (String.IsNullOrWhiteSpace(t.SourceReceiptNo))
                            throw new Exception("فایل پشتیبان دارای حساب قرض لینک‌شده بدون Receipt No است.");

                        if (!linkedReceipts.Add(t.SourceReceiptNo.Trim()))
                            throw new Exception(
                                "فایل پشتیبان یک Receipt No اصلی را دوبار دارد: " +
                                t.SourceReceiptNo
                            );
                    }
                }

                appData = restored;

                // Legacy standalone Hawala sequence is preserved only for old records.
                foreach (CustomerTransaction t in appData.Transactions)
                {
                    if (t != null && t.HawalaNo > 0)
                        issuedNumbers.Add(t.HawalaNo);
                }

                WriteIssuedNumbers();
                RepairSequence();

                MarkDirty();
                SaveData(true);
                ReloadGrid();

                MessageBox.Show(
                    "پشتیبان بازیابی شد.\nلینک Receipt No های برنامه اول محفوظ ماند.",
                    "بازیابی موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "بازیابی انجام نشد.\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string CsvValue(string value)
        {
            if (value == null) value = "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void ExportCsv()
        {
            if (!SaveData(true))
                return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.InitialDirectory = exportDir;
            dlg.Filter = "Excel CSV (*.csv)|*.csv";
            dlg.FileName =
                "customer_debts_" +
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm") +
                ".csv";
            dlg.Title = "خروجی Excel";

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(
                    CsvValue("ردیف") + "," +
                    CsvValue("تاریخ") + "," +
                    CsvValue("Receipt No اصلی") + "," +
                    CsvValue("حواله اصلی") + "," +
                    CsvValue("صفحه / همکار برنامه اول") + "," +
                    CsvValue("نام مشتری") + "," +
                    CsvValue("تلفن") + "," +
                    CsvValue("مبلغ کل") + "," +
                    CsvValue("پرداخت شده") + "," +
                    CsvValue("باقی قرض") + "," +
                    CsvValue("ارز") + "," +
                    CsvValue("وضعیت") + "," +
                    CsvValue("تفصیلات")
                );

                int no = 1;

                foreach (CustomerTransaction t in appData.Transactions)
                {
                    if (t == null) continue;

                    sb.AppendLine(
                        CsvValue(no.ToString()) + "," +
                        CsvValue(t.Date) + "," +
                        CsvValue(t.SourceReceiptNo) + "," +
                        CsvValue(t.DisplayHawala()) + "," +
                        CsvValue(t.SourceLedgerName) + "," +
                        CsvValue(t.CustomerName) + "," +
                        CsvValue(t.Phone) + "," +
                        CsvValue(MoneyUtil.FormatMoney(t.TotalAmount)) + "," +
                        CsvValue(MoneyUtil.FormatMoney(t.PaidAmount())) + "," +
                        CsvValue(MoneyUtil.FormatMoney(t.RemainingAmount())) + "," +
                        CsvValue(t.Currency) + "," +
                        CsvValue(t.Status()) + "," +
                        CsvValue(t.Details)
                    );

                    no++;
                }

                File.WriteAllText(
                    dlg.FileName,
                    sb.ToString(),
                    new UTF8Encoding(true)
                );

                MessageBox.Show(
                    "خروجی Excel ساخته شد:\n\n" + dlg.FileName,
                    "خروجی موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خروجی ساخته نشد.\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ResolveSarafiDataFile()
        {
            sarafiDataFile = "";

            try
            {
                DirectoryInfo parent =
                    Directory.GetParent(appDir);

                if (parent != null)
                {
                    string sibling =
                        Path.Combine(
                            parent.FullName,
                            "01_SarafiMalek",
                            "Data",
                            "sarafi_malek_data.json"
                        );

                    if (File.Exists(sibling))
                    {
                        sarafiDataFile = sibling;
                        SaveSarafiLinkPath();
                        return;
                    }
                }
            }
            catch
            {
            }

            try
            {
                if (File.Exists(sarafiLinkFile))
                {
                    string saved =
                        File.ReadAllText(
                            sarafiLinkFile,
                            Encoding.UTF8
                        ).Trim();

                    if (File.Exists(saved))
                        sarafiDataFile = saved;
                }
            }
            catch
            {
            }
        }

        private void SaveSarafiLinkPath()
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(sarafiDataFile))
                {
                    File.WriteAllText(
                        sarafiLinkFile,
                        sarafiDataFile,
                        new UTF8Encoding(false)
                    );
                }
            }
            catch
            {
            }
        }

        private void UpdateConnectionLabel()
        {
            if (lblConnection == null)
                return;

            if (!String.IsNullOrWhiteSpace(sarafiDataFile) &&
                File.Exists(sarafiDataFile))
            {
                lblConnection.Text =
                    "✓ متصل به داده‌های صرافی مالک";

                lblConnection.ForeColor =
                    Color.SeaGreen;
            }
            else
            {
                lblConnection.Text =
                    "⚠ اتصال به صرافی مالک پیدا نشد";

                lblConnection.ForeColor =
                    Color.Firebrick;
            }
        }

        private void ConnectToSarafiMalik()
        {
            OpenFileDialog dlg =
                new OpenFileDialog();

            dlg.Title =
                "فایل داده برنامه صرافی مالک را انتخاب کن";

            dlg.Filter =
                "Sarafi Malik data (sarafi_malek_data.json)|sarafi_malek_data.json|JSON files (*.json)|*.json";

            try
            {
                DirectoryInfo parent =
                    Directory.GetParent(appDir);

                if (parent != null)
                {
                    string candidate =
                        Path.Combine(
                            parent.FullName,
                            "01_SarafiMalek",
                            "Data"
                        );

                    if (Directory.Exists(candidate))
                        dlg.InitialDirectory = candidate;
                }
            }
            catch
            {
            }

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string selected =
                    dlg.FileName;

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength =
                    Int32.MaxValue;

                string json =
                    File.ReadAllText(
                        selected,
                        Encoding.UTF8
                    );

                SarafiSourceData test =
                    serializer.Deserialize<SarafiSourceData>(
                        json
                    );

                if (test == null ||
                    test.Ledgers == null)
                {
                    throw new Exception(
                        "این فایل داده معتبر صرافی مالک نیست."
                    );
                }

                sarafiDataFile = selected;
                SaveSarafiLinkPath();
                UpdateConnectionLabel();

                MessageBox.Show(
                    "برنامه دوم به داده‌های صرافی مالک وصل شد.\n\n" +
                    "این برنامه فایل برنامه اول را فقط می‌خواند و هیچ چیزی داخل آن تغییر نمی‌دهد.",
                    "اتصال موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "اتصال انجام نشد.\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private SarafiSourceData LoadSarafiSourceData(
            bool interactive)
        {
            ResolveSarafiDataFile();
            UpdateConnectionLabel();

            if (String.IsNullOrWhiteSpace(sarafiDataFile) ||
                !File.Exists(sarafiDataFile))
            {
                if (interactive)
                {
                    DialogResult answer =
                        MessageBox.Show(
                            "داده‌های برنامه «صرافی مالک» پیدا نشد.\n" +
                            "می‌خواهی حالا فایل sarafi_malek_data.json را انتخاب کنی؟",
                            "اتصال به برنامه اول",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                    if (answer == DialogResult.Yes)
                    {
                        ConnectToSarafiMalik();

                        if (String.IsNullOrWhiteSpace(sarafiDataFile) ||
                            !File.Exists(sarafiDataFile))
                            return null;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }

            try
            {
                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength =
                    Int32.MaxValue;

                string json =
                    File.ReadAllText(
                        sarafiDataFile,
                        Encoding.UTF8
                    );

                SarafiSourceData data =
                    serializer.Deserialize<SarafiSourceData>(
                        json
                    );

                if (data == null)
                    throw new Exception(
                        "فایل داده برنامه اول خالی یا نامعتبر است."
                    );

                if (data.Ledgers == null)
                    data.Ledgers =
                        new List<SarafiSourceLedger>();

                foreach (SarafiSourceLedger ledger in data.Ledgers)
                {
                    if (ledger == null)
                        continue;

                    if (ledger.Entries == null)
                        ledger.Entries =
                            new List<SarafiSourceEntry>();
                }

                return data;
            }
            catch (Exception ex)
            {
                UpdateConnectionLabel();

                if (interactive)
                {
                    MessageBox.Show(
                        "خواندن داده‌های صرافی مالک انجام نشد.\n\n" +
                        ex.Message,
                        "خطا در اتصال",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

                return null;
            }
        }

        private void OpenProgramFolder()
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", appDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "فولدر باز نشد.\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ShowStatus(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.FromArgb(18, 105, 112);
            statusTimer.Stop();
            statusTimer.Start();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                NewTransaction();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                SaveData(false);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                searchBox.Focus();
                searchBox.SelectAll();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.Delete)
            {
                DeleteSelectedTransaction();
                e.SuppressKeyPress = true;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;
            autoSaveTimer.Stop();
            SaveData(true);
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "برنامه با خطای غیرمنتظره روبه‌رو شد.\n\n" + ex.Message,
                    "حساب مشتریان مالک",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
