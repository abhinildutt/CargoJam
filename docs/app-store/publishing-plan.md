# Dock Dash 1.0: publishing plan

Written 7 Dec 2026 after a test pass on `main` (ad71c3f). The store text is in [listing.md](listing.md).

## Test results on main

| Check | Result |
|---|---|
| Compile Core, Meta and Game (editor and iOS player defines) | Pass |
| Unit tests (`tools/check/check.py`) | 261 passed, 0 failed |
| Level grading (`tools/levelgen grade`) | 99 of 100 in band. **Level 100 fails** (see below) |
| Unity iOS build, then Xcode build for the Simulator | Pass, with no compile errors |
| Fresh install on the iPhone 17 Pro Simulator (iOS 26.5) | Title → home → Level 1 tutorial → win (+40 coins) → Level 2 |
| Level 43 (frost, straps, bollards, mystery), Undo, Pause | Work |
| Force quit and relaunch | Progress and coins kept |
| Errors or exceptions in the device log | None |
| Store icon 1024 px, no alpha | OK |
| Info.plist | 1.0.0 (1), iPhone only, portrait only, display name "Dock Dash" |
| Screenshots | 7 at 1320×2868 and 7 at 1206×2622, no alpha, no dev button showing |
| Unity cloud services (analytics, crash reporting, ads) | All off, so the "Data Not Collected" label is accurate |

Not covered by the Simulator: real-device frame rate, haptics, sound on the phone's speaker, and the
release runtime. Unity ships only a development runtime for the Simulator, so the dev-only
**Levels** button always shows there. Check on TestFlight that it is gone (step 5).

### Level 100 is harder than its band

The thoughtful bot fails it 81% of the time, against a HARD band of 25–74% (target 66%).
Regenerating with the default seed gives the same board, so the generator also flags it. It is
solvable (the solver proves it), and it is the final level, so shipping it is defensible. If you
want it in band, try another seed for that level (`--levels 100 --seed N`) and keep a board whose
smart fail lands near 0.66.

## Before submitting

Done on 7 Dec 2026:

- The release settings are committed on `main`: version 1.0.0, build 1, iPhone only, automatic
  signing, `submitAnalytics: 0` (Unity's hardware stats; it must be off for "Data Not Collected"),
  4× MSAA and the iOS build profile.
- The privacy and support pages carry the contact email and are served by GitHub Pages from
  `main` → `/docs`, at the URLs in listing.md.
- Builds mark themselves as using no non-exempt encryption (`Assets/Editor/IosInfoPlist.cs`).

Still to keep in mind: **leave `feature/phase0-launch-prep` out of 1.0.** It adds GameAnalytics,
notifications and a rating prompt. With analytics in, the privacy label, privacy policy and App
Review answers all change. Ship 1.0 as is, and bring that branch in for 1.1 with an updated label.

## Step by step

### 1. Apple accounts (one time; enrollment can take 1–2 days)

- Enroll in the **Apple Developer Program** ($99 a year) at developer.apple.com/programs, as an
  individual (the seller name shown is your legal name) or an organization (needs a D-U-N-S number).
- In App Store Connect → **Business**, accept the latest agreements. A free app needs no banking or
  tax forms.
- **EU trader status** (Digital Services Act): App Store Connect asks whether you are a trader. A
  trader's address, phone and email are shown on the EU product page. If you aren't ready to decide,
  leave the EU out of availability for now (listing.md covers this).

### 2. Create the app record in App Store Connect

**Apps → + → New App**, filled in from listing.md: name *Dock Dash: Truck Sort Puzzle*, bundle ID
`com.abhinildutt.cargojam` (register it under Certificates, Identifiers & Profiles first, or let
Xcode do it at the first archive), SKU `cargojam-ios`.

### 3. Build the release in Unity

1. **File → Build Profiles → iOS**. Make sure **Development Build is off**.
2. **Player Settings → iOS → Other Settings → Target SDK = Device SDK** (not Simulator SDK).
3. Check the version is 1.0.0. Raise **Build** by one for every upload (1, 2, 3…).
4. **Build** into `builds/ios` at the top of the repo (git ignores it). Choose **Replace** if Unity
   asks, so nothing from an old build carries over.

### 4. Archive and upload from Xcode

1. Open `Unity-iPhone.xcodeproj`. Target **Unity-iPhone → Signing & Capabilities**: tick
   *Automatically manage signing* and pick your paid team.
2. Set the device to **Any iOS Device (arm64)**, then choose **Product → Archive**.
3. In the Organizer: **Distribute App → App Store Connect → Upload**.
4. After 10–30 minutes the build appears under TestFlight. It doesn't ask about encryption: the
   build already says it uses none.

### 5. TestFlight on your own iPhone (don't skip this)

Add yourself as an internal tester, install **TestFlight** on the iPhone, then check:

- [ ] The home screen has **no Levels button** (it proves this is a release runtime)
- [ ] Fresh install: Play → the Level 1 tutorial hand → win → Level 2
- [ ] Sound, music and haptics, and that the toggles are remembered
- [ ] Smooth at 60 fps on a level from 40 up, with the phone not getting hot
- [ ] Take a call or switch apps mid-level, then come back: the level resumes
- [ ] Dynamic Island and home bar don't cover any buttons
- [ ] Daily reward, chest, journey and postcards open and close
- [ ] Lose a level on purpose: Continue and Retry work
- [ ] Delete and reinstall: starts fresh at Level 1 with 300 coins

### 6. Fill in the version page

From listing.md: subtitle, promotional text, description, keywords, support URL, copyright,
the 6.9" screenshots (and 6.3" if asked), App Privacy = **Data Not Collected**, price Free,
availability, and the App Review notes (no sign-in needed). Select the TestFlight build.

**Age rating:** Apple's age rating questionnaire changed in 2025 (ratings are now 4+, 9+, 13+, 16+
and 18+, with new questions on in-app controls and capabilities). Answer None or No throughout,
as in listing.md. You should get **4+**.

### 7. Submit

Choose **Add for Review → Submit**, with *Manually release this version*. Review usually takes
1–2 days. Common rejections for a game like this are a dead privacy or support URL, a crash on
the reviewer's device, or screenshots that don't match the app; this plan covers all three.

### 8. Release

When the status reads *Pending Developer Release*, press **Release This Version**. The app shows
up in search within a few hours (up to a day).

## Optional polish

- The Unity splash screen still shows at launch (`m_ShowUnitySplashScreen: 1`). Unity 6 lets
  Personal licenses turn it off (Player Settings → Splash Image), which takes about 2 s off startup.
