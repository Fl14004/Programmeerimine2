# GitHubi harud

Õpetaja juhendi järgi tuleb üldised tööd esitada `main` (või `master`) harus ning Repository iseseisev töö `repository` harus.

Kui alustad GitHubis tühjast hoidlast, ava terminal projekti juurkaustas ja käivita:

```bash
git init
git add .
git commit -m "Projektijuhtimise rakendus ja kodutööd"
git branch -M main
git remote add origin SINU_GITHUBI_REPOSITORY_URL
git push -u origin main

git switch -c repository
git push -u origin repository
```

Kui hoidlas on juba `main` ja `repository` harud, ära loo neid käske pimesi uuesti; kasuta olemasolevaid harusid ja tee vastavad commitid. Selle ZIP-i sees ei ole `.git` kataloogi ega sinu GitHubi kaugühendust, seega ei saa ZIP ise sinu eest push'i teha.
