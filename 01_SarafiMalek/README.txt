صرافی مالک - نسخه آماده چاپ رسید 80mm
======================================

این نسخه همان برنامه چندصفحه‌ای صرافی مالک است و چاپ رسید حرفه‌ای
English برای پرینتر حرارتی 80mm به آن اضافه شده است.

موارد جدید:
- نام فرستنده در جدول
- نام گیرنده در جدول
- جزئیات رسید برای هر حواله:
  • Sender name
  • Sender phone
  • Sender email
  • Receiver name
  • Receiver phone
  • Destination country/city
  • Additional reference
- Receipt No خودکار و ثابت برای هر ردیف
- لوگوی SARAFI MALIK در بالای رسید
- English Money Transfer Receipt
- Preview Receipt
- Print Receipt
- ORIGINAL در اولین چاپ
- REPRINT #2 / #3 ... در چاپ‌های دوباره
- ذخیره Print Count
- ذخیره Last Printed
- ذخیره Last Printer
- Customer Signature line
- تنظیم Business Phone / Email / Address / ABN
- انتخاب و ذخیره پرینتر از داخل برنامه
- خروجی Excel شامل تمام معلومات جدید
- Search شامل sender / receiver / phone / receipt no / destination
- Scrollbar افقی و عمودی حفظ شده است

برای چاپ رسید حداقل:
1) Hawala No
2) Sender Name
3) Receiver Name

بعد از خرید Star MCP30:
1) Driver رسمی Star را در Windows نصب کن.
2) MCP30 را با USB وصل کن.
3) برنامه را باز کن.
4) روی «تنظیمات رسید و پرینتر» بزن.
5) Star MCP30 / mC-Print3 را از لیست Printer انتخاب کن.
6) اگر می‌خواهی Phone / Address / Email / ABN روی رسید بیاید، همانجا وارد کن.
7) یک حواله را انتخاب کن.
8) روی «جزئیات رسید» بزن و Sender / Receiver را تکمیل کن.
9) «پیش‌نمایش رسید» را بزن.
10) «چاپ رسید» را بزن.

اطلاعات نسخه قبلی:
اگر نسخه چندصفحه‌ای قبلی اطلاعات واقعی دارد، فولدر Data آن نسخه را
به این نسخه منتقل کن. فایل sarafi_malek_data.json با فیلدهای جدید سازگار
می‌شود و اطلاعات قبلی حذف نمی‌شود.

اگر فقط نسخه خیلی قدیمی را داری:
Data\ledger.json را داخل Data این نسخه قرار بده.

میانبرها:
Ctrl+N        = حواله جدید
Ctrl+Shift+N  = صفحه فرد جدید
Ctrl+S        = ذخیره
Ctrl+F        = جستجو
Ctrl+P        = چاپ رسید
Ctrl+Shift+P  = پیش‌نمایش رسید
Delete        = حذف ردیف

فایل لوگو:
Assets\SarafiMalikLogo.jpg

فایل اصلی اطلاعات:
Data\sarafi_malek_data.json


نسخه Compact Receipt:
- طول کاغذ رسید دیگر 10.5 اینچ ثابت نیست.
- برنامه طول رسید را بر اساس اطلاعات همان حواله حساب می‌کند.
- فضای سفید اضافه در پایین رسید بسیار کمتر شده است.
- پرینتر بعد از پایان همان رسید Cut می‌کند؛ یک رول کامل برای یک رسید مصرف نمی‌شود.


نسخه نهایی Australia / AUD
==========================
- تمام نوشته‌های پول دالری روی رسید از USD به AUD تغییر کرده است.
- در جدول نیز عنوان‌ها «رسید AUD» و «گرفت AUD» هستند.
- جمع پایین صفحه هم AUD نشان می‌دهد.
- Fee (AUD) اختیاری به «جزئیات رسید» اضافه شده است.
- Exchange Rate اختیاری به «جزئیات رسید» اضافه شده است.
- اگر Fee یا Exchange Rate خالی باشد، روی رسید چاپ نمی‌شود.
- برچسب‌های رسید کمی عریض‌تر شده‌اند تا Receiver Phone و عبارت‌های AUD قطع نشوند.

پیشنهاد استفاده:
اگر از مشتری فیس می‌گیرید، حتماً Fee را وارد کنید تا رسید شفاف باشد.
اگر نرخ تبدیل به مشتری اعلام می‌شود، Exchange Rate را هم وارد کنید.


نسخه نهایی Australia / AUD / Digital Signature
================================================
- روی رسید، USD Received و USD Paid Out به AUD Received و AUD Paid Out تغییر کرده است.
- برای سازگاری با اطلاعات نسخه‌های قبلی، نام داخلی فیلدهای قدیمی در کد تغییر نکرده،
  اما در رابط و رسید به AUD نمایش داده می‌شوند.
- Fee (AUD) به جزئیات رسید اضافه شده است.
- Exchange Rate نیز اختیاری است و در صورت وارد کردن روی رسید چاپ می‌شود.
- Fee را جدا روی رسید نشان دادن توصیه می‌شود تا مبلغ خدمات برای مشتری شفاف باشد.
- دکمه «امضای مشتری» اضافه شده است.
- مشتری می‌تواند با Mouse، Touchscreen یا Stylus داخل برنامه امضا کند.
- امضا به صورت PNG داخل همان JSON معامله ذخیره می‌شود؛ بنابراین همراه Backup باقی می‌ماند.
- اگر امضا ثبت شده باشد، تصویر امضا داخل رسید 80mm چاپ می‌شود.
- اگر امضا ثبت نشده باشد و Signature Line فعال باشد، خط امضای کاغذی نمایش داده می‌شود.
- برای Signature Pad اختصاصی مانند Wacom STU یا Topaz، اگر دستگاه مثل Mouse/Pointer عمل کند
  همین کادر کار می‌کند؛ در غیر این صورت برای اتصال مستقیم باید Driver/SDK همان مدل را اضافه کنیم.


Wacom STU-540 FINAL SETUP
=========================
دکمه اصلی امضا حالا «امضا با Wacom» است و Mouse Capture دیگر مسیر اصلی نیست.
این نسخه برای Wacom STU-540 آماده شده است.
بعد از خرید، فقط Wacom STU SDK for Windows Desktop را نصب کن، دستگاه را USB وصل کن
و Run Sarafi Malek.bat را دوباره اجرا کن. Launcher خودش Wacom Helper را می‌سازد.
راهنمای کامل: WacomSTU\README_WACOM_STU540.txt


QR RECEIPT + USB QR SCANNER
===========================
- هر رسید حالا یک QR Code دارد.
- QR فقط Receipt No همان معامله را نگه می‌دارد؛ بنابراین اطلاعات حساس مشتری
  داخل خود QR قرار نمی‌گیرد.
- پایین QR روی رسید نوشته می‌شود: SCAN TO VERIFY RECEIPT
- بالای برنامه یک قسمت اختصاصی Verify Receipt / QR اضافه شده است.
- اگر Receipt No را دستی وارد کنی و «بررسی رسید» را بزنی، برنامه Exact Match می‌کند.
- اگر پیدا شود، صفحه/Tab صحیح باز می‌شود و ردیف همان حواله انتخاب می‌شود.
- وضعیت سبز FOUND اطلاعات خلاصه را نشان می‌دهد:
  Hawala, Sender, Receiver, Status, Signature, Print Count
- اگر پیدا نشود، NOT FOUND قرمز نشان داده می‌شود.

QR SCANNER:
- برنامه برای USB QR Scannerهایی که به شکل HID Keyboard کار می‌کنند آماده است.
- این رایج‌ترین حالت اسکنرهای USB فروشگاهی است و Driver/SDK مخصوص لازم ندارد.
- Scanner را USB وصل کن، روی «آماده اسکن» بزن یا F8 را فشار بده، سپس QR رسید را اسکن کن.
- Scanner باید بعد از اسکن Enter بفرستد؛ برنامه همان لحظه Receipt را Verify می‌کند.
- اگر Scanner بعداً خریداری شد و روی حالت COM/Serial خاص تنظیم بود، آن را به HID Keyboard
  Mode تغییر بده؛ معمولاً از Barcode تنظیمات خود Scanner انجام می‌شود.

میانبر:
F8 = آماده اسکن QR


FINAL RECEIPT / QR UNIQUENESS HARDENING
=======================================
- Receipt No is now reserved from ONE global sequence shared by every page/person.
- New format: SM-YYYYMMDD-00000001 (global counter; the date is only descriptive).
- The number is reserved BEFORE a new transaction is added to the ledger.
- Every issued Receipt No is mirrored in:
  Data\issued_receipt_numbers.txt
  Data\receipt_sequence.txt
  and also inside sarafi_malek_data.json for backups.
- The issued registry is global across ALL tabs/pages. Two different people can never receive
  the same active Receipt No.
- QR contains that exact Receipt No, so QR uniqueness follows Receipt No uniqueness.
- Before every Save, the program scans every transaction in every page and refuses to save if
  a duplicate Receipt No is detected.
- Old/legacy data is checked on startup. Blank or duplicated legacy Receipt Nos are automatically
  assigned fresh globally unique Receipt Nos.
- Restore does NOT roll the permanent issued-number registry backward.
- Stronger safety rule: even if a transaction is completely deleted, its old Receipt No is NEVER
  reused. This is intentional because a customer may still hold the old printed/QR receipt.
  Reusing it for a new person would make an old paper receipt point to the wrong transaction.
