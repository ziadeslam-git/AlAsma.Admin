# Prompts

Ready prompts to start a Claude Code session in this repo. Paste one, fill the `<...>`, and send. Each one sends
Claude down the [reading route](rules/reading-route.md) first, so it reads the same files in the same order every
time. This repo has no `AGENTS.md`: `CLAUDE.md` and the rules in [`rules/`](rules/) are the binding text.

## Start any session

```text
اقرا CLAUDE.md، وبعدين engineering/claude-skills/rules/reading-route.md وامشي عليه خطوة خطوة.
ما تقراش حاجة برا المسار، وما تفترضش أي حاجة: لو معلومة ناقصة اسألني باختيارات. repo-safety فوق أي حاجة.
```

## What's next

```text
امشي على reading-route لحد الخطوة 2، وقولي التاسك اللي عليها الدور من جدول Now في engineering/tasks/README.md،
وإيه اللي هتقراه ليها من الخطوة 4. ما تكتبش كود.
```

## Plan new work

```text
/plan-task <الشاشة أو الفيتشر في سطر، والأدوار (SuperAdmin، Admin، Author)، والنطاق، واللي برا النطاق>
```

## Groom an old or To Do task

```text
/groom-task <ID>
```

## Build a Ready task

```text
/implement-task <ID>
```

## Fix a bug

```text
/debug-task <العرَض: الصفحة (URL)، الدور، الخطوات، المتوقع، اللي حصل، local ولا production>
```

## Work on the store link

```text
/integration-task <V2-ANN من engineering/tasks/v2/phase-…، أو التغيير المطلوب في الربط مع المتجر>
اقرا Contract وMapping وOpen questions في engineering/integration.md، ولو أي سؤال التاسك مستنياه (في Open Questions بتاعتها أو "waits on" في Blockers) لسه من غير إجابة وقّف واسألني.
افتح التاسك التوأم في AlAsmaPro للقراية بس، وما تغيرش فيها حاجة.
```

## Close a session

```text
اقفل المسار بالعكس: ملف التاسك، README الفولدر، جدول Now والـ Index في engineering/tasks/README.md، وكل doc
اتغير (docs-stay-current)، وengineering/integration.md لو الربط مع المتجر اتغير. وبعدين اديني التقرير: الملفات
اللي اتغيرت، نتيجة الـ build، الـ manual check، وأي migration لازم أطبقها أنا، ورسالة commit في سطر.
```

## Make a skill from a repeated prompt

```text
/create-skill <البرومبت اللي بيتكرر، وبيتعمل إمتى، ومش المفروض يعمل إيه>
```
