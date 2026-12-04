close all
_screen.visible=.f.
set talk off
set century on
set date to ymd
set mark to "-"
local cDir
cDir = justpath(sys(16))
if empty(cDir)
  cDir = curdir()
endif
set default to (cDir)
do form ±íµ¥1.scx
read events
set talk on
set century off
set date to american
set mark to "/"
close all
quit