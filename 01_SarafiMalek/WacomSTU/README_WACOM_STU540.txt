Wacom STU-540 - Setup for Sarafi Malik
======================================

Recommended signature pad:
Wacom STU-540 (USB, 5-inch colour LCD, 800x480)

Why this model:
- Professional counter / teller use
- Customer signs directly on the pad with the supplied pen
- Signature is captured electronically into the selected Sarafi Malik transaction
- The stored signature is printed on the 80mm receipt
- Wacom STU SDK supports STU-540 on Windows
- The STU SDK / Device Kit does not require an application licence key

ONE-TIME WINDOWS SETUP AFTER BUYING THE PAD
-------------------------------------------
1) Create/login to a Wacom Developer account.
2) Download and install:
   Wacom Device Kit -> STU SDK for Windows Desktop
3) During installation, install the STU driver/components.
   Colour STU models such as the STU-540 need the driver.
4) Connect STU-540 to the Sarafi Windows PC by USB.
5) Close Sarafi Malik if it is open.
6) Run:
   Run Sarafi Malek.bat
7) The launcher automatically detects:
   C:\Program Files (x86)\Wacom STU SDK\COM\bin\Win32\Interop.wgssSTU.dll
   and builds WacomSTU\SarafiMalek.WacomSTU.dll.
8) Open a transaction and press:
   «امضا با Wacom»
9) The customer signs on the STU-540 with its pen.
10) Click Accept Signature on the PC.
11) The signature is saved inside the transaction JSON and appears on the printed receipt.

IMPORTANT
---------
- The old mouse/touch signature screen is no longer used by the main button.
- The main button is prepared specifically for a Wacom STU-series USB pad.
- This build targets 32-bit (x86) so it matches Wacom's standard Win32 COM installation.
- If WacomSTU\WacomBuildLog.txt appears, send that file to ChatGPT for troubleshooting.
- No Wacom proprietary DLL is included in this ZIP. The official Wacom SDK installer
  provides the required DLLs on your Windows PC.

Device notes
------------
The code uses the Wacom STU SDK directly (not the higher-level Signature SDK),
so there is no Signature SDK commercial licence dependency in this integration.
