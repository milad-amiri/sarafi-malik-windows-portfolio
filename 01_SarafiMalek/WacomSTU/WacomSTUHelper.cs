
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using wgssSTU;

namespace SarafiMalekWacomSTU
{
    public static class WacomSTUCapture
    {
        public static string CaptureBase64(string who)
        {
            UsbDevices devices = new UsbDevices();

            if (devices.Count == 0)
                throw new Exception("No Wacom STU signature pad was detected.");

            IUsbDevice device = devices[0];

            using (STUCaptureForm form =
                new STUCaptureForm(
                    device,
                    String.IsNullOrWhiteSpace(who)
                        ? "Customer"
                        : who
                ))
            {
                DialogResult result =
                    form.ShowDialog();

                if (result == DialogResult.OK)
                    return form.SignatureBase64 ?? "";

                return "";
            }
        }
    }

    internal class STUCaptureForm : Form
    {
        private readonly string who;
        private Tablet tablet;
        private ICapability capability;
        private IInformation information;

        private Bitmap signatureBitmap;
        private PictureBox preview;

        private bool penIsDown = false;
        private bool hasInk = false;
        private PointF lastPoint;

        public string SignatureBase64 { get; private set; }

        public STUCaptureForm(
            IUsbDevice device,
            string who)
        {
            this.who = who;
            SignatureBase64 = "";

            Text = "Wacom STU Signature";
            StartPosition =
                FormStartPosition.CenterScreen;

            ClientSize =
                new Size(720, 430);

            MinimumSize =
                new Size(620, 390);

            Font =
                new Font("Segoe UI", 10F);

            BuildUi();

            tablet = new Tablet();

            IErrorCode ec =
                tablet.usbConnect(
                    device,
                    true
                );

            if (ec.value != 0)
                throw new Exception(ec.message);

            capability =
                tablet.getCapability();

            information =
                tablet.getInformation();

            // Force basic pen-data events for a simple and reliable capture path.
            try
            {
                tablet.setPenDataOptionMode(
                    (byte)penDataOptionMode.PenDataOptionMode_None
                );
            }
            catch
            {
                // Some older pads may not support this setting.
            }

            tablet.onPenData +=
                new ITabletEvents2_onPenDataEventHandler(
                    OnPenData
                );

            tablet.onGetReportException +=
                new ITabletEvents2_onGetReportExceptionEventHandler(
                    OnTabletException
                );

            // Clear the LCD and let the STU render ink locally while
            // pen coordinates are also captured by this form.
            tablet.setClearScreen();
            tablet.setInkingMode(0x01);

            UpdateDeviceLabel();

            FormClosed +=
                delegate
                {
                    DisconnectTablet();
                };
        }

        private void BuildUi()
        {
            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock =
                DockStyle.Fill;

            layout.Padding =
                new Padding(16);

            layout.RowCount = 4;
            layout.ColumnCount = 1;

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    60F
                )
            );

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent,
                    100F
                )
            );

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    34F
                )
            );

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Absolute,
                    52F
                )
            );

            Controls.Add(layout);

            Label title =
                new Label();

            title.Name =
                "DeviceTitle";

            title.Dock =
                DockStyle.Fill;

            title.TextAlign =
                ContentAlignment.MiddleLeft;

            title.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold
                );

            title.Text =
                "Customer: " + who +
                "\nPlease sign on the Wacom signature pad.";

            layout.Controls.Add(
                title,
                0,
                0
            );

            preview =
                new PictureBox();

            preview.Dock =
                DockStyle.Fill;

            preview.BackColor =
                Color.White;

            preview.BorderStyle =
                BorderStyle.FixedSingle;

            preview.SizeMode =
                PictureBoxSizeMode.StretchImage;

            layout.Controls.Add(
                preview,
                0,
                1
            );

            Label status =
                new Label();

            status.Name =
                "PadStatus";

            status.Dock =
                DockStyle.Fill;

            status.TextAlign =
                ContentAlignment.MiddleLeft;

            status.ForeColor =
                Color.DimGray;

            status.Text =
                "Waiting for Wacom STU...";

            layout.Controls.Add(
                status,
                0,
                2
            );

            FlowLayoutPanel buttons =
                new FlowLayoutPanel();

            buttons.Dock =
                DockStyle.Fill;

            buttons.FlowDirection =
                FlowDirection.RightToLeft;

            buttons.WrapContents =
                false;

            Button accept =
                new Button();

            accept.Text =
                "Accept Signature";

            accept.Width = 135;
            accept.Height = 36;
            accept.BackColor =
                Color.FromArgb(
                    31,
                    38,
                    50
                );

            accept.ForeColor =
                Color.White;

            accept.FlatStyle =
                FlatStyle.Flat;

            accept.FlatAppearance.BorderSize =
                0;

            accept.Click +=
                delegate
                {
                    AcceptSignature();
                };

            Button clear =
                new Button();

            clear.Text = "Clear";
            clear.Width = 90;
            clear.Height = 36;

            clear.Click +=
                delegate
                {
                    ClearSignature();
                };

            Button cancel =
                new Button();

            cancel.Text = "Cancel";
            cancel.Width = 90;
            cancel.Height = 36;
            cancel.DialogResult =
                DialogResult.Cancel;

            buttons.Controls.Add(accept);
            buttons.Controls.Add(clear);
            buttons.Controls.Add(cancel);

            layout.Controls.Add(
                buttons,
                0,
                3
            );

            CancelButton = cancel;

            signatureBitmap =
                new Bitmap(
                    900,
                    300
                );

            using (Graphics g =
                Graphics.FromImage(
                    signatureBitmap
                ))
            {
                g.Clear(Color.White);
            }

            preview.Image =
                signatureBitmap;
        }

        private void UpdateDeviceLabel()
        {
            Control[] labels =
                Controls.Find(
                    "PadStatus",
                    true
                );

            if (labels.Length == 0)
                return;

            string model =
                information == null
                ? "Wacom STU"
                : information.modelName;

            labels[0].Text =
                "Connected: " +
                model +
                "  |  Sign on the pad, then press Accept Signature.";
        }

        private void OnTabletException(
            ITabletEventsException ex)
        {
            try
            {
                ex.getException();
            }
            catch (Exception real)
            {
                if (!IsDisposed)
                {
                    BeginInvoke(
                        (MethodInvoker)delegate
                        {
                            MessageBox.Show(
                                "Wacom STU error:\n\n" +
                                real.Message,
                                "Signature Pad",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );

                            DialogResult =
                                DialogResult.Cancel;

                            Close();
                        }
                    );
                }
            }
        }

        private void OnPenData(
            IPenData penData)
        {
            if (capability == null ||
                signatureBitmap == null)
                return;

            bool down =
                penData.sw != 0;

            PointF point =
                new PointF(
                    (float)penData.x *
                    signatureBitmap.Width /
                    capability.tabletMaxX,

                    (float)penData.y *
                    signatureBitmap.Height /
                    capability.tabletMaxY
                );

            if (down)
            {
                if (penIsDown)
                {
                    lock (signatureBitmap)
                    {
                        using (Graphics g =
                            Graphics.FromImage(
                                signatureBitmap
                            ))
                        using (Pen pen =
                            new Pen(
                                Color.Black,
                                4.0F
                            ))
                        {
                            pen.StartCap =
                                LineCap.Round;

                            pen.EndCap =
                                LineCap.Round;

                            pen.LineJoin =
                                LineJoin.Round;

                            g.SmoothingMode =
                                SmoothingMode.AntiAlias;

                            g.DrawLine(
                                pen,
                                lastPoint,
                                point
                            );
                        }
                    }

                    hasInk = true;

                    if (!IsDisposed)
                    {
                        BeginInvoke(
                            (MethodInvoker)delegate
                            {
                                preview.Invalidate();
                            }
                        );
                    }
                }

                lastPoint = point;
                penIsDown = true;
            }
            else
            {
                penIsDown = false;
            }
        }

        private void ClearSignature()
        {
            lock (signatureBitmap)
            {
                using (Graphics g =
                    Graphics.FromImage(
                        signatureBitmap
                    ))
                {
                    g.Clear(Color.White);
                }
            }

            hasInk = false;
            penIsDown = false;

            try
            {
                tablet.setInkingMode(0x00);
                tablet.setClearScreen();
                tablet.setInkingMode(0x01);
            }
            catch
            {
            }

            preview.Invalidate();
        }

        private void AcceptSignature()
        {
            if (!hasInk)
            {
                MessageBox.Show(
                    "No signature was captured. Please ask the customer to sign on the Wacom pad.",
                    "Signature Pad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            try
            {
                using (Bitmap cropped =
                    CropSignature(
                        signatureBitmap
                    ))
                using (MemoryStream ms =
                    new MemoryStream())
                {
                    cropped.Save(
                        ms,
                        ImageFormat.Png
                    );

                    SignatureBase64 =
                        Convert.ToBase64String(
                            ms.ToArray()
                        );
                }

                DialogResult =
                    DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Signature could not be saved.\n\n" +
                    ex.Message,
                    "Signature Pad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Bitmap CropSignature(
            Bitmap source)
        {
            int minX = source.Width;
            int minY = source.Height;
            int maxX = -1;
            int maxY = -1;

            // Sampling every second pixel keeps this fast for a small signature image.
            for (int y = 0;
                y < source.Height;
                y += 2)
            {
                for (int x = 0;
                    x < source.Width;
                    x += 2)
                {
                    Color c =
                        source.GetPixel(
                            x,
                            y
                        );

                    if (c.R < 225 ||
                        c.G < 225 ||
                        c.B < 225)
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < minX ||
                maxY < minY)
            {
                return new Bitmap(source);
            }

            int padding = 18;

            minX =
                Math.Max(
                    0,
                    minX - padding
                );

            minY =
                Math.Max(
                    0,
                    minY - padding
                );

            maxX =
                Math.Min(
                    source.Width - 1,
                    maxX + padding
                );

            maxY =
                Math.Min(
                    source.Height - 1,
                    maxY + padding
                );

            Rectangle crop =
                Rectangle.FromLTRB(
                    minX,
                    minY,
                    maxX + 1,
                    maxY + 1
                );

            Bitmap result =
                new Bitmap(
                    crop.Width,
                    crop.Height
                );

            using (Graphics g =
                Graphics.FromImage(
                    result
                ))
            {
                g.Clear(Color.White);

                g.DrawImage(
                    source,
                    new Rectangle(
                        0,
                        0,
                        result.Width,
                        result.Height
                    ),
                    crop,
                    GraphicsUnit.Pixel
                );
            }

            return result;
        }

        private void DisconnectTablet()
        {
            if (tablet == null)
                return;

            try
            {
                tablet.onPenData -=
                    new ITabletEvents2_onPenDataEventHandler(
                        OnPenData
                    );

                tablet.onGetReportException -=
                    new ITabletEvents2_onGetReportExceptionEventHandler(
                        OnTabletException
                    );
            }
            catch
            {
            }

            try
            {
                tablet.setInkingMode(0x00);
                tablet.setClearScreen();
            }
            catch
            {
            }

            try
            {
                tablet.disconnect();
            }
            catch
            {
            }

            tablet = null;
        }

        protected override void Dispose(
            bool disposing)
        {
            if (disposing)
            {
                DisconnectTablet();

                if (signatureBitmap != null)
                {
                    signatureBitmap.Dispose();
                    signatureBitmap = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
