SARAFI MALIK SUITE - READ THIS FIRST
=====================================

تصمیم نهایی:
هر دو برنامه در یک ZIP هستند، اما داخل دو فولدر جدا.
این بهترین حالت است چون:
- فایل‌های اجرایی دو برنامه با هم مخلوط نمی‌شوند.
- Data هر برنامه جدا و امن می‌ماند.
- برنامه دوم فایل داده برنامه اول را می‌خواند و به Receipt No اصلی وصل می‌شود.
- برنامه اول هیچ تغییری برای اتصال لازم ندارد.

ساختار:
01_SarafiMalek
    برنامه اصلی حواله، Receipt, QR, Wacom, Print
    Data\  <-- مهم‌ترین اطلاعات حواله و Registry رسیدها

02_CustomerDebt
    فقط قرض، پرداخت‌های بعدی و تصفیه
    Data\  <-- تاریخچه قرض و پرداخت‌ها

Start Program 1 - Sarafi Malek.bat
Start Program 2 - Customer Debt.bat
Backup All Data Now.bat
Open Data Backup Folder.bat

قانون مهم Data:
برنامه را می‌توانی دوباره از ZIP استخراج کنی، ولی Data واقعی را هرگز دور نریز.

برای Program 1 مخصوصاً این فایل‌ها بسیار مهم‌اند:
01_SarafiMalek\Data\sarafi_malek_data.json
01_SarafiMalek\Data\issued_receipt_numbers.txt
01_SarafiMalek\Data\receipt_sequence.txt

این سه فایل با هم باعث می‌شوند Receipt No و QR قدیمی هرگز برای شخص دیگری تکرار نشود.

Backup خارجی:
هر بار که از Start Program 1 یا Start Program 2 در ریشه Suite استفاده کنی،
قبل از باز شدن برنامه یک Snapshot از Data هر دو برنامه در این مسیر ساخته می‌شود:

Documents\SarafiMalik_Data_Backups\YYYY-MM-DD_HH-mm-ss

این Backup بیرون از فولدر برنامه است.
پس اگر فولدر خود برنامه خراب یا حذف شد، Backupها داخل Documents می‌مانند.

همچنین هر وقت خواستی:
Backup All Data Now.bat
را اجرا کن.

اگر برنامه را دوباره نصب/Extract کردی:
1) هر دو برنامه را ببند.
2) ZIP تازه را در یک فولدر جدید Extract کن.
3) Open Data Backup Folder.bat را بزن.
4) از آخرین Backup:
   01_SarafiMalek_Data
   را داخل
   01_SarafiMalek\Data
   کپی کن.
5) از همان Backup:
   02_CustomerDebt_Data
   را داخل
   02_CustomerDebt\Data
   کپی کن.
6) برنامه اول را باز کن.
7) برنامه دوم را باز کن؛ چون در همان Suite است، اتصال را خودکار پیدا می‌کند.

اتصال Program 2 به Program 1:
Program 2 به صورت Read-Only این فایل را می‌خواند:
01_SarafiMalek\Data\sarafi_malek_data.json

Program 2 هیچ Receipt No یا Hawala No جدید برای حواله ایجاد نمی‌کند.
وقتی مشتری قرضدار شد:
+ قرض از حواله
را بزن و حواله اصلی را انتخاب کن.

اگر یک Receipt No قبلاً در Program 2 ثبت شده باشد، دوباره برای یک حساب قرض دیگر
قابل انتخاب نیست.

توصیه Backup:
Backup داخل Documents برای خرابی/تعویض فایل‌های برنامه بسیار خوب است.
برای محافظت در برابر خرابی کامل هارد، بهتر است گاهی فولدر
Documents\SarafiMalik_Data_Backups
را روی USB/OneDrive/هارد دیگر هم کپی کنی.


Program 2 - Delete Row:
Program 2 now has a permanent «حذف ردیف» button.
It makes an internal backup first and requires two confirmations.
Deleting a debt row never deletes the original transaction, Receipt No, or QR from Program 1.
