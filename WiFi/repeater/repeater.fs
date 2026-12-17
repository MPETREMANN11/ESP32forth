\ *********************************************************************
\ Repeteur WiFi (NAPT) for ESP32forth VSC v104+
\    Filename:      repeater.fs
\    Date:          17 dec 2026
\    Updated:       17 dec 2026
\    File Version:  1.0
\    MCU:           ESP32-S3
\    Forth:         ESP32forth VSC v 1.0.4+
\                   (env esp32_s3_n16r8, pioarduino / arduino-esp32 3.x)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ **************************************

RECORDFILE /spiffs/repeater.fs
also WiFi

\ construit une adresse IP au format attendu par ToIP / .ip
\ exemple : 192 168 4 1 ip>n
: ip>n ( a b c d -- n )
    24 lshift  swap 16 lshift or  swap 8 lshift or  or ;

\ --- parametres a adapter --------------------------------------------
defined? WIFI_SSID [IF]
    \ part of code if WIFI_SSID is
    : box-ssid   WIFI_SSID ;
    : box-pass   WIFI_PSWD ;
[ELSE]
    \ part of code if WIFI_SSID is not defined
    : box-ssid   z" box-name" ;  \ replace box-name with real name of your box
    : box-pass   z" box-pswd" ;  \ replace box-pswd with real code of your box
[THEN]
: rep-ssid   z" ESP32-Repeater" ;
: rep-pass   z" password123"    ;    \ 8 chars minimum

\ reseau du repeteur : doit etre different de celui de la box
192 168 4 1    ip>n constant rep-ip      \ adresse de l'ESP32 cote AP
255 255 255 0  ip>n constant rep-mask
192 168 4 10   ip>n constant rep-lease   \ 1re adresse distribuee (DHCP)

\ --- cote station : connexion a la box -------------------------------
: sta-connect ( -- )
    WIFI_MODE_APSTA WiFi.mode
    box-ssid box-pass WiFi.begin
    ." Connection to the box "
    begin  WiFi.localIP 0=  while  250 ms  [char] . emit  repeat  cr
    ." IP station : " WiFi.localIP .ip cr ;

\ DNS fourni par la box au cote station
: box-dns ( -- n )
    0 NETIF_STA WiFi.netif.dnsIP ;

\ --- cote point d'acces ----------------------------------------------
: ap-start ( -- f )
    rep-ssid rep-pass WiFi.softAP 0= if
        ." softAP failure" cr  0 exit
    then
    \ ip  passerelle  masque  debut-DHCP  DNS-offert  interface
    rep-ip rep-ip rep-mask rep-lease box-dns NETIF_AP WiFi.netif.config
    0= if
        ." AP Configuration failed" cr  0 exit
    then
    ." IP AP      : " WiFi.softAPIP .ip cr
    ." DNS effer  : " box-dns .ip cr
    -1 ;

\ --- routage --------------------------------------------------------
: napt-on ( -- f )
    -1 WiFi.AP.enableNAPT dup
    if      ." NAPT active" 
    else    ." NAPT refuse (see serial log)" 
    then cr ;

: repeater ( -- )
    sta-connect
    ap-start 0=     if exit then
    napt-on drop
  ;

\ nombre de clients connectes au repeteur
: clients ( -- )
    ." Clients : " WiFi.softAPgetStationNum . cr ;

previous

cr ." /spiffs/repeater.fs loaded"
<EOF>


