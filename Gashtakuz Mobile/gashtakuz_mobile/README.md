# GashtakUz Mobile

Flutter mobile client for the current GashtakUz ASP.NET backend.

The app is wired to the backend controllers that currently exist:

- `GET/POST/PATCH/DELETE api/User/...`
- `GET/POST/PATCH/DELETE api/Role/...`
- `GET/POST/PATCH/DELETE api/PenaltyRule/...`

Default API base URL:

```bash
http://10.0.2.2:5090/api
```

That works for Android Emulator when the backend runs on host port `5090`.
For a real Android/iOS device, run with:

```bash
flutter run --dart-define=API_BASE_URL=http://YOUR_HOST:5090/api
```

If Android/iOS platform folders are missing, recreate only those platforms:

```bash
flutter create --platforms=android,ios .
flutter pub get
flutter run
```
