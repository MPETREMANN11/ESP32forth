\ *************************************
\ main for repeater
\    Filename:      main.fs
\    Date:          17 dec 2026
\    Updated:       17 dec 2026
\    File Version:  1.0
\    MCU:           ESP32-WROOM | ESP32-S3
\    Forth:         ESP32forth VSC v1.0.4+
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ **************************************


RECORDFILE /spiffs/main.fs
internals 120 to line-width forth

include /spiffs/config.fs
include /spiffs/voc-extend.fs
include /spiffs/wifiScan.fs
include /spiffs/repeater.fs

cr ." /spiffs/main.fs loaded "
<EOF>
