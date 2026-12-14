# Repo safety

The system is in real use in production. These rules win over any skill.

- Git: agents never push to `master` and never merge; the owner merges. Reading `git log`, `diff`, `status` and `blame` is allowed.
- Database: EF migrations against the production database are the owner's step. Never run `dotnet ef database update` or a SQL script against it.
- The app migrates on start (`Database.Migrate()` in `AlAsma.Admin/Program.cs:106`): never run it with the production connection string.
- Deploys are the owner's step.
- Secrets: `appsettings*.json` values, connection strings and the seeded SuperAdmin credentials are never committed or copied into code, docs, task files, logs or chat. They live in User Secrets (local) and environment variables (hosting); `appsettings.Example.json` holds placeholders only.
