# SCIALLA — landing page (tervezet)

Egyoldalas, konverzióközpontú landing page a SCIALLA coaching márkának.
Statikus HTML + CSS + ~120 sor JavaScript. Nincs build-lépés, nincs függőség.

---

## Fájlok

```
index.html            a landing page (12 szekció)
adatvedelem.html      jogi aloldal (kitöltendő)
impresszum.html       jogi aloldal (kitöltendő)
vercel.json           biztonsági fejlécek + cache
.vercelignore         mi NEM kerül fel a deployra
.gitignore            mi NEM kerül fel a GitHubra
assets/
  styles.css          teljes design rendszer, CSS custom property tokenekkel
  script.js           scroll-reveal, sticky header, mobil menü, CTA sáv, aktív menüpont, Cal.com, űrlap, animációk
  img/favicon.svg
_ajanlat/             árajánlat — se a GitHubra, se a deployra nem kerül fel
```

---

## Helyi megtekintés

```bash
python -m http.server 4321
```

Utána: `http://localhost:4321`

---

## Kitelepítés

A repo Vercelhez van kötve, tehát elég pusholni:

```bash
git add -A && git commit -m "Landing page" && git push
```

Kézi deployhoz: `npx vercel --prod`

---

## Az oldal szerkezete

| # | Szekció | Layout |
|---|---|---|
| 01 | Hero | aszimmetrikus split, Karina fotója jobbra kifutva, alatta név és titulusok |
| 02 | Miben segítek | hajszálvonalas sorindex |
| 03 | Kinek szól | Nebbia sáv, sticky cím + kétszintű lista |
| 04 | Rólam | sticky név + titulusok + a „scialla” szó jelentése, mellette a bemutatkozás |
| 05 | Hogyan dolgozom | négylépéses idővonal |
| 06 | Képsáv | teljes szélességű fotó, 21:9 |
| 07 | Szemlélet | teljes szélességű sötét sáv, egy mondat |
| 08 | Vélemények | tipográfiai idézetek, kártya nélkül |
| 09 | Mit / mit nem | kétoszlopos szedés |
| 09b | Díjak | Rapid Segítség + Fullextrás csomag, lemondási feltétel |
| 10 | Gyakori kérdések | Nebbia sáv, natív `<details>` harmonika |
| 11 | Első beszélgetés | az oldal egyetlen panelje |
| 12 | Időpontfoglalás | nagy tipográfiai blokk |

---

## Fotók

| Hol | Kép |
|---|---|
| Hero | Karina saját fotója: `assets/img/karina-1000.jpg` és `karina-640.jpg` (srcset) |
| Képsáv | Unsplash `photo-1703914647827-5e4d2e7d5365` — tea laptop mellett: `assets/img/kepsav-2000.jpg` (asztal) és `kepsav-1000.jpg` (mobil) |

Minden kép és betűtípus a saját tárhelyről töltődik, az oldal nem küld kérést külső szolgáltatónak
(az űrlap beküldését kivéve). A `.photo` és `.band__img` osztály egységes tónust
ad a képeknek (`saturate(.92) contrast(1.03)` + finom sötét lefutás).

---

## Állapot: élesítve (2026. december 3.)

Az oldal él a **https://www.scialla.hu** címen, a keresők indexelhetik. Helyőrző (`[ … ]`,
a `.ph` osztály) egyik oldalon sem maradt; ha később új kerül be, az oldalon szaggatottan
aláhúzott, sárgaréz színnel látszik.

| Oldal | Keresőkben |
|---|---|
| `index.html`, `impresszum.html`, `adatvedelem.html` | igen (`index, follow`, a `sitemap.xml`-ben) |
| `koszonjuk.html`, `404.html` | nem (`noindex`) |

- **Vélemények:** valódiak, a szerzők írásos hozzájárulása Karinánál megvan.
- **Jogi szövegek:** az ÁSZF-et és az adatvédelmi tájékoztatót jogász átnézte; a tájékoztató
  hatályos: 2026. december 3., adatmegőrzés: 2 év, illetve a hozzájárulás visszavonásáig.
- **Ha később bekerül:** Cal.com (`#calEmbed` `data-cal-link`) vagy látogatottságmérés —
  mindkettőt az adatvédelmi tájékoztatóba is be kell írni.

> Az asset-hivatkozásokon `?v=14` verziószám van. **Minden CSS/JS módosítás után
> növeld meg** (`?v=15`), különben a visszatérő látogató egy órán át a régi
> fájlt kapja a Vercel cache-éből.

---

## SEO

- **Kulcsszavak (Karina listája, max. 10):** coaching, séma, önismeret, minták, stressz
  (elsődlegesek), önbizalom, szorongás, párkapcsolati problémák, kapcsolati problémák, család.
  Szerepelnek a címben, a leírásban, a `keywords` metában és a látható szövegben.
- **Strukturált adat:** `ProfessionalService` JSON-LD az `index.html` `<head>`-jében
  (név, szakember, elérhetőség, székhely, ajánlatok).
- `robots.txt` és `sitemap.xml` a gyökérben.
- Saját domain: **https://www.scialla.hu** (DotRoll DNS: `A @ 76.76.21.21`, `CNAME www cname.vercel-dns.com`; a `scialla.hu` 308-cal a www-re irányít; a régi `scalia-sable.vercel.app` is ide irányít).
- **Google Search Console:** a `www.scialla.hu` (vagy `scialla.hu` domain-tulajdon) ellenőrzése
  DNS TXT rekorddal a DotRoll domainkezelőjében, majd a `https://www.scialla.hu/sitemap.xml` beküldése.

---

## Design rendszer dióhéjban

| Token | HEX | Szerep |
|---|---|---|
| `--carta` | `#FAF9F7` | alap háttér |
| `--nebbia` | `#EFEEEA` | másodlagos sáv és az egyetlen panel |
| `--ink` | `#1F2A28` | szöveg, gombok, sötét sáv, footer |
| `--pietra` | `#5C6461` | másodlagos szöveg |
| `--filo` | `#DFDDD7` | hajszálvonal |
| `--ottone` | `#7F6440` | akcent világos alapon |
| `--ottone-chiaro` | `#C4A574` | akcent sötét alapon |

Betűk: **Newsreader** (címek, 200–500 súly, dőlt is) + **Schibsted Grotesk** (szöveg, UI), saját tárhelyről:
`assets/fonts/*.woff2` (változtatható vastagság, latin + latin-ext — a magyar ő/ű a latin-extben), `@font-face` a
`styles.css` elején, a főoldal két latin fájlt előtölt. Licenc: SIL Open Font License 1.1.
Töréspontok: 600 / 900 / 1000 / 1200 px. 1000 px alatt a fejlécben „Menü” gomb nyit egy
teljes képernyős menüt (csak JS-sel), és alsó sticky CTA sáv jelenik meg a hero elhagyása után.

---

## Ellenőrzött viselkedés

Böngészőben, futó szerveren mérve — nem csak elméletben:

- **Nincs vízszintes görgetés** 320 / 375 / 768 / 1024 / 1440 / 1920 px-en.
- **Nincs konzolhiba**, nincs 404-es kérés, mindhárom fotó betölt.
- **A tartalom JavaScript nélkül is látszik** (a rejtett kezdőállapotot csak a
  `js` osztály kapcsolja be, plusz van egy 4 másodperces biztonsági háló).
- **A GYIK JavaScript nélkül is működik** — natív `<details>` elem.
- **`prefers-reduced-motion`** esetén minden animáció kikapcsol.
- **Minden érintési cél ≥ 44 px**, átfedés nélkül.
- **Sticky elemek** (header, „Kinek szól” és GYIK cím) mérve működnek — a `html`-en
  `overflow-x: clip` van, nem `hidden` a `body`-n, épp emiatt.
- **Aktív menüpont** követi a görgetést, szekciónként pontosan egy aktív.
- Egy `h1`, hézagmentes címhierarchia, minden képnek van `alt`-ja,
  minden horgonylink létező célra mutat.
- Képek `aspect-ratio`-val és `srcset`-tel, előre lefoglalt hellyel (nincs
  layout-ugrás).

> A `.claude/launch.json` csak helyi előnézethez kell; se a GitHubra, se a
> deployra nem kerül fel.

---

## Időpontfoglalás (Cal.com)

A `#foglalas` szekcióban beágyazott Cal.com naptár van, de **csak akkor jelenik meg,
ha az `index.html`-ben a `#calEmbed` elem `data-cal-link` attribútuma ki van töltve**
(pl. `data-cal-link="scialla/ismerkedes"`, vagyis a `cal.com/` utáni rész).

- Üres értéknél nincs naptár; ilyenkor a kapcsolatfelvételi űrlap a foglalás módja.
- A Cal.com szkript csak akkor töltődik be, amikor a látogató a foglalás közelébe görget.
- Ha a szkript nem tölt be, vagy 12 másodperc alatt nem jelenik meg a naptár, az űrlap marad
- Élő naptár mellett az űrlap „Inkább írnál?” címmel, másodlagos útként jelenik meg.
- **Az adatvédelmi tájékoztatóba be kell írni a Cal.com-ot** mint adatfeldolgozót.

Helyi előnézet Python nélkül: `powershell -File .claude/serve.ps1` → `http://localhost:4321`

---

## Kapcsolatfelvételi űrlap

A `#foglalas` szekció alján (`#uzenet`). Mezők: név*, e-mail*, telefon, témák
(több is jelölhető), szolgáltatás (ismerkedő / Rapid Segítség), időpont-preferencia (délelőtt / délután / este), szabad szöveg,
adatkezelési hozzájárulás*. Magyar nyelvű, mezőnkénti hibaüzenetek; spamcsapda (`_gotcha`).

**Küldés:** a `#contactForm` `action` attribútuma dönt.

- `mailto:karina@scialla.hu`: tartalék — a látogató levelezőprogramja nyílik meg a kitöltött levéllel.
- **Jelenleg:** `https://formspree.io/f/xkjrdyao` („SCIALLA weboldal” form, címzett karina@scialla.hu): háttérben küld, utána köszönő üzenet jelenik meg. A témák és az időpontok egy sorba fűzve mennek, a levél tárgya „Új jelentkezés a weboldalról — [név]”, válaszcím a megadott e-mail. A Formspree-ben a reCAPTCHA legyen kikapcsolva.
  Ingyenes Formspree fiók → új űrlap → az URL-t az `action`-be. Más szolgáltató is jó,
  ha JSON választ ad `Accept: application/json` fejlécre.

> A témaválasztás egészségügyi adatnak minősülhet (GDPR 9. cikk). A hozzájárulás
> szövege ezt lefedi, de **az adatvédelmi tájékoztatóba be kell írni** az űrlapot és
> az űrlapszolgáltatót is.

---

## Animációk

Mind kikapcsol `prefers-reduced-motion` esetén, és JS nélkül is minden látszik.

- Szekcióelemek: felúszás + enyhe elmosódásból élesedés (`.reveal`).
- Nagy címek (`.split`): szavanként felúsznak; a felolvasó az `aria-label`-ben az egész mondatot kapja.
- Fotók: alulról kinyíló maszk, a kép közben a helyére ül.
- Eyebrow-k előtti vonal, sötét sáv vonala, idővonal: kirajzolódnak.
- Képsáv: enyhe parallax; fejléc alján olvasási csík — CSS scroll-driven animációval,
  ahol a böngésző nem támogatja, egyszerűen elmarad.
- GYIK: lágy nyitás (`::details-content`, Chrome 131+), máshol azonnali.
- Mobil menü sorai egymás után úsznak be; űrlap: kiterülő aláhúzás fókuszra, chip-ek, pipa-animáció.

---

## Logó — Karina saját arculata

Karina logója (tűz és víz egy körben, arany lótusz, „SCIALLA – LÉLEKVEZETÉS”) raszteres,
akvarelles kép. Forrás: Karina átlátszó hátterű eredetije (`_logo/export/scialla-logo-eredeti.png`);
a jel és az ikonok ebből vannak kivágva és méretezve (`_logo/tools/LogoTools.cs`).

| Fájl | Mire |
|---|---|
| `assets/img/logo/scialla-jel.png` | a kör alakú jel, a fejlécben a „SCIALLA” felirat mellett |
| `assets/img/favicon-48.png` | böngészőfül |
| `assets/img/apple-touch-icon.png`, `icon-192.png`, `icon-512.png` | telefonos ikonok (`site.webmanifest`), krém háttéren |
| `assets/img/og-image.png` | 1200×630 megosztási kép: teljes logó + mottó (`_logo/render/og.html`) |
| `_logo/export/scialla-logo-atlatszo.png`, `scialla-jel-atlatszo.png` | átlátszó hátterű kivágások |

- A fejlécben csak a jel és a talpas, ritkított „SCIALLA” felirat van (a teljes logó apróban
  olvashatatlan); 375 px alatt csak a jel.
- Sötét háttéren (lábléc) a logó felirata nem olvasható, ott csak szöveges „SCIALLA / Lélekvezetés” áll.
- A korábbi saját tervezésű „Sárkányfarok” logó a `_logo/sarkanyfarok/` mappában van archiválva.
- Az eredeti szinte teljesen félig átlátszó, sötét háttéren színes szélek látszanak benne: csak világos háttéren használjuk.

---

## Levelezés (karina@scialla.hu) — DNS

A postafiók a DotRoll cPanel-tárhelyén van; a domain DNS-zónája a DotRoll domainkezelőjében
(nem a cPanelben — a cPanel „SPF telepítése / DKIM engedélyezése” gombjai oda nem írnak).

| Rekord | Típus | Érték |
|---|---|---|
| `scialla.hu` | MX | `10 mail.scialla.hu` |
| `mail.scialla.hu`, `webmail.scialla.hu` | A | `185.33.55.1` |
| `scialla.hu` | TXT (SPF) | `v=spf1 mx include:spf.webspacecontrol.com ~all` |
| `scialla.hu` | TXT | `google-site-verification=k8N_CLihlYloCVJ94OZ_NBtzwdygk4Es3-qLmRp9L8E` (Search Console — ne töröld) |
| `default._domainkey.scialla.hu` | TXT (DKIM) | a cPanel „E-mail védelem” oldalán generált 2048 bites kulcs |
| `_dmarc.scialla.hu` | TXT (DMARC) | `v=DMARC1; p=none` |

Levelezőprogram: IMAP/SMTP szerver `thcjpdwx.loginssl.com` (993 / 465, SSL), felhasználónév a teljes cím.
A kimenő szerver 185.33.55.231 (cpmail01-mailout1.webspacecontrol.com), ezt az `include` lefedi.
Pár hét hibátlan működés után az SPF `~all` → `-all`, a DMARC `p=none` → `p=quarantine` szigorítható.

---

## Köszönőoldal és válaszsablonok

- Sikeres űrlapküldés után az oldal a `koszonjuk.html`-re lép (noindex, nincs a sitemapben).
  Mit kap a látogató: mi történik most (3 lépés), hasznos linkek, krízisvonal (116-123, 112).
  Ha a Rapid Segítséget választotta, egy plusz mondat jelenik meg (a választás `sessionStorage`-ban
  megy át, személyes adat nem).
- JavaScript nélkül a Formspree saját köszönőoldala jelenik meg (az egyedi átirányítás ott fizetős).
- Automatikus visszaigazoló e-mail nincs (a Formspree-nél fizetős; a cPanel automatikus válasza
  minden bejövő levélre válaszolna). Helyette Karina személyes válaszsablonjai: `_sablonok/valasz-sablonok.md`
  (nem kerül a deployra).
