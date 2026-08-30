# GashtakUz

GashtakUz — qarindoshlar, mahalladoshlar yoki do'stlar guruhining muntazam yig'ilishlarini (gap-gashtak) avtomatlashtiruvchi platforma. Guruh a'zolarini, yig'ilish sanalarini, kelish-ketishni (davomat) va qoidabuzarlik uchun jarimalarni boshqarish imkonini beradi.

Loyiha ASP.NET Core (.NET 8) backend, PostgreSQL ma'lumotlar bazasi va Flutter asosidagi mobil ilovadan iborat.

## 🏗 Texnologiyalar

**Backend**
- ASP.NET Core 8 Web API
- PostgreSQL + Entity Framework Core 8 (Npgsql)
- MediatR (CQRS pattern)
- Swagger / Swashbuckle — API hujjatlashtirish

**Mobil ilova**
- Flutter (Android va iOS)
- `http` paketi orqali backend bilan ishlash

## 📁 Loyiha tuzilishi

Loyiha Clean Architecture bo'yicha qatlamlarga bo'lingan:

```
GashtakUz/
├── GashtakUz/                    # Web API qatlami (Controllers, Program.cs, konfiguratsiya)
├── GashtakUz.Domain/             # Entity'lar (User, Group, GroupMember, Meeting, Attendance,
│                                  #   Penalty, PenaltyRule, Role) va enum'lar
├── GashtakUz.Application/        # Biznes logika: MediatR command/query handler'lari
│                                  #   (Users, Groups, GroupMembers, Meetings, Attendances,
│                                  #   Penalties, PenaltyRules, Roles)
├── GashtakUz.Infrastructure/     # DbContext va EF Core migratsiyalari
└── Gashtakuz Mobile/
    └── gashtakuz_mobile/         # Flutter mobil ilova
```

## ✨ Asosiy funksionallik

API quyidagi modullarni o'z ichiga oladi (`api/[controller]/[action]` route shabloni bilan, har biri GetList/Get/Create/Update/Delete amallariga ega):

| Controller | Vazifasi |
|---|---|
| `UserController` | Foydalanuvchilarni boshqarish |
| `GroupController` | Guruhlarni (gashtak jamoalarini) boshqarish |
| `RoleController` | Guruh ichidagi rollarni boshqarish |
| `MeetingController` | Yig'ilishlarni rejalashtirish (holat: Planned, Completed, Cancelled) |
| `PenaltyRuleController` | Jarima qoidalarini belgilash |
| `PenaltyController` | A'zolarga qo'llangan jarimalarni boshqarish |

Domenda shuningdek quyidagilar mavjud:
- **GroupMember** — foydalanuvchining guruhdagi a'zoligi va roli
- **Attendance** — yig'ilishga kelish-ketish holati (Present, Late, Absent, ExcusedAbsent)
- **PenaltyReason** — jarima sababi (LateArrival, Absence)

## ⚙️ O'rnatish va ishga tushirish

### Talablar
- .NET 8 SDK
- PostgreSQL
- Flutter SDK (mobil ilova uchun)

### Backend

1. Repozitoriyni klonlang:
   ```bash
   git clone https://github.com/SohibCore/GashtakUz.git
   cd GashtakUz
   ```

2. `GashtakUz/appsettings.json` faylida ulanish satrini o'zingizning muhitingizga moslang:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=GashtakUz.WebApi;Username=postgres;Password=SIZNING_PAROLINGIZ"
     }
   }
   ```

3. Ma'lumotlar bazasi migratsiyalarini qo'llang:
   ```bash
   dotnet ef database update --project GashtakUz.Infrastructure --startup-project GashtakUz
   ```

4. Loyihani ishga tushiring:
   ```bash
   dotnet run --project GashtakUz
   ```

5. Development muhitida Swagger UI orqali API'ni tekshiring: `https://localhost:{port}/swagger`

### Mobil ilova

```bash
cd "Gashtakuz Mobile/gashtakuz_mobile"
flutter pub get
flutter run
```

## 🔐 Xavfsizlik bo'yicha muhim eslatma

Joriy `GashtakUz/appsettings.json` fayli **haqiqiy baza paroli bilan repozitoriyga qo'shilgan**. Buni tezroq tuzatish tavsiya etiladi:

1. PostgreSQL parolini darhol almashtiring (chunki eski parol repo tarixida qolib ketadi).
2. `appsettings.json` faylini `.gitignore` ga qo'shing va uni repo tarixidan olib tashlang (`git filter-repo` yoki BFG Repo-Cleaner yordamida).
3. Uning o'rniga faqat maxfiy ma'lumotlarsiz `appsettings.Example.json` namunasini repo'da qoldiring, haqiqiy qiymatlarni esa mahalliy muhitda yoki environment variable/User Secrets orqali saqlang.

## 📄 Litsenziya

Loyiha muallifi: [SohibCore](https://github.com/SohibCore)
