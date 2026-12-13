# deluge by byte

A standalone Windows x64 firmware player for Synthstrom Deluge, powered by [delugemu v0.5.7](https://github.com/SynthstromAudible/delugemu/releases/tag/v0.5.7). Unofficial. No DAW required. This is an early build. Firmware runs inside delugemu's ARM machine with its own DSP and sequencer.

## Play

1. Extract the complete Windows ZIP. Keep deluge.exe beside the engine folder. Run deluge.exe on Windows 10 or 11 with .NET Framework 4.8. The build is unsigned.
2. Drop your extracted OLED .bin onto the loader or use Browse. It remembers the path. Firmware and samples stay local.
3. Choose Import SD folder to copy a backup of a Deluge card containing SONGS, SYNTHS, KITS and SAMPLES. Without an import the first start creates a blank 512 MB FAT32 card. The internal synth can play without factory samples.
4. Click Start deluge. Wait for the grid to light up. Press 1 through 8 to audition. Click steps and press Space. Press Enter for Sound. Turn encoders with the wheel or the two arrows. Click outside the arrows on the knob to push it. Hold left Alt to latch several controls until released.
5. Use R to record, Tab for Song, C for Clip, K for Keyboard, Shift for Shift and Backspace for Back. Ctrl+Alt+F toggles GTK fullscreen. Alt+F4 closes the emulator and returns to the loader. Finish saving in the firmware before closing.

## Card and audio

The active card is %LOCALAPPDATA%\byte\deluge\card.img. Export SD copies its contents to a new subfolder. Import creates an independent image and retains the old one as Backup-*.img. Allow room for both. Keep backups. Test save and reload before relying on this for sessions. Avoid junctions in import folders.

SDL output is the default. Try dsound or none for diagnosis. See engine.log via Data folder. Audio input, live external MIDI ports and CV hardware are outside this loader's scope. Audio timing and the OLED can vary with emulator speed. Active colors, overlays and some encoder faces come from the emulator. The fixed panel keeps its aspect ratio.

## Build

Run build.ps1 from Windows PowerShell, optionally with -Bundle pointing to the original DelugEmu-windows-x86_64.zip. The script verifies the pinned archive hash and builds deluge-Windows-x64.zip. No firmware is included. Run deluge.exe --test from a writable extracted copy to exercise card creation, panel generation and QEMU startup without opening the GUI. This creates a separate test directory and test-result.txt.

## Credits and licence

Launcher and panel by byte, GPL-2.0-or-later. Control geometry from delugemu contributors, GPL-2.0-or-later. [Licence text](https://www.gnu.org/licenses/old-licenses/gpl-2.0.html). The Windows package includes the original engine bundle with its LICENSE. [Engine source with QEMU submodule, build and packaging scripts](https://github.com/SynthstromAudible/delugemu/tree/v0.5.7). Third-party components retain their licences. Independent project, unaffiliated with Synthstrom Audible.
