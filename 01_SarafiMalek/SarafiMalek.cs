
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace SarafiMalek
{
    public class LedgerEntry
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
        public string TransferReference { get; set; }

        // Optional receipt fields for Australian money-transfer receipts.
        public string FeeAUD { get; set; }
        public string ExchangeRate { get; set; }

        // Stored inside the JSON backup as PNG Base64 so the signature
        // stays with the transaction when the Data folder is copied/restored.
        public string SignaturePngBase64 { get; set; }
        public string SignatureCapturedAt { get; set; }

        public string Details { get; set; }
        public string AmountAFN { get; set; }
        public string ReceivedUSD { get; set; }
        public string PaidUSD { get; set; }

        public bool Settled { get; set; }

        public int PrintCount { get; set; }
        public string LastPrintedAt { get; set; }
        public string LastPrinterName { get; set; }

        public LedgerEntry()
        {
            ID = Guid.NewGuid().ToString();
            ReceiptNo = "";
            PersianDate = "";
            HawalaNo = "";

            SenderName = "";
            SenderPhone = "";
            SenderEmail = "";

            ReceiverName = "";
            ReceiverPhone = "";

            Destination = "";
            TransferReference = "";

            FeeAUD = "";
            ExchangeRate = "";

            SignaturePngBase64 = "";
            SignatureCapturedAt = "";

            Details = "";
            AmountAFN = "";
            ReceivedUSD = "";
            PaidUSD = "";

            Settled = false;

            PrintCount = 0;
            LastPrintedAt = "";
            LastPrinterName = "";
        }
    }

    public class PersonLedger
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public List<LedgerEntry> Entries { get; set; }

        public PersonLedger()
        {
            ID = Guid.NewGuid().ToString();
            Name = "حساب اصلی";
            Entries = new List<LedgerEntry>();
        }
    }

    public class ReceiptSettings
    {
        public string BusinessName { get; set; }
        public string ReceiptTitle { get; set; }

        public string BusinessPhone { get; set; }
        public string BusinessEmail { get; set; }
        public string BusinessAddress { get; set; }
        public string ABN { get; set; }

        public string PrinterName { get; set; }
        public bool ShowSignatureLine { get; set; }

        public ReceiptSettings()
        {
            BusinessName = "SARAFI MALIK";
            ReceiptTitle = "MONEY TRANSFER RECEIPT";
            BusinessPhone = "";
            BusinessEmail = "";
            BusinessAddress = "";
            ABN = "";
            PrinterName = "";
            ShowSignatureLine = true;
        }
    }

    public class AppData
    {
        public string ActiveLedgerID { get; set; }
        public List<PersonLedger> Ledgers { get; set; }
        public ReceiptSettings ReceiptSettings { get; set; }

        // Global receipt registry. This is deliberately stored inside the
        // JSON backup as well as mirrored to Data\issued_receipt_numbers.txt.
        // A receipt number is never re-used, even if its row is later deleted.
        public List<string> IssuedReceiptNumbers { get; set; }
        public long ReceiptSequence { get; set; }

        public AppData()
        {
            ActiveLedgerID = "";
            Ledgers = new List<PersonLedger>();
            ReceiptSettings = new ReceiptSettings();
            IssuedReceiptNumbers = new List<string>();
            ReceiptSequence = 0;
        }
    }

    public static class EntryUtil
    {
        public static void Normalize(LedgerEntry entry)
        {
            if (entry == null)
                return;

            if (String.IsNullOrWhiteSpace(entry.ID))
                entry.ID = Guid.NewGuid().ToString();

            if (entry.PersianDate == null) entry.PersianDate = "";
            if (entry.HawalaNo == null) entry.HawalaNo = "";

            if (entry.SenderName == null) entry.SenderName = "";
            if (entry.SenderPhone == null) entry.SenderPhone = "";
            if (entry.SenderEmail == null) entry.SenderEmail = "";

            if (entry.ReceiverName == null) entry.ReceiverName = "";
            if (entry.ReceiverPhone == null) entry.ReceiverPhone = "";

            if (entry.Destination == null) entry.Destination = "";
            if (entry.TransferReference == null) entry.TransferReference = "";

            if (entry.FeeAUD == null) entry.FeeAUD = "";
            if (entry.ExchangeRate == null) entry.ExchangeRate = "";

            if (entry.SignaturePngBase64 == null) entry.SignaturePngBase64 = "";
            if (entry.SignatureCapturedAt == null) entry.SignatureCapturedAt = "";

            if (entry.Details == null) entry.Details = "";
            if (entry.AmountAFN == null) entry.AmountAFN = "";
            if (entry.ReceivedUSD == null) entry.ReceivedUSD = "";
            if (entry.PaidUSD == null) entry.PaidUSD = "";

            if (entry.LastPrintedAt == null) entry.LastPrintedAt = "";
            if (entry.LastPrinterName == null) entry.LastPrinterName = "";

            if (entry.ReceiptNo == null)
                entry.ReceiptNo = "";
        }
    }

    public class TextPromptDialog : Form
    {
        private TextBox textBox;

        public string ResultText
        {
            get { return textBox.Text.Trim(); }
        }

        public TextPromptDialog(string title, string label, string initialValue)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 145);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            Label lbl = new Label();
            lbl.Text = label;
            lbl.AutoSize = true;
            lbl.Location = new Point(300, 20);
            Controls.Add(lbl);

            textBox = new TextBox();
            textBox.Width = 350;
            textBox.Location = new Point(32, 50);
            textBox.RightToLeft = RightToLeft.Yes;
            textBox.Text = initialValue ?? "";
            Controls.Add(textBox);

            Button ok = new Button();
            ok.Text = "تأیید";
            ok.Width = 90;
            ok.Height = 34;
            ok.Location = new Point(292, 92);
            ok.DialogResult = DialogResult.OK;
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 90;
            cancel.Height = 34;
            cancel.Location = new Point(192, 92);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;

            Shown += delegate
            {
                textBox.Focus();
                textBox.SelectAll();
            };
        }
    }

    public class ReceiptDetailsDialog : Form
    {
        private readonly LedgerEntry entry;

        private TextBox senderName;
        private TextBox senderPhone;
        private TextBox senderEmail;
        private TextBox receiverName;
        private TextBox receiverPhone;
        private TextBox destination;
        private TextBox reference;
        private TextBox feeAUD;
        private TextBox exchangeRate;

        public ReceiptDetailsDialog(LedgerEntry entry)
        {
            this.entry = entry;
            EntryUtil.Normalize(entry);

            Text = "جزئیات فرستنده و گیرنده";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(610, 555);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.Padding = new Padding(20);
            form.ColumnCount = 2;
            form.RowCount = 12;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            for (int i = 0; i < 11; i++)
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));

            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(form);

            AddReadOnly(form, 0, "نمبر رسید:", entry.ReceiptNo);
            AddReadOnly(form, 1, "نمبر حواله:", entry.HawalaNo);

            senderName = AddEdit(form, 2, "نام فرستنده:", entry.SenderName);
            senderPhone = AddEdit(form, 3, "تماس فرستنده:", entry.SenderPhone);
            senderEmail = AddEdit(form, 4, "ایمیل فرستنده:", entry.SenderEmail);

            receiverName = AddEdit(form, 5, "نام گیرنده:", entry.ReceiverName);
            receiverPhone = AddEdit(form, 6, "تماس گیرنده:", entry.ReceiverPhone);

            destination = AddEdit(form, 7, "کشور / شهر مقصد:", entry.Destination);
            reference = AddEdit(form, 8, "Reference اضافی:", entry.TransferReference);
            feeAUD = AddEdit(form, 9, "Fee (AUD):", entry.FeeAUD);
            exchangeRate = AddEdit(form, 10, "Exchange Rate:", entry.ExchangeRate);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.Padding = new Padding(0, 9, 0, 0);

            Button save = new Button();
            save.Text = "ذخیره جزئیات";
            save.Width = 125;
            save.Height = 36;
            save.BackColor = Color.FromArgb(255, 193, 7);
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += delegate
            {
                entry.SenderName = senderName.Text.Trim();
                entry.SenderPhone = senderPhone.Text.Trim();
                entry.SenderEmail = senderEmail.Text.Trim();
                entry.ReceiverName = receiverName.Text.Trim();
                entry.ReceiverPhone = receiverPhone.Text.Trim();
                entry.Destination = destination.Text.Trim();
                entry.TransferReference = reference.Text.Trim();
                entry.FeeAUD = feeAUD.Text.Trim();
                entry.ExchangeRate = exchangeRate.Text.Trim();

                DialogResult = DialogResult.OK;
                Close();
            };

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 95;
            cancel.Height = 36;
            cancel.DialogResult = DialogResult.Cancel;

            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);

            form.Controls.Add(buttons, 0, 11);
            form.SetColumnSpan(buttons, 2);

            AcceptButton = save;
            CancelButton = cancel;

            Shown += delegate { senderName.Focus(); };
        }

        private Label MakeLabel(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleRight;
            return l;
        }

        private void AddReadOnly(TableLayoutPanel form, int row, string label, string value)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.ReadOnly = true;
            box.BackColor = Color.FromArgb(245, 245, 245);
            box.Text = value ?? "";
            box.RightToLeft = RightToLeft.No;

            form.Controls.Add(box, 0, row);
            form.Controls.Add(MakeLabel(label), 1, row);
        }

        private TextBox AddEdit(TableLayoutPanel form, int row, string label, string value)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Text = value ?? "";
            box.RightToLeft = RightToLeft.Yes;

            form.Controls.Add(box, 0, row);
            form.Controls.Add(MakeLabel(label), 1, row);
            return box;
        }
    }

    public class ReceiptSettingsDialog : Form
    {
        private readonly ReceiptSettings settings;

        private TextBox businessName;
        private TextBox receiptTitle;
        private TextBox phone;
        private TextBox email;
        private TextBox address;
        private TextBox abn;
        private ComboBox printer;
        private CheckBox signature;

        public ReceiptSettingsDialog(ReceiptSettings settings)
        {
            this.settings = settings;

            Text = "تنظیمات رسید و پرینتر";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(650, 500);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.Padding = new Padding(20);
            form.ColumnCount = 2;
            form.RowCount = 10;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            for (int i = 0; i < 9; i++)
                form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(form);

            businessName = AddEdit(form, 0, "Business name:", settings.BusinessName);
            receiptTitle = AddEdit(form, 1, "Receipt title:", settings.ReceiptTitle);
            phone = AddEdit(form, 2, "Business phone:", settings.BusinessPhone);
            email = AddEdit(form, 3, "Business email:", settings.BusinessEmail);
            address = AddEdit(form, 4, "Business address:", settings.BusinessAddress);
            abn = AddEdit(form, 5, "ABN:", settings.ABN);

            printer = new ComboBox();
            printer.Dock = DockStyle.Fill;
            printer.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (string p in PrinterSettings.InstalledPrinters)
                printer.Items.Add(p);

            if (!String.IsNullOrWhiteSpace(settings.PrinterName) &&
                printer.Items.Contains(settings.PrinterName))
            {
                printer.SelectedItem = settings.PrinterName;
            }
            else if (printer.Items.Count > 0)
            {
                PrinterSettings ps = new PrinterSettings();

                if (!String.IsNullOrWhiteSpace(ps.PrinterName) &&
                    printer.Items.Contains(ps.PrinterName))
                    printer.SelectedItem = ps.PrinterName;
                else
                    printer.SelectedIndex = 0;
            }

            form.Controls.Add(printer, 0, 6);
            form.Controls.Add(MakeLabel("پرینتر رسید:"), 1, 6);

            signature = new CheckBox();
            signature.Text = "Customer signature line on receipt";
            signature.Checked = settings.ShowSignatureLine;
            signature.AutoSize = true;
            signature.Dock = DockStyle.Fill;
            form.Controls.Add(signature, 0, 7);
            form.SetColumnSpan(signature, 2);

            Label note = new Label();
            note.Text =
                "برای Star MCP30 بعد از نصب Driver ویندوز، نام پرینتر را از لیست بالا انتخاب کن. " +
                "عرض رسید روی 80mm آماده شده است.";
            note.Dock = DockStyle.Fill;
            note.TextAlign = ContentAlignment.MiddleRight;
            note.ForeColor = Color.DimGray;
            form.Controls.Add(note, 0, 8);
            form.SetColumnSpan(note, 2);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.Padding = new Padding(0, 10, 0, 0);

            Button save = new Button();
            save.Text = "ذخیره تنظیمات";
            save.Width = 125;
            save.Height = 36;
            save.BackColor = Color.FromArgb(255, 193, 7);
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += delegate
            {
                settings.BusinessName =
                    String.IsNullOrWhiteSpace(businessName.Text)
                    ? "SARAFI MALIK"
                    : businessName.Text.Trim();

                settings.ReceiptTitle =
                    String.IsNullOrWhiteSpace(receiptTitle.Text)
                    ? "MONEY TRANSFER RECEIPT"
                    : receiptTitle.Text.Trim();

                settings.BusinessPhone = phone.Text.Trim();
                settings.BusinessEmail = email.Text.Trim();
                settings.BusinessAddress = address.Text.Trim();
                settings.ABN = abn.Text.Trim();

                settings.PrinterName =
                    printer.SelectedItem == null
                    ? ""
                    : Convert.ToString(printer.SelectedItem);

                settings.ShowSignatureLine = signature.Checked;

                DialogResult = DialogResult.OK;
                Close();
            };

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 95;
            cancel.Height = 36;
            cancel.DialogResult = DialogResult.Cancel;

            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);

            form.Controls.Add(buttons, 0, 9);
            form.SetColumnSpan(buttons, 2);

            AcceptButton = save;
            CancelButton = cancel;
        }

        private Label MakeLabel(string text)
        {
            Label l = new Label();
            l.Text = text;
            l.Dock = DockStyle.Fill;
            l.TextAlign = ContentAlignment.MiddleRight;
            return l;
        }

        private TextBox AddEdit(TableLayoutPanel form, int row, string label, string value)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Text = value ?? "";
            box.RightToLeft = RightToLeft.No;

            form.Controls.Add(box, 0, row);
            form.Controls.Add(MakeLabel(label), 1, row);
            return box;
        }
    }




    public static class WacomSTUBridge
    {
        public static bool CaptureSignature(
            IWin32Window owner,
            LedgerEntry entry)
        {
            EntryUtil.Normalize(entry);

            string helperPath =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "WacomSTU",
                    "SarafiMalek.WacomSTU.dll"
                );

            if (!File.Exists(helperPath))
            {
                MessageBox.Show(
                    "Wacom STU integration is not installed yet.\n\n" +
                    "For the Wacom STU-540:\n" +
                    "1) Install the official Wacom STU SDK for Windows Desktop.\n" +
                    "2) Connect the STU-540 by USB.\n" +
                    "3) Close Sarafi Malik and run «Run Sarafi Malek.bat» again.\n\n" +
                    "The launcher will automatically build the Wacom helper when the SDK is detected.",
                    "Wacom STU-540",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return false;
            }

            try
            {
                System.Reflection.Assembly helperAssembly =
                    System.Reflection.Assembly.LoadFrom(helperPath);

                Type helperType =
                    helperAssembly.GetType(
                        "SarafiMalekWacomSTU.WacomSTUCapture",
                        true
                    );

                System.Reflection.MethodInfo captureMethod =
                    helperType.GetMethod(
                        "CaptureBase64",
                        System.Reflection.BindingFlags.Public |
                        System.Reflection.BindingFlags.Static
                    );

                if (captureMethod == null)
                    throw new Exception("Wacom capture method was not found.");

                string who =
                    String.IsNullOrWhiteSpace(entry.SenderName)
                    ? "Customer"
                    : entry.SenderName;

                object result =
                    captureMethod.Invoke(
                        null,
                        new object[] { who }
                    );

                string signatureBase64 =
                    result == null
                    ? ""
                    : Convert.ToString(result);

                if (String.IsNullOrWhiteSpace(signatureBase64))
                    return false;

                // Validate that the helper returned a real Base64 image.
                byte[] test =
                    Convert.FromBase64String(signatureBase64);

                if (test.Length < 32)
                    throw new Exception("The signature image returned by the pad is empty.");

                entry.SignaturePngBase64 =
                    signatureBase64;

                entry.SignatureCapturedAt =
                    DateTime.Now.ToString(
                        "yyyy-MM-dd HH:mm:ss"
                    );

                return true;
            }
            catch (System.Reflection.TargetInvocationException ex)
            {
                Exception real =
                    ex.InnerException ?? ex;

                MessageBox.Show(
                    "Wacom STU-540 signature capture failed.\n\n" +
                    real.Message +
                    "\n\nMake sure the STU SDK/driver is installed and the pad is connected by USB.",
                    "Wacom STU-540",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Wacom STU-540 signature capture failed.\n\n" +
                    ex.Message,
                    "Wacom STU-540",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
    }

    public class SignatureCaptureDialog : Form
    {
        private readonly LedgerEntry entry;
        private readonly Panel canvas;
        private Bitmap signatureBitmap;
        private bool drawing = false;
        private Point lastPoint;
        private bool hasInk = false;

        public SignatureCaptureDialog(LedgerEntry entry)
        {
            this.entry = entry;
            EntryUtil.Normalize(entry);

            Text = "امضای الکترونیکی مشتری";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 500);
            MinimumSize = new Size(680, 440);
            Font = new Font("Segoe UI", 10F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(18);
            layout.RowCount = 4;
            layout.ColumnCount = 1;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            Controls.Add(layout);

            Label title = new Label();
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleRight;
            title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            title.Text =
                "Customer Signature - " +
                (String.IsNullOrWhiteSpace(entry.SenderName)
                    ? "Selected transaction"
                    : entry.SenderName) +
                "\nبا ماوس، قلم یا صفحه لمسی داخل کادر امضا کن.";
            layout.Controls.Add(title, 0, 0);

            canvas = new Panel();
            canvas.Dock = DockStyle.Fill;
            canvas.BackColor = Color.White;
            canvas.BorderStyle = BorderStyle.FixedSingle;
            canvas.Cursor = Cursors.Cross;
            canvas.MouseDown += Canvas_MouseDown;
            canvas.MouseMove += Canvas_MouseMove;
            canvas.MouseUp += Canvas_MouseUp;
            canvas.Paint += Canvas_Paint;
            canvas.Resize += delegate { EnsureBitmap(); };
            layout.Controls.Add(canvas, 0, 1);

            Label note = new Label();
            note.Dock = DockStyle.Fill;
            note.TextAlign = ContentAlignment.MiddleRight;
            note.ForeColor = Color.DimGray;
            note.Text =
                "این کادر با Mouse/Touch/Stylus کار می‌کند. اگر Signature Pad اختصاصی مثل Wacom STU یا Topaz بخری، " +
                "برای اتصال مستقیم ممکن است Driver/SDK همان مدل لازم باشد.";
            layout.Controls.Add(note, 0, 2);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;

            Button save = new Button();
            save.Text = "ذخیره امضا";
            save.Width = 118;
            save.Height = 36;
            save.BackColor = Color.FromArgb(31, 38, 50);
            save.ForeColor = Color.White;
            save.FlatStyle = FlatStyle.Flat;
            save.FlatAppearance.BorderSize = 0;
            save.Click += delegate { SaveSignature(); };

            Button clear = new Button();
            clear.Text = "پاک کردن";
            clear.Width = 100;
            clear.Height = 36;
            clear.Click += delegate { ClearSignature(); };

            Button remove = new Button();
            remove.Text = "حذف امضای ذخیره‌شده";
            remove.Width = 155;
            remove.Height = 36;
            remove.Click += delegate
            {
                if (MessageBox.Show(
                    "امضای ذخیره‌شده این حواله حذف شود؟",
                    "حذف امضا",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    entry.SignaturePngBase64 = "";
                    entry.SignatureCapturedAt = "";
                    ClearSignature();
                }
            };

            Button cancel = new Button();
            cancel.Text = "انصراف";
            cancel.Width = 95;
            cancel.Height = 36;
            cancel.DialogResult = DialogResult.Cancel;

            buttons.Controls.Add(save);
            buttons.Controls.Add(clear);
            buttons.Controls.Add(remove);
            buttons.Controls.Add(cancel);

            layout.Controls.Add(buttons, 0, 3);

            CancelButton = cancel;

            Shown += delegate
            {
                EnsureBitmap();
                LoadExistingSignature();
            };
        }

        private void EnsureBitmap()
        {
            if (canvas.ClientSize.Width <= 0 || canvas.ClientSize.Height <= 0)
                return;

            if (signatureBitmap != null &&
                signatureBitmap.Width == canvas.ClientSize.Width &&
                signatureBitmap.Height == canvas.ClientSize.Height)
                return;

            Bitmap next = new Bitmap(
                Math.Max(1, canvas.ClientSize.Width),
                Math.Max(1, canvas.ClientSize.Height)
            );

            using (Graphics g = Graphics.FromImage(next))
            {
                g.Clear(Color.White);

                if (signatureBitmap != null)
                    g.DrawImage(signatureBitmap, new Rectangle(0, 0, next.Width, next.Height));
            }

            if (signatureBitmap != null)
                signatureBitmap.Dispose();

            signatureBitmap = next;
            canvas.Invalidate();
        }

        private void LoadExistingSignature()
        {
            if (String.IsNullOrWhiteSpace(entry.SignaturePngBase64))
                return;

            try
            {
                byte[] bytes = Convert.FromBase64String(entry.SignaturePngBase64);

                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image img = Image.FromStream(ms))
                {
                    EnsureBitmap();

                    using (Graphics g = Graphics.FromImage(signatureBitmap))
                    {
                        g.Clear(Color.White);
                        Rectangle target = FitRectangle(img.Size, signatureBitmap.Size);
                        g.DrawImage(img, target);
                    }
                }

                hasInk = true;
                canvas.Invalidate();
            }
            catch
            {
                // Keep the existing data untouched if a malformed legacy signature exists.
            }
        }

        private Rectangle FitRectangle(Size source, Size target)
        {
            if (source.Width <= 0 || source.Height <= 0)
                return new Rectangle(0, 0, target.Width, target.Height);

            float scale = Math.Min(
                (float)target.Width / source.Width,
                (float)target.Height / source.Height
            );

            int w = Math.Max(1, (int)(source.Width * scale));
            int h = Math.Max(1, (int)(source.Height * scale));

            return new Rectangle(
                (target.Width - w) / 2,
                (target.Height - h) / 2,
                w,
                h
            );
        }

        private void Canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            EnsureBitmap();
            drawing = true;
            lastPoint = e.Location;
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing || signatureBitmap == null)
                return;

            using (Graphics g = Graphics.FromImage(signatureBitmap))
            using (Pen pen = new Pen(Color.Black, 3.0F))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawLine(pen, lastPoint, e.Location);
            }

            lastPoint = e.Location;
            hasInk = true;
            canvas.Invalidate();
        }

        private void Canvas_MouseUp(object sender, MouseEventArgs e)
        {
            drawing = false;
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            if (signatureBitmap != null)
                e.Graphics.DrawImageUnscaled(signatureBitmap, 0, 0);
        }

        private void ClearSignature()
        {
            EnsureBitmap();

            if (signatureBitmap != null)
            {
                using (Graphics g = Graphics.FromImage(signatureBitmap))
                    g.Clear(Color.White);
            }

            hasInk = false;
            canvas.Invalidate();
        }

        private void SaveSignature()
        {
            if (!hasInk || signatureBitmap == null)
            {
                MessageBox.Show(
                    "ابتدا مشتری داخل کادر امضا کند.",
                    "امضا خالی است",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    signatureBitmap.Save(
                        ms,
                        System.Drawing.Imaging.ImageFormat.Png
                    );

                    entry.SignaturePngBase64 =
                        Convert.ToBase64String(ms.ToArray());
                }

                entry.SignatureCapturedAt =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "امضا ذخیره نشد.\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && signatureBitmap != null)
            {
                signatureBitmap.Dispose();
                signatureBitmap = null;
            }

            base.Dispose(disposing);
        }
    }


    public static class ReceiptQrCode
    {
        private const int Size = 25;          // QR Version 2
        private const int DataCodewords = 34; // Version 2-L
        private const int EccCodewords = 10;  // Version 2-L

        public static Bitmap CreateBitmap(
            string receiptNo,
            int pixelsPerModule)
        {
            if (String.IsNullOrWhiteSpace(receiptNo))
                throw new ArgumentException("Receipt number is empty.");

            byte[] payload =
                Encoding.ASCII.GetBytes(
                    receiptNo.Trim()
                );

            if (payload.Length > 32)
                throw new ArgumentException(
                    "Receipt number is too long for the compact QR format."
                );

            bool[,] modules =
                CreateModules(payload);

            if (pixelsPerModule < 2)
                pixelsPerModule = 2;

            int quiet = 4;
            int imageSize =
                (Size + quiet * 2) *
                pixelsPerModule;

            Bitmap bmp =
                new Bitmap(
                    imageSize,
                    imageSize
                );

            using (Graphics g =
                Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        if (!modules[y, x])
                            continue;

                        g.FillRectangle(
                            Brushes.Black,
                            (x + quiet) * pixelsPerModule,
                            (y + quiet) * pixelsPerModule,
                            pixelsPerModule,
                            pixelsPerModule
                        );
                    }
                }
            }

            return bmp;
        }

        private static bool[,] CreateModules(
            byte[] payload)
        {
            bool[,] modules =
                new bool[Size, Size];

            bool[,] function =
                new bool[Size, Size];

            DrawFinder(
                modules,
                function,
                3,
                3
            );

            DrawFinder(
                modules,
                function,
                Size - 4,
                3
            );

            DrawFinder(
                modules,
                function,
                3,
                Size - 4
            );

            // Timing patterns.
            for (int i = 0; i < Size; i++)
            {
                if (!function[6, i])
                    SetFunction(
                        modules,
                        function,
                        i,
                        6,
                        (i % 2) == 0
                    );

                if (!function[i, 6])
                    SetFunction(
                        modules,
                        function,
                        6,
                        i,
                        (i % 2) == 0
                    );
            }

            // Version 2 has one alignment pattern at (18,18).
            DrawAlignment(
                modules,
                function,
                18,
                18
            );

            int mask = 0;

            DrawFormatBits(
                modules,
                function,
                mask
            );

            byte[] dataCodewords =
                BuildDataCodewords(
                    payload
                );

            byte[] ecc =
                ReedSolomonRemainder(
                    dataCodewords,
                    EccCodewords
                );

            byte[] allCodewords =
                new byte[
                    dataCodewords.Length +
                    ecc.Length
                ];

            Buffer.BlockCopy(
                dataCodewords,
                0,
                allCodewords,
                0,
                dataCodewords.Length
            );

            Buffer.BlockCopy(
                ecc,
                0,
                allCodewords,
                dataCodewords.Length,
                ecc.Length
            );

            List<bool> bits =
                new List<bool>(
                    allCodewords.Length * 8
                );

            foreach (byte b in allCodewords)
            {
                for (int i = 7; i >= 0; i--)
                    bits.Add(
                        ((b >> i) & 1) != 0
                    );
            }

            int bitIndex = 0;

            for (
                int right = Size - 1;
                right >= 1;
                right -= 2)
            {
                if (right == 6)
                    right = 5;

                for (
                    int vert = 0;
                    vert < Size;
                    vert++)
                {
                    bool upward =
                        ((right + 1) & 2) == 0;

                    int y =
                        upward
                        ? Size - 1 - vert
                        : vert;

                    for (int j = 0; j < 2; j++)
                    {
                        int x =
                            right - j;

                        if (function[y, x])
                            continue;

                        bool bit =
                            bitIndex < bits.Count
                            ? bits[bitIndex]
                            : false;

                        bitIndex++;

                        // Mask pattern 0.
                        if (((x + y) % 2) == 0)
                            bit = !bit;

                        modules[y, x] = bit;
                    }
                }
            }

            return modules;
        }

        private static byte[] BuildDataCodewords(
            byte[] payload)
        {
            List<bool> bits =
                new List<bool>();

            // Byte mode = 0100.
            AppendBits(
                bits,
                0x4,
                4
            );

            // Versions 1-9 use an 8-bit character count for byte mode.
            AppendBits(
                bits,
                payload.Length,
                8
            );

            foreach (byte b in payload)
                AppendBits(
                    bits,
                    b,
                    8
                );

            int capacity =
                DataCodewords * 8;

            int terminator =
                Math.Min(
                    4,
                    capacity - bits.Count
                );

            for (int i = 0; i < terminator; i++)
                bits.Add(false);

            while ((bits.Count % 8) != 0)
                bits.Add(false);

            List<byte> data =
                new List<byte>();

            for (
                int i = 0;
                i < bits.Count;
                i += 8)
            {
                int value = 0;

                for (int j = 0; j < 8; j++)
                {
                    value =
                        (value << 1) |
                        (bits[i + j] ? 1 : 0);
                }

                data.Add(
                    (byte)value
                );
            }

            bool toggle = false;

            while (data.Count < DataCodewords)
            {
                data.Add(
                    toggle
                    ? (byte)0x11
                    : (byte)0xEC
                );

                toggle = !toggle;
            }

            return data.ToArray();
        }

        private static void AppendBits(
            List<bool> bits,
            int value,
            int length)
        {
            for (
                int i = length - 1;
                i >= 0;
                i--)
            {
                bits.Add(
                    ((value >> i) & 1) != 0
                );
            }
        }

        private static void DrawFinder(
            bool[,] modules,
            bool[,] function,
            int cx,
            int cy)
        {
            for (int dy = -4; dy <= 4; dy++)
            {
                for (int dx = -4; dx <= 4; dx++)
                {
                    int x = cx + dx;
                    int y = cy + dy;

                    if (
                        x < 0 ||
                        y < 0 ||
                        x >= Size ||
                        y >= Size)
                        continue;

                    int dist =
                        Math.Max(
                            Math.Abs(dx),
                            Math.Abs(dy)
                        );

                    bool dark =
                        dist != 2 &&
                        dist != 4;

                    SetFunction(
                        modules,
                        function,
                        x,
                        y,
                        dark
                    );
                }
            }
        }

        private static void DrawAlignment(
            bool[,] modules,
            bool[,] function,
            int cx,
            int cy)
        {
            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    bool dark =
                        Math.Max(
                            Math.Abs(dx),
                            Math.Abs(dy)
                        ) != 1;

                    SetFunction(
                        modules,
                        function,
                        cx + dx,
                        cy + dy,
                        dark
                    );
                }
            }
        }

        private static void DrawFormatBits(
            bool[,] modules,
            bool[,] function,
            int mask)
        {
            // Error correction level L = binary 01.
            int data =
                (1 << 3) |
                mask;

            int remainder =
                data << 10;

            int generator =
                0x537;

            for (int i = 14; i >= 10; i--)
            {
                if (((remainder >> i) & 1) != 0)
                {
                    remainder ^=
                        generator <<
                        (i - 10);
                }
            }

            int bits =
                ((data << 10) |
                 remainder) ^
                0x5412;

            for (int i = 0; i <= 5; i++)
            {
                SetFunction(
                    modules,
                    function,
                    8,
                    i,
                    GetBit(bits, i)
                );
            }

            SetFunction(
                modules,
                function,
                8,
                7,
                GetBit(bits, 6)
            );

            SetFunction(
                modules,
                function,
                8,
                8,
                GetBit(bits, 7)
            );

            SetFunction(
                modules,
                function,
                7,
                8,
                GetBit(bits, 8)
            );

            for (int i = 9; i <= 14; i++)
            {
                SetFunction(
                    modules,
                    function,
                    14 - i,
                    8,
                    GetBit(bits, i)
                );
            }

            for (int i = 0; i <= 7; i++)
            {
                SetFunction(
                    modules,
                    function,
                    Size - 1 - i,
                    8,
                    GetBit(bits, i)
                );
            }

            for (int i = 8; i <= 14; i++)
            {
                SetFunction(
                    modules,
                    function,
                    8,
                    Size - 15 + i,
                    GetBit(bits, i)
                );
            }

            // Dark module.
            SetFunction(
                modules,
                function,
                8,
                Size - 8,
                true
            );
        }

        private static bool GetBit(
            int value,
            int index)
        {
            return
                ((value >> index) & 1) != 0;
        }

        private static void SetFunction(
            bool[,] modules,
            bool[,] function,
            int x,
            int y,
            bool dark)
        {
            modules[y, x] = dark;
            function[y, x] = true;
        }

        private static byte[] ReedSolomonRemainder(
            byte[] data,
            int degree)
        {
            byte[] divisor =
                ReedSolomonDivisor(
                    degree
                );

            byte[] result =
                new byte[degree];

            foreach (byte b in data)
            {
                byte factor =
                    (byte)(
                        b ^
                        result[0]
                    );

                for (int i = 0; i < degree - 1; i++)
                    result[i] =
                        result[i + 1];

                result[degree - 1] = 0;

                for (int i = 0; i < degree; i++)
                {
                    result[i] ^=
                        GaloisMultiply(
                            divisor[i],
                            factor
                        );
                }
            }

            return result;
        }

        private static byte[] ReedSolomonDivisor(
            int degree)
        {
            byte[] result =
                new byte[degree];

            result[degree - 1] = 1;

            byte root = 1;

            for (int i = 0; i < degree; i++)
            {
                for (int j = 0; j < degree; j++)
                {
                    result[j] =
                        GaloisMultiply(
                            result[j],
                            root
                        );

                    if (j + 1 < degree)
                        result[j] ^=
                            result[j + 1];
                }

                root =
                    GaloisMultiply(
                        root,
                        0x02
                    );
            }

            return result;
        }

        private static byte GaloisMultiply(
            byte x,
            byte y)
        {
            int a = x;
            int b = y;
            int z = 0;

            while (b != 0)
            {
                if ((b & 1) != 0)
                    z ^= a;

                b >>= 1;
                a <<= 1;

                if ((a & 0x100) != 0)
                    a ^= 0x11D;
            }

            return (byte)z;
        }
    }

    public static class ReceiptPrinter
    {
        public static bool ValidateForReceipt(IWin32Window owner, LedgerEntry entry)
        {
            EntryUtil.Normalize(entry);

            List<string> missing = new List<string>();

            if (String.IsNullOrWhiteSpace(entry.HawalaNo))
                missing.Add("Hawala / transfer number");

            if (String.IsNullOrWhiteSpace(entry.SenderName))
                missing.Add("Sender name");

            if (String.IsNullOrWhiteSpace(entry.ReceiverName))
                missing.Add("Receiver name");

            if (missing.Count == 0)
                return true;

            MessageBox.Show(
                "برای چاپ رسید این معلومات تکمیل شود:\n\n- " +
                String.Join("\n- ", missing.ToArray()) +
                "\n\nاز دکمه «جزئیات رسید» معلومات فرستنده و گیرنده را وارد کن.",
                "Receipt information is incomplete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return false;
        }

        public static PrintDocument CreateDocument(
            LedgerEntry entry,
            ReceiptSettings settings,
            string logoPath)
        {
            PrintDocument doc = new PrintDocument();

            doc.DocumentName =
                "Sarafi Malik Receipt " +
                (entry.ReceiptNo ?? "");

            try
            {
                int compactHeight =
                    CalculateReceiptPaperHeight(
                        entry,
                        settings
                    );

                doc.DefaultPageSettings.PaperSize =
                    new PaperSize(
                        "80mm Compact Receipt",
                        315,
                        compactHeight
                    );

                doc.DefaultPageSettings.Margins =
                    new Margins(7, 7, 5, 5);
            }
            catch
            {
            }

            doc.PrintPage += delegate(object sender, PrintPageEventArgs e)
            {
                DrawReceipt(e, entry, settings, logoPath);
            };

            return doc;
        }

        private static int CalculateReceiptPaperHeight(
            LedgerEntry entry,
            ReceiptSettings settings)
        {
            // PaperSize units are 1/100 inch.
            // The old version used 1050 (10.5 inches / about 267mm),
            // which made the preview look unnecessarily long.
            // This version estimates only the paper length actually needed.

            int height = 0;

            // Logo + business title + receipt title.
            height += 135;

            if (!String.IsNullOrWhiteSpace(settings.BusinessAddress))
            {
                height +=
                    14 *
                    EstimatedWrappedLines(
                        settings.BusinessAddress,
                        42
                    );
            }

            if (!String.IsNullOrWhiteSpace(settings.BusinessPhone) ||
                !String.IsNullOrWhiteSpace(settings.BusinessEmail))
            {
                string contact =
                    (settings.BusinessPhone ?? "") +
                    " " +
                    (settings.BusinessEmail ?? "");

                height +=
                    14 *
                    EstimatedWrappedLines(
                        contact,
                        44
                    );
            }

            if (!String.IsNullOrWhiteSpace(settings.ABN))
                height += 14;

            // Divider + ORIGINAL/REPRINT.
            height += 28;

            // Receipt No, Hawala No, Date.
            height += 48;

            if (!String.IsNullOrWhiteSpace(entry.TransferReference))
                height += 16;

            // Divider + sender.
            height += 25;
            height += 16;

            if (!String.IsNullOrWhiteSpace(entry.SenderPhone))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.SenderEmail))
                height += 16;

            // Receiver.
            height += 4;
            height += 16;

            if (!String.IsNullOrWhiteSpace(entry.ReceiverPhone))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.Destination))
                height += 16;

            // Divider.
            height += 12;

            if (!String.IsNullOrWhiteSpace(entry.AmountAFN))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.ReceivedUSD))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.PaidUSD))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.FeeAUD))
                height += 16;

            if (!String.IsNullOrWhiteSpace(entry.ExchangeRate))
                height += 16;

            // Status.
            height += 16;

            if (!String.IsNullOrWhiteSpace(entry.Details))
            {
                height += 17;
                height +=
                    14 *
                    EstimatedWrappedLines(
                        entry.Details,
                        42
                    );
            }

            // Divider + signature.
            height += 15;

            if (!String.IsNullOrWhiteSpace(entry.SignaturePngBase64))
                height += 82;
            else if (settings.ShowSignatureLine)
                height += 22;

            // QR code + label.
            if (!String.IsNullOrWhiteSpace(entry.ReceiptNo))
                height += 100;

            // Thank you + generated receipt + printed time.
            height += 52;

            // Small safety area for cutter/feed.
            height += 32;

            // Keep a sensible minimum while still being much shorter than before.
            if (height < 520)
                height = 520;

            // Prevent pathological text from creating an absurdly long page.
            if (height > 920)
                height = 920;

            return height;
        }

        private static int EstimatedWrappedLines(
            string text,
            int charsPerLine)
        {
            if (String.IsNullOrWhiteSpace(text))
                return 0;

            if (charsPerLine < 1)
                charsPerLine = 1;

            int lines =
                (text.Trim().Length + charsPerLine - 1) /
                charsPerLine;

            if (lines < 1)
                lines = 1;

            return lines;
        }

        public static void Preview(
            IWin32Window owner,
            LedgerEntry entry,
            ReceiptSettings settings,
            string logoPath)
        {
            if (!ValidateForReceipt(owner, entry))
                return;

            try
            {
                using (PrintDocument doc = CreateDocument(entry, settings, logoPath))
                {
                    if (!String.IsNullOrWhiteSpace(settings.PrinterName))
                        doc.PrinterSettings.PrinterName = settings.PrinterName;

                    PrintPreviewDialog preview = new PrintPreviewDialog();
                    preview.Document = doc;
                    preview.Width = 820;
                    preview.Height = 900;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.Text = "Receipt Preview - " + entry.ReceiptNo;
                    preview.ShowDialog(owner);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "پیش‌نمایش رسید باز نشد.\n\n" + ex.Message,
                    "Receipt Preview",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        public static bool Print(
            IWin32Window owner,
            LedgerEntry entry,
            ReceiptSettings settings,
            string logoPath)
        {
            if (!ValidateForReceipt(owner, entry))
                return false;

            try
            {
                using (PrintDocument doc = CreateDocument(entry, settings, logoPath))
                {
                    bool configuredPrinterValid = false;

                    if (!String.IsNullOrWhiteSpace(settings.PrinterName))
                    {
                        doc.PrinterSettings.PrinterName = settings.PrinterName;
                        configuredPrinterValid = doc.PrinterSettings.IsValid;
                    }

                    if (!configuredPrinterValid)
                    {
                        PrintDialog dialog = new PrintDialog();
                        dialog.Document = doc;
                        dialog.UseEXDialog = true;

                        if (dialog.ShowDialog(owner) != DialogResult.OK)
                            return false;

                        settings.PrinterName = doc.PrinterSettings.PrinterName;
                    }

                    doc.Print();

                    entry.PrintCount++;
                    entry.LastPrintedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    entry.LastPrinterName = doc.PrinterSettings.PrinterName;

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "چاپ رسید انجام نشد.\n\n" + ex.Message +
                    "\n\nاگر پرینتر را تازه وصل کرده‌ای، Driver آن را در Windows نصب و سپس از «تنظیمات رسید و پرینتر» انتخاب کن.",
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }

        private static void DrawReceipt(
            PrintPageEventArgs e,
            LedgerEntry entry,
            ReceiptSettings settings,
            string logoPath)
        {
            Graphics g = e.Graphics;

            float left = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;

            if (width <= 20)
            {
                left = 8;
                width = 295;
            }

            float y = 8;

            Font businessFont = new Font("Arial", 13F, FontStyle.Bold);
            Font titleFont = new Font("Arial", 9.5F, FontStyle.Bold);
            Font normal = new Font("Arial", 8.5F, FontStyle.Regular);
            Font bold = new Font("Arial", 8.5F, FontStyle.Bold);
            Font small = new Font("Arial", 7F, FontStyle.Regular);
            Font copyFont = new Font("Arial", 7.5F, FontStyle.Bold);

            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;

            try
            {
                if (File.Exists(logoPath))
                {
                    using (Image logo = Image.FromFile(logoPath))
                    {
                        float logoWidth = 92F;
                        float logoHeight =
                            logo.Height == 0
                            ? 70F
                            : logoWidth * ((float)logo.Height / (float)logo.Width);

                        if (logoHeight > 88F)
                            logoHeight = 88F;

                        RectangleF logoRect = new RectangleF(
                            left + (width - logoWidth) / 2F,
                            y,
                            logoWidth,
                            logoHeight
                        );

                        g.DrawImage(logo, logoRect);
                        y += logoHeight + 4F;
                    }
                }

                string businessName =
                    String.IsNullOrWhiteSpace(settings.BusinessName)
                    ? "SARAFI MALIK"
                    : settings.BusinessName;

                string receiptTitle =
                    String.IsNullOrWhiteSpace(settings.ReceiptTitle)
                    ? "MONEY TRANSFER RECEIPT"
                    : settings.ReceiptTitle;

                g.DrawString(
                    businessName,
                    businessFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 22),
                    center
                );
                y += 21;

                g.DrawString(
                    receiptTitle,
                    titleFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 18),
                    center
                );
                y += 18;

                if (!String.IsNullOrWhiteSpace(settings.BusinessAddress))
                {
                    y = DrawCenteredWrapped(
                        g,
                        settings.BusinessAddress,
                        small,
                        left,
                        y,
                        width
                    );
                }

                string contactLine = "";

                if (!String.IsNullOrWhiteSpace(settings.BusinessPhone))
                    contactLine = "Phone: " + settings.BusinessPhone;

                if (!String.IsNullOrWhiteSpace(settings.BusinessEmail))
                {
                    if (contactLine.Length > 0)
                        contactLine += "  |  ";

                    contactLine += settings.BusinessEmail;
                }

                if (contactLine.Length > 0)
                {
                    y = DrawCenteredWrapped(
                        g,
                        contactLine,
                        small,
                        left,
                        y,
                        width
                    );
                }

                if (!String.IsNullOrWhiteSpace(settings.ABN))
                {
                    g.DrawString(
                        "ABN: " + settings.ABN,
                        small,
                        Brushes.Black,
                        new RectangleF(left, y, width, 14),
                        center
                    );
                    y += 14;
                }

                y += 3;
                DrawDivider(g, left, y, width);
                y += 7;

                string copyText =
                    entry.PrintCount == 0
                    ? "ORIGINAL"
                    : "REPRINT #" + (entry.PrintCount + 1).ToString();

                g.DrawString(
                    copyText,
                    copyFont,
                    Brushes.Black,
                    new RectangleF(left, y, width, 15),
                    center
                );
                y += 17;

                y = DrawPair(g, "Receipt No", entry.ReceiptNo, bold, normal, left, y, width);
                y = DrawPair(g, "Hawala No", entry.HawalaNo, bold, normal, left, y, width);
                y = DrawPair(g, "Date", entry.PersianDate, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.TransferReference))
                    y = DrawPair(g, "Reference", entry.TransferReference, bold, normal, left, y, width);

                DrawDivider(g, left, y + 1, width);
                y += 9;

                y = DrawPair(g, "Sender", entry.SenderName, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.SenderPhone))
                    y = DrawPair(g, "Sender Phone", entry.SenderPhone, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.SenderEmail))
                    y = DrawPair(g, "Sender Email", entry.SenderEmail, bold, normal, left, y, width);

                y += 2;

                y = DrawPair(g, "Receiver", entry.ReceiverName, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.ReceiverPhone))
                    y = DrawPair(g, "Receiver Phone", entry.ReceiverPhone, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.Destination))
                    y = DrawPair(g, "Destination", entry.Destination, bold, normal, left, y, width);

                DrawDivider(g, left, y + 1, width);
                y += 9;

                if (!String.IsNullOrWhiteSpace(entry.AmountAFN))
                    y = DrawPair(g, "Amount AFN", entry.AmountAFN, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.ReceivedUSD))
                    y = DrawPair(g, "AUD Received", entry.ReceivedUSD, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.PaidUSD))
                    y = DrawPair(g, "AUD Paid Out", entry.PaidUSD, bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.FeeAUD))
                    y = DrawPair(g, "Service Fee", entry.FeeAUD + " AUD", bold, normal, left, y, width);

                if (!String.IsNullOrWhiteSpace(entry.ExchangeRate))
                    y = DrawPair(g, "Exchange Rate", entry.ExchangeRate, bold, normal, left, y, width);

                y = DrawPair(
                    g,
                    "Status",
                    entry.Settled ? "SETTLED" : "OPEN / UNSETTLED",
                    bold,
                    normal,
                    left,
                    y,
                    width
                );

                if (!String.IsNullOrWhiteSpace(entry.Details))
                {
                    y += 3;

                    g.DrawString(
                        "Details:",
                        bold,
                        Brushes.Black,
                        new RectangleF(left, y, width, 15)
                    );
                    y += 14;

                    y = DrawLeftWrapped(
                        g,
                        entry.Details,
                        normal,
                        left,
                        y,
                        width
                    );
                }

                y += 3;
                DrawDivider(g, left, y, width);
                y += 8;

                if (!String.IsNullOrWhiteSpace(entry.SignaturePngBase64))
                {
                    try
                    {
                        byte[] signatureBytes =
                            Convert.FromBase64String(entry.SignaturePngBase64);

                        using (MemoryStream signatureStream =
                            new MemoryStream(signatureBytes))
                        using (Image signature =
                            Image.FromStream(signatureStream))
                        {
                            g.DrawString(
                                "Customer Signature:",
                                normal,
                                Brushes.Black,
                                new RectangleF(left, y, width, 15)
                            );

                            y += 14;

                            float sigWidth = Math.Min(width - 20F, 185F);
                            float sigHeight =
                                signature.Width <= 0
                                ? 54F
                                : sigWidth *
                                  ((float)signature.Height /
                                   (float)signature.Width);

                            if (sigHeight > 58F)
                                sigHeight = 58F;

                            if (sigHeight < 34F)
                                sigHeight = 34F;

                            RectangleF sigRect =
                                new RectangleF(
                                    left + (width - sigWidth) / 2F,
                                    y,
                                    sigWidth,
                                    sigHeight
                                );

                            g.DrawImage(signature, sigRect);
                            y += sigHeight + 3F;
                        }

                        if (!String.IsNullOrWhiteSpace(entry.SignatureCapturedAt))
                        {
                            g.DrawString(
                                "Signed: " + entry.SignatureCapturedAt,
                                small,
                                Brushes.Black,
                                new RectangleF(left, y, width, 13),
                                center
                            );

                            y += 14;
                        }
                    }
                    catch
                    {
                        g.DrawString(
                            "Customer Signature: [stored signature unavailable]",
                            small,
                            Brushes.Black,
                            new RectangleF(left, y, width, 15)
                        );

                        y += 16;
                    }
                }
                else if (settings.ShowSignatureLine)
                {
                    g.DrawString(
                        "Customer Signature: __________________",
                        normal,
                        Brushes.Black,
                        new RectangleF(left, y, width, 16)
                    );
                    y += 20;
                }

                if (!String.IsNullOrWhiteSpace(entry.ReceiptNo))
                {
                    try
                    {
                        using (Bitmap qr =
                            ReceiptQrCode.CreateBitmap(
                                entry.ReceiptNo,
                                4
                            ))
                        {
                            float qrSize = 82F;

                            RectangleF qrRect =
                                new RectangleF(
                                    left +
                                    (width - qrSize) / 2F,
                                    y,
                                    qrSize,
                                    qrSize
                                );

                            g.InterpolationMode =
                                System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

                            g.PixelOffsetMode =
                                System.Drawing.Drawing2D.PixelOffsetMode.Half;

                            g.DrawImage(
                                qr,
                                qrRect
                            );

                            y += qrSize + 2F;
                        }

                        g.DrawString(
                            "SCAN TO VERIFY RECEIPT",
                            small,
                            Brushes.Black,
                            new RectangleF(
                                left,
                                y,
                                width,
                                13
                            ),
                            center
                        );

                        y += 14;
                    }
                    catch
                    {
                        // Printing the receipt must still work even if QR rendering fails.
                    }
                }

                g.DrawString(
                    "Thank you for choosing Sarafi Malik",
                    bold,
                    Brushes.Black,
                    new RectangleF(left, y, width, 18),
                    center
                );
                y += 18;

                g.DrawString(
                    "This is a computer-generated receipt.",
                    small,
                    Brushes.Black,
                    new RectangleF(left, y, width, 14),
                    center
                );
                y += 14;

                g.DrawString(
                    "Printed: " + DateTime.Now.ToString("yyyy-MM-dd hh:mm tt"),
                    small,
                    Brushes.Black,
                    new RectangleF(left, y, width, 14),
                    center
                );

                e.HasMorePages = false;
            }
            finally
            {
                businessFont.Dispose();
                titleFont.Dispose();
                normal.Dispose();
                bold.Dispose();
                small.Dispose();
                copyFont.Dispose();
                center.Dispose();
            }
        }

        private static float DrawPair(
            Graphics g,
            string label,
            string value,
            Font labelFont,
            Font valueFont,
            float left,
            float y,
            float width)
        {
            if (value == null)
                value = "";

            float labelWidth = 104F;
            float valueWidth = width - labelWidth;

            g.DrawString(
                label + ":",
                labelFont,
                Brushes.Black,
                new RectangleF(left, y, labelWidth, 16)
            );

            StringFormat valueFormat = new StringFormat();
            valueFormat.Alignment = StringAlignment.Far;

            g.DrawString(
                value,
                valueFont,
                Brushes.Black,
                new RectangleF(left + labelWidth, y, valueWidth, 16),
                valueFormat
            );

            valueFormat.Dispose();
            return y + 16F;
        }

        private static void DrawDivider(Graphics g, float left, float y, float width)
        {
            g.DrawLine(Pens.Black, left, y, left + width, y);
        }

        private static float DrawCenteredWrapped(
            Graphics g,
            string text,
            Font font,
            float left,
            float y,
            float width)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;

            SizeF size = g.MeasureString(text, font, new SizeF(width, 100));
            float height = Math.Max(14F, size.Height);

            g.DrawString(
                text,
                font,
                Brushes.Black,
                new RectangleF(left, y, width, height),
                sf
            );

            sf.Dispose();
            return y + height;
        }

        private static float DrawLeftWrapped(
            Graphics g,
            string text,
            Font font,
            float left,
            float y,
            float width)
        {
            SizeF size = g.MeasureString(text, font, new SizeF(width, 120));
            float height = Math.Max(14F, size.Height);

            g.DrawString(
                text,
                font,
                Brushes.Black,
                new RectangleF(left, y, width, height)
            );

            return y + height;
        }
    }


    public class LedgerPageControl : UserControl
    {
        private readonly PersonLedger ledger;
        private readonly Action dataChanged;
        private readonly Action requestSave;
        private readonly Action requestBackup;
        private readonly Action requestRestore;
        private readonly Action<LedgerPageControl> requestExport;
        private readonly Action requestOpenFolder;

        private readonly Func<ReceiptSettings> getReceiptSettings;
        private readonly Func<string> getLogoPath;
        private readonly Func<string> reserveReceiptNumber;

        private DataGridView grid;
        private TextBox searchBox;
        private CheckBox unsettledOnly;
        private Label totalsLabel;
        private Label statusLabel;

        private Timer statusTimer;
        private TextBox activeEditor;
        private bool loading = false;

        public PersonLedger Ledger
        {
            get { return ledger; }
        }

        public bool IsEditing
        {
            get { return grid != null && grid.IsCurrentCellInEditMode; }
        }

        public LedgerPageControl(
            PersonLedger ledger,
            Action dataChanged,
            Action requestSave,
            Action requestBackup,
            Action requestRestore,
            Action<LedgerPageControl> requestExport,
            Action requestOpenFolder,
            Func<ReceiptSettings> getReceiptSettings,
            Func<string> getLogoPath,
            Func<string> reserveReceiptNumber)
        {
            this.ledger = ledger;
            this.dataChanged = dataChanged;
            this.requestSave = requestSave;
            this.requestBackup = requestBackup;
            this.requestRestore = requestRestore;
            this.requestExport = requestExport;
            this.requestOpenFolder = requestOpenFolder;
            this.getReceiptSettings = getReceiptSettings;
            this.getLogoPath = getLogoPath;
            this.reserveReceiptNumber = reserveReceiptNumber;

            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(245, 247, 250);
            RightToLeft = RightToLeft.Yes;

            BuildUi();
            LoadRows();
            ApplyFilter();
            UpdateTotals();
        }

        private void BuildUi()
        {
            FlowLayoutPanel toolbar = new FlowLayoutPanel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 60;
            toolbar.Padding = new Padding(10, 10, 10, 8);
            toolbar.FlowDirection = FlowDirection.RightToLeft;
            toolbar.WrapContents = false;
            toolbar.AutoScroll = true;
            toolbar.BackColor = Color.White;
            Controls.Add(toolbar);

            Button btnNew = MakeButton("＋ حواله جدید", 120);
            Button btnReceiptDetails = MakeButton("جزئیات رسید", 105);
            Button btnSignature = MakeButton("امضا با Wacom", 110);
            Button btnPreview = MakeButton("پیش‌نمایش رسید", 125);
            Button btnPrint = MakeButton("چاپ رسید", 100);
            Button btnDelete = MakeButton("حذف ردیف", 95);
            Button btnSettled = MakeButton("تغییر تصفیه", 108);
            Button btnSave = MakeButton("ذخیره", 78);
            Button btnBackup = MakeButton("پشتیبان", 86);
            Button btnRestore = MakeButton("بازیابی", 86);
            Button btnExport = MakeButton("خروجی Excel", 108);
            Button btnFolder = MakeButton("فولدر برنامه", 105);

            btnNew.BackColor = Color.FromArgb(255, 193, 7);
            btnNew.FlatAppearance.BorderSize = 0;

            btnPrint.BackColor = Color.FromArgb(31, 38, 50);
            btnPrint.ForeColor = Color.White;
            btnPrint.FlatAppearance.BorderSize = 0;

            btnNew.Click += delegate { AddNewRow(); };
            btnReceiptDetails.Click += delegate { EditSelectedReceiptDetails(); };
            btnSignature.Click += delegate { CaptureCustomerSignature(); };
            btnPreview.Click += delegate { PreviewSelectedReceipt(); };
            btnPrint.Click += delegate { PrintSelectedReceipt(); };
            btnDelete.Click += delegate { DeleteSelectedRows(); };
            btnSettled.Click += delegate { ToggleSettled(); };

            btnSave.Click += delegate
            {
                CaptureActiveEditor();
                if (requestSave != null) requestSave();
                ShowStatus("✓ اطلاعات ذخیره شد");
            };

            btnBackup.Click += delegate
            {
                CaptureActiveEditor();
                if (requestBackup != null) requestBackup();
            };

            btnRestore.Click += delegate
            {
                CaptureActiveEditor();
                if (requestRestore != null) requestRestore();
            };

            btnExport.Click += delegate
            {
                CaptureActiveEditor();
                if (requestExport != null) requestExport(this);
            };

            btnFolder.Click += delegate
            {
                if (requestOpenFolder != null) requestOpenFolder();
            };

            toolbar.Controls.Add(btnNew);
            toolbar.Controls.Add(btnReceiptDetails);
            toolbar.Controls.Add(btnSignature);
            toolbar.Controls.Add(btnPreview);
            toolbar.Controls.Add(btnPrint);
            toolbar.Controls.Add(btnDelete);
            toolbar.Controls.Add(btnSettled);
            toolbar.Controls.Add(btnSave);
            toolbar.Controls.Add(btnBackup);
            toolbar.Controls.Add(btnRestore);
            toolbar.Controls.Add(btnExport);
            toolbar.Controls.Add(btnFolder);

            FlowLayoutPanel filters = new FlowLayoutPanel();
            filters.Dock = DockStyle.Top;
            filters.Height = 56;
            filters.Padding = new Padding(10, 10, 10, 7);
            filters.FlowDirection = FlowDirection.RightToLeft;
            filters.WrapContents = false;
            filters.AutoScroll = true;
            filters.BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(filters);

            Label searchLabel = new Label();
            searchLabel.Text = "جستجو:";
            searchLabel.AutoSize = true;
            searchLabel.Margin = new Padding(8, 8, 3, 0);

            searchBox = new TextBox();
            searchBox.Width = 360;
            searchBox.Margin = new Padding(5, 3, 8, 0);
            searchBox.RightToLeft = RightToLeft.Yes;
            searchBox.TextChanged += delegate { ApplyFilter(); };

            unsettledOnly = new CheckBox();
            unsettledOnly.Text = "فقط تصفیه‌نشده‌ها";
            unsettledOnly.AutoSize = true;
            unsettledOnly.Margin = new Padding(16, 8, 8, 0);
            unsettledOnly.CheckedChanged += delegate { ApplyFilter(); };

            Button clearFilter = MakeButton("پاک کردن فیلتر", 108);
            clearFilter.Height = 32;
            clearFilter.Margin = new Padding(8, 2, 8, 0);
            clearFilter.Click += delegate
            {
                searchBox.Text = "";
                unsettledOnly.Checked = false;
                searchBox.Focus();
            };

            Label personLabel = new Label();
            personLabel.Text = "صفحه: " + ledger.Name;
            personLabel.AutoSize = true;
            personLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            personLabel.ForeColor = Color.FromArgb(31, 38, 50);
            personLabel.Margin = new Padding(22, 8, 8, 0);

            filters.Controls.Add(searchLabel);
            filters.Controls.Add(searchBox);
            filters.Controls.Add(unsettledOnly);
            filters.Controls.Add(clearFilter);
            filters.Controls.Add(personLabel);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 66;
            bottom.Padding = new Padding(12, 6, 12, 5);
            bottom.BackColor = Color.White;
            Controls.Add(bottom);

            totalsLabel = new Label();
            totalsLabel.Dock = DockStyle.Top;
            totalsLabel.Height = 31;
            totalsLabel.TextAlign = ContentAlignment.MiddleRight;
            totalsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            bottom.Controls.Add(totalsLabel);

            statusLabel = new Label();
            statusLabel.Dock = DockStyle.Bottom;
            statusLabel.Height = 21;
            statusLabel.TextAlign = ContentAlignment.MiddleRight;
            statusLabel.ForeColor = Color.DimGray;
            statusLabel.Text = "ذخیره خودکار فعال است";
            bottom.Controls.Add(statusLabel);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = true;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.EditMode = DataGridViewEditMode.EditOnEnter;
            grid.RowHeadersVisible = false;
            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ColumnHeadersHeight = 41;
            grid.RowTemplate.Height = 35;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 193, 7);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 232, 249);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 252);
            grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            AddNumberColumn();
            AddTextColumn("PersianDate", "تاریخ", 115, DataGridViewContentAlignment.MiddleCenter);
            AddTextColumn("HawalaNo", "حواله", 120, DataGridViewContentAlignment.MiddleCenter);
            AddTextColumn("SenderName", "فرستنده", 155, DataGridViewContentAlignment.MiddleRight);
            AddTextColumn("ReceiverName", "گیرنده", 155, DataGridViewContentAlignment.MiddleRight);
            AddTextColumn("Details", "تفصیلات", 330, DataGridViewContentAlignment.MiddleRight);
            AddTextColumn("AmountAFN", "مبلغ افغانی", 125, DataGridViewContentAlignment.MiddleCenter);
            AddTextColumn("ReceivedUSD", "رسید AUD", 120, DataGridViewContentAlignment.MiddleCenter);
            AddTextColumn("PaidUSD", "گرفت AUD", 120, DataGridViewContentAlignment.MiddleCenter);
            AddSettledColumn();

            grid.EditingControlShowing += Grid_EditingControlShowing;
            grid.CellValidating += Grid_CellValidating;
            grid.CellEndEdit += Grid_CellEndEdit;
            grid.CurrentCellDirtyStateChanged += Grid_CurrentCellDirtyStateChanged;
            grid.CellValueChanged += Grid_CellValueChanged;

            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 &&
                    e.ColumnIndex >= 0 &&
                    (grid.Columns[e.ColumnIndex].Name == "SenderName" ||
                     grid.Columns[e.ColumnIndex].Name == "ReceiverName"))
                {
                    EditSelectedReceiptDetails();
                }
            };

            grid.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
            };

            Controls.Add(grid);
            grid.BringToFront();

            statusTimer = new Timer();
            statusTimer.Interval = 2200;
            statusTimer.Tick += delegate
            {
                statusTimer.Stop();
                statusLabel.Text = "ذخیره خودکار فعال است";
                statusLabel.ForeColor = Color.DimGray;
            };
        }

        private Button MakeButton(string text, int width)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = width;
            b.Height = 36;
            b.Margin = new Padding(5, 2, 5, 2);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(215, 220, 225);
            b.BackColor = Color.FromArgb(250, 250, 250);
            b.Cursor = Cursors.Hand;
            return b;
        }

        private void AddNumberColumn()
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = "RowNo";
            c.HeaderText = "ردیف";
            c.Width = 62;
            c.ReadOnly = true;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            c.DefaultCellStyle.BackColor = Color.FromArgb(242, 244, 247);
            grid.Columns.Add(c);
        }

        private void AddTextColumn(
            string name,
            string header,
            int width,
            DataGridViewContentAlignment align)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = name;
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.DefaultCellStyle.Alignment = align;
            grid.Columns.Add(c);
        }

        private void AddSettledColumn()
        {
            DataGridViewCheckBoxColumn c = new DataGridViewCheckBoxColumn();
            c.Name = "Settled";
            c.HeaderText = "تصفیه شده";
            c.Width = 100;
            c.TrueValue = true;
            c.FalseValue = false;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns.Add(c);
        }

        private bool IsTextColumn(string name)
        {
            return name == "PersianDate" ||
                   name == "HawalaNo" ||
                   name == "SenderName" ||
                   name == "ReceiverName" ||
                   name == "Details" ||
                   name == "AmountAFN" ||
                   name == "ReceivedUSD" ||
                   name == "PaidUSD";
        }

        private LedgerEntry EntryForRow(DataGridViewRow row)
        {
            LedgerEntry entry = row.Tag as LedgerEntry;

            if (entry == null)
            {
                entry = new LedgerEntry();
                EntryUtil.Normalize(entry);
                row.Tag = entry;
                ledger.Entries.Add(entry);
            }

            return entry;
        }

        private string GetField(LedgerEntry entry, string columnName)
        {
            if (entry == null) return "";
            if (columnName == "PersianDate") return entry.PersianDate ?? "";
            if (columnName == "HawalaNo") return entry.HawalaNo ?? "";
            if (columnName == "SenderName") return entry.SenderName ?? "";
            if (columnName == "ReceiverName") return entry.ReceiverName ?? "";
            if (columnName == "Details") return entry.Details ?? "";
            if (columnName == "AmountAFN") return entry.AmountAFN ?? "";
            if (columnName == "ReceivedUSD") return entry.ReceivedUSD ?? "";
            if (columnName == "PaidUSD") return entry.PaidUSD ?? "";
            return "";
        }

        private void SetField(LedgerEntry entry, string columnName, string value)
        {
            if (entry == null) return;
            value = value ?? "";

            if (columnName == "PersianDate") entry.PersianDate = value;
            else if (columnName == "HawalaNo") entry.HawalaNo = value;
            else if (columnName == "SenderName") entry.SenderName = value;
            else if (columnName == "ReceiverName") entry.ReceiverName = value;
            else if (columnName == "Details") entry.Details = value;
            else if (columnName == "AmountAFN") entry.AmountAFN = value;
            else if (columnName == "ReceivedUSD") entry.ReceivedUSD = value;
            else if (columnName == "PaidUSD") entry.PaidUSD = value;
        }

        private void Grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (activeEditor != null)
                activeEditor.TextChanged -= ActiveEditor_TextChanged;

            activeEditor = e.Control as TextBox;

            if (activeEditor != null)
            {
                activeEditor.RightToLeft = RightToLeft.Yes;
                activeEditor.ShortcutsEnabled = true;
                activeEditor.HideSelection = false;
                activeEditor.TextChanged += ActiveEditor_TextChanged;

                activeEditor.BeginInvoke((MethodInvoker)delegate
                {
                    if (activeEditor != null && !activeEditor.IsDisposed)
                    {
                        activeEditor.SelectionStart = activeEditor.TextLength;
                        activeEditor.SelectionLength = 0;
                    }
                });
            }
        }

        private void ActiveEditor_TextChanged(object sender, EventArgs e)
        {
            if (loading || grid.CurrentCell == null) return;

            int rowIndex = grid.CurrentCell.RowIndex;
            int colIndex = grid.CurrentCell.ColumnIndex;

            if (rowIndex < 0 || colIndex < 0 || rowIndex >= grid.Rows.Count)
                return;

            string columnName = grid.Columns[colIndex].Name;
            if (!IsTextColumn(columnName)) return;

            TextBox editor = sender as TextBox;
            if (editor == null) return;

            LedgerEntry entry = EntryForRow(grid.Rows[rowIndex]);
            SetField(entry, columnName, editor.Text);

            if (dataChanged != null) dataChanged();
            UpdateTotals();
        }

        public void CaptureActiveEditor()
        {
            if (activeEditor == null || activeEditor.IsDisposed || grid.CurrentCell == null)
                return;

            int rowIndex = grid.CurrentCell.RowIndex;
            int colIndex = grid.CurrentCell.ColumnIndex;

            if (rowIndex < 0 || colIndex < 0 || rowIndex >= grid.Rows.Count)
                return;

            string columnName = grid.Columns[colIndex].Name;
            if (!IsTextColumn(columnName)) return;

            LedgerEntry entry = EntryForRow(grid.Rows[rowIndex]);
            SetField(entry, columnName, activeEditor.Text);
        }

        private void Grid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (loading || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = grid.Columns[e.ColumnIndex].Name;
            if (!IsTextColumn(columnName)) return;

            string value = e.FormattedValue == null ? "" : Convert.ToString(e.FormattedValue);
            LedgerEntry entry = EntryForRow(grid.Rows[e.RowIndex]);
            SetField(entry, columnName, value);

            if (dataChanged != null) dataChanged();
        }

        private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (loading || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = grid.Columns[e.ColumnIndex].Name;

            if (IsTextColumn(columnName))
            {
                LedgerEntry entry = EntryForRow(grid.Rows[e.RowIndex]);
                grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value =
                    GetField(entry, columnName);
            }

            if (dataChanged != null) dataChanged();
            RefreshRowNumbers();
            UpdateTotals();
        }

        private void Grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            DataGridViewCheckBoxCell check = grid.CurrentCell as DataGridViewCheckBoxCell;

            if (check != null && grid.IsCurrentCellDirty)
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loading || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = grid.Columns[e.ColumnIndex].Name;

            if (columnName == "Settled")
            {
                LedgerEntry entry = EntryForRow(grid.Rows[e.RowIndex]);
                entry.Settled = CellBool(grid.Rows[e.RowIndex], "Settled");

                if (dataChanged != null) dataChanged();
                UpdateTotals();
            }
        }

        public void AddNewRow()
        {
            CaptureActiveEditor();

            searchBox.Text = "";
            unsettledOnly.Checked = false;

            if (grid.IsCurrentCellInEditMode)
                grid.EndEdit();

            LedgerEntry entry = new LedgerEntry();
            EntryUtil.Normalize(entry);

            if (reserveReceiptNumber == null)
                throw new Exception("Receipt-number service is unavailable.");

            entry.ReceiptNo =
                reserveReceiptNumber();

            ledger.Entries.Add(entry);

            int index = grid.Rows.Add();
            DataGridViewRow row = grid.Rows[index];
            row.Tag = entry;
            FillRowFromEntry(row, entry);

            if (dataChanged != null) dataChanged();

            RefreshRowNumbers();
            UpdateTotals();

            grid.ClearSelection();
            grid.CurrentCell = row.Cells["PersianDate"];
            row.Cells["PersianDate"].Selected = true;

            try { grid.FirstDisplayedScrollingRowIndex = index; }
            catch { }

            grid.BeginEdit(true);
            ShowStatus("✓ حواله جدید اضافه شد");
        }

        private void FillRowFromEntry(DataGridViewRow row, LedgerEntry entry)
        {
            row.Cells["PersianDate"].Value = entry.PersianDate ?? "";
            row.Cells["HawalaNo"].Value = entry.HawalaNo ?? "";
            row.Cells["SenderName"].Value = entry.SenderName ?? "";
            row.Cells["ReceiverName"].Value = entry.ReceiverName ?? "";
            row.Cells["Details"].Value = entry.Details ?? "";
            row.Cells["AmountAFN"].Value = entry.AmountAFN ?? "";
            row.Cells["ReceivedUSD"].Value = entry.ReceivedUSD ?? "";
            row.Cells["PaidUSD"].Value = entry.PaidUSD ?? "";
            row.Cells["Settled"].Value = entry.Settled;
        }

        private void LoadRows()
        {
            loading = true;

            try
            {
                grid.Rows.Clear();

                if (ledger.Entries == null)
                    ledger.Entries = new List<LedgerEntry>();

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null) continue;

                    EntryUtil.Normalize(entry);

                    int index = grid.Rows.Add();
                    DataGridViewRow row = grid.Rows[index];
                    row.Tag = entry;
                    FillRowFromEntry(row, entry);
                }
            }
            finally
            {
                loading = false;
            }
        }

        private LedgerEntry SelectedEntry()
        {
            CaptureActiveEditor();

            if (grid.CurrentRow != null)
            {
                LedgerEntry current = grid.CurrentRow.Tag as LedgerEntry;
                if (current != null) return current;
            }

            if (grid.SelectedCells.Count > 0)
            {
                int rowIndex = grid.SelectedCells[0].RowIndex;

                if (rowIndex >= 0 && rowIndex < grid.Rows.Count)
                    return grid.Rows[rowIndex].Tag as LedgerEntry;
            }

            return null;
        }

        public void EditSelectedReceiptDetails()
        {
            LedgerEntry entry = SelectedEntry();

            if (entry == null)
            {
                MessageBox.Show(
                    "ابتدا یک ردیف حواله را انتخاب کن.",
                    "جزئیات رسید",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ReceiptDetailsDialog dlg = new ReceiptDetailsDialog(entry);

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (Object.ReferenceEquals(row.Tag, entry))
                    {
                        FillRowFromEntry(row, entry);
                        break;
                    }
                }

                if (dataChanged != null) dataChanged();
                if (requestSave != null) requestSave();

                ShowStatus("✓ جزئیات رسید ذخیره شد");
            }
        }

        public void CaptureCustomerSignature()
        {
            LedgerEntry entry = SelectedEntry();

            if (entry == null)
            {
                MessageBox.Show(
                    "ابتدا یک ردیف حواله را انتخاب کن.",
                    "امضای مشتری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            bool captured =
                WacomSTUBridge.CaptureSignature(
                    this,
                    entry
                );

            if (captured)
            {
                if (dataChanged != null)
                    dataChanged();

                if (requestSave != null)
                    requestSave();

                ShowStatus("✓ امضا از Wacom STU ذخیره شد");
            }
        }

        public void PreviewSelectedReceipt()
        {
            LedgerEntry entry = SelectedEntry();

            if (entry == null)
            {
                MessageBox.Show(
                    "ابتدا یک ردیف حواله را انتخاب کن.",
                    "پیش‌نمایش رسید",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ReceiptSettings settings =
                getReceiptSettings == null
                ? new ReceiptSettings()
                : getReceiptSettings();

            string logo =
                getLogoPath == null
                ? ""
                : getLogoPath();

            ReceiptPrinter.Preview(this, entry, settings, logo);
        }

        public void PrintSelectedReceipt()
        {
            LedgerEntry entry = SelectedEntry();

            if (entry == null)
            {
                MessageBox.Show(
                    "ابتدا یک ردیف حواله را انتخاب کن.",
                    "چاپ رسید",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ReceiptSettings settings =
                getReceiptSettings == null
                ? new ReceiptSettings()
                : getReceiptSettings();

            string logo =
                getLogoPath == null
                ? ""
                : getLogoPath();

            bool printed = ReceiptPrinter.Print(this, entry, settings, logo);

            if (printed)
            {
                if (dataChanged != null) dataChanged();
                if (requestSave != null) requestSave();

                ShowStatus(
                    "✓ رسید چاپ شد | تعداد چاپ: " +
                    entry.PrintCount
                );
            }
        }

        private List<int> SelectedRowIndexes()
        {
            List<int> indexes = new List<int>();

            foreach (DataGridViewCell cell in grid.SelectedCells)
            {
                if (cell.RowIndex >= 0 && !indexes.Contains(cell.RowIndex))
                    indexes.Add(cell.RowIndex);
            }

            if (indexes.Count == 0 && grid.CurrentRow != null)
                indexes.Add(grid.CurrentRow.Index);

            indexes.Sort();
            indexes.Reverse();
            return indexes;
        }

        public void DeleteSelectedRows()
        {
            CaptureActiveEditor();

            List<int> indexes = SelectedRowIndexes();

            if (indexes.Count == 0)
            {
                MessageBox.Show(
                    "ابتدا یک خانه از ردیف موردنظر را انتخاب کن.",
                    "حذف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            string msg =
                indexes.Count == 1
                ? "این ردیف حذف شود؟"
                : indexes.Count + " ردیف حذف شوند؟";

            if (MessageBox.Show(
                msg,
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (grid.IsCurrentCellInEditMode)
                grid.EndEdit();

            foreach (int index in indexes)
            {
                if (index < 0 || index >= grid.Rows.Count)
                    continue;

                LedgerEntry entry = grid.Rows[index].Tag as LedgerEntry;

                if (entry != null && ledger.Entries.Contains(entry))
                    ledger.Entries.Remove(entry);

                grid.Rows.RemoveAt(index);
            }

            if (dataChanged != null) dataChanged();

            RefreshRowNumbers();
            UpdateTotals();
            ShowStatus("✓ ردیف حذف شد");
        }

        public void ToggleSettled()
        {
            CaptureActiveEditor();

            List<int> indexes = SelectedRowIndexes();

            if (indexes.Count == 0)
            {
                MessageBox.Show(
                    "ابتدا یک خانه از ردیف موردنظر را انتخاب کن.",
                    "تصفیه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (grid.IsCurrentCellInEditMode)
                grid.EndEdit();

            foreach (int index in indexes)
            {
                if (index < 0 || index >= grid.Rows.Count)
                    continue;

                DataGridViewRow row = grid.Rows[index];
                LedgerEntry entry = EntryForRow(row);

                entry.Settled = !entry.Settled;
                row.Cells["Settled"].Value = entry.Settled;
            }

            if (dataChanged != null) dataChanged();

            ApplyFilter();
            UpdateTotals();
            ShowStatus("✓ وضعیت تصفیه تغییر کرد");
        }

        private void RefreshRowNumbers()
        {
            int no = 1;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Visible)
                {
                    row.Cells["RowNo"].Value =
                        no.ToString(CultureInfo.InvariantCulture);

                    no++;
                }
            }
        }

        private bool CellBool(DataGridViewRow row, string column)
        {
            object value = row.Cells[column].Value;
            if (value == null) return false;

            bool result;

            if (Boolean.TryParse(Convert.ToString(value), out result))
                return result;

            try { return Convert.ToBoolean(value); }
            catch { return false; }
        }

        private void ApplyFilter()
        {
            if (grid == null) return;

            CaptureActiveEditor();

            if (grid.IsCurrentCellInEditMode)
                grid.EndEdit();

            grid.CurrentCell = null;

            string needle =
                searchBox == null
                ? ""
                : searchBox.Text.Trim().ToLowerInvariant();

            bool onlyUnsettled =
                unsettledOnly != null &&
                unsettledOnly.Checked;

            foreach (DataGridViewRow row in grid.Rows)
            {
                LedgerEntry entry = EntryForRow(row);

                string haystack =
                    (entry.ReceiptNo ?? "") + " " +
                    (entry.PersianDate ?? "") + " " +
                    (entry.HawalaNo ?? "") + " " +
                    (entry.SenderName ?? "") + " " +
                    (entry.SenderPhone ?? "") + " " +
                    (entry.SenderEmail ?? "") + " " +
                    (entry.ReceiverName ?? "") + " " +
                    (entry.ReceiverPhone ?? "") + " " +
                    (entry.Destination ?? "") + " " +
                    (entry.TransferReference ?? "") + " " +
                    (entry.FeeAUD ?? "") + " " +
                    (entry.ExchangeRate ?? "") + " " +
                    (entry.Details ?? "") + " " +
                    (entry.AmountAFN ?? "") + " " +
                    (entry.ReceivedUSD ?? "") + " " +
                    (entry.PaidUSD ?? "");

                bool matchesText =
                    needle.Length == 0 ||
                    haystack.ToLowerInvariant().Contains(needle);

                bool matchesStatus =
                    !onlyUnsettled ||
                    !entry.Settled;

                row.Visible = matchesText && matchesStatus;
            }

            RefreshRowNumbers();
            UpdateTotals();
        }

        private string NormalizeDigits(string input)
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
                else if (
                    ch == ',' ||
                    ch == '٬' ||
                    ch == '،' ||
                    ch == ' ' ||
                    ch == '\t')
                {
                }
                else
                    sb.Append(ch);
            }

            return sb.ToString();
        }

        private decimal ParseMoney(string input)
        {
            string normalized = NormalizeDigits(input);

            if (normalized.Length == 0)
                return 0m;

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

            decimal value;

            if (decimal.TryParse(
                clean.ToString(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out value))
                return value;

            return 0m;
        }

        public void UpdateTotals()
        {
            if (grid == null || totalsLabel == null)
                return;

            decimal afn = 0m;
            decimal received = 0m;
            decimal paid = 0m;
            int unsettled = 0;
            int count = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.Visible) continue;

                LedgerEntry entry = EntryForRow(row);
                count++;

                afn += ParseMoney(entry.AmountAFN);
                received += ParseMoney(entry.ReceivedUSD);
                paid += ParseMoney(entry.PaidUSD);

                if (!entry.Settled) unsettled++;
            }

            decimal balance = received - paid;

            totalsLabel.Text =
                "تعداد: " + count +
                "     |     تصفیه‌نشده: " + unsettled +
                "     |     مجموع افغانی: " + afn.ToString("N0") +
                "     |     رسید AUD: " + received.ToString("N2") +
                "     |     گرفت AUD: " + paid.ToString("N2") +
                "     |     بیلانس AUD: " + balance.ToString("N2");
        }

        public bool SelectReceiptByNumber(
            string receiptNo)
        {
            if (String.IsNullOrWhiteSpace(receiptNo))
                return false;

            CaptureActiveEditor();

            searchBox.Text = "";
            unsettledOnly.Checked = false;

            string target =
                receiptNo.Trim();

            foreach (DataGridViewRow row in grid.Rows)
            {
                LedgerEntry entry =
                    row.Tag as LedgerEntry;

                if (entry == null)
                    continue;

                EntryUtil.Normalize(entry);

                if (String.Equals(
                    entry.ReceiptNo,
                    target,
                    StringComparison.OrdinalIgnoreCase))
                {
                    row.Visible = true;

                    grid.ClearSelection();

                    DataGridViewCell targetCell =
                        row.Cells["HawalaNo"];

                    grid.CurrentCell =
                        targetCell;

                    targetCell.Selected = true;

                    try
                    {
                        grid.FirstDisplayedScrollingRowIndex =
                            row.Index;
                    }
                    catch
                    {
                    }

                    return true;
                }
            }

            return false;
        }

        public void FocusSearch()
        {
            searchBox.Focus();
            searchBox.SelectAll();
        }

        public void ShowStatus(string message)
        {
            statusLabel.Text = message;
            statusLabel.ForeColor = Color.SeaGreen;

            statusTimer.Stop();
            statusTimer.Start();
        }
    }


    public class MainForm : Form
    {
        private readonly string appDir;
        private readonly string dataDir;
        private readonly string backupDir;
        private readonly string exportDir;
        private readonly string assetsDir;

        private readonly string dataFile;
        private readonly string legacyDataFile;
        private readonly string logoPath;

        private readonly string receiptSequenceFile;
        private readonly string issuedReceiptNumbersFile;

        private AppData appData;
        private HashSet<string> issuedReceiptNumbers =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );
        private TabControl tabs;
        private Timer autoSaveTimer;

        private TextBox verifyReceiptBox;
        private Label verifyReceiptStatus;

        private bool dirty = false;
        private bool loading = false;
        private bool closing = false;

        public MainForm()
        {
            appDir =
                AppDomain.CurrentDomain.BaseDirectory
                    .TrimEnd(Path.DirectorySeparatorChar);

            dataDir = Path.Combine(appDir, "Data");
            backupDir = Path.Combine(appDir, "Backups");
            exportDir = Path.Combine(appDir, "Exports");
            assetsDir = Path.Combine(appDir, "Assets");

            dataFile =
                Path.Combine(
                    dataDir,
                    "sarafi_malek_data.json"
                );

            legacyDataFile =
                Path.Combine(
                    dataDir,
                    "ledger.json"
                );

            logoPath =
                Path.Combine(
                    assetsDir,
                    "SarafiMalikLogo.jpg"
                );

            receiptSequenceFile =
                Path.Combine(
                    dataDir,
                    "receipt_sequence.txt"
                );

            issuedReceiptNumbersFile =
                Path.Combine(
                    dataDir,
                    "issued_receipt_numbers.txt"
                );

            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(backupDir);
            Directory.CreateDirectory(exportDir);
            Directory.CreateDirectory(assetsDir);

            LoadIssuedReceiptNumbers();
            LoadAppData();
            NormalizeAllData();
            RepairReceiptRegistry();

            BuildShell();
            BuildTabs();

            CreateDailyBackupIfNeeded();

            autoSaveTimer.Start();
        }

        private void BuildShell()
        {
            Text = "صرافی مالک";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1480;
            Height = 900;
            MinimumSize = new Size(1060, 650);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            KeyDown += MainForm_KeyDown;
            FormClosing += MainForm_FormClosing;

            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Top;
            header.Height = 72;
            header.Padding = new Padding(16, 7, 16, 7);
            header.ColumnCount = 2;
            header.RowCount = 1;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            header.BackColor = Color.FromArgb(31, 38, 50);
            Controls.Add(header);

            Label subtitle = new Label();
            subtitle.Text = "حساب حواله‌ها، همکاران و چاپ رسید 80mm";
            subtitle.Dock = DockStyle.Fill;
            subtitle.TextAlign = ContentAlignment.MiddleRight;
            subtitle.ForeColor = Color.Gainsboro;
            subtitle.Font = new Font("Segoe UI", 9.5F);
            header.Controls.Add(subtitle, 0, 0);

            Label title = new Label();
            title.Text = "صرافی مالک";
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleRight;
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            header.Controls.Add(title, 1, 0);

            FlowLayoutPanel personBar = new FlowLayoutPanel();
            personBar.Dock = DockStyle.Top;
            personBar.Height = 58;
            personBar.Padding = new Padding(10, 9, 10, 7);
            personBar.FlowDirection = FlowDirection.RightToLeft;
            personBar.WrapContents = false;
            personBar.AutoScroll = true;
            personBar.BackColor = Color.FromArgb(237, 240, 244);
            Controls.Add(personBar);

            Button btnAddPerson = MakeButton("＋ صفحه فرد جدید", 135);
            Button btnRenamePerson = MakeButton("تغییر نام صفحه", 122);
            Button btnDeletePerson = MakeButton("حذف صفحه", 100);
            Button btnReceiptSettings = MakeButton("تنظیمات رسید و پرینتر", 155);

            btnAddPerson.BackColor = Color.FromArgb(255, 193, 7);
            btnAddPerson.FlatAppearance.BorderSize = 0;

            btnAddPerson.Click += delegate { AddPersonPage(); };
            btnRenamePerson.Click += delegate { RenameCurrentPage(); };
            btnDeletePerson.Click += delegate { DeleteCurrentPage(); };
            btnReceiptSettings.Click += delegate { OpenReceiptSettings(); };

            Label help = new Label();
            help.Text = "رسیدها به انگلیسی و برای کاغذ حرارتی 80mm آماده شده‌اند";
            help.AutoSize = true;
            help.ForeColor = Color.DimGray;
            help.Margin = new Padding(25, 9, 8, 0);

            personBar.Controls.Add(btnAddPerson);
            personBar.Controls.Add(btnRenamePerson);
            personBar.Controls.Add(btnDeletePerson);
            personBar.Controls.Add(btnReceiptSettings);
            personBar.Controls.Add(help);

            TableLayoutPanel verifyBar =
                new TableLayoutPanel();

            verifyBar.Dock =
                DockStyle.Top;

            verifyBar.Height = 54;
            verifyBar.Padding =
                new Padding(
                    10,
                    7,
                    10,
                    7
                );

            verifyBar.ColumnCount = 5;
            verifyBar.RowCount = 1;

            verifyBar.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute,
                    155F
                )
            );

            verifyBar.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    42F
                )
            );

            verifyBar.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute,
                    105F
                )
            );

            verifyBar.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute,
                    105F
                )
            );

            verifyBar.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent,
                    58F
                )
            );

            verifyBar.BackColor =
                Color.FromArgb(
                    245,
                    248,
                    250
                );

            Controls.Add(verifyBar);

            Label verifyLabel =
                new Label();

            verifyLabel.Text =
                "Verify Receipt / QR:";

            verifyLabel.Dock =
                DockStyle.Fill;

            verifyLabel.TextAlign =
                ContentAlignment.MiddleRight;

            verifyLabel.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Bold
                );

            verifyBar.Controls.Add(
                verifyLabel,
                0,
                0
            );

            verifyReceiptBox =
                new TextBox();

            verifyReceiptBox.Dock =
                DockStyle.Fill;

            verifyReceiptBox.Margin =
                new Padding(
                    4,
                    5,
                    6,
                    5
                );

            verifyReceiptBox.RightToLeft =
                RightToLeft.No;

            verifyReceiptBox.Font =
                new Font(
                    "Consolas",
                    10F
                );

            verifyReceiptBox.KeyDown +=
                delegate(
                    object sender,
                    KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        VerifyReceiptNumber(
                            verifyReceiptBox.Text
                        );

                        e.SuppressKeyPress = true;
                    }
                };

            verifyBar.Controls.Add(
                verifyReceiptBox,
                1,
                0
            );

            Button btnVerify =
                MakeButton(
                    "بررسی رسید",
                    98
                );

            btnVerify.Dock =
                DockStyle.Fill;

            btnVerify.Margin =
                new Padding(
                    4,
                    2,
                    4,
                    2
                );

            btnVerify.BackColor =
                Color.FromArgb(
                    255,
                    193,
                    7
                );

            btnVerify.FlatAppearance
                .BorderSize = 0;

            btnVerify.Click +=
                delegate
                {
                    VerifyReceiptNumber(
                        verifyReceiptBox.Text
                    );
                };

            verifyBar.Controls.Add(
                btnVerify,
                2,
                0
            );

            Button btnScannerReady =
                MakeButton(
                    "آماده اسکن",
                    98
                );

            btnScannerReady.Dock =
                DockStyle.Fill;

            btnScannerReady.Margin =
                new Padding(
                    4,
                    2,
                    4,
                    2
                );

            btnScannerReady.Click +=
                delegate
                {
                    PrepareQrScanner();
                };

            verifyBar.Controls.Add(
                btnScannerReady,
                3,
                0
            );

            verifyReceiptStatus =
                new Label();

            verifyReceiptStatus.Dock =
                DockStyle.Fill;

            verifyReceiptStatus.TextAlign =
                ContentAlignment.MiddleRight;

            verifyReceiptStatus.ForeColor =
                Color.DimGray;

            verifyReceiptStatus.Text =
                "USB QR scanner: scan Receipt QR here — Enter verifies automatically.";

            verifyBar.Controls.Add(
                verifyReceiptStatus,
                4,
                0
            );

            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabs.RightToLeft = RightToLeft.Yes;

            tabs.SelectedIndexChanged += delegate
            {
                if (loading) return;

                PersonLedger ledger = CurrentLedger();

                if (ledger != null)
                {
                    appData.ActiveLedgerID = ledger.ID;
                    MarkDirty();
                }
            };

            Controls.Add(tabs);
            tabs.BringToFront();

            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 700;

            autoSaveTimer.Tick += delegate
            {
                if (closing) return;

                LedgerPageControl page = CurrentPage();

                if (page != null)
                    page.CaptureActiveEditor();

                if (dirty)
                    SaveAppData(true);
            };
        }

        private Button MakeButton(string text, int width)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = width;
            b.Height = 36;
            b.Margin = new Padding(5, 2, 5, 2);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(205, 211, 219);
            b.BackColor = Color.White;
            b.Cursor = Cursors.Hand;
            return b;
        }

        private ReceiptSettings GetReceiptSettings()
        {
            if (appData.ReceiptSettings == null)
                appData.ReceiptSettings = new ReceiptSettings();

            return appData.ReceiptSettings;
        }

        private string GetLogoPath()
        {
            return logoPath;
        }

        private void OpenReceiptSettings()
        {
            ReceiptSettingsDialog dlg =
                new ReceiptSettingsDialog(
                    GetReceiptSettings()
                );

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                MarkDirty();
                SaveAppData(true);

                MessageBox.Show(
                    "تنظیمات رسید و پرینتر ذخیره شد.",
                    "صرافی مالک",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void BuildTabs()
        {
            loading = true;

            try
            {
                tabs.TabPages.Clear();

                if (appData.Ledgers == null)
                    appData.Ledgers = new List<PersonLedger>();

                if (appData.Ledgers.Count == 0)
                {
                    PersonLedger first = new PersonLedger();
                    first.Name = "حساب اصلی";

                    appData.Ledgers.Add(first);
                    appData.ActiveLedgerID = first.ID;
                    dirty = true;
                }

                int selectedIndex = 0;

                for (int i = 0; i < appData.Ledgers.Count; i++)
                {
                    PersonLedger ledger = appData.Ledgers[i];
                    NormalizeLedger(ledger);

                    TabPage tab = new TabPage(ledger.Name);
                    tab.Tag = ledger;
                    tab.Padding = new Padding(0);

                    LedgerPageControl page = CreateLedgerPage(ledger);

                    tab.Controls.Add(page);
                    tabs.TabPages.Add(tab);

                    if (ledger.ID == appData.ActiveLedgerID)
                        selectedIndex = i;
                }

                if (tabs.TabPages.Count > 0)
                    tabs.SelectedIndex = selectedIndex;
            }
            finally
            {
                loading = false;
            }
        }

        private LedgerPageControl CreateLedgerPage(PersonLedger ledger)
        {
            return new LedgerPageControl(
                ledger,
                MarkDirty,
                delegate { SaveAppData(false); },
                delegate { CreateBackup(true); },
                RestoreBackup,
                ExportPage,
                OpenProgramFolder,
                GetReceiptSettings,
                GetLogoPath,
                ReserveNextReceiptNumber
            );
        }

        private LedgerPageControl CurrentPage()
        {
            if (tabs == null || tabs.SelectedTab == null)
                return null;

            foreach (Control c in tabs.SelectedTab.Controls)
            {
                LedgerPageControl page = c as LedgerPageControl;

                if (page != null)
                    return page;
            }

            return null;
        }

        private PersonLedger CurrentLedger()
        {
            if (tabs == null || tabs.SelectedTab == null)
                return null;

            return tabs.SelectedTab.Tag as PersonLedger;
        }

        private void MarkDirty()
        {
            dirty = true;
        }

        private void AddPersonPage()
        {
            TextPromptDialog dlg =
                new TextPromptDialog(
                    "صفحه فرد جدید",
                    "نام فرد:",
                    ""
                );

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            string name = dlg.ResultText;

            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "نام فرد را بنویس.",
                    "نام لازم است",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            LedgerPageControl current = CurrentPage();

            if (current != null)
                current.CaptureActiveEditor();

            PersonLedger ledger = new PersonLedger();
            ledger.Name = name;

            appData.Ledgers.Add(ledger);
            appData.ActiveLedgerID = ledger.ID;

            MarkDirty();

            TabPage tab = new TabPage(ledger.Name);
            tab.Tag = ledger;

            LedgerPageControl page = CreateLedgerPage(ledger);

            tab.Controls.Add(page);
            tabs.TabPages.Add(tab);
            tabs.SelectedTab = tab;

            SaveAppData(true);
        }

        private void RenameCurrentPage()
        {
            PersonLedger ledger = CurrentLedger();

            if (ledger == null)
                return;

            TextPromptDialog dlg =
                new TextPromptDialog(
                    "تغییر نام صفحه",
                    "نام جدید:",
                    ledger.Name
                );

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            string name = dlg.ResultText;

            if (String.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "نام صفحه نمی‌تواند خالی باشد.",
                    "نام لازم است",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            LedgerPageControl page = CurrentPage();

            if (page != null)
                page.CaptureActiveEditor();

            ledger.Name = name;
            tabs.SelectedTab.Text = name;

            MarkDirty();
            SaveAppData(true);

            appData.ActiveLedgerID = ledger.ID;
            BuildTabs();
        }

        private void DeleteCurrentPage()
        {
            if (appData.Ledgers.Count <= 1)
            {
                MessageBox.Show(
                    "حداقل یک صفحه باید در برنامه باقی بماند.",
                    "حذف صفحه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            PersonLedger ledger = CurrentLedger();

            if (ledger == null)
                return;

            DialogResult answer =
                MessageBox.Show(
                    "صفحه «" + ledger.Name +
                    "» و تمام حساب‌های داخل آن حذف شود؟\n" +
                    "قبل از حذف یک پشتیبان خودکار ساخته می‌شود.",
                    "تأیید حذف صفحه",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

            if (answer != DialogResult.Yes)
                return;

            LedgerPageControl page = CurrentPage();

            if (page != null)
                page.CaptureActiveEditor();

            CreateBackup(false);

            appData.Ledgers.Remove(ledger);

            if (appData.Ledgers.Count > 0)
                appData.ActiveLedgerID = appData.Ledgers[0].ID;

            MarkDirty();
            SaveAppData(true);
            BuildTabs();
        }

        private void LoadAppData()
        {
            loading = true;

            try
            {
                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength = Int32.MaxValue;

                if (File.Exists(dataFile))
                {
                    string json =
                        File.ReadAllText(
                            dataFile,
                            Encoding.UTF8
                        );

                    if (!String.IsNullOrWhiteSpace(json))
                        appData =
                            serializer.Deserialize<AppData>(json);
                }

                if (appData == null)
                    appData = new AppData();

                if (appData.Ledgers == null)
                    appData.Ledgers = new List<PersonLedger>();

                if (appData.ReceiptSettings == null)
                    appData.ReceiptSettings = new ReceiptSettings();

                if (appData.Ledgers.Count == 0 &&
                    File.Exists(legacyDataFile))
                {
                    try
                    {
                        string oldJson =
                            File.ReadAllText(
                                legacyDataFile,
                                Encoding.UTF8
                            );

                        List<LedgerEntry> oldEntries =
                            serializer.Deserialize<List<LedgerEntry>>(oldJson);

                        PersonLedger imported = new PersonLedger();
                        imported.Name = "حساب اصلی";
                        imported.Entries =
                            oldEntries ?? new List<LedgerEntry>();

                        appData.Ledgers.Add(imported);
                        appData.ActiveLedgerID = imported.ID;
                        dirty = true;
                    }
                    catch
                    {
                    }
                }

                if (appData.Ledgers.Count == 0)
                {
                    PersonLedger first = new PersonLedger();
                    first.Name = "حساب اصلی";

                    appData.Ledgers.Add(first);
                    appData.ActiveLedgerID = first.ID;
                    dirty = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "اطلاعات برنامه خوانده نشد. فایل قبلی حذف نشده است.\n\n" +
                    ex.Message,
                    "صرافی مالک",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                appData = new AppData();

                PersonLedger first = new PersonLedger();
                first.Name = "حساب اصلی";

                appData.Ledgers.Add(first);
                appData.ActiveLedgerID = first.ID;
            }
            finally
            {
                loading = false;
            }
        }

        private void NormalizeAllData()
        {
            if (appData == null)
                appData = new AppData();

            if (appData.ReceiptSettings == null)
                appData.ReceiptSettings = new ReceiptSettings();

            if (appData.IssuedReceiptNumbers == null)
                appData.IssuedReceiptNumbers = new List<string>();

            if (appData.Ledgers == null)
                appData.Ledgers = new List<PersonLedger>();

            foreach (PersonLedger ledger in appData.Ledgers)
                NormalizeLedger(ledger);
        }

        private void NormalizeLedger(PersonLedger ledger)
        {
            if (ledger == null)
                return;

            if (String.IsNullOrWhiteSpace(ledger.ID))
                ledger.ID = Guid.NewGuid().ToString();

            if (String.IsNullOrWhiteSpace(ledger.Name))
                ledger.Name = "بدون نام";

            if (ledger.Entries == null)
                ledger.Entries = new List<LedgerEntry>();

            foreach (LedgerEntry entry in ledger.Entries)
                EntryUtil.Normalize(entry);
        }

        private bool SaveAppData(bool silent)
        {
            try
            {
                LedgerPageControl page = CurrentPage();

                if (page != null)
                    page.CaptureActiveEditor();

                NormalizeAllData();
                ValidateUniqueReceiptNumbers();
                SyncReceiptRegistryIntoAppData();

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength = Int32.MaxValue;

                string json = serializer.Serialize(appData);
                string tempFile = dataFile + ".tmp";

                File.WriteAllText(
                    tempFile,
                    json,
                    new UTF8Encoding(false)
                );

                if (File.Exists(dataFile))
                    File.Copy(tempFile, dataFile, true);
                else
                    File.Move(tempFile, dataFile);

                if (File.Exists(tempFile))
                    File.Delete(tempFile);

                dirty = false;

                if (!silent && page != null)
                    page.ShowStatus("✓ اطلاعات ذخیره شد");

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
            if (!SaveAppData(true))
                throw new Exception("ابتدا ذخیره اطلاعات ناموفق شد.");

            string name =
                "sarafi_malek_" +
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") +
                ".json";

            string destination =
                Path.Combine(backupDir, name);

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
                        "پشتیبان کامل همه صفحه‌ها ساخته شد:\n\n" +
                        destination,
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
                        "پشتیبان ساخته نشد.\n\n" +
                        ex.Message,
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
                    SaveAppData(true);
                    return;
                }

                string[] files =
                    Directory.GetFiles(
                        backupDir,
                        "sarafi_malek_*.json"
                    );

                DateTime latest = DateTime.MinValue;

                foreach (string file in files)
                {
                    DateTime t =
                        File.GetLastWriteTime(file);

                    if (t > latest)
                        latest = t;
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
            LedgerPageControl page = CurrentPage();

            if (page != null)
                page.CaptureActiveEditor();

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.InitialDirectory = backupDir;
            dlg.Filter =
                "Sarafi Malek backup (*.json)|*.json|All files (*.*)|*.*";
            dlg.Title = "فایل پشتیبان را انتخاب کن";

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            DialogResult answer =
                MessageBox.Show(
                    "تمام صفحه‌ها و حساب‌های فعلی با این پشتیبان جایگزین شوند؟\n" +
                    "قبل از بازیابی از وضعیت فعلی پشتیبان ساخته می‌شود.",
                    "بازیابی پشتیبان",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (answer != DialogResult.Yes)
                return;

            try
            {
                CreateBackupFile();

                string selectedJson =
                    File.ReadAllText(
                        dlg.FileName,
                        Encoding.UTF8
                    );

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                serializer.MaxJsonLength = Int32.MaxValue;

                AppData restored =
                    serializer.Deserialize<AppData>(
                        selectedJson
                    );

                if (restored == null ||
                    restored.Ledgers == null ||
                    restored.Ledgers.Count == 0)
                {
                    throw new Exception(
                        "فایل پشتیبان معتبر نیست."
                    );
                }

                appData = restored;
                NormalizeAllData();

                // The permanent registry in memory is intentionally NOT rolled
                // back by Restore. Merge anything the backup knows about, then
                // repair duplicate/blank legacy receipt numbers if necessary.
                MergeReceiptRegistryFromAppData();
                RepairReceiptRegistry();

                MarkDirty();
                SaveAppData(true);

                BuildTabs();

                MessageBox.Show(
                    "پشتیبان با موفقیت بازیابی شد.",
                    "بازیابی",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "بازیابی انجام نشد.\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string CsvValue(string value)
        {
            if (value == null)
                value = "";

            return "\"" +
                   value.Replace("\"", "\"\"") +
                   "\"";
        }

        private void ExportPage(LedgerPageControl page)
        {
            if (page == null)
                return;

            page.CaptureActiveEditor();
            SaveAppData(true);

            PersonLedger ledger = page.Ledger;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.InitialDirectory = exportDir;
            dlg.Filter = "Excel CSV (*.csv)|*.csv";

            dlg.FileName =
                "sarafi_" +
                SafeFileName(ledger.Name) +
                "_" +
                DateTime.Now.ToString("yyyy-MM-dd_HH-mm") +
                ".csv";

            dlg.Title =
                "خروجی Excel - " +
                ledger.Name;

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(
                    CsvValue("ردیف") + "," +
                    CsvValue("Receipt No") + "," +
                    CsvValue("تاریخ") + "," +
                    CsvValue("حواله") + "," +
                    CsvValue("نام فرستنده") + "," +
                    CsvValue("تماس فرستنده") + "," +
                    CsvValue("ایمیل فرستنده") + "," +
                    CsvValue("نام گیرنده") + "," +
                    CsvValue("تماس گیرنده") + "," +
                    CsvValue("مقصد") + "," +
                    CsvValue("Reference") + "," +
                    CsvValue("Fee AUD") + "," +
                    CsvValue("Exchange Rate") + "," +
                    CsvValue("Signature Captured") + "," +
                    CsvValue("Signature Captured At") + "," +
                    CsvValue("تفصیلات") + "," +
                    CsvValue("مبلغ افغانی") + "," +
                    CsvValue("رسید AUD") + "," +
                    CsvValue("گرفت AUD") + "," +
                    CsvValue("تصفیه شده") + "," +
                    CsvValue("Print Count") + "," +
                    CsvValue("Last Printed") + "," +
                    CsvValue("Last Printer")
                );

                int no = 1;

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    EntryUtil.Normalize(entry);

                    sb.AppendLine(
                        CsvValue(no.ToString()) + "," +
                        CsvValue(entry.ReceiptNo) + "," +
                        CsvValue(entry.PersianDate) + "," +
                        CsvValue(entry.HawalaNo) + "," +
                        CsvValue(entry.SenderName) + "," +
                        CsvValue(entry.SenderPhone) + "," +
                        CsvValue(entry.SenderEmail) + "," +
                        CsvValue(entry.ReceiverName) + "," +
                        CsvValue(entry.ReceiverPhone) + "," +
                        CsvValue(entry.Destination) + "," +
                        CsvValue(entry.TransferReference) + "," +
                        CsvValue(entry.FeeAUD) + "," +
                        CsvValue(entry.ExchangeRate) + "," +
                        CsvValue(
                            String.IsNullOrWhiteSpace(entry.SignaturePngBase64)
                            ? "No"
                            : "Yes"
                        ) + "," +
                        CsvValue(entry.SignatureCapturedAt) + "," +
                        CsvValue(entry.Details) + "," +
                        CsvValue(entry.AmountAFN) + "," +
                        CsvValue(entry.ReceivedUSD) + "," +
                        CsvValue(entry.PaidUSD) + "," +
                        CsvValue(entry.Settled ? "بلی" : "نخیر") + "," +
                        CsvValue(entry.PrintCount.ToString()) + "," +
                        CsvValue(entry.LastPrintedAt) + "," +
                        CsvValue(entry.LastPrinterName)
                    );

                    no++;
                }

                File.WriteAllText(
                    dlg.FileName,
                    sb.ToString(),
                    new UTF8Encoding(true)
                );

                MessageBox.Show(
                    "خروجی صفحه «" +
                    ledger.Name +
                    "» ساخته شد.\n\n" +
                    dlg.FileName,
                    "خروجی موفق",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خروجی ساخته نشد.\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string SafeFileName(string name)
        {
            if (String.IsNullOrWhiteSpace(name))
                return "person";

            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name;
        }

        private string NormalizeScannedReceipt(
            string raw)
        {
            if (String.IsNullOrWhiteSpace(raw))
                return "";

            string value =
                raw.Trim();

            // Some scanners may be configured to append line breaks.
            value =
                value.Replace(
                    "\r",
                    ""
                )
                .Replace(
                    "\n",
                    ""
                )
                .Trim();

            // The QR currently contains only the Receipt No.
            // This small fallback also accepts future payloads that contain
            // the number inside a longer string.
            int index =
                value.IndexOf(
                    "SM-",
                    StringComparison.OrdinalIgnoreCase
                );

            if (index >= 0)
            {
                string tail =
                    value.Substring(index);

                int stop =
                    tail.IndexOfAny(
                        new char[]
                        {
                            ' ',
                            '|',
                            ';',
                            ',',
                            '\t'
                        }
                    );

                if (stop > 0)
                    tail =
                        tail.Substring(
                            0,
                            stop
                        );

                value = tail.Trim();
            }

            return value;
        }

        private void PrepareQrScanner()
        {
            verifyReceiptBox.Text = "";

            verifyReceiptStatus.Text =
                "SCANNER READY — scan the QR code now.";

            verifyReceiptStatus.ForeColor =
                Color.FromArgb(
                    31,
                    96,
                    156
                );

            verifyReceiptBox.Focus();
            verifyReceiptBox.SelectAll();
        }

        private void VerifyReceiptNumber(
            string rawReceiptNo)
        {
            string receiptNo =
                NormalizeScannedReceipt(
                    rawReceiptNo
                );

            if (String.IsNullOrWhiteSpace(receiptNo))
            {
                verifyReceiptStatus.Text =
                    "Enter or scan a Receipt No.";

                verifyReceiptStatus.ForeColor =
                    Color.DarkOrange;

                verifyReceiptBox.Focus();
                return;
            }

            PersonLedger foundLedger = null;
            LedgerEntry foundEntry = null;

            foreach (PersonLedger ledger in appData.Ledgers)
            {
                if (ledger == null ||
                    ledger.Entries == null)
                    continue;

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    EntryUtil.Normalize(entry);

                    if (String.Equals(
                        entry.ReceiptNo,
                        receiptNo,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        foundLedger = ledger;
                        foundEntry = entry;
                        break;
                    }
                }

                if (foundEntry != null)
                    break;
            }

            if (foundEntry == null)
            {
                verifyReceiptStatus.Text =
                    "NOT FOUND ✗  " +
                    receiptNo;

                verifyReceiptStatus.ForeColor =
                    Color.Firebrick;

                System.Media.SystemSounds.Hand.Play();

                verifyReceiptBox.SelectAll();
                verifyReceiptBox.Focus();
                return;
            }

            int tabIndex = -1;

            for (int i = 0; i < tabs.TabPages.Count; i++)
            {
                PersonLedger ledger =
                    tabs.TabPages[i].Tag
                    as PersonLedger;

                if (ledger != null &&
                    ledger.ID == foundLedger.ID)
                {
                    tabIndex = i;
                    break;
                }
            }

            if (tabIndex >= 0)
                tabs.SelectedIndex = tabIndex;

            LedgerPageControl page =
                CurrentPage();

            if (page != null)
                page.SelectReceiptByNumber(
                    foundEntry.ReceiptNo
                );

            string signed =
                String.IsNullOrWhiteSpace(
                    foundEntry.SignaturePngBase64
                )
                ? "No signature"
                : "Signed";

            verifyReceiptStatus.Text =
                "FOUND ✓  Hawala " +
                foundEntry.HawalaNo +
                "  |  " +
                foundEntry.SenderName +
                " → " +
                foundEntry.ReceiverName +
                "  |  " +
                (foundEntry.Settled
                    ? "SETTLED"
                    : "OPEN") +
                "  |  " +
                signed +
                "  |  Prints: " +
                foundEntry.PrintCount;

            verifyReceiptStatus.ForeColor =
                Color.SeaGreen;

            System.Media.SystemSounds.Asterisk.Play();

            verifyReceiptBox.Text =
                foundEntry.ReceiptNo;

            verifyReceiptBox.SelectAll();
            verifyReceiptBox.Focus();
        }

        private void LoadIssuedReceiptNumbers()
        {
            issuedReceiptNumbers =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase
                );

            if (!File.Exists(issuedReceiptNumbersFile))
                return;

            try
            {
                foreach (string line in
                    File.ReadAllLines(
                        issuedReceiptNumbersFile,
                        Encoding.UTF8
                    ))
                {
                    string value =
                        (line ?? "").Trim();

                    if (value.Length > 0)
                        issuedReceiptNumbers.Add(value);
                }
            }
            catch
            {
                // The JSON registry will be merged after app data loads.
            }
        }

        private void MergeReceiptRegistryFromAppData()
        {
            if (appData == null)
                return;

            if (appData.IssuedReceiptNumbers == null)
                appData.IssuedReceiptNumbers =
                    new List<string>();

            foreach (string value in appData.IssuedReceiptNumbers)
            {
                string receipt =
                    (value ?? "").Trim();

                if (receipt.Length > 0)
                    issuedReceiptNumbers.Add(receipt);
            }
        }

        private long ReadReceiptSequence()
        {
            long value =
                appData == null
                ? 0
                : appData.ReceiptSequence;

            try
            {
                if (File.Exists(receiptSequenceFile))
                {
                    string text =
                        File.ReadAllText(
                            receiptSequenceFile,
                            Encoding.UTF8
                        ).Trim();

                    long fileValue;

                    if (Int64.TryParse(
                        text,
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out fileValue))
                    {
                        if (fileValue > value)
                            value = fileValue;
                    }
                }
            }
            catch
            {
            }

            return value < 0 ? 0 : value;
        }

        private void WriteReceiptSequence(long value)
        {
            if (value < 0)
                value = 0;

            if (appData != null &&
                value > appData.ReceiptSequence)
            {
                appData.ReceiptSequence = value;
            }

            string temp =
                receiptSequenceFile + ".tmp";

            File.WriteAllText(
                temp,
                value.ToString(
                    CultureInfo.InvariantCulture
                ),
                new UTF8Encoding(false)
            );

            if (File.Exists(receiptSequenceFile))
                File.Copy(
                    temp,
                    receiptSequenceFile,
                    true
                );
            else
                File.Move(
                    temp,
                    receiptSequenceFile
                );

            if (File.Exists(temp))
                File.Delete(temp);
        }

        private void WriteIssuedReceiptNumbers()
        {
            List<string> numbers =
                new List<string>(
                    issuedReceiptNumbers
                );

            numbers.Sort(
                StringComparer.OrdinalIgnoreCase
            );

            string temp =
                issuedReceiptNumbersFile +
                ".tmp";

            File.WriteAllLines(
                temp,
                numbers.ToArray(),
                new UTF8Encoding(false)
            );

            if (File.Exists(issuedReceiptNumbersFile))
                File.Copy(
                    temp,
                    issuedReceiptNumbersFile,
                    true
                );
            else
                File.Move(
                    temp,
                    issuedReceiptNumbersFile
                );

            if (File.Exists(temp))
                File.Delete(temp);
        }

        private bool CurrentReceiptExists(
            string receiptNo)
        {
            if (String.IsNullOrWhiteSpace(receiptNo) ||
                appData == null ||
                appData.Ledgers == null)
                return false;

            foreach (PersonLedger ledger in appData.Ledgers)
            {
                if (ledger == null ||
                    ledger.Entries == null)
                    continue;

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    if (String.Equals(
                        (entry.ReceiptNo ?? "").Trim(),
                        receiptNo.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private string ReserveNextReceiptNumber()
        {
            long sequence =
                ReadReceiptSequence();

            string candidate;

            do
            {
                sequence++;

                candidate =
                    "SM-" +
                    DateTime.Now.ToString(
                        "yyyyMMdd"
                    ) +
                    "-" +
                    sequence.ToString(
                        "D8",
                        CultureInfo.InvariantCulture
                    );
            }
            while (
                issuedReceiptNumbers.Contains(candidate) ||
                CurrentReceiptExists(candidate)
            );

            // Reserve permanently BEFORE the transaction is added/saved.
            // If Windows crashes after this point, the number is skipped
            // rather than ever being reused.
            issuedReceiptNumbers.Add(candidate);
            WriteReceiptSequence(sequence);
            WriteIssuedReceiptNumbers();

            if (appData != null)
            {
                if (appData.IssuedReceiptNumbers == null)
                    appData.IssuedReceiptNumbers =
                        new List<string>();

                if (!appData.IssuedReceiptNumbers.Contains(candidate))
                    appData.IssuedReceiptNumbers.Add(candidate);

                appData.ReceiptSequence =
                    Math.Max(
                        appData.ReceiptSequence,
                        sequence
                    );
            }

            MarkDirty();

            return candidate;
        }

        private long NumericReceiptSuffix(
            string receiptNo)
        {
            if (String.IsNullOrWhiteSpace(receiptNo))
                return 0;

            string[] parts =
                receiptNo.Trim().Split('-');

            if (parts.Length < 3)
                return 0;

            long value;

            if (Int64.TryParse(
                parts[parts.Length - 1],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out value))
                return value;

            return 0;
        }

        private void RepairReceiptRegistry()
        {
            MergeReceiptRegistryFromAppData();

            if (appData == null ||
                appData.Ledgers == null)
                return;

            HashSet<string> active =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase
                );

            long maxSequence =
                ReadReceiptSequence();

            foreach (PersonLedger ledger in appData.Ledgers)
            {
                if (ledger == null)
                    continue;

                if (ledger.Entries == null)
                    ledger.Entries =
                        new List<LedgerEntry>();

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    EntryUtil.Normalize(entry);

                    string receipt =
                        (entry.ReceiptNo ?? "").Trim();

                    bool needsReplacement =
                        receipt.Length == 0 ||
                        active.Contains(receipt);

                    if (needsReplacement)
                    {
                        receipt =
                            ReserveNextReceiptNumber();

                        entry.ReceiptNo =
                            receipt;

                        dirty = true;
                    }

                    active.Add(receipt);
                    issuedReceiptNumbers.Add(receipt);

                    long suffix =
                        NumericReceiptSuffix(receipt);

                    if (suffix > maxSequence)
                        maxSequence = suffix;
                }
            }

            WriteReceiptSequence(maxSequence);
            WriteIssuedReceiptNumbers();
            SyncReceiptRegistryIntoAppData();
        }

        private void ValidateUniqueReceiptNumbers()
        {
            if (appData == null ||
                appData.Ledgers == null)
                return;

            HashSet<string> seen =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase
                );

            foreach (PersonLedger ledger in appData.Ledgers)
            {
                if (ledger == null ||
                    ledger.Entries == null)
                    continue;

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    string receipt =
                        (entry.ReceiptNo ?? "").Trim();

                    if (receipt.Length == 0)
                    {
                        throw new Exception(
                            "A transaction has no Receipt No. Saving was stopped for safety."
                        );
                    }

                    if (!seen.Add(receipt))
                    {
                        throw new Exception(
                            "Duplicate Receipt No detected: " +
                            receipt +
                            "\nSaving was stopped for safety."
                        );
                    }
                }
            }
        }

        private void SyncReceiptRegistryIntoAppData()
        {
            if (appData == null)
                return;

            foreach (PersonLedger ledger in appData.Ledgers)
            {
                if (ledger == null ||
                    ledger.Entries == null)
                    continue;

                foreach (LedgerEntry entry in ledger.Entries)
                {
                    if (entry == null)
                        continue;

                    string receipt =
                        (entry.ReceiptNo ?? "").Trim();

                    if (receipt.Length > 0)
                        issuedReceiptNumbers.Add(receipt);
                }
            }

            List<string> list =
                new List<string>(
                    issuedReceiptNumbers
                );

            list.Sort(
                StringComparer.OrdinalIgnoreCase
            );

            appData.IssuedReceiptNumbers =
                list;

            long sequence =
                ReadReceiptSequence();

            if (sequence > appData.ReceiptSequence)
                appData.ReceiptSequence =
                    sequence;

            WriteIssuedReceiptNumbers();
        }

        private void OpenProgramFolder()
        {
            try
            {
                System.Diagnostics.Process.Start(
                    "explorer.exe",
                    appDir
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "فولدر باز نشد.\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            LedgerPageControl page = CurrentPage();

            if (e.Control && e.Shift && e.KeyCode == Keys.N)
            {
                AddPersonPage();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                if (page != null)
                    page.AddNewRow();

                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                if (page != null)
                    page.CaptureActiveEditor();

                SaveAppData(false);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                if (page != null)
                    page.FocusSearch();

                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F8)
            {
                PrepareQrScanner();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.Shift && e.KeyCode == Keys.P)
            {
                if (page != null)
                    page.PreviewSelectedReceipt();

                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.P)
            {
                if (page != null)
                    page.PrintSelectedReceipt();

                e.SuppressKeyPress = true;
            }
            else if (
                e.KeyCode == Keys.Delete &&
                page != null &&
                !page.IsEditing)
            {
                page.DeleteSelectedRows();
                e.SuppressKeyPress = true;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;
            autoSaveTimer.Stop();

            LedgerPageControl page = CurrentPage();

            if (page != null)
                page.CaptureActiveEditor();

            SaveAppData(true);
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
                    "برنامه با خطای غیرمنتظره روبه‌رو شد.\n\n" +
                    ex.Message,
                    "صرافی مالک",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
