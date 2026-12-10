using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using TobaccoShop.Models;

namespace TobaccoShop
{
    public static class PrintHelper
    {
        private static PersianCalendar pc = new PersianCalendar();

        private static string ConvertToPersianDate(DateTime date)
        {
            int year = pc.GetYear(date);
            int month = pc.GetMonth(date);
            int day = pc.GetDayOfMonth(date);
            return $"{year:0000}/{month:00}/{day:00}";
        }

        public static void PrintInvoice(Invoice invoice)
        {
            PrintDocument printDoc = new PrintDocument();

            // تنظیم سایز کاغذ برای پرینتر حرارتی ۸۰ میلی‌متری
            PaperSize paperSize = new PaperSize("Receipt80mm", 315, 1200);
            printDoc.DefaultPageSettings.PaperSize = paperSize;
            printDoc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);

            // اتصال رویداد چاپ
            printDoc.PrintPage += (sender, e) =>
            {
                if (e.Graphics == null) return;
                DrawReceipt(e.Graphics, invoice, 320f);
                e.HasMorePages = false;
            };

            // نمایش پیش‌نمایش چاپ
            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                WindowState = FormWindowState.Maximized,
                Text = "پیش‌نمایش چاپ فاکتور (۸۰ میلی‌متری)"
            };

            preview.ShowDialog();
        }

        public static float DrawReceipt(Graphics g, Invoice invoice, float pageWidth)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using Font titleFont = new Font("Tahoma", 13, FontStyle.Bold);
            using Font tableFont = new Font("Tahoma", 7, FontStyle.Bold);
            using Font totalFont = new Font("Tahoma", 8, FontStyle.Bold);
            using Font footerFont = new Font("Tahoma", 8);
            using Font thanksFont = new Font("Tahoma", 10, FontStyle.Bold);

            float y = 15f;
            float padding = 6f;

            StringFormat centerRTL = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };
            StringFormat rightRTL = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            g.DrawString("🚬 فروشگاه دخانیات کوبا", titleFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 28;

            g.DrawString($"فاکتور شماره: {invoice.Id}     تاریخ: {ConvertToPersianDate(invoice.OrderDate)}",
                tableFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 18;

            g.DrawString($"مشتری: {invoice.CustomerName}", tableFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 16;
            g.DrawString($"پرداخت: {invoice.PayMethod}     {(invoice.IsSettled ? "تسویه شده" : "بدهکار")}",
                tableFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 24;

            float maxMablagh = g.MeasureString("مبلغ", tableFont).Width;
            float maxTedad = g.MeasureString("تعداد", tableFont).Width;
            float maxGheymat = g.MeasureString("قیمت", tableFont).Width;
            float maxName = g.MeasureString("نام کالا", tableFont).Width;
            float maxRadif = g.MeasureString("ردیف", tableFont).Width;

            int rowIndex = 1;
            foreach (var item in invoice.Items)
            {
                maxMablagh = Math.Max(maxMablagh, g.MeasureString(item.TotalPrice.ToString("N0"), tableFont).Width);
                maxTedad = Math.Max(maxTedad, g.MeasureString(item.Quantity.ToString("0.###"), tableFont).Width);
                maxGheymat = Math.Max(maxGheymat, g.MeasureString(item.UnitPrice.ToString("N0"), tableFont).Width);
                maxName = Math.Max(maxName, g.MeasureString(item.ProductName, tableFont).Width);
                maxRadif = Math.Max(maxRadif, g.MeasureString(rowIndex.ToString(), tableFont).Width);
                rowIndex++;
            }

            float colMablagh = maxMablagh + padding;
            float colTedad = maxTedad + padding;
            float colGheymat = maxGheymat + padding;
            float colName = maxName + padding;
            float colRadif = maxRadif + padding;
            float tableWidth = colMablagh + colTedad + colGheymat + colName + colRadif;

            if (tableWidth > pageWidth - 20)
            {
                float scale = (pageWidth - 20) / tableWidth;
                colMablagh *= scale;
                colTedad *= scale;
                colGheymat *= scale;
                colName *= scale;
                colRadif *= scale;
                tableWidth = colMablagh + colTedad + colGheymat + colName + colRadif;
            }

            float tableLeft = (pageWidth - tableWidth) / 2;
            float xMablagh = tableLeft;
            float xTedad = xMablagh + colMablagh;
            float xGheymat = xTedad + colTedad;
            float xName = xGheymat + colGheymat;
            float xRadif = xName + colName;
            float rowHeight = 20f;

            using var headerBrush = new SolidBrush(Color.LightGray);
            using var altBrush = new SolidBrush(Color.FromArgb(240, 240, 240));
            using var totalBrush = new SolidBrush(Color.FromArgb(230, 240, 255));
            using var thickPen = new Pen(Color.Black, 1.5f);
            using var thinPen = new Pen(Color.Black, 0.8f);

            g.FillRectangle(headerBrush, tableLeft, y, tableWidth, rowHeight);
            g.DrawRectangle(thickPen, tableLeft, y, tableWidth, rowHeight);
            g.DrawLine(thickPen, xMablagh, y, xMablagh, y + rowHeight);
            g.DrawLine(thickPen, xTedad, y, xTedad, y + rowHeight);
            g.DrawLine(thickPen, xGheymat, y, xGheymat, y + rowHeight);
            g.DrawLine(thickPen, xName, y, xName, y + rowHeight);
            g.DrawLine(thickPen, xRadif, y, xRadif, y + rowHeight);

            g.DrawString("مبلغ", tableFont, Brushes.Black, new RectangleF(xMablagh + 2, y, colMablagh - 4, rowHeight), centerRTL);
            g.DrawString("تعداد", tableFont, Brushes.Black, new RectangleF(xTedad + 2, y, colTedad - 4, rowHeight), centerRTL);
            g.DrawString("قیمت", tableFont, Brushes.Black, new RectangleF(xGheymat + 2, y, colGheymat - 4, rowHeight), centerRTL);
            g.DrawString("نام کالا", tableFont, Brushes.Black, new RectangleF(xName + 2, y, colName - 4, rowHeight), centerRTL);
            g.DrawString("ردیف", tableFont, Brushes.Black, new RectangleF(xRadif + 2, y, colRadif - 4, rowHeight), centerRTL);
            y += rowHeight;

            int i = 1;
            bool alt = false;
            foreach (var item in invoice.Items)
            {
                if (alt) g.FillRectangle(altBrush, tableLeft, y, tableWidth, rowHeight);
                g.DrawRectangle(thinPen, tableLeft, y, tableWidth, rowHeight);
                g.DrawLine(thinPen, xMablagh, y, xMablagh, y + rowHeight);
                g.DrawLine(thinPen, xTedad, y, xTedad, y + rowHeight);
                g.DrawLine(thinPen, xGheymat, y, xGheymat, y + rowHeight);
                g.DrawLine(thinPen, xName, y, xName, y + rowHeight);
                g.DrawLine(thinPen, xRadif, y, xRadif, y + rowHeight);

                g.DrawString(item.TotalPrice.ToString("N0"), tableFont, Brushes.Black, new RectangleF(xMablagh + 2, y, colMablagh - 4, rowHeight), rightRTL);
                g.DrawString(item.Quantity.ToString("0.###"), tableFont, Brushes.Black, new RectangleF(xTedad + 2, y, colTedad - 4, rowHeight), centerRTL);
                g.DrawString(item.UnitPrice.ToString("N0"), tableFont, Brushes.Black, new RectangleF(xGheymat + 2, y, colGheymat - 4, rowHeight), rightRTL);
                g.DrawString(item.ProductName, tableFont, Brushes.Black, new RectangleF(xName + 2, y, colName - 4, rowHeight), centerRTL);
                g.DrawString(i.ToString(), tableFont, Brushes.Black, new RectangleF(xRadif + 2, y, colRadif - 4, rowHeight), centerRTL);

                y += rowHeight;
                i++;
                alt = !alt;
            }

            g.FillRectangle(totalBrush, tableLeft, y, tableWidth, rowHeight);
            g.DrawRectangle(thickPen, tableLeft, y, tableWidth, rowHeight);
            g.DrawString($"جمع کل: {invoice.TotalAmount:N0} تومان", totalFont, Brushes.DarkBlue,
                new RectangleF(tableLeft + 2, y, tableWidth - 4, rowHeight), centerRTL);
            y += rowHeight + 20;

            g.DrawString("با تشکر از خرید شما", thanksFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 18;
            g.DrawString("🚬 فروشگاه دخانیات کوبا - بهترین انتخاب شما", footerFont, Brushes.Black, pageWidth / 2, y, centerRTL);
            y += 22;

            centerRTL.Dispose();
            rightRTL.Dispose();
            return y;
        }
    }
}
