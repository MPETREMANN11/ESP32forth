\ *************************************
\ wifi congig
\    Filename:      config.fs
\    Date:          17 dec 2026
\    Updated:       17 dec 2026
\    File Version:  1.0
\    MCU:           ESP32 all versions
\    Forth:         ESP32forth VSC v 1.0.4+
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ **************************************


RECORDFILE /spiffs/config.fs

\ router parameters
z" Livebox-1390L"      constant WIFI_SSID
z" z4S3RuPgdopjekrNQC" constant WIFI_PSWD

cr ." /spiffs/config.fs loaded"
<EOF>
