**2.1.0:** F-UI mineral matte redesign + latest runtime, engines, and language models.

* **F-UI-styled desktop interface:** redesigned with F-UI's mineral matte palette, floating grouped sidebar, hairline-bordered cards, pill status chips, 5 muted light/dark accent themes (Slate, Sage, Clay, Plum, Graphite), and an updated slate app icon, with full RTL support in Persian.
* **Latest packages & runtime:** upgraded from .NET 8 + Avalonia 11.2.3 to **.NET 10 LTS** and **Avalonia 12.2.2**.
* **Updated engines:** `whisper.cpp` **b5907 (v1.9.6)**, `llama.cpp` **b13721** (`b13050` on Intel macOS), and FFmpeg **9.1** Windows fallback.
* **Updated language models:**
  * **Persian givia turbo** now downloads the v6 ready-made GGML build directly (1.6 GB instead of 3.2 GB, 6.9% WER on FLEURS).
  * **Turkish TurkMedSTT large-v3** replaces generic Whisper large-v3 as the default Turkish model (fine-tuned on general Turkish speech: 7.9% WER vs 12.1% baseline).
  * Keeps the latest **English TheWhisper turbo**, **English Parakeet v3**, **Turkish Whisper turbo**, and **Tencent Hy-MT3 7B / 1.8B** translation models.

**Download the file for your system**, unpack it, and run the installer inside
(`Install.bat` on Windows, right-click → Open on `Install.command` on macOS,
`./Install.sh` on Linux). Or use the one-line commands in the README.

| System | File |
|---|---|
| Windows (most PCs) | `WhisperX-Lite-windows-x64.zip` |
| Windows on ARM | `WhisperX-Lite-windows-arm64.zip` |
| Mac with Apple Silicon (M1–M4) | `WhisperX-Lite-macos-arm64.tar.gz` |
| Mac with Intel | `WhisperX-Lite-macos-x64.tar.gz` |
| Linux (most PCs) | `WhisperX-Lite-linux-x64.tar.gz` |
| Linux on ARM | `WhisperX-Lite-linux-arm64.tar.gz` |

The installer downloads the engines and models it needs and explains every step.
An existing installation is updated in place: settings, models and your word list are kept.

`SHA256SUMS.txt` lists the checksums of the downloads. Full instructions:
[English](README.md) · [فارسی](README.fa.md) · [Türkçe](README.tr.md)
