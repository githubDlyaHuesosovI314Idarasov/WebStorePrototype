# Git Resources

## Knowledge

- [Book: Pro Git, глава 3 «Ветвление в Git» (рус.)](https://git-scm.com/book/ru/v2/Ветвление-в-Git-О-ветвлении-в-двух-словах)
  Первоисточник. Использовать для: модель «ветка — указатель на коммит», merge,
  удаление веток, отслеживание удалённых веток.
- [Docs: git-push, `--force-with-lease`](https://git-scm.com/docs/git-push#Documentation/git-push.txt---force-with-lease)
  Точное определение защиты от перезаписи чужой работы. Использовать для: разбор
  расхождений и почему `--force` опаснее.
- [Docs: Visual Studio — создание ветки](https://learn.microsoft.com/ru-ru/visualstudio/version-control/git-create-branch?view=vs-2022)
  Диалог New Branch, «Based on», «Checkout branch», «Track remote branch».
- [Docs: Visual Studio — fetch, pull, push, sync](https://learn.microsoft.com/ru-ru/visualstudio/version-control/git-fetch-pull-sync?view=vs-2022)
  Что именно делает Sync (pull, затем push) и почему VS блокирует push при отставании.
- [Docs: Visual Studio — Git settings](https://learn.microsoft.com/ru-ru/visualstudio/version-control/git-settings?view=vs-2022)
  Настройки «Prune remote branches during fetch», «Rebase local branch when pulling»,
  «Enable push --force-with-lease» (по умолчанию выключена).
- [Docs: Visual Studio — создание pull request](https://learn.microsoft.com/ru-ru/visualstudio/version-control/git-create-pull-request?view=vs-2022)
  PR из IDE, выбор целевой ветки, черновики.

## Wisdom (Communities)

- [Stack Overflow, тег git](https://stackoverflow.com/questions/tagged/git)
  Использовать для: конкретных ошибок git («divergent branches», «rejected non-fast-forward»).
- [r/git](https://reddit.com/r/git)
  Использовать для: разбора «правильно ли я поступил с историей», обсуждения практик.

> Примечание: русские страницы Microsoft Learn по Git машинно переведены
> («вытягивание», «подтолкнуть»). Названия пунктов русской Visual Studio сверяйте
> с реальным интерфейсом (см. `reference/git-branch-lifecycle.html`).

## Gaps

- Нет хорошего источника про командную модель ветвления именно для этого проекта
  (какая ветка стабильная, куда идут PR). Нужно уточнить у пользователя и записать
  в `AGENTS.md`/`MISSION.md`.
