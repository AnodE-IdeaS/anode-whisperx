<p align="right"><a href="README.fa.md">فارسی</a> · <b>English</b> · <a href="README.tr.md">Türkçe</a> · <a href="https://t.me/AnodE_IdeaS">Telegram</a></p>

# AnodE WhisperX

**AnodE WhisperX is a private, offline subtitle generator and translator** for **Windows, macOS, and Linux** (Intel/AMD and ARM). Drop in videos, audio files, or whole folders, press **Start**, and get clean `.srt`, `.vtt`, or `.txt` subtitles in **Persian, English, or Turkish** — with optional offline neural translation into the other two languages.

Everything runs locally on your own computer using native **whisper.cpp** (speech recognition), **Silero VAD** (speech detection), and **llama.cpp + Tencent Hy-MT3** (translation), wrapped in a lightweight **.NET 10 + Avalonia** desktop app styled with F-UI's mineral matte interface. No Python, no PyTorch, no cloud uploads, and no accounts. *(Part of the **AnodE** family — formerly named WhisperX Lite.)*

![AnodE WhisperX](https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/ci-logs/screens/main-en-light.png)

<details>
<summary>More screenshots (dark, Persian RTL, Turkish)</summary>

![Dark](https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/ci-logs/screens/main-en-dark.png)
![Persian](https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/ci-logs/screens/main-fa-light.png)
![Turkish](https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/ci-logs/screens/main-tr-dark.png)

</details>

- [Credits and licences](#credits-and-licences)
- [AnodE WhisperX vs WhisperX & whisper.cpp — what is different?](#anode-whisperx-vs-whisperx--whispercpp--what-is-different)
- [Install](#install)
- [What the installer does](#what-the-installer-does)
- [Using the app](#using-the-app)
- [Models](#models)
- [Your word list](#your-word-list)
- [Command line](#command-line)
- [Updating, adding models, uninstalling](#updating-adding-models-uninstalling)
- [Where things are kept](#where-things-are-kept)
- [Privacy](#privacy)
- [Troubleshooting](#troubleshooting)
- [Changelog](#changelog)
- [For developers](#for-developers)

---

## Credits and licences

AnodE WhisperX is released under the [MIT licence](LICENSE) and stands on the work of these open-source projects:

| Project | Author | What AnodE WhisperX uses | Licence |
|---|---|---|---|
| [whisper.cpp](https://github.com/ggml-org/whisper.cpp) | ggml-org | Native C/C++ speech recognition engine (`whisper-cli`, `parakeet-cli`, `whisper-quantize`, VAD runner) | MIT |
| [llama.cpp](https://github.com/ggml-org/llama.cpp) | ggml-org | Local neural translation server (`llama-server` on `127.0.0.1`) | MIT |
| [OpenAI Whisper](https://github.com/openai/whisper) | OpenAI | Model architecture and tokenizer | MIT |
| [Silero VAD](https://github.com/snakers4/silero-vad) | Snakers4 | Voice Activity Detection (`ggml-silero-v6.2.0.bin`) to skip silence and music | MIT |
| [Hy-MT3](https://huggingface.co/tencent) | Tencent | Offline neural translation models (`Hy-MT3 7B` & `1.8B` GGUF) | See model page |
| Fine-tuned speech models | givia, MohammadGholizadeh, TheStageAI, TurkMedSTT, NVIDIA Parakeet | Language-specific Persian, English, and Turkish checkpoints | See each model page |
| [FFmpeg](https://ffmpeg.org) | FFmpeg | Decoding any audio/video container (reused if installed or downloaded separately) | LGPL / GPL |
| [Avalonia](https://avaloniaui.net) | AvaloniaUI | Cross-platform desktop UI framework (`.NET 10 LTS` + `Avalonia 12.2.2`) | MIT |
| [Inter](https://rsms.me/inter/) & [Vazirmatn](https://github.com/rastikerdar/vazirmatn) | Rasmus Andersson, Saber Rastikerdar | Bundled Latin and Persian typefaces for consistent rendering on every OS | SIL OFL 1.1 |

Models are downloaded directly from their authors' Hugging Face pages and keep their own licences.

---

## AnodE WhisperX vs WhisperX & whisper.cpp — what is different?

The original [WhisperX](https://github.com/m-bain/whisperX) is a powerful Python research pipeline, and [whisper.cpp](https://github.com/ggml-org/whisper.cpp) is a fast C++ command-line engine — but setting either one up for everyday Persian, English, and Turkish subtitling usually means juggling Python environments, CUDA/cuDNN mismatches, manual Hugging Face conversions, and separate tools for translation and word fixes.

**AnodE WhisperX** turns that entire workflow into a single offline desktop & CLI suite:

### 1. Zero Python, PyTorch, or CUDA toolkit setup

- Original Python WhisperX requires Python, PyTorch, `torchaudio`, `faster-whisper`, and matching CUDA/cuDNN libraries (often 5–10 GB of fragile environment dependencies).
- AnodE WhisperX is a **self-contained native `.NET 10 + Avalonia` binary** paired with an explained 11-step installer (`anode-whisperx-setup`). It inspects your hardware, downloads the exact GPU-accelerated `whisper.cpp` and `llama.cpp` binaries for your machine (CUDA on Windows, Metal on Apple Silicon, Vulkan on Linux, or CPU fallback), verifies them with a self-test, and leaves Python out of the picture completely.

### 2. F-UI-styled native desktop app (plus full CLI)

- Designed around [AnodE Panel](https://github.com/AnodE-IdeaS/anode-panel)'s *(formerly F-UI)* mineral matte visual system: floating grouped sidebar, hairline-bordered cards, pill status chips, 5 muted light/dark accent themes (*Slate, Sage, Clay, Plum, Graphite*), bundled **Inter** and **Vazirmatn** fonts, and native **RTL layout in Persian** (plus English and Turkish).
- Drag and drop videos, audio, `.srt` files, or entire folders into a background queue that keeps your computer awake while processing — or automate everything headlessly with `anode-whisperx-setup transcribe`, `fix`, and `convert`.

### 3. Curated Persian, English & Turkish models with automatic conversion

- Instead of making you hunt for GGML files or write Python export scripts, AnodE WhisperX includes a curated catalog of high-accuracy fine-tuned models — including **Persian givia turbo v6** (`6.9%` WER on FLEURS), **Persian Gholizadeh turbo**, **English TheWhisper turbo**, **English Parakeet v3**, **Turkish TurkMedSTT large-v3** (`7.9%` WER), and **Turkish Whisper turbo**.
- Its built-in C# converter (`anode-whisperx-setup convert`) automatically converts Hugging Face Whisper checkpoints into `whisper.cpp` GGML format and quantizes them to 8-bit (`Q8_0`) locally during setup, cutting disk and VRAM usage in half.

### 4. Built-in offline subtitle translation into Persian, English & Turkish

- OpenAI Whisper's built-in `--task translate` can only translate speech *into English*.
- AnodE WhisperX bundles local **llama.cpp + Tencent Hy-MT3 (7B / 1.8B)** running strictly on `127.0.0.1` to translate `.srt` subtitles cleanly between **Persian, English, and Turkish** while preserving timestamps, cue numbering, and line breaks.

### 5. Silero VAD segmentation + your own domain word list

- Runs **Silero VAD v6.2.0** ahead of transcription so music and long silences are skipped, avoiding Whisper's classic hallucination loops.
- Includes a user-owned UTF-8 **word list** (`wrong => right` and guessed `=>?` rules, plus optional Persian prompt hinting) to automatically fix names, acronyms, and technical terms — never overwritten during upgrades.

### Side-by-side comparison

| Area | Python WhisperX | Raw `whisper.cpp` | AnodE WhisperX |
|---|---|---|---|
| **Installation** | Python, PyTorch, `faster-whisper`, CUDA/cuDNN | Manual build or CLI zip | One-line installer (`anode-whisperx-setup`) with 11 explained steps & resumable downloads |
| **Interface** | CLI only | CLI only | Native **F-UI-styled Avalonia GUI** (EN / FA RTL / TR, light/dark, 5 accents) + full CLI |
| **GPU acceleration** | NVIDIA CUDA (via PyTorch) | Manual compile flags per OS | Auto-detected **CUDA** (Windows), **Metal** (Apple Silicon), **Vulkan** (Linux), or CPU |
| **Persian & Turkish models** | Manual Hugging Face download | Manual Python conversion to GGML | Curated catalog (**givia v6**, **TurkMedSTT**, **TheWhisper**, **Parakeet v3**) + built-in HF→GGML converter & Q8 quantizer |
| **Subtitle translation** | Whisper English-only translate | Whisper English-only translate | Built-in offline **llama.cpp + Hy-MT3 (7B / 1.8B)** translating between Persian, English & Turkish |
| **Silence & hallucination guard** | PyTorch VAD | Separate VAD CLI step | Integrated **Silero VAD v6.2.0** pipeline + configurable subtitle lengths (`5s` / `8s` / `12s`) |
| **Custom vocabulary fixes** | None built in | None built in | User-owned UTF-8 word list (`=>`, `=>?`, prompt hinting) + standalone `.srt` fix mode |
| **Privacy & footprint** | Offline after pip/HF downloads | Offline | **100% offline** after install; zero telemetry; app makes zero network calls |

---

## Install

You need about **10 GB** of free disk space for the recommended models (less if you pick fewer), and an internet connection during installation.

### Windows (10 or 11, x64 or ARM64)

**Option A — download:**

1. Open the [latest release](https://github.com/AnodE-IdeaS/anode-whisperx/releases/latest) and download `AnodE-WhisperX-windows-x64.zip` (or `-windows-arm64.zip` on an ARM laptop).
2. Right-click the zip → **Extract All…**
3. Open the extracted folder and double-click **`Install.bat`**. If Windows shows *"Windows protected your PC"*, click **More info → Run anyway** (the program is not signed with a paid certificate).

**Option B — one line in PowerShell:**

```powershell
irm https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/main/install/get.ps1 | iex
```

### macOS (12 Monterey or newer, Apple Silicon or Intel)

**Option A — one line in Terminal (easiest):**

```bash
curl -fsSL https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/main/install/get.sh | bash
```

**Option B — download:**

1. Download `AnodE-WhisperX-macos-arm64.tar.gz` (Apple Silicon: M1, M2, M3, M4…) or `AnodE-WhisperX-macos-x64.tar.gz` (Intel Mac) from the [latest release](https://github.com/AnodE-IdeaS/anode-whisperx/releases/latest).
2. Double-click it to unpack.
3. In the unpacked folder, **right-click `Install.command` → Open → Open**. (A plain double-click is refused the first time because the app is not notarised by Apple.)

The app is placed in your **Applications** folder.

### Linux (x64 or ARM64; glibc 2.35+, e.g. Ubuntu 22.04, Debian 12, Fedora 36 or newer)

```bash
curl -fsSL https://raw.githubusercontent.com/AnodE-IdeaS/anode-whisperx/main/install/get.sh | bash
```

Or download `AnodE-WhisperX-linux-x64.tar.gz` / `-linux-arm64.tar.gz`, then:

```bash
tar -xzf AnodE-WhisperX-linux-x64.tar.gz
cd AnodE-WhisperX
./Install.sh
```

For the graphics card to be used, install your Vulkan driver (`sudo apt install mesa-vulkan-drivers libvulkan1` on Ubuntu/Debian; the NVIDIA driver already includes it). Without it, the processor is used.

The app appears in your applications menu.

### Automatic installation

All options of the installer can be given on the command line, for example:

```bash
./anode-whisperx-setup install --dir ~/AnodE-WhisperX --models 1,3,7 --yes
```

`--yes` accepts every recommended answer without asking.

---

## What the installer does

The installer is a text window that explains each step **before** doing it, shows a progress bar with speed and time left for every download, and can be stopped and started again at any time — downloads continue where they stopped.

| Step | What happens |
|---|---|
| 1. Your computer | Checks the system, memory, free disk space and graphics card, and picks the fastest engine for it. |
| 2. Folder | Asks where to install. An earlier installation is found and **updated in place** — nothing of yours is overwritten. |
| 3. Word list | Keeps your existing word list, or starts you with an example. |
| 4. Models | Shows the available models with size and memory needs, and ticks the ones that suit your computer. |
| 5. Prerequisites | Windows: Microsoft Visual C++ runtime (if missing). Linux: checks the Vulkan driver. |
| 6. Engines | Downloads `whisper.cpp` (speech) and `llama.cpp` (translation) built for your system. |
| 7. ffmpeg | Reads every audio/video format. An `ffmpeg` already on your computer is reused. |
| 8. Speech detector | Silero VAD, which finds where people speak. |
| 9. The app | Copies the app and creates shortcuts (Start menu + desktop / Applications / applications menu). |
| 10. Models | Downloads the chosen models; converts and compresses them to 8-bit where needed. |
| 11. Test | Runs each engine and model once, so you know everything works before you start. |

Nothing needs administrator rights, except the optional Visual C++ runtime on Windows, which Windows asks you to approve.

---

## Using the app

1. **Add files** — drag videos, audio or whole folders onto the window, or use the **+** button. An `.srt` file is only corrected and translated.
2. **Choose a speech model** — pick the one for the language spoken in the video.
3. **Translate to** (optional) — tick English, Persian and/or Turkish.
4. Press **Start**. Each file shows its progress; the computer is kept awake until the queue is done.

Subtitles are saved next to each video (or in a folder you choose) as `video.srt`, `video.en.srt`, `video.tr.srt`, …

| Option | What it does |
|---|---|
| Line length | Short / Normal / Long: at most about 5, 8 or 12 seconds per subtitle. |
| Formats | SRT (works everywhere), VTT (web players), TXT (plain text). |
| Fix my words | Corrects misheard words with your word list. **Edit** opens the list. |
| Hint my words to the model | Tells a Persian model which special terms to expect. Turn it off if you see repeated lines. |
| Skip files already done | Files that already have subtitles are skipped; right-click → **Do again** to redo one. |
| Use the graphics card | Much faster when supported; turn off if you see errors. |

Right-click a file for *Show in folder*, *Open subtitle*, *Do again* and *Remove*. The **appearance** button switches light/dark, the accent colour (Slate, Sage, Clay, Plum, Graphite) and the language of the app (English, فارسی, Türkçe).

---

## Models

| No | Name | Language | Size | Memory | Notes |
|---|---|---|---|---|---|
| 1 | Persian givia turbo | Persian | 1.6 GB download → 0.9 GB | 2 GB | Most accurate for Persian (v6 GGML) |
| 2 | Persian Gholizadeh turbo | Persian | 3.2 GB → 0.9 GB | 2 GB | A second opinion |
| 3 | English TheWhisper turbo | English | 3.2 GB → 0.9 GB | 2 GB | Most accurate for English |
| 4 | English Parakeet v3 | English | 0.7 GB | 1.5 GB | Very fast |
| 5 | Turkish TurkMedSTT large-v3 | Turkish | 3.1 GB → 1.6 GB | 2.5 GB | Most accurate for Turkish |
| 6 | Turkish Whisper turbo | Turkish | 0.9 GB | 1.5 GB | Faster |
| 7 | Hy-MT3 7B | Translation | 5.1 GB | 6.5 GB | Best translation |
| 8 | Hy-MT3 1.8B | Translation | 1.9 GB | 2.5 GB | Lighter translation |

"Memory" is graphics memory when the graphics card is used, otherwise normal RAM. The installer recommends models based on your hardware, and you can add or remove models at any time. Any other `whisper.cpp` model works too: place the `.bin` file in the `models` folder and name it `<Language> <name>.bin`, for example `Persian my-model.bin`.

---

## Your word list

The word list fixes words that speech models often get wrong — names, technical terms, and the vocabulary of your field. It is **yours**: the installer never replaces it, and it is not part of this repository (the repository only ships a neutral example).

One rule per line:

```text
wrong spelling | another wrong spelling => right text
```

* `=>?` marks a guess: it is still changed, and listed in the log so you can check it.
* A space at the very start or end is written as `\s`.
* Rules are applied from top to bottom; lines starting with `#` are ignored.
* Rules can also turn numbers written in words into digits (`بیست و پنج => ۲۵`).
* Save the file as UTF-8.

Open it with the **Edit** button in the app. To move it to another computer, copy the file (see [Where things are kept](#where-things-are-kept)); the installer also asks if you have one to import.

---

## Command line

The installer program doubles as a command-line tool:

```text
anode-whisperx-setup install    [--dir DIR] [--models 1,3,7] [--yes]
anode-whisperx-setup transcribe [--model NAME] [--translate en,fa,tr] [--out DIR] [--cpu] [--no-fix] FILES...
anode-whisperx-setup fix        FILE.srt...            # apply the word list only
anode-whisperx-setup convert    HF_FOLDER OUT.bin      # Hugging Face Whisper -> whisper.cpp
anode-whisperx-setup uninstall  [--all]
anode-whisperx-setup selftest
anode-whisperx-setup version
```

Example:

```bash
anode-whisperx-setup transcribe --model "English Parakeet v3" --translate fa ~/Videos/*.mp4
```

---

## Updating, adding models, uninstalling

* **Update:** run the installer of a newer release (or the one-line command again). It finds your installation and updates only what changed. Settings, models and your word list are kept.
* **Add models:** in the app, click **Add or update models…** (it opens the installer).
* **Uninstall:** `anode-whisperx-setup uninstall` removes the app, engines and models, and keeps your settings and word list; `anode-whisperx-setup uninstall --all` removes those too.

---

## Where things are kept

| What | Windows | macOS | Linux |
|---|---|---|---|
| App, engines, models | `%LOCALAPPDATA%\AnodE-WhisperX` | `~/AnodE-WhisperX` (app in `~/Applications`) | `~/.local/share/anode-whisperx` |
| Settings, word list | `%APPDATA%\AnodE WhisperX` | `~/Library/Application Support/AnodE WhisperX` | `~/.config/anode-whisperx` |

You can choose another folder for the app during installation. On Windows, use a folder name with only English letters, because the speech engine cannot open non-ASCII paths.

---

## Privacy

* Audio, video, subtitles, translations and your word list **never leave your computer**.
* The app makes no network connections at all. The translator runs as a local program that only listens on `127.0.0.1` (your own computer).
* The installer downloads only from GitHub (this project's releases, `whisper.cpp`, `llama.cpp`, `ffmpeg` builds), Hugging Face (models), `gyan.dev` (`ffmpeg` for Windows), and Microsoft (Visual C++ runtime). No analytics, no telemetry.
* All packages are built from this repository by GitHub Actions; build logs (`ci-logs`) and checksums (`SHA256SUMS.txt`) are published with every release.

---

## Troubleshooting

**Downloads fail or are very slow.** Run the installer again — downloads continue where they stopped. If `huggingface.co` is blocked where you are, use a VPN, or point model downloads to a mirror:

```bash
HF_ENDPOINT=https://hf-mirror.com ./anode-whisperx-setup install        # macOS / Linux
```
```powershell
$env:HF_ENDPOINT="https://hf-mirror.com"; .\anode-whisperx-setup.exe install   # Windows
```

**"Some parts are missing."** Run the installer again; it repairs what is missing.

**Errors with the graphics card.** Switch off *Use the graphics card*. On Windows, update the NVIDIA driver; on Linux, install the Vulkan driver.

**Repeated lines in Persian subtitles.** Switch off *Hint my words to the model*, or try the other Persian model.

**macOS says the app "is damaged" or "can't be opened".** Run once in Terminal:

```bash
xattr -dr com.apple.quarantine ~/Applications/"AnodE WhisperX.app"
```

**Something else.** Open the log (the list button in the toolbar), or run `anode-whisperx-setup selftest`, and open an issue with what it shows.

---

## Changelog

Every release updates both this file and [README.fa.md](README.fa.md); CI automatically enforces matching changelog entries and publishes them to the GitHub Release notes.

### v2.2.0 (2026-12-27)

Full rebrand from **WhisperX Lite** to **AnodE WhisperX** (`AnodE-IdeaS/anode-whisperx`) for a unified visual and naming language across the entire AnodE suite (**AnodE**, **AnodE Panel**, and **AnodE WhisperX**).

- **New AnodE WhisperX app icon & sidebar badge:** designed a cohesive icon matching **AnodE** and **AnodE Panel** (deep midnight navy squircle with glowing cyan-to-violet `"A"` monogram, warm gold orbital swoosh, and crisp subtitle accent bars at the base), generated programmatically by `tools/make_assets.py` (`.png`, `.ico`, `.icns`) and displayed in the app window icon and sidebar brand header.
- **Complete rebrand to AnodE WhisperX:** renamed the repository (`AnodE-IdeaS/anode-whisperx`), desktop binary (`AnodEWhisperX`), installer/CLI (`anode-whisperx-setup`), macOS bundle (`AnodE WhisperX.app`, `io.github.anode-whisperx`), Windows shortcuts (`AnodE WhisperX.lnk`), Linux `.desktop` entry (`anode-whisperx.desktop`), and release archives (`AnodE-WhisperX-<os>-<arch>`).
- **Seamless upgrade from WhisperX Lite:** automatically migrates settings and your custom word list from the legacy `WhisperX Lite` config folder and detects existing `WhisperX-Lite` model folders during install so existing users upgrade in place without re-downloading models.

### v2.1.0 (2026-12-26)

Major UI redesign matching **F-UI**'s mineral matte system, full upgrade to **.NET 10 LTS + Avalonia 12.2.2**, and updated speech/translation engines and language models.

- **F-UI-styled desktop interface:** redesigned the entire desktop app (`src/App`) with F-UI's mineral matte palette, floating grouped sidebar, hairline-bordered cards, pill status chips, 5 muted light/dark accent themes (**Slate, Sage, Clay, Plum, Graphite**), and a redesigned slate app icon — with full RTL support in Persian and updated off-screen screenshots.
- **Latest runtime & packages:** upgraded target framework and UI stack from `.NET 8` + `Avalonia 11.2.3` to **`.NET 10 LTS`** and **`Avalonia 12.2.2`**.
- **Updated speech & translation engines:**
  - Upgraded **`whisper.cpp`** from `b5454` to **`b5907` (`v1.9.6`)**, rebuilding and publishing the `engines-b5907` release for macOS ARM64 (Metal), macOS x64, Linux x64 (Vulkan), and Linux ARM64.
  - Upgraded **`llama.cpp`** to **`b13721`** (`b13050` on Intel macOS, the last release with macOS x64 binaries).
  - Updated the Windows **FFmpeg** fallback release to **`9.1`**.
- **Updated language models:**
  - **Persian givia turbo** now downloads the v6 ready-made GGML checkpoint directly (`1.6 GB` download instead of `3.2 GB` → `0.9 GB` Q8, `6.9%` WER on FLEURS).
  - **Turkish TurkMedSTT large-v3** replaces generic Whisper large-v3 as the default Turkish model (`7.9%` WER vs `12.1%` baseline).
  - Kept the latest **English TheWhisper turbo**, **English Parakeet v3**, **Turkish Whisper turbo**, and **Tencent Hy-MT3 7B / 1.8B** models.
- **Documentation & release automation:** rewrote English and Persian READMEs in F-UI's style with a detailed comparison against WhisperX & `whisper.cpp`, and added `tools/changelog.py` + CI checks to enforce bilingual changelogs and sync GitHub Release notes automatically.

### v2.0.1 (2026-12-09)

- **Fixed Windows installer hang:** fixed `wxl-setup` hanging after the speech engine check on Windows. `whisper-cli` prints its help and CUDA diagnostics to `stderr`, which filled the Windows pipe buffer when only `stdout` was drained. Both streams are now read concurrently, `stdin` is closed, hung probes are terminated on timeout, and `wxl-setup selftest` verifies full-`stderr` subprocesses on every OS.
- **Release pipeline reliability:** uploaded release packages sequentially with retries and uploaded `SHA256SUMS.txt` last so a transient upload error never leaves a release without binaries; normalized script line endings and set explicit `contents: write` on the `engines` release job.

### v2.0.0 (2026-12-08)

Initial native cross-platform release (replacing the earlier Python setup):

- Built the self-contained **Avalonia desktop app** (`src/App`), **core pipeline** (`src/Core`: audio extraction, Silero VAD v6.2.0 segmentation, `whisper.cpp` / Parakeet runner, Hugging Face & CTranslate2 → GGML converter, Q8 quantizer, user word list, local `llama.cpp` translator), and **11-step installer / CLI** (`src/Setup`, `wxl-setup`).
- Added automatic hardware detection and acceleration for NVIDIA CUDA (Windows), Apple Silicon Metal (macOS), and Vulkan (Linux), backed by CI-built `whisper.cpp` (`engines-b5454`) for macOS and Linux.
- Added trilingual UI (**English**, **Persian RTL**, **Turkish**) with bundled **Inter** and **Vazirmatn** fonts, mixed-direction text handling, non-mirrored icons in RTL, one-line installers (`install/get.ps1`, `install/get.sh`), and automated 6-platform GitHub Actions builds with off-screen screenshot rendering (`tests/Screens`).

---

## For developers

Requirements: **.NET 10 SDK**, **Python 3** with `Pillow`.

```bash
python3 tools/make_assets.py          # vocabulary, icons and fonts (downloaded and checked)
python3 tools/changelog.py check      # verify README.md & README.fa.md changelogs and RTL tags
dotnet publish src/Setup -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o out
dotnet publish src/App   -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true -o out/app
./out/anode-whisperx-setup selftest
```

Replace `linux-x64` with your target RID: `win-x64`, `win-arm64`, `osx-arm64`, `osx-x64`, `linux-x64`, or `linux-arm64`.

| Path | Purpose |
|---|---|
| `Directory.Build.props` | Single source of truth for the release `<Version>` |
| `src/Core` | Engine pipeline, subtitles, word list, local translator, HF→GGML model converter (no UI) |
| `src/Setup` | `anode-whisperx-setup`: 11-step installer and command-line tool |
| `src/App` | F-UI-styled cross-platform desktop app (Avalonia) |
| `tests/Screens` | Off-screen renderer generating light/dark/EN/FA/TR screenshots in CI |
| `install/` | One-line installers (`get.ps1`, `get.sh`) |
| `tools/` | `make_assets.py` (icons, fonts, mel vocabulary) and `changelog.py` (changelog verification & bilingual release notes) |
| `.github/workflows/build.yml` | Verifies changelogs, builds & tests all 6 platforms, renders screenshots, and publishes releases on `main` |
| `.github/workflows/engines.yml` | Builds `whisper.cpp` for macOS (Metal/x64) and Linux (Vulkan/ARM64) into `engines-<tag>` |
| `.github/workflows/docs-check.yml` | Fast check of `README.md` / `README.fa.md` changelogs & RTL tags, syncing GitHub Release notes on `main` |

**Licence:** [MIT](LICENSE). Included components and downloaded models keep their own licences (see [Credits and licences](#credits-and-licences)).
